using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public partial class Form1 : Form
{
    private Bitmap canvas;
    private Graphics g;
    private Pen p;
    private Point last;
    private bool draw;

    public Form1()
    {
        InitializeComponent();
        DoubleBuffered = true;
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        canvas = new Bitmap(ClientSize.Width, ClientSize.Height);
        g = Graphics.FromImage(canvas);
        g.Clear(BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        p = new Pen(Color.Black, 2);
        p.StartCap = LineCap.Round;
        p.EndCap = LineCap.Round;
    }

    private void Form1_MouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        last = e.Location;
        draw = true;
    }

    private void Form1_MouseMove(object sender, MouseEventArgs e)
    {
        if (!draw) return;
        g.DrawLine(p, last, e.Location);
        last = e.Location;
        Invalidate();
    }

    private void Form1_MouseUp(object sender, MouseEventArgs e)
    {
        draw = false;
    }

    private void Form1_Paint(object sender, PaintEventArgs e)
    {
        if (canvas != null)
            e.Graphics.DrawImage(canvas, 0, 0);
    }
    private void panel1_Paint(object sender, PaintEventArgs e)
    {
        g.Clear(Color.White);
    }
    private void button1_Click(object sender, EventArgs e)
    {
        g.Clear(Color.White);
    }
}