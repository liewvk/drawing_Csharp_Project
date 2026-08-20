using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace drawing_Csharp_Project
{
    public partial class Form2 : Form
    {
        private Image playerImage;

        public Form2()
        {
            InitializeComponent();
            this.Paint += Form2_Paint;
            playerImage = Image.FromFile("C:\\Users\\Pavilion\\OneDrive\\Documents\\csharp\\csharp_game\\MyFirstGame\\Images\\player.png");
        }

        private void Form2_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.DrawRectangle(Pens.Blue, 100, 100, 80, 50);
            

            graphics.FillEllipse(Brushes.Yellow, 200, 100, 60, 60);
            graphics.DrawLine(Pens.Red, 50, 50, 300, 50);
            Font font = new Font("Arial", 20, FontStyle.Bold);
            graphics.DrawString("Score: 0", font, Brushes.Green, 400, 20);
        
            graphics.DrawImage(playerImage, 100, 300, 60, 60);


        }
    }
}
