using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace jogo
{
    public class Player : PictureBox
    {
        public int Velocidade { get; set; } = 10;
        public System.Collections.Generic.List<Bullet> Balas { get; } = new();

        public Player(string imagem)
        {
            Size = new Size(100, 120);
            SizeMode = PictureBoxSizeMode.Zoom;
            BackColor = Color.Transparent;
            if (File.Exists(imagem))
            {
                using var arquivo = Image.FromFile(imagem);
                Image = new Bitmap(arquivo);
            }
        }

        public void Mover(int x, int y)
        {
            Left += x * Velocidade;
            Top += y * Velocidade;
        }

        public Bullet Atirar()
        {
            var bala = new Bullet(Left + Width - 5, Top + Height / 2 - 10);
            Balas.Add(bala);
            return bala;
        }
    }
}
