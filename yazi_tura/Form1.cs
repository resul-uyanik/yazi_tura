using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace yazi_tura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            int radius = 30; 
            GraphicsPath yol = new GraphicsPath();

            yol.AddArc(0, 0, radius, radius, 180, 90);
            yol.AddArc(panel1.Width - radius, 0, radius, radius, 270, 90);
            yol.AddArc(panel1.Width - radius, panel1.Height - radius, radius, radius, 0, 90);
            yol.AddArc(0, panel1.Height - radius, radius, radius, 90, 90);
            yol.CloseAllFigures();

            panel1.Region = new Region(yol);
        }
        int gecen_sure = 0;
        private void dondur_Click(object sender, EventArgs e)
        {
            gecen_sure = 0;
            timer1.Start();
            
        }

        private void sifirla_Click(object sender, EventArgs e)
        {
            label3.Text = "0";
            label4.Text = "0";
        }

        
        private void timer1_Tick(object sender, EventArgs e)
        {
            gecen_sure += 1;
            if (gecen_sure == 1)
            {

                yazi.Visible = false;
                tura.Visible = true;
            }

            else if (gecen_sure == 2)
            {

                yazi.Visible = true;
                tura.Visible = false;
            }

            else if (gecen_sure == 3)
            {

                yazi.Visible = false;
                tura.Visible = true;
            }

            else if (gecen_sure == 4)
            {

                yazi.Visible = true;
                tura.Visible = false;
            }

            else if (gecen_sure == 5)
            {

                yazi.Visible = false;
                tura.Visible = true;
            }

            else if (gecen_sure == 6)
            {

                yazi.Visible = true;
                tura.Visible = false;
            }

            else if (gecen_sure == 7)
            {

                yazi.Visible = false;
                tura.Visible = true;
            }

            else if (gecen_sure == 8)
            {

                yazi.Visible = true;
                tura.Visible = false;
            }

            else if (gecen_sure == 9)
            {

                yazi.Visible = false;
                tura.Visible = true;
            }

            else if (gecen_sure == 10)
            {

                yazi.Visible = true;
                tura.Visible = false;
            }

            else
            {
                timer1.Stop();
                gecen_sure = 0;

                Random rnd = new Random();
                int yazi_tura_sonuc = rnd.Next(0, 2);

                if (yazi_tura_sonuc == 0)
                {
                    yazi.Visible = true;
                    tura.Visible = false;
                    label3.Text = (int.Parse(label3.Text) + 1).ToString();
                    textBox1.Text = "         Yazı";
                }
                else 
                {
                    yazi.Visible = false;
                    tura.Visible = true;                
                    label4.Text = (int.Parse(label4.Text) + 1).ToString();
                    textBox1.Text = "         Tura";
                }
            }
        }
    }
}
