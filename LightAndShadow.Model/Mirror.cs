namespace LightAndShadow.Model
{
    public class Mirror
    {
        public int X { get; set; }
        public int Y { get; set; }
        public MirrorOrientation Orientation { get; set; }

        public Mirror(int x, int y, MirrorOrientation orientation)
        {
            X = x;
            Y = y;
            Orientation = orientation;
        }

        // Отражение луча под 90 градусов
        public Direction Reflect(Direction dir)
        {
            if (Orientation == MirrorOrientation.Slash) 
            {
                switch (dir)
                {
                    case Direction.Right: return Direction.Up;
                    case Direction.Left: return Direction.Down;
                    case Direction.Up: return Direction.Right;
                    case Direction.Down: return Direction.Left;
                }
            }
            else 
            {
                switch (dir)
                {
                    case Direction.Right: return Direction.Down;
                    case Direction.Left: return Direction.Up;
                    case Direction.Up: return Direction.Left;
                    case Direction.Down: return Direction.Right;
                }
            }
            return dir;
        }
    }
}