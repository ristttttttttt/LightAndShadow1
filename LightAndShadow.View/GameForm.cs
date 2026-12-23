using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;
using LightAndShadow.Model;

namespace LightAndShadow.View
{
    public partial class GameForm : Form
    {
        private GameModel _model;
        private System.Windows.Forms.Timer _gameTimer;

        private Image _imgBackground;
        private Image _imgFloor;
        private Image _imgWall;
        private Image _imgExit;
        private Image _imgPlayer;
        private Image _imgEnemy;
        private Image _imgEnemyFrozen;
        private Image _imgMirrorSlash;
        private Image _imgMirrorBackslash;
        private Image _imgBattery;

        private Image _imgBgMenu;
        private Image _imgBgCutscene;
        private Image _imgBgDifficulty;
        private Image _imgBgDefeat;
        private Image _imgBgVictory;
        private Image _imgDefeatArt;
        private Image _imgVictoryArt;
        private Image _imgPrologueArt;

        // Тёмные цвета текста под светлые фоны/панели
        private readonly Brush _textDark = new SolidBrush(Color.FromArgb(28, 32, 42));
        private readonly Brush _textMuted = new SolidBrush(Color.FromArgb(85, 82, 78));
        private readonly Brush _titleMenu = new SolidBrush(Color.FromArgb(155, 25, 25));
        private readonly Brush _titleGold = new SolidBrush(Color.FromArgb(135, 90, 0));
        private readonly Brush _titleDefeat = new SolidBrush(Color.FromArgb(165, 15, 15));
        private readonly Brush _titleVictory = new SolidBrush(Color.FromArgb(20, 110, 45));
        private readonly Brush _promptBrush = new SolidBrush(Color.FromArgb(90, 55, 10));

        private readonly Brush _panelBrush = new SolidBrush(Color.FromArgb(200, 248, 244, 232));
        private readonly Pen _panelBorder = new Pen(Color.FromArgb(150, 110, 95, 75), 2);

        public GameForm()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.Text = "Свет и тени";
            this.BackColor = Color.Black;
            this.WindowState = FormWindowState.Maximized;
            this.Resize += (s, e) => Invalidate();

            LoadAssets();

            _model = new GameModel();

            _gameTimer = new System.Windows.Forms.Timer();
            _gameTimer.Interval = 250;
            _gameTimer.Tick += GameTimer_Tick;
            _gameTimer.Start();
        }

        private void LoadAssets()
        {
            string folder = FindResourcesFolder();

            _imgBackground = LoadImage(folder, "background.png");
            _imgFloor = LoadImage(folder, "floor.png");
            _imgWall = LoadImage(folder, "wall.png");
            _imgExit = LoadImage(folder, "exit.png");
            _imgPlayer = LoadImage(folder, "player.png");
            _imgEnemy = LoadImage(folder, "enemy.png");
            _imgEnemyFrozen = LoadImage(folder, "enemy_frozen.png");
            _imgMirrorSlash = LoadImage(folder, "mirror_slash.png");
            _imgMirrorBackslash = LoadImage(folder, "mirror_backslash.png");
            _imgBattery = LoadImage(folder, "battery.png");

            _imgBgMenu = LoadImage(folder, "bg_menu.png");
            _imgBgCutscene = LoadImage(folder, "bg_cutscene.png");
            _imgBgDifficulty = LoadImage(folder, "bg_difficulty.png");
            _imgBgDefeat = LoadImage(folder, "bg_defeat.png");
            _imgBgVictory = LoadImage(folder, "bg_victory.png");
            _imgDefeatArt = LoadImage(folder, "defeat_art.png");
            _imgVictoryArt = LoadImage(folder, "victory_art.png");
            _imgPrologueArt = LoadImage(folder, "prologue_art.png");
        }

