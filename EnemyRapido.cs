using System.Drawing;

namespace jogo
{
    public class EnemyRapido : Enemy
    {
        public override int Velocidade => 8;
        public new int Pontos => 20;

        public EnemyRapido(int x, int y) : base(x, y)
        {
            Size = new Size(42, 40);
            BackColor = Color.DeepSkyBlue;
        }
    }
}
