using System;
using System.Collections.Generic;

namespace LightAndShadow.Model
{
    public class GameModel
    {
        public Level CurrentLevel { get; private set; }
        public Player CurrentPlayer { get; private set; }
        public List<Enemy> Enemies { get; private set; } = new List<Enemy>();
        public List<Mirror> Mirrors { get; private set; } = new List<Mirror>();
        public List<Battery> Batteries { get; private set; } = new List<Battery>();

        public int BatteryCharge { get; private set; } = 100;
        public bool IsFlashlightOn { get; private set; } = true;
        public GameState State { get; private set; } = GameState.Menu;
        public int PendingEnemySteps { get; private set; } = 0;

        public int CurrentEpisodeIndex { get; private set; } = 0;
        public string CutsceneText { get; private set; } = "";
        public Difficulty SelectedDifficulty { get; private set; } = Difficulty.Medium;

        // ПРОЛОГ 

        public int PrologueIndex { get; private set; } = -1;
        public int PrologueCount => _prologueSlides.Length;

        public string PrologueTitle =>
            (PrologueIndex >= 0 && PrologueIndex < _prologueSlides.Length)
                ? _prologueSlides[PrologueIndex].Title
                : "";

        public string PrologueText =>
            (PrologueIndex >= 0 && PrologueIndex < _prologueSlides.Length)
                ? _prologueSlides[PrologueIndex].Text
                : "";

        private readonly (string Title, string Text)[] _prologueSlides = new[]
        {
            ("ПРОЛОГ · ШТОРМ",
             "Ночь. Шторм неистово бьёт в скалы старого маяка.\n\n" +
             "Где-то у берега раздаётся треск дерева — корабль разбился о рифы."),

            ("ПРОЛОГ · ТЕНЕВИКИ",
             "Из трюма затонувшего судна вырываются странные существа — Теневики.\n\n" +
             "Они боятся света, но во тьме чувствуют себя как дома и охотятся на всё живое."),

            ("ПРОЛОГ · ОБЕСТОЧИВАНИЕ",
             "Вспышка молнии — и маяк погружается во мрак. Резервный генератор заглох.\n\n" +
             "У тебя остался лишь аварийный ручной фонарь. Заряд: 100%."),

            ("ПРОЛОГ · СПУСК В ПОДВАЛ",
             "Теневики уже почуяли добычу и рыщут в темноте коридоров.\n\n" +
             "Твоя цель — спуститься в подвал маяка, пройти лабиринт и добраться до резервного генератора, чтобы вернуть свет.")
        };

        public void StartPrologue()
        {
            PrologueIndex = 0;
            State = GameState.Prologue;
        }

        public void AdvancePrologue()
        {
            if (State != GameState.Prologue) return;

            PrologueIndex++;
            if (PrologueIndex >= _prologueSlides.Length)
            {
                PrologueIndex = -1;
                SelectedDifficulty = Difficulty.Medium;
                CurrentEpisodeIndex = 0;
                LoadEpisode(0);
                State = GameState.Playing;
            }
        }

        // ТЕКСТЫ СЛОЖНОСТИ / ФИНАЛА 

        public string DifficultyPrompt =>
            "Теневики отступили, но впереди три пути к генератору.\n\n" +
            "1 — Лёгкий: южная галерея (1 Теневик, без зеркал)\n" +
            "2 — Средний: восточный зал (2 Теневика, зеркала)\n" +
            "3 — Сложный: западная комната (3 Теневика, зеркала)\n\n" +
            "Нажми 1, 2 или 3, чтобы выбрать маршрут.";

        public string DefeatText
        {
            get
            {
                if (CurrentEpisodeIndex == 0)
                    return "Тьма сомкнулась в подвале маяка. Теневики не оставили смотрителю шанса...";

                if (CurrentEpisodeIndex == 1)
                    return "На винтовой лестнице эхо шагов выдало тебя. Тьма поглотила смотрителя.";

                return SelectedDifficulty switch
                {
                    Difficulty.Easy => "Южная галерея оказалась не такой безопасной, как казалось. Тьма настигла тебя у самого генератора.",
                    Difficulty.Medium => "Восточный зал с его зеркалами и патрулями стал ловушкой. Теневики окружили смотрителя.",
                    Difficulty.Hard => "Западная комната не прощает ошибок. Даже свет фонаря не спас от Теневиков.",
                    _ => "Тьма поглотила тебя."
                };
            }
        }