        private string FindResourcesFolder()
        {
            var dir = new DirectoryInfo(Application.StartupPath);
            for (int i = 0; i < 8 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, "Resources");
                if (Directory.Exists(candidate) &&
                    File.Exists(Path.Combine(candidate, "player.png")))
                    return candidate;
                dir = dir.Parent;
            }
            return Path.Combine(Application.StartupPath, "Resources");
        }

        private Image LoadImage(string folder, string name)
        {
            string path = Path.Combine(folder, name);
            if (!File.Exists(path)) return null;
            try
            {
                using (var tmp = Image.FromFile(path))
                    return new Bitmap(tmp);
            }
            catch
            {
                return null;
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            _model.Step();
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (_model.State == GameState.Menu)
            {
                if (e.KeyCode == Keys.Space) _model.StartPrologue();
            }
            else if (_model.State == GameState.Prologue)
            {
                if (e.KeyCode == Keys.Space) _model.AdvancePrologue();
            }
            else if (_model.State == GameState.Cutscene)
            {
                if (e.KeyCode == Keys.Space) _model.AdvanceCutscene();
            }
            else if (_model.State == GameState.DifficultySelect)
            {
                if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1)
                    _model.ChooseDifficulty(Difficulty.Easy);
                else if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2)
                    _model.ChooseDifficulty(Difficulty.Medium);
                else if (e.KeyCode == Keys.D3 || e.KeyCode == Keys.NumPad3)
                    _model.ChooseDifficulty(Difficulty.Hard);
            }
            else if (_model.State == GameState.Defeat)
            {
                if (e.KeyCode == Keys.R || e.KeyCode == Keys.Space)
                    _model.RestartEpisode();
            }
            else if (_model.State == GameState.Victory)
            {
                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.R || e.KeyCode == Keys.Escape)
                    _model.ReturnToMenu();
            }
            else if (_model.State == GameState.Playing)
            {
                if (_model.PendingEnemySteps > 0) return;

                if (e.KeyCode == Keys.W) _model.MovePlayer(Direction.Up);
                else if (e.KeyCode == Keys.S) _model.MovePlayer(Direction.Down);
                else if (e.KeyCode == Keys.A) _model.MovePlayer(Direction.Left);
                else if (e.KeyCode == Keys.D) _model.MovePlayer(Direction.Right);
                else if (e.KeyCode == Keys.Q) _model.RotateFlashlight(false);
                else if (e.KeyCode == Keys.E) _model.RotateFlashlight(true);
                else if (e.KeyCode == Keys.Space) _model.ToggleFlashlight();
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            switch (_model.State)
            {
                case GameState.Menu:
                    DrawScreenBackground(g, _imgBgMenu);
                    DrawMenu(g);
                    return;

                case GameState.Prologue:
                    DrawScreenBackground(g, _imgBgCutscene ?? _imgBgMenu);
                    DrawPrologue(g);
                    return;

                case GameState.Cutscene:
                    DrawScreenBackground(g, _imgBgCutscene);
                    DrawCutscene(g);
                    return;

                case GameState.DifficultySelect:
                    DrawScreenBackground(g, _imgBgDifficulty);
                    DrawDifficultySelect(g);
                    return;

                case GameState.Defeat:
                    DrawScreenBackground(g, _imgBgDefeat);
                    DrawDefeat(g);
                    return;

                case GameState.Victory:
                    DrawScreenBackground(g, _imgBgVictory);
                    DrawVictory(g);
                    return;
            }

            DrawScreenBackground(g, _imgBackground);

            int w = _model.CurrentLevel.Width;
            int h = _model.CurrentLevel.Height;
            float cellSize = Math.Min((float)ClientSize.Width / w, (float)ClientSize.Height / h);
            float offsetX = (ClientSize.Width - w * cellSize) / 2f;
            float offsetY = (ClientSize.Height - h * cellSize) / 2f;

            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    var cell = _model.CurrentLevel.Grid[x, y];
                    RectangleF rect = new RectangleF(offsetX + x * cellSize, offsetY + y * cellSize, cellSize, cellSize);

                    if (cell.IsWall())
                    {
                        if (_imgWall != null) g.DrawImage(_imgWall, rect);
                        else { g.FillRectangle(Brushes.DarkSlateGray, rect); g.DrawRectangle(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height); }
                    }
                    else if (cell.IsExit())
                    {
                        if (_imgExit != null) g.DrawImage(_imgExit, rect);
                        else g.FillRectangle(Brushes.Gold, rect);
                    }
                    else
                    {
                        if (_imgFloor != null) g.DrawImage(_imgFloor, rect);
                        else g.FillRectangle(Brushes.Black, rect);
                    }
                }
            }

            var lightCells = _model.GetLightCells();
            using (Brush lightBrush = new SolidBrush(Color.FromArgb(90, 255, 255, 150)))
            {
                foreach (var cell in lightCells)
                {
                    RectangleF rect = new RectangleF(offsetX + cell.X * cellSize, offsetY + cell.Y * cellSize, cellSize, cellSize);
                    g.FillRectangle(lightBrush, rect);
                }
            }

            foreach (var b in _model.Batteries)
            {
                RectangleF rect = new RectangleF(offsetX + b.X * cellSize + cellSize * 0.15f, offsetY + b.Y * cellSize + cellSize * 0.15f, cellSize * 0.7f, cellSize * 0.7f);
                if (_imgBattery != null) g.DrawImage(_imgBattery, rect);
                else g.FillRectangle(Brushes.LimeGreen, rect);
            }

            foreach (var m in _model.Mirrors)
            {
                RectangleF rect = new RectangleF(offsetX + m.X * cellSize, offsetY + m.Y * cellSize, cellSize, cellSize);
                Image img = m.Orientation == MirrorOrientation.Slash ? _imgMirrorSlash : _imgMirrorBackslash;
                if (img != null) g.DrawImage(img, rect);
                else
                {
                    g.FillRectangle(Brushes.DimGray, rect);
                    using (Pen pen = new Pen(Color.White, 3))
                    {
                        if (m.Orientation == MirrorOrientation.Slash)
                            g.DrawLine(pen, rect.Left + 4, rect.Bottom - 4, rect.Right - 4, rect.Top + 4);
                        else
                            g.DrawLine(pen, rect.Left + 4, rect.Top + 4, rect.Right - 4, rect.Bottom - 4);
                    }
                }
            }

            foreach (var enemy in _model.Enemies)
            {
                RectangleF rect = new RectangleF(offsetX + enemy.X * cellSize, offsetY + enemy.Y * cellSize, cellSize, cellSize);
                Image img = enemy.IsFrozen ? _imgEnemyFrozen : _imgEnemy;
                if (img != null) g.DrawImage(img, rect);
                else
                {
                    RectangleF er = new RectangleF(rect.X + cellSize * 0.125f, rect.Y + cellSize * 0.125f, cellSize * 0.75f, cellSize * 0.75f);
                    Brush b = enemy.IsFrozen ? Brushes.Cyan : Brushes.MediumPurple;
                    g.FillEllipse(b, er);
                }
            }

            var player = _model.CurrentPlayer;
            float px = offsetX + player.X * cellSize + cellSize / 2f;
            float py = offsetY + player.Y * cellSize + cellSize / 2f;

            if (_imgPlayer != null)
            {
                var state = g.Save();
                g.TranslateTransform(px, py);

                if (player.Facing == Direction.Left)
                    g.ScaleTransform(-1, 1);

                g.DrawImage(_imgPlayer, -cellSize / 2f, -cellSize / 2f, cellSize, cellSize);
                g.Restore(state);
            }
            else
            {
                RectangleF pr = new RectangleF(px - cellSize * 0.375f, py - cellSize * 0.375f, cellSize * 0.75f, cellSize * 0.75f);
                g.FillEllipse(Brushes.Yellow, pr);
            }

            DrawHud(g);
        }

        private void DrawScreenBackground(Graphics g, Image img)
        {
            if (img != null)
                g.DrawImage(img, 0, 0, ClientSize.Width, ClientSize.Height);
            else
                g.Clear(Color.Black);
        }

        private void DrawPanel(Graphics g, Rectangle rect)
        {
            g.FillRectangle(_panelBrush, rect);
            g.DrawRectangle(_panelBorder, rect);
        }

        private void DrawHud(Graphics g)
        {
            int y = Math.Max(0, ClientSize.Height - 90);
            using (Brush bg = new SolidBrush(Color.FromArgb(170, 20, 22, 28)))
                g.FillRectangle(bg, 0, y, ClientSize.Width, 90);

            string diffName = _model.SelectedDifficulty switch
            {
                Difficulty.Easy => "Лёгкий",
                Difficulty.Medium => "Средний",
                Difficulty.Hard => "Сложный",
                _ => ""
            };

            string episodeLine = _model.CurrentEpisodeIndex >= 2
                ? $"Финал ({diffName})"
                : $"Эпизод: {_model.CurrentEpisodeIndex + 1}/3";

            g.DrawString($"Батарея: {_model.BatteryCharge}%", this.Font, Brushes.White, 10, y + 5);
            g.DrawString($"Фонарь: {(_model.IsFlashlightOn ? "ВКЛ" : "ВЫКЛ")}", this.Font, Brushes.White, 10, y + 25);
            g.DrawString(episodeLine, this.Font, Brushes.White, 10, y + 45);
            g.DrawString("WASD — ход | Q/E — поворот фонаря | Пробел — вкл/выкл", this.Font, Brushes.LightGray, 10, y + 65);
        }

        private void DrawMenu(Graphics g)
        {
            using (var titleFont = new Font(this.Font.FontFamily, 18, FontStyle.Bold))
            using (var textFont = new Font(this.Font.FontFamily, 12))
            {
                int pw = Math.Min(700, ClientSize.Width - 80);
                int ph = 320;
                int px = (ClientSize.Width - pw) / 2;
                int py = (ClientSize.Height - ph) / 2;

                DrawPanel(g, new Rectangle(px, py, pw, ph));

                g.DrawString("Аварийное освещение: ОФФЛАЙН", titleFont, _titleMenu, px + 60, py + 30);
                g.DrawString("Заряд фонаря: 100%", textFont, _textDark, px + 230, py + 110);
                g.DrawString("Доберись до генератора", textFont, _textDark, px + 215, py + 145);
                g.DrawString("Нажми ПРОБЕЛ, чтобы начать спуск в подвал маяка", textFont, _promptBrush, px + 110, py + 235);
            }
        }

        private void DrawPrologue(Graphics g)
        {
            using (var titleFont = new Font(this.Font.FontFamily, 16, FontStyle.Bold))
            using (var textFont = new Font(this.Font.FontFamily, 12))
            using (var smallFont = new Font(this.Font.FontFamily, 10))
            using (var centerFormat = new StringFormat { Alignment = StringAlignment.Center })
            {
                int pw = Math.Min(820, ClientSize.Width - 100);
                int ph = 420;
                int px = (ClientSize.Width - pw) / 2;
                int py = (ClientSize.Height - ph) / 2;

                DrawPanel(g, new Rectangle(px, py, pw, ph));

                int textTop = py + 85;

                if (_imgPrologueArt != null)
                {
                    float w = _imgPrologueArt.Width;
                    float h = _imgPrologueArt.Height;
                    float maxW = pw - 160;
                    float maxH = 140;
                    float scale = Math.Min(maxW / w, maxH / h);
                    g.DrawImage(_imgPrologueArt, px + (pw - w * scale) / 2, py + 20, w * scale, h * scale);
                    textTop = py + 175;
                }

                g.DrawString(_model.PrologueTitle, titleFont, _titleGold,
                    new RectangleF(px, textTop - 55, pw, 40), centerFormat);

                g.DrawString(_model.PrologueText, textFont, _textDark,
                    new RectangleF(px + 50, textTop, pw - 100, 190), centerFormat);

                string progress = $"Слайд {_model.PrologueIndex + 1} / {_model.PrologueCount}";
                g.DrawString(progress, smallFont, _textMuted,
                    new RectangleF(px, py + ph - 85, pw, 20), centerFormat);

                bool isLast = _model.PrologueIndex == _model.PrologueCount - 1;
                string prompt = isLast
                    ? "Нажми ПРОБЕЛ, чтобы начать спуск в подвал..."
                    : "Нажми ПРОБЕЛ, чтобы продолжить...";

                g.DrawString(prompt, textFont, _promptBrush,
                    new RectangleF(px, py + ph - 55, pw, 30), centerFormat);
            }
        }

        private void DrawCutscene(Graphics g)
        {
            using (var font = new Font(this.Font.FontFamily, 12))
            {
                int pw = Math.Min(800, ClientSize.Width - 100);
                int ph = 280;
                int px = (ClientSize.Width - pw) / 2;
                int py = (ClientSize.Height - ph) / 2 - 40;

                DrawPanel(g, new Rectangle(px, py, pw, ph));

                g.DrawString(_model.CutsceneText, font, _textDark,
                    new RectangleF(px + 30, py + 25, pw - 60, ph - 80));

                g.DrawString("Нажми ПРОБЕЛ, чтобы продолжить...", font, _textMuted,
                    px + pw / 2 - 130, py + ph + 20);
            }
        }

        private void DrawDifficultySelect(Graphics g)
        {
            using (var titleFont = new Font(this.Font.FontFamily, 16, FontStyle.Bold))
            using (var textFont = new Font(this.Font.FontFamily, 12))
            {
                int pw = Math.Min(800, ClientSize.Width - 100);
                int ph = 440;
                int px = (ClientSize.Width - pw) / 2;
                int py = (ClientSize.Height - ph) / 2 - 20;

                DrawPanel(g, new Rectangle(px, py, pw, ph));

                g.DrawString("ВЫБОР МАРШРУТА", titleFont, _titleGold, px + pw / 2 - 130, py + 25);

                g.DrawString(_model.DifficultyPrompt, textFont, _textDark,
                    new RectangleF(px + 40, py + 90, pw - 80, 300));
            }
        }

        private void DrawDefeat(Graphics g)
        {
            using (var titleFont = new Font(this.Font.FontFamily, 18, FontStyle.Bold))
            using (var textFont = new Font(this.Font.FontFamily, 12))
            {
                int pw = Math.Min(740, ClientSize.Width - 100);
                int ph = 460;
                int px = (ClientSize.Width - pw) / 2;
                int py = (ClientSize.Height - ph) / 2;

                DrawPanel(g, new Rectangle(px, py, pw, ph));

                int textTop = py + 130;

                if (_imgDefeatArt != null)
                {
                    float w = _imgDefeatArt.Width;
                    float h = _imgDefeatArt.Height;
                    float maxW = pw - 120;
                    float maxH = 150;
                    float scale = Math.Min(maxW / w, maxH / h);
                    g.DrawImage(_imgDefeatArt, px + (pw - w * scale) / 2, py + 20, w * scale, h * scale);
                    textTop = py + 180;
                }

                g.DrawString("ТЬМА ПОГЛОТИЛА ТЕБЯ", titleFont, _titleDefeat, px + pw / 2 - 170, textTop - 50);
                g.DrawString(_model.DefeatText, textFont, _textDark,
                    new RectangleF(px + 40, textTop, pw - 80, 130));
                g.DrawString("Нажми R — попробовать снова", textFont, _titleDefeat, px + pw / 2 - 130, py + ph - 55);
            }
        }

        private void DrawVictory(Graphics g)
        {
            using (var titleFont = new Font(this.Font.FontFamily, 18, FontStyle.Bold))
            using (var textFont = new Font(this.Font.FontFamily, 12))
            {
                int pw = Math.Min(760, ClientSize.Width - 100);
                int ph = 480;
                int px = (ClientSize.Width - pw) / 2;
                int py = (ClientSize.Height - ph) / 2;

                DrawPanel(g, new Rectangle(px, py, pw, ph));

                int textTop = py + 130;

                if (_imgVictoryArt != null)
                {
                    float w = _imgVictoryArt.Width;
                    float h = _imgVictoryArt.Height;
                    float maxW = pw - 120;
                    float maxH = 150;
                    float scale = Math.Min(maxW / w, maxH / h);
                    g.DrawImage(_imgVictoryArt, px + (pw - w * scale) / 2, py + 20, w * scale, h * scale);
                    textTop = py + 180;
                }

                g.DrawString("СВЕТ ПОБЕДИЛ", titleFont, _titleVictory, px + pw / 2 - 130, textTop - 50);
                g.DrawString(_model.VictoryText, textFont, _textDark,
                    new RectangleF(px + 40, textTop, pw - 80, 150));
                g.DrawString("Нажми ПРОБЕЛ — вернуться в меню", textFont, _titleVictory, px + pw / 2 - 165, py + ph - 55);
            }
        }
    }
}