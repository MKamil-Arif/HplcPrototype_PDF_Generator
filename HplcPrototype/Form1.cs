using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ScottPlot;
using System.Data;
using System.Diagnostics;

namespace HplcPrototype
{
    public partial class Form1 : Form
    {
        private ScottPlot.Plottables.Scatter chromatogramScatter;
        private double[] chromatogramTime;
        private double[] chromatogramSignal;

        public Form1()
        {
            InitializeComponent();
            
            // Add custom columns for label positioning
            dgvPeaks.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Label X Offset", Name = "LabelXOffset", Width = 70 });
            dgvPeaks.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Label Y Offset", Name = "LabelYOffset", Width = 70 });
            dgvPeaks.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Label Rotation", Name = "LabelRotation", Width = 70 });

            // QuestPDF License (Community)
            QuestPDF.Settings.License = LicenseType.Community;

            LoadDefaultData();
            SetupChart();
            
            btnUpdateChart.Click += (s, e) => UpdateChart();
            btnGeneratePDF.Click += (s, e) => GeneratePdf();
            btnExportLcd.Click += (s, e) => ExportLcd();
        }

        private void ExportLcd()
        {
            try
            {
                if (chromatogramTime == null || chromatogramSignal == null)
                {
                    MessageBox.Show("No chromatogram data to export.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double[] time = chromatogramTime;
                double[] signal = chromatogramSignal;

                if (time.Length == 0 || time.Length != signal.Length)
                {
                    MessageBox.Show("Invalid chromatogram data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Create a SaveFileDialog to let the user choose the file path
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "LCD Files (*.lcd)|*.lcd|All Files (*.*)|*.*";
                    saveFileDialog.FileName = $"Chromatogram_{DateTime.Now:yyyyMMdd_HHmmss}.lcd";
                    saveFileDialog.Title = "Save Chromatogram Data as .lcd";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName))
                        {
                            // Write header similar to [PDA Multi Chromatogram(Ch1)] section
                            sw.WriteLine("[PDA Multi Chromatogram(Ch1)]");
                            sw.WriteLine($"# of Points\t{time.Length}");
                            // For Interval, Start Time, End Time, we use the plot's current range and calculate an approximate interval
                            // This is a simplification; a real .lcd might have more precise metadata.
                            double startTime = formsPlot1.Plot.Axes.Bottom.Min;
                            double endTime = formsPlot1.Plot.Axes.Bottom.Max;
                            double intervalMsec = (time.Length > 1) ? (time[1] - time[0]) * 60 * 1000 : 0; // Convert min to msec
                            
                            sw.WriteLine($"Interval(msec)\t{intervalMsec:F0}"); // Format as integer
                            sw.WriteLine($"Start Time(min)\t{startTime:F5}");
                            sw.WriteLine($"End Time(min)\t{endTime:F5}");
                            sw.WriteLine("Intensity Units\tmV"); // Assuming mV from the chart
                            sw.WriteLine("Intensity Multiplier\t1");
                            sw.WriteLine("Type\tMultiChrom");
                            sw.WriteLine("Wavelength(nm)\t254"); // Based on Detector A 254nm
                            sw.WriteLine("Bandwidth(nm)\t4"); // Default or estimated

                            sw.WriteLine("R.Time (min)\tIntensity");

                            // Write data points
                            for (int i = 0; i < time.Length; i++)
                            {
                                // Replace comma with dot for decimal separator in time and intensity for consistency with typical data files
                                sw.WriteLine($"{time[i]:F5}	{signal[i]:F0}".Replace(',', '.'));
                            }
                        }
                        MessageBox.Show($"Chromatogram data exported to {saveFileDialog.FileName}", "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting .lcd: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDefaultData()
        {
            // Sample Info Defaults
            txtAcquiredBy.Text = "ACCUIRED";
            txtSampleName.Text = "SAMPLENAME";
            txtSampleID.Text = "SAMPLEID";
            txtTray.Text = "TRAY";
            txtVial.Text = "VIAL";
            txtInjectionVolume.Text = "INJECTIONVOLUME";
            txtDataFile.Text = "DATAFILE";
            txtMethodFile.Text = "METHODFILE";
            txtBatchFile.Text = "BATCHFILE";
            txtReportFormatFile.Text = "REPORTFORMATFILE";
            txtDateAcquired.Text = "DATEA";
            txtDateProcessed.Text = "DATEP";

            // Peak Table Defaults
            dgvPeaks.Rows.Add("1", "5.715", "26820727", "1290522", "0.3", "Beclomethasone Dipropionate", "0.3", "-900", "-90");
        }

        private void SetupChart()
        {
            //formsPlot1.Plot.Title("Chromatogram");
            //formsPlot1.Plot.YLabel("mV");
            //formsPlot1.Plot.XLabel("min");
            
            // Style to match the report (simple lines)
            formsPlot1.Plot.Axes.Bottom.Min = 0;
            formsPlot1.Plot.Axes.Bottom.Max = 15;
            formsPlot1.Plot.Axes.Left.Min = 0;
            formsPlot1.Plot.Axes.Left.Max = 2000;

            UpdateChart();
        }

        private void UpdateChart()
        {
            formsPlot1.Plot.Clear();

            // Simulate Chromatogram Data
            // 1. Baseline noise
            int pointCount = 1000;
            double[] time = new double[pointCount];
            double[] signal = new double[pointCount];
            double maxTime = 15.0;

            Random rand = new Random();

            for (int i = 0; i < pointCount; i++)
            {
                time[i] = (double)i / pointCount * maxTime;
                signal[i] = rand.NextDouble() * 5; // Minimal baseline noise
            }

            // 2. Add Peaks from DataGridView
            foreach (DataGridViewRow row in dgvPeaks.Rows)
            {
                if (row.IsNewRow) continue;
                
                if (double.TryParse(row.Cells[1].Value?.ToString(), out double retTime) &&
                    double.TryParse(row.Cells[3].Value?.ToString(), out double height))
                {
                    double heightMv = height / 1000.0; // Convert uV to mV
                    
                    // Parse width (col index 4), default to 0.4 if invalid
                    if (!double.TryParse(row.Cells[4].Value?.ToString(), out double width))
                        width = 0.4;
                        
                    AddGaussianPeak(time, signal, retTime, heightMv, width);
                    
                    // Add Peak Label using values from the grid
                    string name = row.Cells[5].Value?.ToString() ?? "";
                    
                    // Parse position and rotation, with defaults
                    if (!double.TryParse(row.Cells["LabelXOffset"].Value?.ToString(), out double xOffset)) xOffset = 0;
                    if (!double.TryParse(row.Cells["LabelYOffset"].Value?.ToString(), out double yOffset)) yOffset = 50;
                    if (!float.TryParse(row.Cells["LabelRotation"].Value?.ToString(), out float rotation)) rotation = -90;
                    
                    var label = formsPlot1.Plot.Add.Text($"{retTime} / {name}", retTime + xOffset, heightMv + yOffset);
                    label.Rotation = rotation;
                    label.LabelFontSize = 14;
                    label.LabelFontColor = ScottPlot.Colors.Black;
                    label.Alignment = ScottPlot.Alignment.MiddleLeft;
                }
            }

            // Store the data at the class level for the export function
            chromatogramTime = time;
            chromatogramSignal = signal;

            var scatter = formsPlot1.Plot.Add.ScatterLine(time, signal);
            chromatogramScatter = scatter; // Store the scatter plot reference
            scatter.Color = ScottPlot.Colors.Black;
            scatter.LineWidth = 0.25f;

            // Add 0 baseline line
            var baseline = formsPlot1.Plot.Add.HorizontalLine(0);
            baseline.Color = ScottPlot.Colors.Black;
            baseline.LineWidth = 0.1f;

            formsPlot1.Plot.Axes.Bottom.Min = 0;
            formsPlot1.Plot.Axes.Bottom.Max = 15;
            formsPlot1.Plot.Axes.Left.Min = -60; // Lift baseline
            formsPlot1.Plot.Axes.Left.Max = 2050; // increased slightly to show 2000 label

            // Set manual ticks for precise control
            ScottPlot.TickGenerators.NumericManual xTickGen = new ScottPlot.TickGenerators.NumericManual();
            for (double x = 0; x <= 15; x += 0.5)
            {
                if (x % 2.5 == 0) xTickGen.AddMajor(x, x.ToString("0.0"));
                else xTickGen.AddMinor(x);
            }
            formsPlot1.Plot.Axes.Bottom.TickGenerator = xTickGen;
            formsPlot1.Plot.Axes.Bottom.TickLabelStyle.FontSize = 15;
            formsPlot1.Plot.Axes.Bottom.MajorTickStyle.Length = 8;  // Increase major tick length
            formsPlot1.Plot.Axes.Bottom.MinorTickStyle.Length = 3;   // Increase minor tick length

            ScottPlot.TickGenerators.NumericManual yTickGen = new ScottPlot.TickGenerators.NumericManual();
            for (double y = 0; y <= 2000; y += 100)
            {
                if (y % 500 == 0) yTickGen.AddMajor(y, y.ToString("F0"));
                else yTickGen.AddMinor(y);
            }
            formsPlot1.Plot.Axes.Left.TickGenerator = yTickGen;
            formsPlot1.Plot.Axes.Left.TickLabelStyle.FontSize = 15;
            formsPlot1.Plot.Axes.Left.MajorTickStyle.Length = 8;  // Increase major tick length
            formsPlot1.Plot.Axes.Left.MinorTickStyle.Length = 3;   // Increase minor tick length


            // Styling: white background and no grid
            formsPlot1.Plot.HideGrid();
            formsPlot1.Plot.FigureBackground.Color = ScottPlot.Colors.White;
            formsPlot1.Plot.DataBackground.Color = ScottPlot.Colors.White;

            
            var annotation = formsPlot1.Plot.Add.Text("Detector A 254nm", 15,2050);
            annotation.LabelFontSize = 15;
            annotation.LabelFontColor = ScottPlot.Colors.Black;
            annotation.Alignment = ScottPlot.Alignment.UpperRight;

            formsPlot1.Refresh();
        }

        private void AddGaussianPeak(double[] time, double[] signal, double center, double height, double width)
        {
            for (int i = 0; i < time.Length; i++)
            {
                double t = time[i];
                // simple gaussian function
                double val = height * Math.Exp(-Math.Pow(t - center, 2) / (2 * Math.Pow(width / 2.355, 2))); // FWHM approx
                signal[i] += val;
            }
        }

        private void GeneratePdf()
        {
            try
            {
                // Export Chart as SVG
                //string chartSvg = formsPlot1.Plot.GetSvgXml(800, 400);
                string chartSvg = formsPlot1.Plot.GetSvgXml(800, 355);

                var doc = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(QuestPDF.Helpers.Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(10).FontFamily(QuestPDF.Helpers.Fonts.Arial));

                        page.Header().Element(ComposeHeader);
                        page.Content().Element(content => ComposeContent(content, chartSvg));
                        page.Footer().Element(ComposeFooter);
                    });
                });

                string fileName = $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                doc.GeneratePdf(fileName);

                Process.Start(new ProcessStartInfo(fileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ComposeHeader(IContainer container)
        {
            container.Column(headerCol =>
            {
                headerCol.Item().PaddingTop(-55).PaddingLeft(-55).Text("Report(Report Editor)").FontSize(9);

                headerCol.Item().PaddingTop(45).PaddingLeft(-10).Row(row =>
                {
                    // Logo Area (Left)
                    row.ConstantItem(100).Column(col =>
                    {
                        col.Item().PaddingTop(8).Container().Width(75).Height(35).Image("logo.png");
                    });

                    // Center Titles
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().PaddingLeft(-31).PaddingTop(1).AlignCenter().Text("Genix Pharma Private limited").FontSize(16).Bold();
                        col.Item().PaddingLeft(-30).PaddingTop(4).AlignCenter().Text("Scientific Research Analytical Laboratory").FontSize(16);
                        col.Item().PaddingLeft(-33).PaddingTop(-3).AlignCenter().Text("Analysis Report").FontSize(16);

                    });
                });

                // Section Title: <Sample Information>
                headerCol.Item().PaddingTop(2).PaddingLeft(-14).Text("<Sample Information>").FontSize(12).Bold();
            });
        }

        private void ComposeContent(IContainer container, string chartSvg)
        {
            container.PaddingLeft(-16).Column(column =>
            {
                column.Item().PaddingLeft(205).PaddingTop(5).Text("Sample Information").FontSize(9).FontFamily("Times New Roman");
                // Sample Information Table (No Borders)
                column.Item().PaddingTop(5).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(120);
                        columns.RelativeColumn();
                    });

                    AddInfoRow(table, "Acquired by", txtAcquiredBy.Text);
                    AddInfoRow(table, "Sample Name", txtSampleName.Text);
                    AddInfoRow(table, "Sample ID", txtSampleID.Text);
                    AddInfoRow(table, "Tray#", txtTray.Text);
                    AddInfoRow(table, "Vial#", txtVial.Text);
                    AddInfoRow(table, "Injection Volume", txtInjectionVolume.Text);
                    AddInfoRow(table, "Data File", txtDataFile.Text);
                    AddInfoRow(table, "Method File", txtMethodFile.Text);
                    AddInfoRow(table, "Batch File", txtBatchFile.Text);
                    AddInfoRow(table, "Report Format File", txtReportFormatFile.Text);
                    AddInfoRow(table, "Date Acquired", txtDateAcquired.Text);
                    AddInfoRow(table, "Date Processed", txtDateProcessed.Text);
                });

                column.Item().PaddingVertical(16);

                 //Section: Chromatogram
                column.Item().PaddingLeft(2).Text("<Chromatogram>").Bold().FontSize(12);
                column.Item().PaddingVertical(2);
                column.Item().PaddingLeft(5).Text("mV").FontSize(9);
                column.Item().PaddingLeft(20).Svg(chartSvg);
                column.Item().AlignRight().PaddingRight(5).PaddingTop(-7).Text("min").FontSize(9);
                column.Item().PaddingVertical(3);

                // Section: Peak Table
                column.Item().PaddingLeft(2).Text("<Peak Table>").Bold().FontSize(12);
                column.Item().PaddingLeft(4).PaddingTop(5).Text("Detector A 254nm").FontSize(10);

                // Peak Table (With Borders)
                column.Item().PaddingLeft(3).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(33);  // Peak#
                        columns.ConstantColumn(50);  // Ret Time
                        columns.ConstantColumn(57);  // Area
                        columns.ConstantColumn(60);  // Height
                        columns.ConstantColumn(140); // Name
                    });

