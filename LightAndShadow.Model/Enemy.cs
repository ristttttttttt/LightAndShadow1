using System.Collections.Generic;

namespace LightAndShadow.Model
{
    public class Enemy
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsFrozen { get; set; }

        public Enemy(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void StepTowards(Level level, Player player, bool isLit, List<Mirror> mirrors = null)
        {
            if (isLit)
            {
                IsFrozen = true;
                return;
            }

            IsFrozen = false;

            if (X == player.X && Y == player.Y) return;

            var next = FindNextStepBfs(level, player.X, player.Y, mirrors);
            if (next != null)
            {
                X = next.X;
                Y = next.Y;
            }
        }

        private Cell FindNextStepBfs(Level level, int targetX, int targetY, List<Mirror> mirrors)
        {
            var queue = new Queue<(int x, int y, Cell firstStep)>();
            var visited = new bool[level.Width, level.Height];
            visited[X, Y] = true;

            (int dx, int dy)[] dirs = { (0, -1), (0, 1), (-1, 0), (1, 0) };

            foreach (var (dx, dy) in dirs)
            {
                int nx = X + dx, ny = Y + dy;
                if (!level.IsWalkable(nx, ny) || visited[nx, ny]) continue;

                if (nx == targetX && ny == targetY)
                    return level.Grid[nx, ny];

                if (HasMirror(mirrors, nx, ny)) continue;

                visited[nx, ny] = true;
                queue.Enqueue((nx, ny, level.Grid[nx, ny]));
            }

            while (queue.Count > 0)
            {
                var (cx, cy, firstStep) = queue.Dequeue();

                foreach (var (dx, dy) in dirs)
                {
                    int nx = cx + dx, ny = cy + dy;
                    if (!level.IsWalkable(nx, ny) || visited[nx, ny]) continue;

                    if (nx == targetX && ny == targetY)
                        return firstStep;

                    if (HasMirror(mirrors, nx, ny)) continue;

                    visited[nx, ny] = true;
                    queue.Enqueue((nx, ny, firstStep));
                }
            }

            return null;
        }

        private bool HasMirror(List<Mirror> mirrors, int x, int y)
        {
            if (mirrors == null) return false;
            foreach (var m in mirrors)
                if (m.X == x && m.Y == y) return true;
            return false;
        }
    }
}