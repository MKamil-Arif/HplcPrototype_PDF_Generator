namespace HplcPrototype
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxSampleInfo = new GroupBox();
            layoutSampleInfo = new TableLayoutPanel();
            txtDateProcessed = new TextBox();
            lblDateProcessed = new Label();
            txtDateAcquired = new TextBox();
            lblDateAcquired = new Label();
            txtReportFormatFile = new TextBox();
            lblReportFormatFile = new Label();
            txtBatchFile = new TextBox();
            lblBatchFile = new Label();
            txtMethodFile = new TextBox();
            lblMethodFile = new Label();
            txtDataFile = new TextBox();
            lblDataFile = new Label();
            txtInjectionVolume = new TextBox();
            lblInjectionVolume = new Label();
            txtVial = new TextBox();
            lblVial = new Label();
            txtTray = new TextBox();
            lblTray = new Label();
            txtSampleID = new TextBox();
            lblSampleID = new Label();
            txtSampleName = new TextBox();
            lblSampleName = new Label();
            lblAcquiredBy = new Label();
            txtAcquiredBy = new TextBox();
            groupBoxPeaks = new GroupBox();
            dgvPeaks = new DataGridView();
            colPeakNo = new DataGridViewTextBoxColumn();
            colRetTime = new DataGridViewTextBoxColumn();
            colArea = new DataGridViewTextBoxColumn();
            colHeight = new DataGridViewTextBoxColumn();
            colWidth = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            btnGeneratePDF = new Button();
            btnExportLcd = new Button();
            btnUpdateChart = new Button();
            splitContainer1 = new SplitContainer();
            groupBoxSampleInfo.SuspendLayout();
            layoutSampleInfo.SuspendLayout();
            groupBoxPeaks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPeaks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxSampleInfo
            // 
            groupBoxSampleInfo.Controls.Add(layoutSampleInfo);
            groupBoxSampleInfo.Dock = DockStyle.Top;
            groupBoxSampleInfo.Location = new Point(0, 0);
            groupBoxSampleInfo.Name = "groupBoxSampleInfo";
            groupBoxSampleInfo.Size = new Size(400, 360);
            groupBoxSampleInfo.TabIndex = 0;
            groupBoxSampleInfo.TabStop = false;
            groupBoxSampleInfo.Text = "Sample Information";
            // 
            // layoutSampleInfo
            // 
            layoutSampleInfo.ColumnCount = 2;
            layoutSampleInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layoutSampleInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            layoutSampleInfo.Controls.Add(txtDateProcessed, 1, 11);
            layoutSampleInfo.Controls.Add(lblDateProcessed, 0, 11);
            layoutSampleInfo.Controls.Add(txtDateAcquired, 1, 10);
            layoutSampleInfo.Controls.Add(lblDateAcquired, 0, 10);
            layoutSampleInfo.Controls.Add(txtReportFormatFile, 1, 9);
            layoutSampleInfo.Controls.Add(lblReportFormatFile, 0, 9);
            layoutSampleInfo.Controls.Add(txtBatchFile, 1, 8);
            layoutSampleInfo.Controls.Add(lblBatchFile, 0, 8);
            layoutSampleInfo.Controls.Add(txtMethodFile, 1, 7);
            layoutSampleInfo.Controls.Add(lblMethodFile, 0, 7);
            layoutSampleInfo.Controls.Add(txtDataFile, 1, 6);
            layoutSampleInfo.Controls.Add(lblDataFile, 0, 6);
            layoutSampleInfo.Controls.Add(txtInjectionVolume, 1, 5);
            layoutSampleInfo.Controls.Add(lblInjectionVolume, 0, 5);
            layoutSampleInfo.Controls.Add(txtVial, 1, 4);
            layoutSampleInfo.Controls.Add(lblVial, 0, 4);
            layoutSampleInfo.Controls.Add(txtTray, 1, 3);
            layoutSampleInfo.Controls.Add(lblTray, 0, 3);
            layoutSampleInfo.Controls.Add(txtSampleID, 1, 2);
            layoutSampleInfo.Controls.Add(lblSampleID, 0, 2);
            layoutSampleInfo.Controls.Add(txtSampleName, 1, 1);
            layoutSampleInfo.Controls.Add(lblSampleName, 0, 1);
            layoutSampleInfo.Controls.Add(lblAcquiredBy, 0, 0);
            layoutSampleInfo.Controls.Add(txtAcquiredBy, 1, 0);
            layoutSampleInfo.Dock = DockStyle.Fill;
            layoutSampleInfo.Location = new Point(3, 19);
            layoutSampleInfo.Name = "layoutSampleInfo";
            layoutSampleInfo.RowCount = 12;
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 8.33F));
            layoutSampleInfo.Size = new Size(394, 338);
            layoutSampleInfo.TabIndex = 0;
            // 
            // txtDateProcessed
            // 
            txtDateProcessed.Dock = DockStyle.Fill;
            txtDateProcessed.Location = new Point(140, 311);
            txtDateProcessed.Name = "txtDateProcessed";
            txtDateProcessed.Size = new Size(251, 23);
            txtDateProcessed.TabIndex = 23;
            // 
            // lblDateProcessed
            // 
            lblDateProcessed.AutoSize = true;
            lblDateProcessed.Dock = DockStyle.Fill;
            lblDateProcessed.Location = new Point(3, 308);
            lblDateProcessed.Name = "lblDateProcessed";
            lblDateProcessed.Size = new Size(131, 30);
            lblDateProcessed.TabIndex = 22;
            lblDateProcessed.Text = "Date Processed:";
            lblDateProcessed.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDateAcquired
            // 
            txtDateAcquired.Dock = DockStyle.Fill;
            txtDateAcquired.Location = new Point(140, 283);
            txtDateAcquired.Name = "txtDateAcquired";
            txtDateAcquired.Size = new Size(251, 23);
            txtDateAcquired.TabIndex = 21;
            // 
            // lblDateAcquired
            // 
            lblDateAcquired.AutoSize = true;
            lblDateAcquired.Dock = DockStyle.Fill;
            lblDateAcquired.Location = new Point(3, 280);
            lblDateAcquired.Name = "lblDateAcquired";
            lblDateAcquired.Size = new Size(131, 28);
            lblDateAcquired.TabIndex = 20;
            lblDateAcquired.Text = "Date Acquired:";
            lblDateAcquired.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtReportFormatFile
            // 
            txtReportFormatFile.Dock = DockStyle.Fill;
            txtReportFormatFile.Location = new Point(140, 255);
            txtReportFormatFile.Name = "txtReportFormatFile";
            txtReportFormatFile.Size = new Size(251, 23);
            txtReportFormatFile.TabIndex = 19;
            // 
            // lblReportFormatFile
            // 
            lblReportFormatFile.AutoSize = true;
            lblReportFormatFile.Dock = DockStyle.Fill;
            lblReportFormatFile.Location = new Point(3, 252);
            lblReportFormatFile.Name = "lblReportFormatFile";
            lblReportFormatFile.Size = new Size(131, 28);
            lblReportFormatFile.TabIndex = 18;
            lblReportFormatFile.Text = "Report Format File:";
            lblReportFormatFile.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtBatchFile
            // 
            txtBatchFile.Dock = DockStyle.Fill;
            txtBatchFile.Location = new Point(140, 227);
            txtBatchFile.Name = "txtBatchFile";
            txtBatchFile.Size = new Size(251, 23);
            txtBatchFile.TabIndex = 17;
            // 
            // lblBatchFile
            // 
            lblBatchFile.AutoSize = true;
            lblBatchFile.Dock = DockStyle.Fill;
            lblBatchFile.Location = new Point(3, 224);
            lblBatchFile.Name = "lblBatchFile";
            lblBatchFile.Size = new Size(131, 28);
            lblBatchFile.TabIndex = 16;
            lblBatchFile.Text = "Batch File:";
            lblBatchFile.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMethodFile
            // 
            txtMethodFile.Dock = DockStyle.Fill;
            txtMethodFile.Location = new Point(140, 199);
            txtMethodFile.Name = "txtMethodFile";
            txtMethodFile.Size = new Size(251, 23);
            txtMethodFile.TabIndex = 15;
            // 
            // lblMethodFile
            // 
            lblMethodFile.AutoSize = true;
            lblMethodFile.Dock = DockStyle.Fill;
            lblMethodFile.Location = new Point(3, 196);
            lblMethodFile.Name = "lblMethodFile";
            lblMethodFile.Size = new Size(131, 28);
            lblMethodFile.TabIndex = 14;
            lblMethodFile.Text = "Method File:";
            lblMethodFile.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDataFile
            // 
            txtDataFile.Dock = DockStyle.Fill;
            txtDataFile.Location = new Point(140, 171);
            txtDataFile.Name = "txtDataFile";
            txtDataFile.Size = new Size(251, 23);
            txtDataFile.TabIndex = 13;
            // 
            // lblDataFile
            // 
            lblDataFile.AutoSize = true;
            lblDataFile.Dock = DockStyle.Fill;
            lblDataFile.Location = new Point(3, 168);
            lblDataFile.Name = "lblDataFile";
            lblDataFile.Size = new Size(131, 28);
            lblDataFile.TabIndex = 12;
            lblDataFile.Text = "Data File:";
            lblDataFile.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtInjectionVolume
            // 
            txtInjectionVolume.Dock = DockStyle.Fill;
            txtInjectionVolume.Location = new Point(140, 143);
            txtInjectionVolume.Name = "txtInjectionVolume";
            txtInjectionVolume.Size = new Size(251, 23);
            txtInjectionVolume.TabIndex = 11;
            // 
            // lblInjectionVolume
            // 
            lblInjectionVolume.AutoSize = true;
            lblInjectionVolume.Dock = DockStyle.Fill;
            lblInjectionVolume.Location = new Point(3, 140);
            lblInjectionVolume.Name = "lblInjectionVolume";
            lblInjectionVolume.Size = new Size(131, 28);
            lblInjectionVolume.TabIndex = 10;
            lblInjectionVolume.Text = "Injection Volume:";
            lblInjectionVolume.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtVial
            // 
            txtVial.Dock = DockStyle.Fill;
            txtVial.Location = new Point(140, 115);
            txtVial.Name = "txtVial";
            txtVial.Size = new Size(251, 23);
            txtVial.TabIndex = 9;
            // 
            // lblVial
            // 
            lblVial.AutoSize = true;
            lblVial.Dock = DockStyle.Fill;
            lblVial.Location = new Point(3, 112);
            lblVial.Name = "lblVial";
            lblVial.Size = new Size(131, 28);
            lblVial.TabIndex = 8;
            lblVial.Text = "Vial#:";
            lblVial.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTray
            // 
            txtTray.Dock = DockStyle.Fill;
            txtTray.Location = new Point(140, 87);
            txtTray.Name = "txtTray";
            txtTray.Size = new Size(251, 23);
            txtTray.TabIndex = 7;
            // 
            // lblTray
            // 
            lblTray.AutoSize = true;
            lblTray.Dock = DockStyle.Fill;
            lblTray.Location = new Point(3, 84);
            lblTray.Name = "lblTray";
            lblTray.Size = new Size(131, 28);
            lblTray.TabIndex = 6;
            lblTray.Text = "Tray#:";
            lblTray.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSampleID
            // 
            txtSampleID.Dock = DockStyle.Fill;
            txtSampleID.Location = new Point(140, 59);
            txtSampleID.Name = "txtSampleID";
            txtSampleID.Size = new Size(251, 23);
            txtSampleID.TabIndex = 5;
            // 
            // lblSampleID
            // 
            lblSampleID.AutoSize = true;
            lblSampleID.Dock = DockStyle.Fill;
            lblSampleID.Location = new Point(3, 56);
            lblSampleID.Name = "lblSampleID";
            lblSampleID.Size = new Size(131, 28);
            lblSampleID.TabIndex = 4;
            lblSampleID.Text = "Sample ID:";
            lblSampleID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSampleName
            // 
            txtSampleName.Dock = DockStyle.Fill;
            txtSampleName.Location = new Point(140, 31);
            txtSampleName.Name = "txtSampleName";
            txtSampleName.Size = new Size(251, 23);
            txtSampleName.TabIndex = 3;
            // 
            // lblSampleName
            // 
            lblSampleName.AutoSize = true;
            lblSampleName.Dock = DockStyle.Fill;
            lblSampleName.Location = new Point(3, 28);
            lblSampleName.Name = "lblSampleName";
            lblSampleName.Size = new Size(131, 28);
            lblSampleName.TabIndex = 2;
            lblSampleName.Text = "Sample Name:";
            lblSampleName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAcquiredBy
            // 
            lblAcquiredBy.AutoSize = true;
            lblAcquiredBy.Dock = DockStyle.Fill;
            lblAcquiredBy.Location = new Point(3, 0);
            lblAcquiredBy.Name = "lblAcquiredBy";
            lblAcquiredBy.Size = new Size(131, 28);
            lblAcquiredBy.TabIndex = 0;
            lblAcquiredBy.Text = "Acquired by:";
            lblAcquiredBy.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtAcquiredBy
            // 
            txtAcquiredBy.Dock = DockStyle.Fill;
            txtAcquiredBy.Location = new Point(140, 3);
            txtAcquiredBy.Name = "txtAcquiredBy";
            txtAcquiredBy.Size = new Size(251, 23);
            txtAcquiredBy.TabIndex = 1;
            // 
            // groupBoxPeaks
            // 
            groupBoxPeaks.Controls.Add(dgvPeaks);
            groupBoxPeaks.Dock = DockStyle.Fill;
            groupBoxPeaks.Location = new Point(0, 360);
            groupBoxPeaks.Name = "groupBoxPeaks";
            groupBoxPeaks.Size = new Size(400, 301);
            groupBoxPeaks.TabIndex = 1;
            groupBoxPeaks.TabStop = false;
            groupBoxPeaks.Text = "Peak Table (Editable)";
            // 
            // dgvPeaks
            // 
            dgvPeaks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPeaks.Columns.AddRange(new DataGridViewColumn[] { colPeakNo, colRetTime, colArea, colHeight, colWidth, colName });
            dgvPeaks.Dock = DockStyle.Fill;
            dgvPeaks.Location = new Point(3, 19);
            dgvPeaks.Name = "dgvPeaks";
            dgvPeaks.Size = new Size(394, 279);
            dgvPeaks.TabIndex = 0;
            // 
            // colPeakNo
            // 
            colPeakNo.HeaderText = "Peak#";
            colPeakNo.Name = "colPeakNo";
            colPeakNo.Width = 50;
            // 
            // colRetTime
            // 
            colRetTime.HeaderText = "Ret. Time";
            colRetTime.Name = "colRetTime";
            // 
            // colArea
            // 
            colArea.HeaderText = "Area";
            colArea.Name = "colArea";
            // 
            // colHeight
            // 
            colHeight.HeaderText = "Height (uV)";
            colHeight.Name = "colHeight";
            // 
            // colWidth
            // 
            colWidth.HeaderText = "Width (min)";
            colWidth.Name = "colWidth";
            colWidth.Width = 80;
            // 
            // colName
            // 
            colName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colName.HeaderText = "Name";
            colName.Name = "colName";
            // 
            // formsPlot1
            // 
            formsPlot1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            formsPlot1.DisplayScale = 1F;
            formsPlot1.Location = new Point(3, 12);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(650, 580);
            formsPlot1.TabIndex = 2;
            // 
            // btnGeneratePDF
            // 
            btnGeneratePDF.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGeneratePDF.Location = new Point(520, 610);
            btnGeneratePDF.Name = "btnGeneratePDF";
            btnGeneratePDF.Size = new Size(133, 40);
            btnGeneratePDF.TabIndex = 3;
            btnGeneratePDF.Text = "Generate PDF";
            btnGeneratePDF.UseVisualStyleBackColor = true;
            // 
            // btnExportLcd
            // 
            btnExportLcd.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExportLcd.Location = new Point(520, 560);
            btnExportLcd.Name = "btnExportLcd";
            btnExportLcd.Size = new Size(133, 40);
            btnExportLcd.TabIndex = 6;
            btnExportLcd.Text = "Export .lcd";
            btnExportLcd.UseVisualStyleBackColor = true;
            // 
            // btnUpdateChart
            // 
            btnUpdateChart.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUpdateChart.Location = new Point(380, 610);
            btnUpdateChart.Name = "btnUpdateChart";
            btnUpdateChart.Size = new Size(133, 40);
            btnUpdateChart.TabIndex = 4;
            btnUpdateChart.Text = "Update Chart";
            btnUpdateChart.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(groupBoxPeaks);
            splitContainer1.Panel1.Controls.Add(groupBoxSampleInfo);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btnUpdateChart);
            splitContainer1.Panel2.Controls.Add(btnGeneratePDF);
            splitContainer1.Panel2.Controls.Add(btnExportLcd);
            splitContainer1.Panel2.Controls.Add(formsPlot1);
            splitContainer1.Size = new Size(1064, 661);
            splitContainer1.SplitterDistance = 400;
            splitContainer1.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1064, 661);
            Controls.Add(splitContainer1);
            Name = "Form1";
            Text = "HPLC Report Generator";
            groupBoxSampleInfo.ResumeLayout(false);
            layoutSampleInfo.ResumeLayout(false);
            layoutSampleInfo.PerformLayout();
            groupBoxPeaks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPeaks).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxSampleInfo;
        private System.Windows.Forms.TableLayoutPanel layoutSampleInfo;
        private System.Windows.Forms.Label lblAcquiredBy;
        private System.Windows.Forms.TextBox txtAcquiredBy;
        private System.Windows.Forms.Label lblSampleName;
        private System.Windows.Forms.TextBox txtSampleName;
        private System.Windows.Forms.Label lblSampleID;
        private System.Windows.Forms.TextBox txtSampleID;
        private System.Windows.Forms.Label lblTray;
        private System.Windows.Forms.TextBox txtTray;
        private System.Windows.Forms.Label lblVial;
        private System.Windows.Forms.TextBox txtVial;
        private System.Windows.Forms.Label lblInjectionVolume;
        private System.Windows.Forms.TextBox txtInjectionVolume;
        private System.Windows.Forms.Label lblDataFile;
        private System.Windows.Forms.TextBox txtDataFile;
        private System.Windows.Forms.Label lblMethodFile;
        private System.Windows.Forms.TextBox txtMethodFile;
        private System.Windows.Forms.Label lblBatchFile;
        private System.Windows.Forms.TextBox txtBatchFile;
        private System.Windows.Forms.Label lblReportFormatFile;
        private System.Windows.Forms.TextBox txtReportFormatFile;
        private System.Windows.Forms.Label lblDateAcquired;
        private System.Windows.Forms.TextBox txtDateAcquired;
        private System.Windows.Forms.Label lblDateProcessed;
        private System.Windows.Forms.TextBox txtDateProcessed;
        private System.Windows.Forms.GroupBox groupBoxPeaks;
        private System.Windows.Forms.DataGridView dgvPeaks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeakNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRetTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWidth;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
        private System.Windows.Forms.Button btnGeneratePDF;
        private System.Windows.Forms.Button btnUpdateChart;
        private System.Windows.Forms.Button btnExportLcd;
        private System.Windows.Forms.SplitContainer splitContainer1;
    }
}