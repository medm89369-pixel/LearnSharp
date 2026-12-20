using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// Gives every DataGridView the same modern look with ONE call: GridStyler.Apply(dgvLessons);
    /// - only horizontal lines, no row headers, row height 36,
    /// - bold header on a light background, alternating row colors,
    /// - the row under the mouse is highlighted, the selected row uses the accent color,
    /// - double buffering so scrolling does not flicker,
    /// - an EMPTY grid shows a friendly "No data yet" message instead of a blank white box.
    /// </summary>
    public static class GridStyler
    {
        /// <summary>Applies the theme look to a grid. Safe to call again after a theme change.</summary>
        public static void Apply(DataGridView grid)
        {
            EnableDoubleBuffering(grid);

            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = Theme.Surface;
            grid.GridColor = Theme.Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;   // otherwise Windows ignores our header colors
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = DrawingHelper.Scale(grid, 40);
            grid.RowTemplate.Height = DrawingHelper.Scale(grid, 36);
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;

            DataGridViewCellStyle header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = Theme.SurfaceAlt;
            header.ForeColor = Theme.TextSecondary;
            header.SelectionBackColor = Theme.SurfaceAlt;
            header.SelectionForeColor = Theme.TextSecondary;
            header.Font = Theme.BodyBold;
            header.Padding = new Padding(DrawingHelper.Scale(grid, 8), 0, 0, 0);

            DataGridViewCellStyle cells = grid.DefaultCellStyle;
            cells.BackColor = Theme.Surface;
            cells.ForeColor = Theme.TextPrimary;
            cells.SelectionBackColor = Theme.AccentSoft;
            cells.SelectionForeColor = Theme.TextPrimary;
            cells.Font = Theme.Body;
            cells.Padding = new Padding(DrawingHelper.Scale(grid, 8), 0, 0, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Theme.Blend(Theme.Surface, Theme.SurfaceAlt, 0.7f);
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.AccentSoft;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Theme.TextPrimary;

            // The hover effect. "-=" first, so calling Apply twice never adds the handler twice.
            grid.CellMouseEnter -= Grid_CellMouseEnter;
            grid.CellMouseEnter += Grid_CellMouseEnter;
            grid.CellMouseLeave -= Grid_CellMouseLeave;
            grid.CellMouseLeave += Grid_CellMouseLeave;
            grid.Paint -= Grid_Paint;
            grid.Paint += Grid_Paint;
            grid.Cursor = Cursors.Hand;
            grid.Invalidate();
        }

        // The empty message of each grid that does not use the default text.
        private static readonly Dictionary<DataGridView, string> emptyTexts = new Dictionary<DataGridView, string>();

        /// <summary>Sets the message drawn when the grid has no rows (default: "No data yet").</summary>
        public static void SetEmptyText(DataGridView grid, string text)
        {
            if (!emptyTexts.ContainsKey(grid))
            {
                // Forget the grid when it is destroyed, so the dictionary does not keep it in memory
                grid.Disposed += Grid_Disposed;
            }
            emptyTexts[grid] = text;
            grid.Invalidate();
        }

        private static void Grid_Disposed(object sender, System.EventArgs e)
        {
            emptyTexts.Remove((DataGridView)sender);
        }

        /// <summary>
        /// EMPTY STATE: after the grid painted itself, we draw a muted message in the middle
        /// when there are no rows. The Paint event runs after the normal painting, so the
        /// message is drawn on top of the empty background.
        /// </summary>
        private static void Grid_Paint(object sender, PaintEventArgs e)
        {
            DataGridView grid = (DataGridView)sender;
            if (grid.Rows.Count > 0)
            {
                return;
            }
            string text = emptyTexts.ContainsKey(grid) ? emptyTexts[grid] : "No data yet";
            int top = grid.ColumnHeadersVisible ? grid.ColumnHeadersHeight : 0;
            Rectangle area = new Rectangle(0, top, grid.ClientSize.Width, grid.ClientSize.Height - top);
            TextRenderer.DrawText(e.Graphics, text, Theme.Body, area, Theme.TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        /// <summary>
        /// DoubleBuffered is a PROTECTED property of DataGridView, so normal code cannot set it.
        /// Reflection lets us set it anyway: we look the property up by name and set it to true.
        /// </summary>
        private static void EnableDoubleBuffering(DataGridView grid)
        {
            PropertyInfo property = typeof(DataGridView).GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            if (property != null)
            {
                property.SetValue(grid, true, null);
            }
        }

        /// <summary>Mouse over a row: give it the hover color.</summary>
        private static void Grid_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView grid = (DataGridView)sender;
            if (e.RowIndex >= 0 && e.RowIndex < grid.Rows.Count)
            {
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Theme.Blend(Theme.Surface, Theme.Accent, Theme.IsDark ? 0.12f : 0.06f);
            }
        }

        /// <summary>Mouse left the row: back to the normal (or alternating) color.</summary>
        private static void Grid_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView grid = (DataGridView)sender;
            if (e.RowIndex >= 0 && e.RowIndex < grid.Rows.Count)
            {
                grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Empty;
            }
        }

        /// <summary>
        /// Draws a cell as a small colored "pill" badge (used for % scores, ranks and roles).
        /// Call it from a CellPainting event handler; it sets e.Handled = true.
        /// </summary>
        public static void PaintBadgeCell(DataGridViewCellPaintingEventArgs e, string text, Color color)
        {
            e.PaintBackground(e.ClipBounds, true);
            Graphics g = e.Graphics;
            DrawingHelper.SetHighQuality(g);

            Font font = Theme.Caption;
            Size textSize = TextRenderer.MeasureText(text, font);
            int width = textSize.Width + 16;
            int height = textSize.Height + 6;
            Rectangle cell = e.CellBounds;
            RectangleF pill = new RectangleF(cell.X + 8, cell.Y + (cell.Height - height) / 2f, width, height);

            DrawingHelper.FillRounded(g, Theme.WithAlpha(color, Theme.IsDark ? 70 : 40), pill, height / 2f);
            DrawingHelper.DrawText(g, text, font, Theme.IsDark ? Theme.Blend(color, Color.White, 0.3f) : Theme.Blend(color, Color.Black, 0.25f),
                Rectangle.Round(pill), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            e.Handled = true;
        }
    }
}
