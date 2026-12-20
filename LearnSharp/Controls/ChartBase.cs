using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Theming;

namespace LearnSharp.Controls
{
    /// <summary>
    /// The common parent of all our charts (ABSTRACTION + INHERITANCE + POLYMORPHISM).
    ///
    /// It does everything that is the SAME for every chart:
    ///   - holds the data (label + value pairs) and the title,
    ///   - runs the "grow" animation when new data arrives (AnimationProgress goes 0 -> 1),
    ///   - tracks which item the mouse is over and draws the hover tooltip,
    ///   - draws the "No data yet" message when the list is empty.
    ///
    /// What is DIFFERENT for every chart is left abstract, so each child class MUST write it:
    ///   - DrawChart(g)   : how the bars / line / donut are drawn,
    ///   - HitTest(point) : which item is under the mouse.
    /// This is the "Template Method" pattern: OnPaint is the template, the children fill the gaps.
    /// </summary>
    public abstract class ChartBase : Control, IThemeable
    {
        // ENCAPSULATION: the data can only be changed through SetData().
        private List<KeyValuePair<string, double>> data = new List<KeyValuePair<string, double>>();
        private string chartTitle = "Chart";
        private string emptyText = "No data yet";
        private string valueSuffix = "%";
        private int hoveredIndex = -1;
        private Point mousePosition;
        private readonly Animation loadAnimation = new Animation(1f);

        /// <summary>Double buffered, redrawn when resized.</summary>
        protected ChartBase()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            this.Size = new Size(420, 260);
            this.Font = new Font(Theme.FontFamilyName, 8.5F);
            loadAnimation.Tick += new EventHandler(this.LoadAnimation_Tick);
        }

        // ---------------- Properties ----------------

