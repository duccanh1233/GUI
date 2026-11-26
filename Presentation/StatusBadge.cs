using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class StatusBadge : Control
{
    public Color BadgeColor { get; set; } = Color.FromArgb(22, 163, 74); // Xanh lá WORK
    public Color BorderColor { get; set; } = Color.FromArgb(21, 128, 61);

    public StatusBadge()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.DoubleBuffer |
                 ControlStyles.SupportsTransparentBackColor, true);

        Size = new Size(92, 32);
        Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        ForeColor = Color.White;
        BackColor = Color.Transparent;
        Text = "WORK";
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width <= 2 || Height <= 2) return;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // Thụt 1px để viền không bị cắt khi vẽ
        Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
        int diameter = rect.Height; // Bằng chiều cao -> bo tròn 2 đầu kiểu viên thuốc

        using (GraphicsPath path = new GraphicsPath())
        {
            if (rect.Width > diameter)
            {
                path.AddArc(rect.X, rect.Y, diameter, diameter, 90, 180);
                path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 180);
                path.CloseFigure();
            }
            else
            {
                path.AddEllipse(rect);
            }

            using (SolidBrush brush = new SolidBrush(BadgeColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            using (Pen pen = new Pen(BorderColor, 1.5F))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            rect,
            ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
        );
    }
}
