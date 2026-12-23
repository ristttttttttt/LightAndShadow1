using System;
using System.Collections.Generic;

namespace LightAndShadow.Model
{
    // Класс одной клетки на карте
    public class Cell
    {
        public int X { get; set; }
        public int Y { get; set; }
        public CellType Type { get; set; }

        public Cell(int x, int y, CellType type)
        {
            X = x;
            Y = y;
            Type = type;
        }

        public bool IsWall() => Type == CellType.Wall;
        public bool IsExit() => Type == CellType.Exit;
    }

    // Класс уровня (сетка)
    public class Level
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public Cell[,] Grid { get; private set; }

        // Загрузка уровня из текстового массива
        public void LoadFromText(string[] map)
        {
            Height = map.Length;
            Width = map[0].Length;
            Grid = new Cell[Width, Height];

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    char symbol = map[y][x];
                    CellType type = CellType.Floor;

                    if (symbol == '#') type = CellType.Wall;
                    else if (symbol == 'X') type = CellType.Exit;
                    else if (symbol == '@') type = CellType.Floor;

                    Grid[x, y] = new Cell(x, y, type);
                }
            }
        }

        // Проверка: можно ли встать в клетку (внутри карты и не стена)
        public bool IsWalkable(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height) return false;
            return !Grid[x, y].IsWall();
        }
    }
}