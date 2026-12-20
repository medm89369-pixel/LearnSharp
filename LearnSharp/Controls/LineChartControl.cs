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
    /// Line chart with a smooth curve, a soft area fill under it and a dot on every point.
    /// INHERITS ChartBase. The animation "draws" the line from left to right:
    /// we clip the drawing to a rectangle that gets wider while AnimationProgress goes 0 -> 1.
    /// </summary>
    [ToolboxItem(true)]
    public class LineChartControl : ChartBase
    {
        private double maxValue = 100;
        private Color lineColor = Color.Empty;
        private readonly List<PointF> points = new List<PointF>();

        /// <summary>Creates the chart with the default title.</summary>
        public LineChartControl()
        {
            ChartTitle = "Scores over time";
        }

        /// <summary>Top of the axis. 0 = calculated from the data.</summary>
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

        /// <summary>Color of the line. Empty = accent color.</summary>
        [Category("Chart")]
        public Color LineColor
        {
            get { return lineColor; }
            set
            {
                lineColor = value;
                Invalidate();
            }
        }

        private bool ShouldSerializeLineColor() { return !lineColor.IsEmpty; }
        private void ResetLineColor() { LineColor = Color.Empty; }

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
            return NiceMaximum(Math.Max(biggest, 1));
        }

        /// <summary>Grid, area fill, smooth line, dots and a few X labels.</summary>
        protected override void DrawChart(Graphics g)
        {
            Rectangle area = PlotArea;
            int left = DrawingHelper.Scale(this, 36);
            int bottomLabels = DrawingHelper.Scale(this, 22);
            Rectangle plot = new Rectangle(area.X + left, area.Y + DrawingHelper.Scale(this, 8),
                area.Width - left - DrawingHelper.Scale(this, 10), area.Height - bottomLabels - DrawingHelper.Scale(this, 8));
            if (plot.Width < 20 || plot.Height < 20)
            {
                return;
            }
            double axisMax = GetAxisMaximum();
            Color color = lineColor.IsEmpty ? Theme.Accent : lineColor;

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

            // Calculate the screen position of every point
            points.Clear();
            float stepX = Data.Count > 1 ? (float)plot.Width / (Data.Count - 1) : 0;
            for (int i = 0; i < Data.Count; i++)
            {
                double value = Math.Max(0, Math.Min(Data[i].Value, axisMax));
                float x = Data.Count > 1 ? plot.Left + i * stepX : plot.Left + plot.Width / 2f;
                float y = plot.Bottom - (float)(plot.Height * value / axisMax);
                points.Add(new PointF(x, y));
            }

            // Animation: only the left part of the chart is visible; it widens to 100 %
            Region oldClip = g.Clip;
            g.SetClip(new RectangleF(plot.Left - 8, area.Top, (plot.Width + 16) * AnimationProgress, area.Height));

            // A smooth curve can swing a little past 0 or 100 between two points. With many points
            // (for example 30 days) we draw straight segments, which never leave the plot.
            float tension = points.Count > 12 ? 0f : 0.25f;
            if (points.Count > 1)
            {
                // Area under the curve: the curve plus the two bottom corners
                using (GraphicsPath areaPath = new GraphicsPath())
                {
                    areaPath.AddCurve(points.ToArray(), tension);
                    areaPath.AddLine(points[points.Count - 1].X, points[points.Count - 1].Y, points[points.Count - 1].X, plot.Bottom);
                    areaPath.AddLine(points[points.Count - 1].X, plot.Bottom, points[0].X, plot.Bottom);
                    areaPath.CloseFigure();
                    using (LinearGradientBrush fill = new LinearGradientBrush(plot,
                        Theme.WithAlpha(color, Theme.IsDark ? 90 : 70), Theme.WithAlpha(color, 0), 90f))
                    {
                        g.FillPath(fill, areaPath);
                    }
                }
                using (Pen linePen = new Pen(color, DrawingHelper.ScaleF(this, 2.5f)))
                {
                    linePen.LineJoin = LineJoin.Round;
                    g.DrawCurve(linePen, points.ToArray(), tension);   // cardinal spline = smooth line
                }
            }

            // Dots (bigger for the hovered point)
            for (int i = 0; i < points.Count; i++)
            {
                float radius = DrawingHelper.ScaleF(this, i == HoveredIndex ? 6 : 3.5f);
                RectangleF dot = new RectangleF(points[i].X - radius, points[i].Y - radius, radius * 2, radius * 2);
                using (SolidBrush inner = new SolidBrush(DrawingHelper.GetParentBackColor(this)))
                using (Pen ring = new Pen(color, DrawingHelper.ScaleF(this, 2)))
                {
                    g.FillEllipse(inner, dot);
                    g.DrawEllipse(ring, dot);
                }
            }
            g.Clip = oldClip;

            if (HoveredIndex >= 0 && HoveredIndex < points.Count)
            {
                using (Pen guide = new Pen(Theme.WithAlpha(color, 120)))
                {
                    guide.DashStyle = DashStyle.Dash;
                    g.DrawLine(guide, points[HoveredIndex].X, plot.Top, points[HoveredIndex].X, plot.Bottom);
                }
            }

            DrawXLabels(g, plot, bottomLabels);
        }

        /// <summary>Draws at most about 7 labels under the axis, so they never overlap.</summary>
        private void DrawXLabels(Graphics g, Rectangle plot, int labelHeight)
        {
            int every = Math.Max(1, (int)Math.Ceiling(Data.Count / 7.0));
            int labelWidth = DrawingHelper.Scale(this, 70);
            for (int i = 0; i < points.Count; i += every)
            {
                Rectangle label = new Rectangle((int)points[i].X - labelWidth / 2, plot.Bottom + 4, labelWidth, labelHeight);
                DrawingHelper.DrawText(g, Data[i].Key, Font, Theme.TextMuted, label,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
            }
        }

        /// <summary>The hovered point is the one closest to the mouse horizontally.</summary>
        protected override int HitTest(Point point)
        {
            if (points.Count == 0)
            {
                return -1;
            }
            int best = -1;
            float bestDistance = DrawingHelper.ScaleF(this, 30);
            for (int i = 0; i < points.Count; i++)
            {
                float distance = Math.Abs(points[i].X - point.X);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = i;
                }
            }
            return best;
        }
    }
}