        /// <summary>Text drawn at the top of the chart.</summary>
        [Category("Chart")]
        [DefaultValue("Chart")]
        public string ChartTitle
        {
            get { return chartTitle; }
            set
            {
                chartTitle = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Message shown when there is no data.</summary>
        [Category("Chart")]
        [DefaultValue("No data yet")]
        public string EmptyText
        {
            get { return emptyText; }
            set
            {
                emptyText = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Text after each value in labels and tooltips (for example "%").</summary>
        [Category("Chart")]
        [DefaultValue("%")]
        public string ValueSuffix
        {
            get { return valueSuffix; }
            set
            {
                valueSuffix = value ?? "";
                Invalidate();
            }
        }

        /// <summary>The data, read-only for child classes.</summary>
        protected List<KeyValuePair<string, double>> Data
        {
            get { return data; }
        }

        /// <summary>0 -> 1 while the chart is "growing" after new data; 1 when finished.</summary>
        protected float AnimationProgress
        {
            get { return loadAnimation.Value; }
        }

        /// <summary>Index of the item under the mouse, or -1.</summary>
        protected int HoveredIndex
        {
            get { return hoveredIndex; }
        }

        /// <summary>The area below the title where the chart itself is drawn.</summary>
        protected Rectangle PlotArea
        {
            get
            {
                int top = chartTitle.Length > 0 ? DrawingHelper.Scale(this, 34) : DrawingHelper.Scale(this, 8);
                int pad = DrawingHelper.Scale(this, 8);
                return new Rectangle(pad, top, Math.Max(1, Width - pad * 2), Math.Max(1, Height - top - pad));
            }
        }

        // ---------------- Public methods ----------------

        /// <summary>Gives the chart new data and starts the grow animation (400 ms).</summary>
        public void SetData(List<KeyValuePair<string, double>> newData)
        {
            data = new List<KeyValuePair<string, double>>();
            if (newData != null)
            {
                data.AddRange(newData);
            }
            hoveredIndex = -1;
            loadAnimation.SetValue(0f);
            loadAnimation.AnimateTo(1f, 400);
            OnDataChanged();
        }

        /// <summary>Removes all data, so the chart shows its empty-state message (EmptyText).</summary>
        public void ClearData()
        {
            SetData(new List<KeyValuePair<string, double>>());
        }

        /// <summary>Lets a child class react to new data (for example to calculate the maximum).</summary>
        protected virtual void OnDataChanged()
        {
        }

        /// <summary>Repaints with the new theme colors.</summary>
        public void ApplyTheme()
        {
            this.BackColor = DrawingHelper.GetParentBackColor(this);
            Invalidate();
        }

        /// <summary>
        /// Copies the chart into a picture (for printing). The animation is finished first,
        /// so the picture never shows a half-grown chart.
        /// </summary>
        public Bitmap ToBitmap()
        {
            loadAnimation.SetValue(1f);
            int oldHover = hoveredIndex;
            hoveredIndex = -1;
            Bitmap bitmap = new Bitmap(Math.Max(1, Width), Math.Max(1, Height));
            DrawToBitmap(bitmap, new Rectangle(0, 0, Width, Height));
            hoveredIndex = oldHover;
            return bitmap;
        }

        // ---------------- The parts every child MUST write (abstract) ----------------

        /// <summary>Draws the chart itself inside PlotArea.</summary>
        protected abstract void DrawChart(Graphics g);

        /// <summary>Returns the index of the item under the point, or -1.</summary>
        protected abstract int HitTest(Point point);

        /// <summary>The text of the tooltip. Children may override it (POLYMORPHISM).</summary>
        protected virtual string GetTooltipText(int index)
        {
            return Data[index].Key + ": " + FormatValue(Data[index].Value);
        }

        /// <summary>Formats a value with the suffix, for example 72.5%.</summary>
        protected string FormatValue(double value)
        {
            return value.ToString("0.#") + valueSuffix;
        }

        // ---------------- Mouse ----------------

        /// <summary>Find the hovered item; repaint only when it changed.</summary>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            mousePosition = e.Location;
            int index = data.Count == 0 ? -1 : HitTest(e.Location);
            if (index != hoveredIndex)
            {
                hoveredIndex = index;
                Cursor = index >= 0 ? Cursors.Hand : Cursors.Default;
            }
            Invalidate();
        }

        /// <summary>The mouse left: no tooltip.</summary>
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hoveredIndex = -1;
            Invalidate();
        }

        private void LoadAnimation_Tick(object sender, EventArgs e)
        {
            Invalidate();
        }

        // ---------------- Painting (the TEMPLATE) ----------------

        /// <summary>
        /// The template: background, title, then either the empty message or DrawChart(),
        /// and finally the tooltip on top of everything.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(DrawingHelper.GetParentBackColor(this));
            DrawingHelper.SetHighQuality(g);

            if (chartTitle.Length > 0)
            {
                DrawingHelper.DrawText(g, chartTitle, Theme.H3, Theme.TextPrimary,
                    new Rectangle(DrawingHelper.Scale(this, 8), DrawingHelper.Scale(this, 4), Width - 16, DrawingHelper.Scale(this, 26)),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }

            if (data.Count == 0)
            {
                DrawEmptyState(g);
                return;
            }

            DrawChart(g);   // POLYMORPHISM: Bar, Line or Donut draws itself here

            if (hoveredIndex >= 0 && hoveredIndex < data.Count)
            {
                DrawTooltip(g, GetTooltipText(hoveredIndex));
            }
        }

        /// <summary>A friendly icon + message when there is nothing to show.</summary>
        private void DrawEmptyState(Graphics g)
        {
            Rectangle area = PlotArea;
            int iconSize = DrawingHelper.Scale(this, 32);
            Rectangle iconArea = new Rectangle(area.X, area.Y + area.Height / 2 - iconSize, area.Width, iconSize);
            DrawingHelper.DrawIcon(g, Theme.IconChart, Theme.IconLarge, Theme.TextMuted, iconArea);
            DrawingHelper.DrawText(g, emptyText, Theme.Body, Theme.TextMuted,
                new Rectangle(area.X, iconArea.Bottom + DrawingHelper.Scale(this, 6), area.Width, DrawingHelper.Scale(this, 24)),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top);
        }

        /// <summary>Draws a small dark rounded box with the text next to the mouse.</summary>
        private void DrawTooltip(Graphics g, string text)
        {
            Size textSize = TextRenderer.MeasureText(g, text, Theme.Caption);
            int pad = DrawingHelper.Scale(this, 8);
            Rectangle box = new Rectangle(mousePosition.X + DrawingHelper.Scale(this, 14), mousePosition.Y - textSize.Height - pad * 2,
                textSize.Width + pad * 2, textSize.Height + pad);

            // Keep the tooltip inside the control
            if (box.Right > Width - 2)
            {
                box.X = mousePosition.X - box.Width - DrawingHelper.Scale(this, 10);
            }
            if (box.Y < 2)
            {
                box.Y = mousePosition.Y + DrawingHelper.Scale(this, 16);
            }

            Color back = Theme.IsDark ? Color.FromArgb(240, 242, 248) : Color.FromArgb(28, 30, 40);
            Color fore = Theme.IsDark ? Color.FromArgb(20, 22, 30) : Color.White;
            DrawingHelper.FillRounded(g, Theme.WithAlpha(back, 235), box, DrawingHelper.ScaleF(this, 6));
            DrawingHelper.DrawText(g, text, Theme.Caption, fore, box,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        /// <summary>
        /// Rounds a maximum up to a "nice" number (10, 20, 25, 50, 100, 200...) for the axis.
        /// Used by the bar and line charts when MaxValue is 0 (= automatic).
        /// </summary>
        protected static double NiceMaximum(double value)
        {
            if (value <= 0)
            {
                return 1;
            }
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(value)));
            double[] steps = { 1, 2, 2.5, 5, 10 };
            foreach (double step in steps)
            {
                if (value <= step * magnitude)
                {
                    return step * magnitude;
                }
            }
            return 10 * magnitude;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                loadAnimation.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