        public string VictoryText
        {
            get
            {
                string diff = SelectedDifficulty switch
                {
                    Difficulty.Easy => "Ты выбрал южную галерею — самый короткий и безопасный путь.",
                    Difficulty.Medium => "Ты прошёл через восточный зал, используя зеркала и свет.",
                    Difficulty.Hard => "Ты выжил в западной комнате, где тьма сильнее всего. Настоящий смотритель!",
                    _ => ""
                };

                return "Генератор запущен. Свет маяка прорезал тьму.\nТеневики отступили. Ты спасён!\n\n" + diff;
            }
        }

        // КАРТЫ 

        private readonly string[][] _episodes = new string[][]
        {
            new string[]
            {
                "#####################",
                "#@..................#",
                "#.#################.#",
                "#...................#",
                "#.#################.#",
                "#..........B........#",
                "#.#####.#####.#####.#",
                "#...................#",
                "#.########.########.#",
                "#...................#",
                "#.#####.#####.#####.#",
                "#...................#",
                "#.########.########.#",
                "#B.................X#",
                "#####################"
            },
            new string[]
            {
                "#########################",
                "#@.......#.............E#",
                "#........#..............#",
                "#........#..............#",
                "#..####........#######..#",
                "#........#..............#",
                "#........#..............#",
                "#..E.....#.......B......#",
                "#........#..............#",
                "#........#..............#",
                "#..####........#######..#",
                "#........#..............#",
                "#........#..............#",
                "#B.......#.............X#",
                "#########################"
            }
        };

        private readonly string[][] _finalMaps = new string[][]
        {
            new string[]
            {
                "#########################",
                "#@......................#",
                "#.......................#",
                "#..####........####.....#",
                "#.....#........#........#",
                "#.....#...B....#...E....#",
                "#.....#........#........#",
                "#..####........####.....#",
                "#.......................#",
                "#.......................#",
                "#..####........####.....#",
                "#.....#........#........#",
                "#.....#........#........#",
                "#B....#................X#",
                "#########################"
            },
            new string[]
            {
                "#########################",
                "#@......................#",
                "#.......................#",
                "#..####........####.....#",
                "#.....#........#........#",
                "#.....#...B....#...E....#",
                "#.....#........#........#",
                "#..####........####.....#",
                "#..E......../...........#",
                "#...........\\...........#",
                "#..####........####.....#",
                "#.....#........#........#",
                "#.....#........#........#",
                "#B....#........#.......X#",
                "#########################"
            },
            new string[]
            {
                "#########################",
                "#@......................#",
                "#.......................#",
                "#..####...####...####...#",
                "#.....#...#..#...#..#...#",
                "#.....#.E.#..#.E.#..#.E.#",
                "#.....#...#..#...#..#...#",
                "#..####...####...####...#",
                "#..........B............#",
                "#.......................#",
                "#..####...####...####...#",
                "#.....#...#..#...#..#...#",
                "#.....#.../..\\...#..#...#",
                "#B....#..........#.....X#",
                "#########################"
            }
        };

        public GameModel()
        {
            CurrentLevel = new Level();
            CurrentPlayer = new Player(0, 0);
        }

        public void StartGame()
        {
            PrologueIndex = -1;
            SelectedDifficulty = Difficulty.Medium;
            CurrentEpisodeIndex = 0;
            LoadEpisode(0);
            State = GameState.Playing;
        }

        public void AdvanceCutscene()
        {
            if (State != GameState.Cutscene) return;

            if (CurrentEpisodeIndex == 0)
            {
                LoadEpisode(1);
                State = GameState.Playing;
            }
            else if (CurrentEpisodeIndex == 1)
            {
                State = GameState.DifficultySelect;
            }
        }

        public void ChooseDifficulty(Difficulty difficulty)
        {
            if (State != GameState.DifficultySelect) return;

            SelectedDifficulty = difficulty;
            CurrentEpisodeIndex = 2;
            LoadLevel(_finalMaps[(int)difficulty]);
            State = GameState.Playing;
        }

        public void ReturnToMenu()
        {
            State = GameState.Menu;
            CutsceneText = "";
            PrologueIndex = -1;
        }

        public void RestartEpisode()
        {
            if (State != GameState.Defeat) return;
            LoadEpisode(CurrentEpisodeIndex);
            State = GameState.Playing;
        }

