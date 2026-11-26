using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedButton : Button
{
    public int CornerRadius { get; set; } = 6;

    private bool _dangFocus = false;
    public bool SangVien { get; set; } = false;
    public RoundedButton()
    {
        this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                      ControlStyles.UserPaint |
                      ControlStyles.DoubleBuffer, true);

        this.FlatStyle = FlatStyle.Flat;
        this.FlatAppearance.BorderSize = 0;
        this.UseVisualStyleBackColor = false;
        this.TabStop = true;
        this.BackColor = Color.FromArgb(15, 42, 68);
        this.ForeColor = Color.White;
        this.Font = new Font("Segoe UI", 12, FontStyle.Bold);
    }

    protected override bool ShowFocusCues
    {
        get { return false; }
    }

    protected override void OnGotFocus(EventArgs e)
    {
        _dangFocus = true;
        this.Invalidate();
        base.OnGotFocus(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        _dangFocus = false;
        this.Invalidate();
        base.OnLostFocus(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width <= 0 || Height <= 0) return;

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        int r = Math.Min(CornerRadius * 2, Math.Min(Width, Height) - 2);

        using (GraphicsPath path = new GraphicsPath())
        {
            path.AddArc(0, 0, r, r, 180, 90);
            path.AddArc(Width - r - 1, 0, r, r, 270, 90);
            path.AddArc(Width - r - 1, Height - r - 1, r, r, 0, 90);
            path.AddArc(0, Height - r - 1, r, r, 90, 90);
            path.CloseFigure();

            this.Region = new Region(path);

            using (SolidBrush brush = new SolidBrush(this.BackColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            using (Pen pen = new Pen(Color.FromArgb(90, 120, 187), 2))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        TextRenderer.DrawText(e.Graphics, this.Text, this.Font,
            this.ClientRectangle, this.ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}