                    // Header
                    table.Header(header =>
                    {
                        header.Cell().Border(0.5f).AlignCenter().Padding(0).Text("Peak#");
                        header.Cell().Border(0.5f).AlignCenter().Padding(0).Text("Ret. Time");
                        header.Cell().Border(0.5f).AlignCenter().Padding(0).Text("Area");
                        header.Cell().Border(0.5f).AlignCenter().Padding(0).Text("Height");
                        header.Cell().Border(0.5f).AlignCenter().Padding(0).Text("Name");
                    });

                    foreach (DataGridViewRow row in dgvPeaks.Rows)
                    {
                        if (row.IsNewRow) continue;

                        table.Cell().Border(0.5f).AlignRight().Padding(0).Text(row.Cells[0].Value?.ToString() ?? "");
                        table.Cell().Border(0.5f).AlignRight().Padding(0).Text(row.Cells[1].Value?.ToString() ?? "");
                        table.Cell().Border(0.5f).AlignRight().Padding(0).Text(row.Cells[2].Value?.ToString() ?? "");
                        table.Cell().Border(0.5f).AlignRight().Padding(0).Text(row.Cells[3].Value?.ToString() ?? "");
                        table.Cell().Border(0.5f).AlignRight().Padding(0).Text(row.Cells[5].Value?.ToString() ?? "");
                    }