        public void LoadEpisode(int index)
        {
            if (index < _episodes.Length)
                LoadLevel(_episodes[index]);
            else
                LoadLevel(_finalMaps[(int)SelectedDifficulty]);

            CurrentEpisodeIndex = index;
        }

        public void LoadLevel(string[] map)
        {
            CurrentLevel.LoadFromText(map);
            Enemies.Clear();
            Mirrors.Clear();
            Batteries.Clear();
            BatteryCharge = 100;
            IsFlashlightOn = true;
            PendingEnemySteps = 0;

            for (int y = 0; y < CurrentLevel.Height; y++)
            {
                for (int x = 0; x < CurrentLevel.Width; x++)
                {
                    char c = map[y][x];
                    if (c == '@')
                        CurrentPlayer = new Player(x, y);
                    else if (c == 'E')
                        Enemies.Add(new Enemy(x, y));
                    else if (c == 'B')
                        Batteries.Add(new Battery(x, y));
                    else if (c == '/')
                        Mirrors.Add(new Mirror(x, y, MirrorOrientation.Slash));
                    else if (c == '\\')
                        Mirrors.Add(new Mirror(x, y, MirrorOrientation.Backslash));
                }
            }
        }

        public void MovePlayer(Direction dir)
        {
            if (State != GameState.Playing || PendingEnemySteps > 0) return;

            int dx = 0, dy = 0;
            if (dir == Direction.Up) dy = -1;
            else if (dir == Direction.Down) dy = 1;
            else if (dir == Direction.Left) dx = -1;
            else if (dir == Direction.Right) dx = 1;

            int nx = CurrentPlayer.X + dx;
            int ny = CurrentPlayer.Y + dy;

            if (!CurrentLevel.IsWalkable(nx, ny)) return;

            var mirror = GetMirrorAt(nx, ny);
            if (mirror != null)
            {
                int bx = nx + dx;
                int by = ny + dy;

                if (!CurrentLevel.IsWalkable(bx, by)) return;
                if (CurrentLevel.Grid[bx, by].IsExit()) return;
                if (GetMirrorAt(bx, by) != null) return;
                if (GetEnemyAt(bx, by) != null) return;

                mirror.X = bx;
                mirror.Y = by;
            }

            CurrentPlayer.X = nx;
            CurrentPlayer.Y = ny;
            CurrentPlayer.Facing = dir;

            var battery = GetBatteryAt(nx, ny);
            if (battery != null)
            {
                Batteries.Remove(battery);
                BatteryCharge = Math.Min(100, BatteryCharge + 30);
            }

            if (IsFlashlightOn && BatteryCharge > 0)
            {
                int drain = CurrentEpisodeIndex == 0 ? 1 : 2;
                BatteryCharge = Math.Max(0, BatteryCharge - drain);
            }

            if (CurrentLevel.Grid[CurrentPlayer.X, CurrentPlayer.Y].IsExit())
            {
                HandleExitReached();
                return;
            }

            CheckEnemyCollision();

            if (State == GameState.Playing)
                PendingEnemySteps = 2;
        }

        private void HandleExitReached()
        {
            if (CurrentEpisodeIndex == 0)
            {
                CutsceneText = "Подвал пройден. Найдены новые батарейки для фонаря.\n\n" +
                               "Теневики почуяли тебя на винтовой лестнице...\n\n" +
                               "Нажми ПРОБЕЛ, чтобы продолжить.";
                State = GameState.Cutscene;
            }
            else if (CurrentEpisodeIndex == 1)
            {
                CutsceneText = "Ты почти у цели. Остался последний рывок к генератору.\n\n" +
                               "Впереди три пути — выбери, каким пойдёшь.\n\n" +
                               "Нажми ПРОБЕЛ, чтобы выбрать маршрут.";
                State = GameState.Cutscene;
            }
            else
            {
                State = GameState.Victory;
            }
        }

        public void ToggleFlashlight()
        {
            if (State != GameState.Playing || PendingEnemySteps > 0) return;
            IsFlashlightOn = !IsFlashlightOn;
        }

