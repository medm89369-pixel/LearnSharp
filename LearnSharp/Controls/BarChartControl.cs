using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// Vertical bar chart. INHERITS ChartBase and only writes what is special about bars:
    /// DrawChart (grid + rounded bars that GROW from the bottom) and HitTest (which bar is hovered).
    /// </summary>
    [ToolboxItem(true)]
    public class BarChartControl : ChartBase
    {
        private double maxValue = 100;
        private Color barColor = Color.Empty;

        // The rectangles of the bars from the last paint, used by HitTest.
        private readonly List<RectangleF> barAreas = new List<RectangleF>();

        /// <summary>Creates the chart with the default title.</summary>
        public BarChartControl()
        {
            ChartTitle = "Average score per category";
        }

        /// <summary>Top of the axis. 0 = calculated from the data. Must not be negative.</summary>
        [Category("Chart")]
        [DefaultValue(100.0)]
        public double MaxValue
        {
            get { return maxValue; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("MaxValue cannot be negative.");
                }
                maxValue = value;
                Invalidate();
            }
        }

        /// <summary>Color of the bars. Empty = the theme's chart colors (one per bar).</summary>
        [Category("Chart")]
        public Color BarColor
        {
            get { return barColor; }
            set
            {
                barColor = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeBarColor() { return !barColor.IsEmpty; }
        private void ResetBarColor() { BarColor = Color.Empty; }

        /// <summary>The maximum actually used for the axis.</summary>
        private double GetAxisMaximum()
        {
            if (maxValue > 0)
            {
                return maxValue;
            }
            double biggest = 0;
            foreach (KeyValuePair<string, double> item in Data)
            {
                biggest = Math.Max(biggest, item.Value);
            }
            return NiceMaximum(biggest);
        }

        /// <summary>Draws 5 grid lines with values, then one rounded bar per item.</summary>
        protected override void DrawChart(Graphics g)
        {
            Rectangle area = PlotArea;
            int left = DrawingHelper.Scale(this, 36);
            int bottomLabels = DrawingHelper.Scale(this, 38);
            Rectangle plot = new Rectangle(area.X + left, area.Y + DrawingHelper.Scale(this, 16),
                area.Width - left, area.Height - bottomLabels - DrawingHelper.Scale(this, 16));
            if (plot.Width < 20 || plot.Height < 20)
            {
                return;
            }
            double axisMax = GetAxisMaximum();

            // Horizontal grid lines and their values
            using (Pen gridPen = new Pen(Theme.Border))
            {
                gridPen.DashStyle = DashStyle.Dot;
                for (int step = 0; step <= 4; step++)
                {
                    int y = plot.Bottom - (int)(plot.Height * step / 4.0);
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                    DrawingHelper.DrawText(g, (axisMax * step / 4).ToString("0"), Font, Theme.TextMuted,
                        new Rectangle(area.X, y - 9, left - 6, 18), TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }

            barAreas.Clear();
            float slot = (float)plot.Width / Data.Count;
            float barWidth = Math.Min(slot * 0.55f, DrawingHelper.ScaleF(this, 56));

            for (int i = 0; i < Data.Count; i++)
            {
                double value = Math.Max(0, Math.Min(Data[i].Value, axisMax));
                // The animation: the bar height is multiplied by AnimationProgress (0 -> 1), so bars grow.
                float height = (float)(plot.Height * value / axisMax) * AnimationProgress;
                float x = plot.Left + i * slot + (slot - barWidth) / 2;
                RectangleF bar = new RectangleF(x, plot.Bottom - height, barWidth, height);
                barAreas.Add(new RectangleF(plot.Left + i * slot, plot.Top, slot, plot.Height));

                Color color = barColor.IsEmpty ? Theme.GetChartColor(i) : barColor;
                if (HoveredIndex >= 0 && HoveredIndex != i)
                {
                    color = Theme.WithAlpha(color, 110);   // dim the other bars while one is hovered
                }
                if (height > 1)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        new RectangleF(bar.X, bar.Y - 1, bar.Width, bar.Height + 2), color, Theme.Blend(color, Color.White, 0.25f), 90f))
                    using (GraphicsPath path = DrawingHelper.RoundedRect(bar, Math.Min(DrawingHelper.ScaleF(this, 6), barWidth / 2)))
                    {
                        g.FillPath(brush, path);
                    }
                }

                // Value above the bar and label below the axis
                Rectangle valueArea = new Rectangle((int)(plot.Left + i * slot), (int)bar.Y - DrawingHelper.Scale(this, 18), (int)slot, DrawingHelper.Scale(this, 16));
                DrawingHelper.DrawText(g, FormatValue(Data[i].Value), Font, Theme.TextSecondary, valueArea,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
                Rectangle labelArea = new Rectangle((int)(plot.Left + i * slot), plot.Bottom + 4, (int)slot, bottomLabels - 4);
                DrawingHelper.DrawText(g, Data[i].Key, Font, Theme.TextSecondary, labelArea,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.WordEllipsis);
            }
        }

        /// <summary>The hovered bar is the column (slot) that contains the mouse.</summary>
        protected override int HitTest(Point point)
        {
            for (int i = 0; i < barAreas.Count; i++)
            {
                if (barAreas[i].Contains(point))
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
