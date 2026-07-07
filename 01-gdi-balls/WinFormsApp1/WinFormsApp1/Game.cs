using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    public class Game
    {
        private List<Ball> balls = new List<Ball>();

        private Random random = new Random();

        public int Width { get; set; }

        public int Height { get; set; }

        public Game(int width, int height)
        {
            this.Width = width;
            this.Height = height;
        }

        public void Update()
        {
            foreach (Ball b in balls)
            {
                b.Move();
               
            }
        }

        public void Draw(Graphics g)
        {
            foreach (Ball b in balls)
            {
                b.Draw(g);
            }
        }

        public void MouseDown(Point location)
        {
            this.balls.Add(new Ball(this) { 
                X = location.X, 
                Y = location.Y, 
                Vx = this.random.Next(-3, 4), 
                Vy = this.random.Next(-3, 4), 
            });
        }
    }
}
