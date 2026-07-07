using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    public class Ball
    {
        private Game game;

        public int X { get; set; }

        public int Y { get; set; }

        public int Vx { get; set; } 

        public int Vy { get; set; }

        public Ball(Game game)
        {
            this.game = game;
        }

        public void Move()
        {
            this.X += this.Vx;
            this.Y += this.Vy;

            if (this.X <= 10 || this.X >= this.game.Width - 10)
            {
                this.Vx *= -1;
            }

            if (this.Y <= 10 || this.Y >= this.game.Height - 10)
            {
                this.Vy *= -1;
                
            }
        }

        public void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.Red, this.X - 10, this.Y - 10, 20, 20);
        }
    }
}
