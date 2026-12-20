using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// Donut (ring) chart with a label in the middle and a legend on the right.
    /// INHERITS ChartBase. The animation SWEEPS the ring: the total angle drawn is
    /// 360 degrees multiplied by AnimationProgress. HitTest uses the angle of the mouse.
    /// </summary>
    [ToolboxItem(true)]
    public class DonutChartControl : ChartBase
    {
        private string centerText = "";
        private string centerSubText = "";
        private Color[] segmentColors;
        private RectangleF ringArea;

        /// <summary>Creates the chart; values are counts, so no "%" suffix.</summary>
        public DonutChartControl()
        {
            ChartTitle = "Distribution";
            ValueSuffix = "";
        }

        /// <summary>Big text in the middle. Empty = the total of all values.</summary>
        [Category("Chart")]
        [DefaultValue("")]
        public string CenterText
        {
            get { return centerText; }
            set
            {
                centerText = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Small text under the center text, for example "attempts".</summary>
        [Category("Chart")]
        [DefaultValue("")]
        public string CenterSubText
        {
            get { return centerSubText; }
            set
            {
                centerSubText = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Optional fixed colors (for example green for Pass, red for Fail). null = theme palette.</summary>
        public void SetColors(Color[] colors)
        {
            segmentColors = colors;
            Invalidate();
        }

        /// <summary>The sum of all values.</summary>
        private double GetTotal()
        {
            double total = 0;
            foreach (KeyValuePair<string, double> item in Data)
            {
                total += Math.Max(0, item.Value);
            }
            return total;
        }

        private Color GetSegmentColor(int index)
        {
            if (segmentColors != null && index < segmentColors.Length)
            {
                return segmentColors[index];
            }
            return Theme.GetChartColor(index);
        }

        /// <summary>Tooltip shows the value AND its share, for example "Pass: 21 (70%)".</summary>
        protected override string GetTooltipText(int index)
        {
            double total = GetTotal();
            double share = total > 0 ? Data[index].Value * 100 / total : 0;
            return Data[index].Key + ": " + FormatValue(Data[index].Value) + " (" + share.ToString("0") + "%)";
        }

        /// <summary>Draws the ring segments, the center label and the legend.</summary>
        protected override void DrawChart(Graphics g)
        {
            Rectangle area = PlotArea;
            double total = GetTotal();
            int legendWidth = Math.Min(DrawingHelper.Scale(this, 150), area.Width / 2);
            float size = Math.Min(area.Width - legendWidth - DrawingHelper.Scale(this, 16), area.Height) - DrawingHelper.ScaleF(this, 8);
            if (size < 30)
            {
                return;
            }
            ringArea = new RectangleF(area.X + DrawingHelper.Scale(this, 8), area.Y + (area.Height - size) / 2, size, size);
            float thickness = size * 0.2f;
            RectangleF ring = new RectangleF(ringArea.X + thickness / 2, ringArea.Y + thickness / 2, size - thickness, size - thickness);

            using (Pen track = new Pen(Theme.Border, thickness))
            {
                g.DrawEllipse(track, ring);
            }

            if (total > 0)
            {
                float angle = -90;
                float available = 360f * AnimationProgress;   // the sweep animation
                for (int i = 0; i < Data.Count; i++)
                {
                    float sweep = (float)(Math.Max(0, Data[i].Value) / total * 360);
                    float drawn = Math.Min(sweep, Math.Max(0, available - (angle + 90)));
                    if (drawn > 0.2f)
                    {
                        float width = i == HoveredIndex ? thickness * 1.25f : thickness;
                        using (Pen pen = new Pen(GetSegmentColor(i), width))
                        {
                            // a 1-degree gap between segments looks cleaner
                            g.DrawArc(pen, ring, angle + 0.5f, Math.Max(0.1f, drawn - 1f));
                        }
                    }
                    angle += sweep;
                }
            }

            // Center label
            string text = centerText.Length > 0 ? centerText : total.ToString("0");
            Rectangle middle = Rectangle.Round(ring);
            Rectangle top = new Rectangle(middle.X, middle.Y, middle.Width, middle.Height / 2 + DrawingHelper.Scale(this, 6));
            Rectangle bottom = new Rectangle(middle.X, middle.Y + middle.Height / 2 + DrawingHelper.Scale(this, 4), middle.Width, middle.Height / 2);
            DrawingHelper.DrawText(g, text, size > DrawingHelper.Scale(this, 140) ? Theme.H1 : Theme.H3, Theme.TextPrimary, top,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
            DrawingHelper.DrawText(g, centerSubText, Theme.Caption, Theme.TextSecondary, bottom,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top);

            DrawLegend(g, new Rectangle((int)ringArea.Right + DrawingHelper.Scale(this, 16), area.Y, legendWidth, area.Height), total);
        }

        /// <summary>One line per segment: colored dot, name and value.</summary>
        private void DrawLegend(Graphics g, Rectangle area, double total)
        {
            int lineHeight = DrawingHelper.Scale(this, 24);
            int y = area.Y + (area.Height - lineHeight * Data.Count) / 2;
            int dot = DrawingHelper.Scale(this, 10);
            for (int i = 0; i < Data.Count; i++)
            {
                using (SolidBrush brush = new SolidBrush(GetSegmentColor(i)))
                {
                    g.FillEllipse(brush, area.X, y + (lineHeight - dot) / 2, dot, dot);
                }
                string share = total > 0 ? (Data[i].Value * 100 / total).ToString("0") + "%" : "0%";
                Font font = i == HoveredIndex ? Theme.BodyBold : Font;
                DrawingHelper.DrawText(g, Data[i].Key + "  " + FormatValue(Data[i].Value) + " · " + share, font, Theme.TextSecondary,
                    new Rectangle(area.X + dot + DrawingHelper.Scale(this, 8), y, area.Width - dot - 8, lineHeight),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                y += lineHeight;
            }
        }

        /// <summary>
        /// Which segment is under the mouse? First check the distance from the center
        /// (must be on the ring), then turn the mouse position into an angle with Atan2.
        /// </summary>
        protected override int HitTest(Point point)
        {
            double total = GetTotal();
            if (total <= 0 || ringArea.Width <= 0)
            {
                return -1;
            }
            float centerX = ringArea.X + ringArea.Width / 2;
            float centerY = ringArea.Y + ringArea.Height / 2;
            double dx = point.X - centerX;
            double dy = point.Y - centerY;
            double distance = Math.Sqrt(dx * dx + dy * dy);
            double outer = ringArea.Width / 2;
            if (distance > outer || distance < outer * 0.55)
            {
                return -1;
            }

            // Angle in degrees, 0 at the top, growing clockwise (like the drawing)
            double angle = Math.Atan2(dy, dx) * 180 / Math.PI + 90;
            if (angle < 0)
            {
                angle += 360;
            }
            double start = 0;
            for (int i = 0; i < Data.Count; i++)
            {
                double sweep = Math.Max(0, Data[i].Value) / total * 360;
                if (angle >= start && angle < start + sweep)
                {
                    return i;
                }
                start += sweep;
            }
            return -1;
        }
    }
}
