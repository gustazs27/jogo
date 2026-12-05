using System.Drawing;
using System.Windows.Forms;

namespace jogo
{
    public class EndGameForm : Form
    {
        public EndGameForm(bool venceu, int pontuacao)
        {
            Text = venceu ? "Vitória!" : "Fim de jogo";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ClientSize = new Size(420, 260);
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = venceu ? Color.LemonChiffon : Color.MistyRose;

            var titulo = new Label
            {
                Text = venceu ? "VOCÊ VENCEU!" : "GAME OVER",
                Font = new Font("Impact", 30, FontStyle.Bold),
                AutoSize = true,
                ForeColor = venceu ? Color.DarkGreen : Color.DarkRed,
                Location = new Point(90, 35)
            };
            var pontos = new Label
            {
                Text = $"Pontuação final: {pontuacao}",
                Font = new Font("Arial", 15, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(105, 100)
            };
            var reiniciar = new Button
            {
                Text = "JOGAR NOVAMENTE", Size = new Size(190, 45),
                Location = new Point(35, 175), Font = new Font("Arial", 10, FontStyle.Bold),
                DialogResult = DialogResult.Retry
            };
            var menu = new Button
            {
                Text = "VOLTAR À SELEÇÃO", Size = new Size(175, 45),
                Location = new Point(230, 175), Font = new Font("Arial", 10, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };

            Controls.Add(titulo);
            Controls.Add(pontos);
            Controls.Add(reiniciar);
            Controls.Add(menu);
            AcceptButton = reiniciar;
            CancelButton = menu;
        }
    }
}
