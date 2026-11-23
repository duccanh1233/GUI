using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;


namespace Presentation
{
    public class RoundedPanel : Panel
    {
        public int CornerRadius { get; set; } = 10;

        public RoundedPanel()
        {
            this.DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            GraphicsPath duongBo = new GraphicsPath();
            int r = CornerRadius * 2;

            duongBo.AddArc(0, 0, r, r, 180, 90);
            duongBo.AddArc(this.Width - r - 1, 0, r, r, 270, 90);
            duongBo.AddArc(this.Width - r - 1, this.Height - r - 1, r, r, 0, 90);
            duongBo.AddArc(0, this.Height - r - 1, r, r, 90, 90);
            duongBo.CloseAllFigures();

            this.Region = new Region(duongBo);
        }
    }
}
