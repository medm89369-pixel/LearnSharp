using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace LearnSharp.Services
{
    /// <summary>
    /// Exports data to Excel (with the ClosedXML library) and prints reports with
    /// PrintDocument + PrintPreviewDialog. To get a PDF the user chooses the printer
    /// "Microsoft Print to PDF" in the print dialog, so no PDF library is needed.
    /// </summary>
    public class ExportService
    {
        private static readonly XLColor HeaderColor = XLColor.FromArgb(108, 92, 231);

        // Data remembered between PrintPage calls (a long table can need several pages).
        private string printTitle;
        private List<string> printSummary;
        private List<Image> printImages;
        private List<DataTable> printTables;
        private int nextImageToPrint;
        private int nextTableToPrint;
        private int nextRowToPrint;
        private int pageNumber;

        // ---------------- Excel ----------------

        /// <summary>
        /// Writes each DataTable to its own worksheet (sheet name = TableName),
        /// with a title row and a colored, bold header row.
        /// </summary>
        public void ExportToExcel(string filePath, string title, List<DataTable> tables)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                foreach (DataTable table in tables)
                {
                    AddWorksheet(workbook, title, table);
                }
                workbook.SaveAs(filePath);
            }
        }

        /// <summary>Fills one worksheet with a title, the header row and the data rows.</summary>
        private static void AddWorksheet(XLWorkbook workbook, string title, DataTable table)
        {
            IXLWorksheet sheet = workbook.Worksheets.Add(table.TableName);

            // Row 1: title, row 2: date of the export
            sheet.Cell(1, 1).Value = title + " - " + table.TableName;
            sheet.Cell(1, 1).Style.Font.Bold = true;
            sheet.Cell(1, 1).Style.Font.FontSize = 14;
            sheet.Cell(2, 1).Value = "Exported on " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            sheet.Cell(2, 1).Style.Font.Italic = true;

            // Row 4: column headers
            const int headerRow = 4;
            for (int col = 0; col < table.Columns.Count; col++)
            {
                IXLCell cell = sheet.Cell(headerRow, col + 1);
                cell.Value = table.Columns[col].ColumnName;
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = HeaderColor;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            // Data rows start under the header
            for (int row = 0; row < table.Rows.Count; row++)
            {
                for (int col = 0; col < table.Columns.Count; col++)
                {
                    IXLCell cell = sheet.Cell(headerRow + 1 + row, col + 1);
                    cell.Value = ToCellValue(table.Rows[row][col]);
                    if (table.Rows[row][col] is DateTime)
                    {
                        cell.Style.DateFormat.Format = "dd.MM.yyyy HH:mm";
                    }
                }
            }

            int lastRow = headerRow + Math.Max(table.Rows.Count, 0);
            if (table.Columns.Count > 0)
            {
                IXLRange range = sheet.Range(headerRow, 1, lastRow, table.Columns.Count);
                range.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                range.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }
            sheet.Columns().AdjustToContents();
            sheet.SheetView.FreezeRows(headerRow);
        }

        /// <summary>Turns a DataTable value into an Excel cell value, keeping numbers and dates as real types.</summary>
        private static XLCellValue ToCellValue(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return Blank.Value;
            }
            if (value is int || value is long || value is double || value is decimal || value is float)
            {
                return Convert.ToDouble(value);
            }
            if (value is DateTime)
            {
                return (DateTime)value;
            }
            return value.ToString();
        }

        /// <summary>
        /// Copies the VISIBLE columns and rows of a DataGridView into a DataTable,
        /// so we export exactly what the user sees on the screen.
        /// </summary>
        public static DataTable GridToDataTable(DataGridView grid, string tableName)
        {
            DataTable table = new DataTable(tableName);
            List<DataGridViewColumn> columns = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (column.Visible)
                {
                    columns.Add(column);
                    table.Columns.Add(column.HeaderText, typeof(object));
                }
            }

            foreach (DataGridViewRow gridRow in grid.Rows)
            {
                if (gridRow.IsNewRow)
                {
                    continue;
                }
                DataRow row = table.NewRow();
                for (int i = 0; i < columns.Count; i++)
                {
                    object value = gridRow.Cells[columns[i].Index].Value;
                    row[i] = value ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }
            return table;
        }

        // ---------------- Print / PDF ----------------

        /// <summary>
        /// Shows a print preview of a report: title, summary lines, ONE chart picture and ONE table.
        /// (Kept for simple reports; it calls the bigger version below.)
        /// </summary>
        public void ShowPrintPreview(string title, List<string> summaryLines, Image chartImage, DataTable table)
        {
            List<Image> images = new List<Image>();
            if (chartImage != null)
            {
                images.Add(chartImage);
            }
            List<DataTable> tables = new List<DataTable>();
            if (table != null)
            {
                tables.Add(table);
            }
            ShowPrintPreview(title, summaryLines, images, tables);
        }

        /// <summary>
        /// Shows a print preview of a report with SEVERAL chart pictures (printed two per row)
        /// and SEVERAL tables (one after the other, continued on new pages when needed).
        /// From the preview the user can print, or choose "Microsoft Print to PDF" to save a PDF.
        /// </summary>
        public void ShowPrintPreview(string title, List<string> summaryLines, List<Image> images, List<DataTable> tables)
        {
            printTitle = title;
            printSummary = summaryLines ?? new List<string>();
            printImages = images ?? new List<Image>();
            printTables = tables ?? new List<DataTable>();

            using (PrintDocument document = new PrintDocument())
            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                document.DocumentName = title;
                document.BeginPrint += new PrintEventHandler(this.Document_BeginPrint);
                document.PrintPage += new PrintPageEventHandler(this.Document_PrintPage);

                preview.Document = document;
                preview.Width = 900;
                preview.Height = 700;
                preview.StartPosition = FormStartPosition.CenterScreen;
                preview.ShowDialog();
            }
        }

        /// <summary>Runs before printing starts (also before each preview), so we restart from the beginning.</summary>
        private void Document_BeginPrint(object sender, PrintEventArgs e)
        {
            nextImageToPrint = 0;
            nextTableToPrint = 0;
            nextRowToPrint = 0;
            pageNumber = 0;
        }

        /// <summary>
        /// Called once for every page. We draw with e.Graphics like in OnPaint.
        /// Setting e.HasMorePages = true asks for one more page.
        /// Order: title + summary (first page only), then the charts, then the tables.
        /// </summary>
        private void Document_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle area = e.MarginBounds;
            float y = area.Top;
            pageNumber++;
            e.HasMorePages = false;

            using (Font titleFont = new Font("Segoe UI", 18, FontStyle.Bold))
            using (Font normalFont = new Font("Segoe UI", 10))
            using (Font boldFont = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Brush accentBrush = new SolidBrush(Color.FromArgb(108, 92, 231)))
            {
                if (pageNumber == 1)
                {
                    g.DrawString(printTitle, titleFont, accentBrush, area.Left, y);
                    y += titleFont.GetHeight(g) + 4;
                    g.DrawString("Printed on " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), normalFont, Brushes.Gray, area.Left, y);
                    y += normalFont.GetHeight(g) + 12;

                    foreach (string line in printSummary)
                    {
                        g.DrawString(line, normalFont, Brushes.Black, area.Left, y);
                        y += normalFont.GetHeight(g) + 2;
                    }
                    y += 12;
                }

                y = DrawImages(g, area, y, e);
                if (e.HasMorePages)
                {
                    return;   // the page is full of charts; the rest comes on the next page
                }
                DrawTables(g, area, y, normalFont, boldFont, accentBrush, e);
            }
        }

        /// <summary>Draws the chart pictures two per row. Returns the new y position.</summary>
        private float DrawImages(Graphics g, Rectangle area, float y, PrintPageEventArgs e)
        {
            const float gap = 12;
            float cellWidth = (area.Width - gap) / 2;
            while (nextImageToPrint < printImages.Count)
            {
                // One row = this picture and (if there is one) the next picture
                Image left = printImages[nextImageToPrint];
                Image right = nextImageToPrint + 1 < printImages.Count ? printImages[nextImageToPrint + 1] : null;
                float leftHeight = ScaledHeight(left, cellWidth);
                float rightHeight = right != null ? ScaledHeight(right, cellWidth) : 0;
                float rowHeight = Math.Max(leftHeight, rightHeight);

                // Not enough room left: continue on a new page (unless the page is still empty)
                if (y + rowHeight > area.Bottom && y > area.Top)
                {
                    e.HasMorePages = true;
                    return y;
                }
                g.DrawImage(left, area.Left, y, cellWidth, leftHeight);
                if (right != null)
                {
                    g.DrawImage(right, area.Left + cellWidth + gap, y, cellWidth, rightHeight);
                }
                y += rowHeight + gap;
                nextImageToPrint += 2;
            }
            return y;
        }

        /// <summary>The height of a picture when it is shrunk to a width (keeps its proportions).</summary>
        private static float ScaledHeight(Image image, float width)
        {
            if (image.Width <= 0)
            {
                return 0;
            }
            return image.Height * width / image.Width;
        }

        /// <summary>Draws the tables one after another, as many rows as fit on the page.</summary>
        private void DrawTables(Graphics g, Rectangle area, float y, Font normalFont, Font boldFont,
            Brush accentBrush, PrintPageEventArgs e)
        {
            float rowHeight = normalFont.GetHeight(g) + 8;
            // One line per cell: long text ends with "..." instead of growing into the next row
            using (StringFormat cellFormat = new StringFormat(StringFormatFlags.NoWrap))
            {
                cellFormat.Trimming = StringTrimming.EllipsisCharacter;
                DrawTableList(g, area, y, rowHeight, normalFont, boldFont, accentBrush, cellFormat, e);
            }
        }

        /// <summary>Draws the tables, starting at the table and row where the previous page stopped.</summary>
        private void DrawTableList(Graphics g, Rectangle area, float y, float rowHeight, Font normalFont, Font boldFont,
            Brush accentBrush, StringFormat cellFormat, PrintPageEventArgs e)
        {
            while (nextTableToPrint < printTables.Count)
            {
                DataTable table = printTables[nextTableToPrint];
                if (table.Columns.Count == 0)
                {
                    nextTableToPrint++;
                    continue;
                }

                // We need room for the table name, the header and at least one row
                if (y + rowHeight * 3 > area.Bottom && y > area.Top)
                {
                    e.HasMorePages = true;
                    return;
                }
                float columnWidth = (float)area.Width / table.Columns.Count;

                string name = table.TableName + (nextRowToPrint > 0 ? " (continued)" : "");
                g.DrawString(name, boldFont, Brushes.Black, area.Left, y);
                y += rowHeight;

                // Header row with white text on the accent color
                g.FillRectangle(accentBrush, area.Left, y, area.Width, rowHeight);
                for (int col = 0; col < table.Columns.Count; col++)
                {
                    g.DrawString(table.Columns[col].ColumnName, boldFont, Brushes.White,
                        new RectangleF(area.Left + col * columnWidth + 4, y + 4, columnWidth - 6, rowHeight), cellFormat);
                }
                y += rowHeight;

                while (nextRowToPrint < table.Rows.Count)
                {
                    if (y + rowHeight > area.Bottom)
                    {
                        e.HasMorePages = true;   // the rest of this table goes on the next page
                        return;
                    }
                    DataRow row = table.Rows[nextRowToPrint];
                    for (int col = 0; col < table.Columns.Count; col++)
                    {
                        g.DrawString(Convert.ToString(row[col]), normalFont, Brushes.Black,
                            new RectangleF(area.Left + col * columnWidth + 4, y + 4, columnWidth - 6, rowHeight), cellFormat);
                    }
                    g.DrawLine(Pens.LightGray, area.Left, y + rowHeight, area.Right, y + rowHeight);
                    y += rowHeight;
                    nextRowToPrint++;
                }

                if (table.Rows.Count == 0)
                {
                    g.DrawString("(no rows)", normalFont, Brushes.Gray, area.Left, y + 4);
                    y += rowHeight;
                }

                // This table is finished: go to the next one
                y += rowHeight;
                nextTableToPrint++;
                nextRowToPrint = 0;
            }
        }
    }
}
