using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowX.UI
{
    // Shown directly on a monitor scaled differently from the primary one, a dialog comes up with too
    // small a client area, so the designed size is applied again for that monitor.
    public class ScaledDialog : Form
    {
        private Size _designSize;

        protected void RememberDesignSize() =>
            _designSize = new Size(ClientSize.Width * 96 / DeviceDpi, ClientSize.Height * 96 / DeviceDpi);

        protected override void OnLoad(EventArgs e)
        {
            // Empty in the Visual Studio designer, which never runs the dialog's constructor.
            if (!_designSize.IsEmpty)
            {
                ClientSize = LogicalToDeviceUnits(_designSize);
                if (StartPosition == FormStartPosition.CenterScreen)
                {
                    CenterToScreen();
                }
            }

            base.OnLoad(e);
        }
    }
}
