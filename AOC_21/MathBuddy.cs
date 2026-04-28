namespace MathBuddy
{
    public struct Coord
    {
        public int x, y;

        public Coord(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        
        public static Coord Zero {
            get { return new Coord(0, 0); }
        }

        public override string ToString()
        {
            return $"({x}, {y})";
        }

        public static Coord operator +(Coord lhs, Coord rhs)
        {
            return new Coord(lhs.x + rhs.x, lhs.y + rhs.y);
        }
        
        public static Coord operator -(Coord lhs, Coord rhs)
        {
            return new Coord(lhs.x - rhs.x, lhs.y - rhs.y);
        }
        
        public static bool operator ==(Coord lhs, Coord rhs)
        {
            return lhs.x == rhs.x && lhs.y == rhs.y;
        }

        public static bool operator !=(Coord lhs, Coord rhs)
        {
            return !(lhs == rhs);
        }
    }
}