# HPLC Report Generator Prototype

This application allows you to simulate and generate an HPLC analysis report matching the format of `OriginalReport.pdf`.

## Features

1.  **Sample Information**: Edit sample details (Name, ID, Acquired By, etc.) in the top-left panel.
2.  **Peak Table**: Add or modify peaks in the "Peak Table (Editable)" section. The chart and report will reflect these changes.
    *   **Ret. Time**: Retention time in minutes (X-axis position).
    *   **Height**: Peak height (Controls the simulated peak amplitude).
    *   **Area**: Peak area (Displayed in the table).
3.  **Interactive Chart**:
    *   Click **Update Chart** to refresh the chromatogram visualization based on the Peak Table data.
    *   The chart uses Gaussian functions to simulate peaks at the specified retention times.
4.  **PDF Generation**:
    *   Click **Generate PDF** to create a PDF report.
    *   The report will be saved in the application directory with a timestamped filename (e.g., `Report_20250101_120000.pdf`) and automatically opened.

## Tech Stack

*   **UI**: Windows Forms (.NET 9)
*   **Charting**: ScottPlot.WinForms
*   **PDF Generation**: QuestPDF

## Usage

1.  Run the application.
2.  Modify the text fields and peak data as needed.
3.  Click "Update Chart" to visualize the changes.
4.  Click "Generate PDF" to produce the final report.
