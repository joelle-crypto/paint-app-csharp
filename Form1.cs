//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace WindowsFormsApp2
//{
//    public partial class Form1 : Form
//    {
//        public Form1()
//        {
//            InitializeComponent();
//        }

//        private void Form1_Load(object sender, EventArgs e)
//        {

//        }
//    }
//}
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab6
{
    public partial class Form1 : Form
    {
        const int W = 800, H = 500;
        Panel pnlContent;
        Point dragStart;

        public Form1()
        {

            // ---- Form setup ----
            this.FormBorderStyle = FormBorderStyle.None;
            this.ClientSize = new Size(W, H);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.DarkRed;
            this.DoubleBuffered = true;

            // ---- 1) Form shape: roof (AddLine) + rounded bottom-right corner (AddArc) ----
            GraphicsPath gp = new GraphicsPath();
            gp.AddLine(0, 60, W / 2, 0);                 // left side of the roof
            gp.AddLine(W / 2, 0, W, 60);                 // right side of the roof
            gp.AddLine(W, 60, W, H - 80);                // right edge going down
            Rectangle arcBounds = new Rectangle(W - 160, H - 160, 160, 160);
            gp.AddArc(arcBounds, 0, 90);                 // rounded bottom-right corner
            gp.AddLine(W - 80, H, 80, H);
            gp.AddArc(new Rectangle(0, H - 160, 160,160), 90, 90); 
           
            gp.CloseFigure();                            // back to the start
            this.Region = new Region(gp);
            gp.Dispose();

            // ---- 2) White content panel with two cut corners (Polygon region) ----
            pnlContent = new Panel();
            pnlContent.BackColor = Color.White;
            pnlContent.Location = new Point(200, 150);
            pnlContent.Size = new Size(560, 300);
            int pw = pnlContent.Width, ph = pnlContent.Height, c = 35;
            Point[] pts = new Point[]
            {
                new Point(0, 0),
                new Point(pw - c, 0),
                new Point(pw, c),          // cut top-right
                new Point(pw, ph),
                new Point(c, ph),
                new Point(0, ph - c)       // cut bottom-left
            };
            GraphicsPath pgp = new GraphicsPath();
            pgp.AddPolygon(pts);
            pnlContent.Region = new Region(pgp);
            pgp.Dispose();
            this.Controls.Add(pnlContent);

            // ---- 3) Slanted (parallelogram) buttons ----
            string[] names = { "Log In", "Sign Up", "Search By Category",
                               "Search By Item", "Track My Orders", "Quit" };
            for (int i = 0; i < names.Length; i++)
            {
                Button b = new Button();
                b.Text = names[i];
                b.Size = new Size(140, 34);
                b.Location = new Point(30, 150 + i * 50);
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = Color.Gainsboro;
                b.ForeColor = Color.DarkRed;
                b.Font = new Font("Segoe Print", 8);

                GraphicsPath bp = new GraphicsPath();
                bp.AddPolygon(new Point[]
                {
                    new Point(0, 0),
                    new Point(b.Width - 25, 0),
                    new Point(b.Width, b.Height),
                    new Point(25, b.Height)
                });
                b.Region = new Region(bp);
                bp.Dispose();

                if (names[i] == "Quit") b.Click += (s, e) => this.Close();
                this.Controls.Add(b);
            }

            // ---- 4) Paint the titles + drag support (borderless form) ----
            this.Paint += Form1_Paint;
            this.MouseDown += (s, e) => dragStart = e.Location;
            this.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    this.Location = new Point(this.Left + e.X - dragStart.X,
                                              this.Top + e.Y - dragStart.Y);
            };
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            Font big = new Font("Segoe Print", 26);
            g.DrawString("Magic", big, Brushes.White, new Point(30, 85));
            g.DrawString("Star", big, Brushes.White, new Point(W / 2 - 40, 25));
            g.DrawString("EOutlet", big, Brushes.White, new Point(W - 230, 85));
            big.Dispose();
        }

        


    }
}