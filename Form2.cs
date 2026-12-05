using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace jogo
{
    public class Form2 : Form
    {
        private readonly Form1 telaInicio;

        public Form2(Form1 telaInicio)
        {
            this.telaInicio = telaInicio;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Escolha seu personagem";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            ClientSize = new Size(900, 600);
            MaximizeBox = false;
            BackColor = Color.FromArgb(255, 220, 234);

            var titulo = new Label
            {
                Text = "ESCOLHA SEU PERSONAGEM",
                Font = new Font("Impact", 28, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 20, 45),
                AutoSize = true,
                Location = new Point(180, 25)
            };

            string pasta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "JogoMeninasSuperPoderosas", "personagens");
            Directory.CreateDirectory(pasta);
            string caminhoBlossom = Path.Combine(pasta, "blossom.png");
            string caminhoBubbles = Path.Combine(pasta, "bubbles.png");

            if (!File.Exists(caminhoBlossom)) CharacterFactory.CriarBlossom(caminhoBlossom);
            if (!File.Exists(caminhoBubbles)) CharacterFactory.CriarBubbles(caminhoBubbles);

            var imgBlossom = new PictureBox
            {
                Size = new Size(220, 260), SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle, Location = new Point(120, 130),
                Image = CarregarImagem(caminhoBlossom)
            };
            var imgBubbles = new PictureBox
            {
                Size = new Size(220, 260), SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle, Location = new Point(520, 130),
                Image = CarregarImagem(caminhoBubbles)
            };

            var btnBlossom = new Button
            {
                Text = "JOGAR COM BLOSSOM", Size = new Size(220, 50),
                Font = new Font("Arial", 12, FontStyle.Bold), Location = new Point(120, 420)
            };
            var btnBubbles = new Button
            {
                Text = "JOGAR COM BUBBLES", Size = new Size(220, 50),
                Font = new Font("Arial", 12, FontStyle.Bold), Location = new Point(520, 420)
            };

            btnBlossom.Click += (s, e) => AbrirJogo(caminhoBlossom);
            btnBubbles.Click += (s, e) => AbrirJogo(caminhoBubbles);

            var btnVoltar = new Button
            {
                Text = "VOLTAR", Size = new Size(150, 50),
                Font = new Font("Arial", 12, FontStyle.Bold), Location = new Point(375, 500)
            };
            btnVoltar.Click += (s, e) => Close();

            Controls.Add(titulo);
            Controls.Add(imgBlossom);
            Controls.Add(imgBubbles);
            Controls.Add(btnBlossom);
            Controls.Add(btnBubbles);
            Controls.Add(btnVoltar);

            FormClosed += (s, e) =>
            {
                if (!telaInicio.IsDisposed) telaInicio.Show();
            };
        }

        private static Image CarregarImagem(string caminho)
        {
            using var imagem = Image.FromFile(caminho);
            return new Bitmap(imagem);
        }

        private void AbrirJogo(string personagem)
        {
            var jogo = new Game(personagem);
            jogo.FormClosed += (s, e) =>
            {
                if (!IsDisposed) Show();
            };
            jogo.Show();
            Hide();
        }
    }

    public static class CharacterFactory
    {
        public static void CriarBlossom(string caminho) => CriarPersonagem(caminho, Color.HotPink, Color.Crimson);
        public static void CriarBubbles(string caminho) => CriarPersonagem(caminho, Color.DeepSkyBlue, Color.Gold);

        private static void CriarPersonagem(string caminho, Color cabelo, Color vestido)
        {
            using var bmp = new Bitmap(300, 350);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            using var cabeloBrush = new SolidBrush(cabelo);
            using var peleBrush = new SolidBrush(Color.FromArgb(245, 220, 170));
            using var vestidoBrush = new SolidBrush(vestido);
            using var contorno = new Pen(Color.Black, 3);
            g.FillEllipse(cabeloBrush, 60, 35, 180, 125);
            g.FillEllipse(vestidoBrush, 78, 175, 145, 145);
            g.FillEllipse(peleBrush, 90, 75, 120, 115);
            g.FillEllipse(Brushes.White, 115, 112, 28, 38);
            g.FillEllipse(Brushes.White, 160, 112, 28, 38);
            g.FillEllipse(Brushes.Black, 124, 124, 12, 20);
            g.FillEllipse(Brushes.Black, 169, 124, 12, 20);
            g.DrawArc(contorno, new Rectangle(125, 150, 55, 30), 10, 160);
            bmp.Save(caminho, ImageFormat.Png);
        }
    }
}
