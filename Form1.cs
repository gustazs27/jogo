using System;
using System.Drawing;
using System.Windows.Forms;

namespace jogo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Jogo - Meninas Super Poderosas";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            ClientSize = new Size(900, 600);
            MaximizeBox = false;
            BackColor = Color.FromArgb(240, 228, 235);

            var titulo = new Label
            {
                Text = "MENINAS SUPER PODEROSAS",
                Font = new Font("Impact", 36, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Location = new Point(155, 80)
            };

            var subtitulo = new Label
            {
                Text = "Derrote os inimigos e alcance 100 pontos!",
                Font = new Font("Arial", 16, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(245, 165)
            };

            var botaoJogar = new Button
            {
                Text = "JOGAR",
                Size = new Size(260, 80),
                Font = new Font("Arial", 20, FontStyle.Bold),
                BackColor = Color.FromArgb(250, 245, 248),
                ForeColor = Color.FromArgb(30, 30, 50),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(320, 280)
            };
            botaoJogar.FlatAppearance.BorderColor = Color.Gray;
            botaoJogar.FlatAppearance.BorderSize = 2;
            botaoJogar.Click += (s, e) =>
            {
                var telaPersonagens = new Form2(this);
                telaPersonagens.Show();
                Hide();
            };

            Controls.Add(titulo);
            Controls.Add(subtitulo);
            Controls.Add(botaoJogar);
        }
    }
}
