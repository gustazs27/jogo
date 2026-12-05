using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace jogo
{
    public class Game : Form
    {
        private const int PontosParaVencer = 100;
        private const int VidasIniciais = 3;
        private readonly string caminhoPersonagem;
        private readonly Player jogador;
        private readonly System.Windows.Forms.Timer timer;
        private readonly List<Enemy> inimigos = new();
        private readonly Random random = new();
        private readonly Label lblPontuacao;
        private readonly Label lblVidas;
        private int pontuacao;
        private int vidas = VidasIniciais;
        private int tempoSpawn;
        private bool encerrando;

        public Game(string personagem)
        {
            caminhoPersonagem = personagem;
            Text = "Jogo - Meninas Super Poderosas";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            ClientSize = new Size(900, 600);
            MaximizeBox = false;
            DoubleBuffered = true;
            KeyPreview = true;
            BackColor = Color.FromArgb(245, 235, 242);

            lblPontuacao = new Label
            {
                AutoSize = true, Location = new Point(15, 15),
                Font = new Font("Arial", 15, FontStyle.Bold), ForeColor = Color.DarkMagenta
            };
            lblVidas = new Label
            {
                AutoSize = true, Location = new Point(760, 15),
                Font = new Font("Arial", 15, FontStyle.Bold), ForeColor = Color.DarkRed
            };
            Controls.Add(lblPontuacao);
            Controls.Add(lblVidas);
            AtualizarHud();

            jogador = new Player(caminhoPersonagem) { Location = new Point(100, 240) };
            Controls.Add(jogador);
            jogador.BringToFront();
            lblPontuacao.BringToFront();
            lblVidas.BringToFront();

            timer = new System.Windows.Forms.Timer { Interval = 30 };
            timer.Tick += Timer_Tick;
            timer.Start();
            KeyDown += Game_KeyDown;
        }

        private void Game_KeyDown(object? sender, KeyEventArgs e)
        {
            if (encerrando) return;

            if (e.KeyCode == Keys.Space)
            {
                var bala = jogador.Atirar();
                Controls.Add(bala);
                bala.BringToFront();
                lblPontuacao.BringToFront();
                lblVidas.BringToFront();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Left) MoverJogador(-1, 0);
            else if (e.KeyCode == Keys.Right) MoverJogador(1, 0);
            else if (e.KeyCode == Keys.Up) MoverJogador(0, -1);
            else if (e.KeyCode == Keys.Down) MoverJogador(0, 1);
        }

        private void MoverJogador(int x, int y)
        {
            jogador.Mover(x, y);
            jogador.Left = Math.Max(0, Math.Min(ClientSize.Width - jogador.Width, jogador.Left));
            jogador.Top = Math.Max(45, Math.Min(ClientSize.Height - jogador.Height, jogador.Top));
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            tempoSpawn += timer.Interval;
            int intervaloSpawn = Math.Max(350, 900 - pontuacao * 3);
            if (tempoSpawn >= intervaloSpawn && inimigos.Count < 8)
            {
                tempoSpawn = 0;
                CriarInimigo();
            }

            AtualizarBalas();
            AtualizarInimigos();
            VerificarColisoes();
            AtualizarHud();

            if (pontuacao >= PontosParaVencer) Encerrar(true);
            else if (vidas <= 0) Encerrar(false);
        }

        private void CriarInimigo()
        {
            int y = random.Next(60, Math.Max(61, ClientSize.Height - 90));
            Enemy inimigo = pontuacao >= 30 && random.Next(100) < 40
                ? new EnemyRapido(ClientSize.Width + 10, y)
                : new Enemy(ClientSize.Width + 10, y);
            inimigos.Add(inimigo);
            Controls.Add(inimigo);
            inimigo.BringToFront();
            jogador.BringToFront();
            lblPontuacao.BringToFront();
            lblVidas.BringToFront();
        }

        private void AtualizarBalas()
        {
            for (int i = jogador.Balas.Count - 1; i >= 0; i--)
            {
                Bullet bala = jogador.Balas[i];
                bala.Mover();
                if (bala.Left > ClientSize.Width)
                {
                    RemoverBala(bala);
                }
            }
        }

        private void AtualizarInimigos()
        {
            for (int i = inimigos.Count - 1; i >= 0; i--)
            {
                Enemy inimigo = inimigos[i];
                inimigo.Mover();
                if (inimigo.Right < 0)
                {
                    RemoverInimigo(inimigo);
                    vidas--;
                }
            }
        }

        private void VerificarColisoes()
        {
            foreach (Enemy inimigo in inimigos.ToArray())
            {
                if (inimigo.Bounds.IntersectsWith(jogador.Bounds))
                {
                    RemoverInimigo(inimigo);
                    vidas--;
                    continue;
                }

                foreach (Bullet bala in jogador.Balas.ToArray())
                {
                    if (!inimigo.Bounds.IntersectsWith(bala.Bounds)) continue;
                    RemoverBala(bala);
                    RemoverInimigo(inimigo);
                    pontuacao += inimigo is EnemyRapido ? 20 : 10;
                    break;
                }
            }
        }

        private void RemoverBala(Bullet bala)
        {
            jogador.Balas.Remove(bala);
            Controls.Remove(bala);
            bala.Dispose();
        }

        private void RemoverInimigo(Enemy inimigo)
        {
            inimigos.Remove(inimigo);
            Controls.Remove(inimigo);
            inimigo.Dispose();
        }

        private void AtualizarHud()
        {
            lblPontuacao.Text = $"Pontos: {pontuacao}/{PontosParaVencer}";
            lblVidas.Text = $"Vidas: {Math.Max(0, vidas)}";
        }

        private void Encerrar(bool venceu)
        {
            if (encerrando) return;
            encerrando = true;
            timer.Stop();

            using var telaFinal = new EndGameForm(venceu, pontuacao);
            DialogResult resultado = telaFinal.ShowDialog(this);
            if (resultado == DialogResult.Retry)
            {
                Reiniciar();
                return;
            }
            Close();
        }

        private void Reiniciar()
        {
            foreach (var bala in jogador.Balas.ToArray()) RemoverBala(bala);
            foreach (var inimigo in inimigos.ToArray()) RemoverInimigo(inimigo);
            pontuacao = 0;
            vidas = VidasIniciais;
            tempoSpawn = 0;
            jogador.Location = new Point(100, 240);
            encerrando = false;
            AtualizarHud();
            timer.Start();
            Activate();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer.Stop();
            timer.Dispose();
            foreach (Control controle in Controls)
                if (controle is PictureBox pictureBox && pictureBox.Image != null)
                    pictureBox.Image.Dispose();
            base.OnFormClosed(e);
        }
    }
}
