using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2023._05._03___MyPaint__P_1_
{
    public partial class Form1 : Form
    {
        Bitmap B;
        Graphics G;
        Pen P = new Pen(Color.Black, 2);
        Pen E = new Pen(Color.White, 50);
        bool paint = false;
        Point p1, p2;
        int type = 1, x, y, x1, y1, x2, y2, w, h;

        public Form1()
        {
            InitializeComponent();
            B = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            G = Graphics.FromImage(B);
            G.Clear(Color.White);
            pictureBox1.Image = B;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Media.SystemSounds.Beep.Play();
            G.Clear(Color.White);
            pictureBox1.Image = B;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Media.SystemSounds.Beep.Play();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = new Bitmap(openFileDialog1.FileName);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Media.SystemSounds.Beep.Play();
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image.Save(saveFileDialog1.FileName);
            }
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Media.SystemSounds.Beep.Play();
            System.Drawing.Printing.PrintDocument myPrintDocument1 = new System.Drawing.Printing.PrintDocument();
            PrintDialog myPrinDialog1 = new PrintDialog();
            myPrintDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(myPrinting);
            myPrinDialog1.Document = myPrintDocument1;
            if (myPrinDialog1.ShowDialog() == DialogResult.OK)
            {
                myPrintDocument1.Print();
            }
        }
        private void myPrinting(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap Print = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            pictureBox1.DrawToBitmap(Print, new Rectangle(0, 0, pictureBox1.Width, pictureBox1.Height));
            e.Graphics.DrawImage(Print, 0, 0);
            Print.Dispose();
        }


        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            type = 1;
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            type = 2;
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            type = 3;
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            type = 4;
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            type = 5;
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                P.Color = colorDialog1.Color;
            }
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            paint = true;
            p1 = e.Location;
            x = e.X;
            y = e.Y;
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            paint = false;
            if(type == 3)
            {
                p2 = e.Location;
                x2 = e.X;
                y2 = e.Y;
                w = x2 - x;
                h = y2 - y;
                if (w < 0)
                {
                    w = x - x2;
                    x = x2;
                }
                if (h < 0)
                {
                    h = y - y2;
                    y = y2;
                }
                G.DrawRectangle(P, x, y, w, h);
            }
            if (type == 2)
            {
                p2 = e.Location;
                G.DrawLine(P, p1, p2);
            }
            if (type == 4)
            {
                p2 = e.Location;
                x2 = e.X;
                y2 = e.Y;
                w = x2 - x;
                h = y2 - y;
                if (w < 0)
                {
                    w = x - x2;
                    x = x2;
                }
                if (h < 0)
                {
                    h = y - y2;
                    y = y2;
                }
                G.DrawEllipse(P, x, y, w, h);
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if(paint)
            {
                if(type == 1)
                {
                    p2 = e.Location;
                    G.DrawLine(P, p1, p2);
                    p1 = p2;
                }
                if (type == 5)
                {
                    p2 = e.Location;
                    G.DrawLine(E, p1, p2);
                    p1 = p2;
                }
            }
            pictureBox1.Refresh();
            x1 = e.X;
            y1 = e.Y;
        }
    }
}