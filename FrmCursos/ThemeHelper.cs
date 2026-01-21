using System.Drawing;
using System.Windows.Forms;

namespace Presentacion
{
    internal static class ThemeHelper
    {
        private static readonly Color FormBackColor = Color.Sienna;
        private static readonly Color ControlBackColor = Color.NavajoWhite;

        public static void ApplyTheme(Form form)
        {
            if (form == null) return;

            form.BackColor = FormBackColor;
            ApplyThemeRecursive(form);
        }

        private static void ApplyThemeRecursive(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Panel || ctrl is GroupBox || ctrl is TabControl || ctrl is TabPage)
                {
                    ctrl.BackColor = FormBackColor;
                }

                if (ctrl is Button btn)
                {
                    btn.UseVisualStyleBackColor = false;
                    btn.BackColor = ControlBackColor;
                }
                else if (ctrl is TextBoxBase tb)
                {
                    tb.BackColor = ControlBackColor;
                }

                if (ctrl.HasChildren)
                {
                    ApplyThemeRecursive(ctrl);
                }
            }
        }
    }
}
