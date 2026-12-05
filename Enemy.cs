using System.Drawing;
using System.Windows.Forms;

namespace jogo
{
    public class Enemy : PictureBox
    {
        public virtual int Velocidade { get; } = 4;
        public int Pontos { get; } = 10;

        public Enemy(int x, int y)
        {
            Size = new Size(52, 48);
            Location = new Point(x, y);
            BackColor = Color.MediumVioletRed;
            BorderStyle = BorderStyle.FixedSingle;
            Paint += Desenhar;
        }

        public virtual void Mover() => Left -= Velocidade;

        private void Desenhar(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var olho = new SolidBrush(Color.White);
            using var pupila = new SolidBrush(Color.Black);
            e.Graphics.FillEllipse(olho, 10, 10, 12, 15);
            e.Graphics.FillEllipse(olho, 30, 10, 12, 15);
            e.Graphics.FillEllipse(pupila, 14, 15, 5, 7);
            e.Graphics.FillEllipse(pupila, 34, 15, 5, 7);
            e.Graphics.DrawArc(Pens.Black, 16, 25, 22, 12, 10, 160);
        }
    }
}
