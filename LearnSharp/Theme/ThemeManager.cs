using System.Drawing;
using System.Windows.Forms;
using LearnSharp.Controls;

namespace LearnSharp.Theming
{
    /// <summary>
    /// Something that knows how to re-color itself when the theme changes.
    /// All our custom controls implement it (ABSTRACTION with an interface):
    /// ThemeManager does not need to know WHICH control it is, it just calls ApplyTheme().
    /// </summary>
    public interface IThemeable
    {
        /// <summary>Reads the colors from Theme and repaints.</summary>
        void ApplyTheme();
    }

    /// <summary>
    /// Walks through all controls of a form (recursively) and gives each one the theme colors.
    ///
    /// HOW A CONTROL GETS ITS ROLE: we use the Tag property, set in the Designer.
    /// For example a Label with Tag = "muted" becomes grey, Tag = "h1" becomes a big title.
    /// Controls without a Tag simply inherit the colors of their parent
    /// (WinForms "ambient" properties: a Label with no BackColor uses its parent's BackColor).
    /// </summary>
    public static class ThemeManager
    {
        /// <summary>Applies the theme to a form (or any control) and to everything inside it.</summary>
        public static void Apply(Control root)
        {
            root.SuspendLayout();
            // Every window gets the LearnSharp icon (title bar, taskbar, Alt+Tab)
            Form form = root as Form;
            if (form != null && AppIcon.Icon != null)
            {
                form.Icon = AppIcon.Icon;
            }
            if (root is Form || root is UserControl && !(root is IThemeable))
            {
                root.BackColor = Theme.Background;
                root.ForeColor = Theme.TextPrimary;
            }
            ApplyToChildren(root);
            root.ResumeLayout();
            root.Invalidate(true);
        }

        /// <summary>The recursive part: style one control, then its children.</summary>
        private static void ApplyToChildren(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                ApplyToControl(control);

                // A custom control draws its own inner parts (for example the TextBox inside
                // ModernTextBox), so we do not walk into it - except custom PANELS (CardPanel,
                // GradientPanel), whose children are normal controls placed by the Designer.
                if (!(control is IThemeable) || control is Panel)
                {
                    ApplyToChildren(control);
                }
            }
        }

        /// <summary>Gives ONE control its colors, depending on its type and its Tag.</summary>
        private static void ApplyToControl(Control control)
        {
            // 1) Our own controls know best how to theme themselves (POLYMORPHISM via interface)
            IThemeable themeable = control as IThemeable;
            if (themeable != null)
            {
                themeable.ApplyTheme();
                return;
            }

            string role = control.Tag as string;

            // 2) Standard controls, by type
            if (control is Form)
            {
                // A page (a Form with TopLevel = false) shown inside a shell
                control.BackColor = Theme.Background;
                control.ForeColor = Theme.TextPrimary;
            }
            else if (control is DataGridView)
            {
                GridStyler.Apply((DataGridView)control);
            }
            else if (control is MenuStrip || control is StatusStrip || control is ToolStrip)
            {
                ToolStrip strip = (ToolStrip)control;
                strip.Renderer = new ThemeToolStripRenderer();
                strip.BackColor = Theme.Surface;
                strip.ForeColor = Theme.TextSecondary;
                foreach (ToolStripItem item in strip.Items)
                {
                    ApplyToToolStripItem(item);
                }
            }
            else if (control is TextBoxBase || control is ListBox || control is NumericUpDown)
            {
                control.BackColor = role == "code" ? Theme.CodeBackground : Theme.InputBackground;
                control.ForeColor = role == "code" ? Theme.CodeText : Theme.TextPrimary;
            }
            else if (control is ComboBox)
            {
                ComboBox combo = (ComboBox)control;
                combo.FlatStyle = FlatStyle.Flat;
                combo.BackColor = Theme.InputBackground;
                combo.ForeColor = Theme.TextPrimary;
            }
            else if (control is DateTimePicker)
            {
                DateTimePicker picker = (DateTimePicker)control;
                picker.CalendarMonthBackground = Theme.InputBackground;
                picker.CalendarForeColor = Theme.TextPrimary;
                picker.CalendarTitleBackColor = Theme.Accent;
                picker.CalendarTitleForeColor = Theme.OnAccent;
            }
            else if (control is TreeView || control is ListView)
            {
                control.BackColor = Theme.Surface;
                control.ForeColor = Theme.TextPrimary;
            }
            else if (control is LinkLabel)
            {
                LinkLabel link = (LinkLabel)control;
                link.LinkColor = Theme.Accent;
                link.ActiveLinkColor = Theme.AccentPressed;
                link.VisitedLinkColor = Theme.Accent;
                link.LinkBehavior = LinkBehavior.HoverUnderline;
            }
            else if (control is CheckBox || control is RadioButton)
            {
                ButtonBase box = (ButtonBase)control;
                box.FlatStyle = FlatStyle.Flat;
                box.FlatAppearance.BorderColor = Theme.Border;
                box.FlatAppearance.CheckedBackColor = Theme.Accent;
                box.Cursor = Cursors.Hand;
            }
            else if (control is Button)
            {
                // A plain Button that is not our RoundedButton: at least make it flat
                Button button = (Button)control;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = Theme.Border;
                button.BackColor = Theme.Surface;
                button.ForeColor = Theme.TextPrimary;
                button.Cursor = Cursors.Hand;
            }

            // 3) Roles from the Tag (these win over the type rules above)
            ApplyRole(control, role);
        }

