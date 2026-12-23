namespace LightAndShadow.Model
{
    public class Player
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Direction Facing { get; set; } = Direction.Up;

        public Direction FlashlightDirection { get; set; } = Direction.Up;

        public Player(int startX, int startY)
        {
            X = startX;
            Y = startY;
        }

        public bool TryMove(Level level, Direction dir)
        {
            int nextX = X;
            int nextY = Y;

            if (dir == Direction.Up) nextY--;
            else if (dir == Direction.Down) nextY++;
            else if (dir == Direction.Left) nextX--;
            else if (dir == Direction.Right) nextX++;

            if (level.IsWalkable(nextX, nextY))
            {
                X = nextX;
                Y = nextY;
                return true;
            }

            return false;
        }
    }
}