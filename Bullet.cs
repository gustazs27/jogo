using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace jogo
{
    public class Bullet : PictureBox
    {
        public int Velocidade { get; set; } = 12;

        public Bullet(int x, int y)
        {
            Size = new Size(25, 20);
            SizeMode = PictureBoxSizeMode.Zoom;
            BackColor = Color.Transparent;
            Location = new Point(x, y);
            string caminho = Path.Combine(AppContext.BaseDirectory, "assets", "bullet.png");
            if (File.Exists(caminho))
            {
                using var arquivo = Image.FromFile(caminho);
                Image = new Bitmap(arquivo);
            }
            else
            {
                BackColor = Color.DeepSkyBlue;
                Paint += (s, e) => e.Graphics.FillEllipse(Brushes.DeepSkyBlue, 0, 0, Width - 1, Height - 1);
            }
        }

        public void Mover() => Left += Velocidade;
    }
}