                    double totalArea = 0;
                    double totalHeight = 0;
                    foreach (DataGridViewRow row in dgvPeaks.Rows)
                    {
                        if (row.IsNewRow) continue;
                        if (double.TryParse(row.Cells[2].Value?.ToString(), out double a)) totalArea += a;
                        if (double.TryParse(row.Cells[3].Value?.ToString(), out double h)) totalHeight += h;
                    }

                    table.Cell().Border(0.5f).AlignRight().Text("Total");
                    table.Cell().Border(0.5f).AlignRight().Text("");
                    table.Cell().Border(0.5f).AlignRight().Text(totalArea.ToString("F0"));
                    table.Cell().Border(0.5f).AlignRight().Text(totalHeight.ToString("F0"));
                    table.Cell().Border(0.5f).AlignRight().Text("");
                });
            });
        }

        private void AddInfoRow(TableDescriptor table, string label, string value)
        {
            table.Cell().PaddingVertical(-1).Text(label).FontSize(9).FontFamily("Times New Roman");
            table.Cell().PaddingLeft(-12).PaddingVertical(-1).Text($": {value}").FontSize(9).FontFamily("Times New Roman");
        }

        private void ComposeFooter(IContainer container)
        {
            container.Column(column =>
            {
                string footerText = "2024$Beclomethasone Dipropionate - 1-5/1-42-3 - 10052024V-27.lcd";
                column.Item().AlignRight().Text(footerText).FontSize(9);
            });
        }
    }
}