        public void RotateFlashlight(bool clockwise)
        {
            if (State != GameState.Playing || PendingEnemySteps > 0) return;

            if (clockwise)
            {
                CurrentPlayer.FlashlightDirection = CurrentPlayer.FlashlightDirection switch
                {
                    Direction.Up => Direction.Right,
                    Direction.Right => Direction.Down,
                    Direction.Down => Direction.Left,
                    Direction.Left => Direction.Up,
                    _ => Direction.Up
                };
            }
            else
            {
                CurrentPlayer.FlashlightDirection = CurrentPlayer.FlashlightDirection switch
                {
                    Direction.Up => Direction.Left,
                    Direction.Left => Direction.Down,
                    Direction.Down => Direction.Right,
                    Direction.Right => Direction.Up,
                    _ => Direction.Up
                };
            }
        }

        public void Step()
        {
            if (State != GameState.Playing || PendingEnemySteps <= 0) return;

            PendingEnemySteps--;

            var litCells = GetLightCells();
            foreach (var enemy in Enemies)
            {
                bool isLit = IsCellInList(litCells, enemy.X, enemy.Y);
                enemy.StepTowards(CurrentLevel, CurrentPlayer, isLit, Mirrors);
            }

            CheckEnemyCollision();
        }

        private void CheckEnemyCollision()
        {
            foreach (var enemy in Enemies)
            {
                if (enemy.X == CurrentPlayer.X && enemy.Y == CurrentPlayer.Y)
                {
                    State = GameState.Defeat;
                    return;
                }
            }
        }

        private bool IsCellInList(List<Cell> list, int x, int y)
        {
            foreach (var c in list)
                if (c.X == x && c.Y == y) return true;
            return false;
        }

        private Mirror GetMirrorAt(int x, int y)
        {
            foreach (var m in Mirrors)
                if (m.X == x && m.Y == y) return m;
            return null;
        }

        private Battery GetBatteryAt(int x, int y)
        {
            foreach (var b in Batteries)
                if (b.X == x && b.Y == y) return b;
            return null;
        }

        private Enemy GetEnemyAt(int x, int y)
        {
            foreach (var e in Enemies)
                if (e.X == x && e.Y == y) return e;
            return null;
        }

        public List<Cell> GetLightCells()
        {
            var lit = new List<Cell>();
            if (!IsFlashlightOn || BatteryCharge <= 0) return lit;

            var litSet = new HashSet<(int, int)>();
            var visitedStates = new HashSet<(int, int, Direction)>();

            int px = CurrentPlayer.X;
            int py = CurrentPlayer.Y;
            Direction dir = CurrentPlayer.FlashlightDirection;

            TraceRay(px, py, dir, litSet, visitedStates);

            int perpX = 0, perpY = 0;
            if (dir == Direction.Up || dir == Direction.Down) { perpX = 1; perpY = 0; }
            else { perpX = 0; perpY = 1; }

            int sx1 = px + perpX, sy1 = py + perpY;
            if (CurrentLevel.IsWalkable(sx1, sy1))
                TraceRay(sx1, sy1, dir, litSet, visitedStates);

            int sx2 = px - perpX, sy2 = py - perpY;
            if (CurrentLevel.IsWalkable(sx2, sy2))
                TraceRay(sx2, sy2, dir, litSet, visitedStates);

            foreach (var (x, y) in litSet)
                lit.Add(CurrentLevel.Grid[x, y]);

            return lit;
        }

        private void TraceRay(int startX, int startY, Direction dir,
            HashSet<(int, int)> litSet, HashSet<(int, int, Direction)> visitedStates)
        {
            int x = startX, y = startY;
            int steps = 0;
            const int maxSteps = 200;

            while (steps++ < maxSteps)
            {
                int dx = 0, dy = 0;
                if (dir == Direction.Up) dy = -1;
                else if (dir == Direction.Down) dy = 1;
                else if (dir == Direction.Left) dx = -1;
                else if (dir == Direction.Right) dx = 1;

                int nx = x + dx, ny = y + dy;

                if (nx < 0 || nx >= CurrentLevel.Width || ny < 0 || ny >= CurrentLevel.Height)
                    break;

                var cell = CurrentLevel.Grid[nx, ny];
                if (cell.IsWall()) break;

                litSet.Add((nx, ny));

                var mirror = GetMirrorAt(nx, ny);
                if (mirror != null)
                {
                    dir = mirror.Reflect(dir);
                    var state = (nx, ny, dir);
                    if (visitedStates.Contains(state)) break;
                    visitedStates.Add(state);
                }

                if (cell.IsExit()) break;

                x = nx;
                y = ny;
            }
        }
    }
}