using System;

namespace AdventOfCode
{
    public class Diver : IProblemSolver
    {
        private string[] input;
        private Coord2D position;
        public Diver(string[] input)
        {
            this.input = input;
        } 
        
        public virtual string Execute()
        {
            position = Coord2D.Zero;
            for (int i = 0; i < input.Length; i++) {
                position += GetVelocity(input[i]);
            }

            return (position.x * position.y).ToString();
        }

        protected virtual Coord2D GetVelocity(string input)
        {
            Coord2D velocity = Coord2D.Zero;
            string[] step = input.Split(' ');
            int speed = int.Parse(step[1]);
                
            switch (step[0]) {
                case "forward":
                    velocity.x += speed;
                    break;
                case "down":
                    velocity.y += speed;
                    break;
                case "up":
                    velocity.y -= speed;
                    break;
            }

            return velocity;
        }

        protected class Coord2D
        {
            public int x, y;

            public Coord2D(int x, int y)
            {
                this.x = x;
                this.y = y;
            }
            
            public static Coord2D operator + (Coord2D lhs, Coord2D rhs)
            {
                return new Coord2D(lhs.x + rhs.x, lhs.y + rhs.y);
            }
            
            public override string ToString()
            {
                return $"c({x}, {y})";
            }

            public static Coord2D Zero {
                get { return new Coord2D(0, 0); }
            }
        }
    }

    public class SteeredDiver : Diver
    {
        private int aim;
        public SteeredDiver(string[] input) : base(input) { }

        protected override Coord2D GetVelocity(string input)
        {
            Coord2D velocity = base.GetVelocity(input);
            aim += velocity.y;

            velocity.y = 0;
            if (MathF.Abs(velocity.x) > 0) {
                velocity.y = aim * velocity.x;
            }
            return velocity;
        }
    }
}