        /// <summary>Colors and fonts by Tag role. Unknown or empty tags change nothing.</summary>
        private static void ApplyRole(Control control, string role)
        {
            switch (role)
            {
                case "h1":
                    control.Font = Theme.H1;
                    control.ForeColor = Theme.TextPrimary;
                    break;
                case "h2":
                    control.Font = Theme.H2;
                    control.ForeColor = Theme.TextPrimary;
                    break;
                case "h3":
                    control.Font = Theme.H3;
                    control.ForeColor = Theme.TextPrimary;
                    break;
                case "muted":
                    control.ForeColor = Theme.TextSecondary;
                    break;
                case "caption":
                    control.ForeColor = Theme.TextMuted;
                    break;
                case "accent":
                    control.ForeColor = Theme.Accent;
                    break;
                case "success":
                    control.ForeColor = Theme.Success;
                    break;
                case "danger":
                    control.ForeColor = Theme.Danger;
                    break;
                case "warning":
                    control.ForeColor = Theme.Warning;
                    break;
                case "surface":
                    control.BackColor = Theme.Surface;
                    control.ForeColor = Theme.TextPrimary;
                    break;
                case "background":
                    control.BackColor = Theme.Background;
                    control.ForeColor = Theme.TextPrimary;
                    break;
                case "topbar":
                    control.BackColor = Theme.TopBar;
                    control.ForeColor = Theme.TextPrimary;
                    break;
                case "sidebar":
                    control.BackColor = Theme.Sidebar;
                    control.ForeColor = Theme.SidebarText;
                    break;
                case "sidebar-title":
                    control.ForeColor = Theme.SidebarIsDark ? Color.White : Theme.TextPrimary;
                    break;
                case "on-accent":
                    // Text placed on an accent gradient: white, and the gradient shows through
                    control.BackColor = Color.Transparent;
                    control.ForeColor = Color.White;
                    break;
                case "on-accent-muted":
                    control.BackColor = Color.Transparent;
                    control.ForeColor = Color.FromArgb(226, 224, 255);
                    break;
                case "border":
                    control.BackColor = Theme.Border;
                    break;
            }
        }

        /// <summary>Menu items also need the theme colors (and their sub-menus too).</summary>
        private static void ApplyToToolStripItem(ToolStripItem item)
        {
            item.ForeColor = Theme.TextPrimary;
            ToolStripMenuItem menuItem = item as ToolStripMenuItem;
            if (menuItem != null)
            {
                foreach (ToolStripItem child in menuItem.DropDownItems)
                {
                    ApplyToToolStripItem(child);
                }
            }
        }
    }

    /// <summary>
    /// Paints MenuStrip / StatusStrip flat with the theme colors.
    /// INHERITANCE: we take the professional renderer from .NET and only OVERRIDE the parts we want to change.
    /// </summary>
    public class ThemeToolStripRenderer : ToolStripProfessionalRenderer
    {
        /// <summary>Fills the strip background with the surface color (no gradient).</summary>
        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(Theme.Surface))
            {
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }
        }

        /// <summary>Draws only a thin line instead of the 3D border.</summary>
        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen pen = new Pen(Theme.Border))
            {
                Rectangle bounds = e.AffectedBounds;
                if (e.ToolStrip is ToolStripDropDown)
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, bounds.Width - 1, bounds.Height - 1);
                }
                else if (e.ToolStrip is StatusStrip)
                {
                    e.Graphics.DrawLine(pen, 0, 0, bounds.Width, 0);
                }
            }
        }

        /// <summary>Hover / open menu item background: a soft accent color.</summary>
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected || e.Item.Pressed)
            {
                Rectangle area = new Rectangle(2, 0, e.Item.Width - 4, e.Item.Height);
                using (SolidBrush brush = new SolidBrush(Theme.AccentSoft))
                {
                    e.Graphics.FillRectangle(brush, area);
                }
            }
        }

        /// <summary>Menu text in the theme text color.</summary>
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Theme.TextPrimary : Theme.TextMuted;
            if (e.ToolStrip is StatusStrip)
            {
                e.TextColor = Theme.TextSecondary;
            }
            base.OnRenderItemText(e);
        }

        /// <summary>The grey column on the left of drop-down menus becomes the surface color.</summary>
        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(Theme.Surface))
            {
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }
        }

        /// <summary>Separators as thin theme lines.</summary>
        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using (Pen pen = new Pen(Theme.Border))
            {
                int y = e.Item.Height / 2;
                e.Graphics.DrawLine(pen, 4, y, e.Item.Width - 4, y);
            }
        }

        /// <summary>The small arrow of sub-menus in the text color.</summary>
        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Theme.TextSecondary;
            base.OnRenderArrow(e);
        }
    }
}
