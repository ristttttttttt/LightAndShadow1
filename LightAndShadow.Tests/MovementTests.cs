using System;
using LightAndShadow.Model;
using Xunit;

namespace LightAndShadow.Tests
{
    public class MovementTests
    {
        // Хелпер: переводит игру в Playing и загружает тестовую карту
        private static GameModel CreateModel(string[] map)
        {
            var model = new GameModel();
            model.StartGame();
            model.LoadLevel(map);
            return model;
        }

        // Хелпер: доигрывает до экрана выбора сложности (после 2-го эпизода)
        private static GameModel ReachDifficultySelect()
        {
            var model = new GameModel();
            model.StartGame();

            // Эпизод 1 -> Cutscene (выход на (19, 13))
            model.CurrentPlayer.X = 18;
            model.CurrentPlayer.Y = 13;
            model.MovePlayer(Direction.Right);
            model.AdvanceCutscene(); // Эпизод 2

            // Эпизод 2 -> Cutscene (выход на (23, 13))
            model.CurrentPlayer.X = 22;
            model.CurrentPlayer.Y = 13;
            model.MovePlayer(Direction.Right);
            model.AdvanceCutscene(); // DifficultySelect

            return model;
        }

        // ==================== КАРТА И ГРАНИЦЫ ====================

        [Fact]
        public void Level_Boundaries_AreNotWalkable()
        {
            var model = CreateModel(new[]
            {
                "#####",
                "#@..#",
                "#####"
            });

            Assert.False(model.CurrentLevel.IsWalkable(-1, 1));
            Assert.False(model.CurrentLevel.IsWalkable(1, -1));
            Assert.False(model.CurrentLevel.IsWalkable(999, 1));
            Assert.False(model.CurrentLevel.IsWalkable(1, 999));
        }

        [Fact]
        public void Player_CannotMoveIntoWall()
        {
            var model = CreateModel(new[]
            {
                "###",
                "#@#",
                "###"
            });

            model.MovePlayer(Direction.Up);

            Assert.Equal(1, model.CurrentPlayer.X);
            Assert.Equal(1, model.CurrentPlayer.Y);
        }

        // ==================== ФОНАРЬ, СВЕТ И ПОВОРОТ ====================

        [Fact]
        public void Move_ChangesSpriteFacing_ButNotFlashlightDirection()
        {
            var model = CreateModel(new[]
            {
                "#####",
                "#@..#",
                "#####"
            });
            model.CurrentPlayer.Facing = Direction.Up;
            model.CurrentPlayer.FlashlightDirection = Direction.Up;

            model.MovePlayer(Direction.Right);

            Assert.Equal(Direction.Right, model.CurrentPlayer.Facing);
            Assert.Equal(Direction.Up, model.CurrentPlayer.FlashlightDirection);
        }

        [Fact]
        public void RotateFlashlight_ChangesLightDirection_WithoutChangingSpriteFacing()
        {
            var model = CreateModel(new[]
            {
                "#####",
                "#@..#",
                "#####"
            });
            model.CurrentPlayer.Facing = Direction.Up;
            model.CurrentPlayer.FlashlightDirection = Direction.Up;

            model.RotateFlashlight(true); // Up -> Right
            Assert.Equal(Direction.Right, model.CurrentPlayer.FlashlightDirection);
            Assert.Equal(Direction.Up, model.CurrentPlayer.Facing);
            Assert.Equal(1, model.CurrentPlayer.X);
            Assert.Equal(1, model.CurrentPlayer.Y);

            model.RotateFlashlight(false); // Right -> Up
            Assert.Equal(Direction.Up, model.CurrentPlayer.FlashlightDirection);
        }

        [Fact]
        public void RotateFlashlight_TowardEnemy_LightsIt()
        {
            var model = CreateModel(new[]
            {
                "#####",
                "#@.E#",
                "#####"
            });
            model.CurrentPlayer.FlashlightDirection = Direction.Up;

            model.RotateFlashlight(true); // луч вправо, на врага
            Assert.Equal(Direction.Right, model.CurrentPlayer.FlashlightDirection);

            var lit = model.GetLightCells();
            bool enemyLit = false;
            foreach (var c in lit)
                if (c.X == model.Enemies[0].X && c.Y == model.Enemies[0].Y) enemyLit = true;

            Assert.True(enemyLit);
        }

        [Fact]
        public void Flashlight_ToggleOff_HidesLight_AndStopsBatteryDrain()
        {
            var model = CreateModel(new[]
            {
                "#####",
                "#@..#",
                "#####"
            });

            model.RotateFlashlight(true); // луч вправо
            Assert.NotEmpty(model.GetLightCells());

            model.ToggleFlashlight(); // выключаем
            Assert.Empty(model.GetLightCells());

            model.MovePlayer(Direction.Right);
            Assert.Equal(100, model.BatteryCharge); // не тратится при выключенном
        }

        [Fact]
        public void Move_WithFlashlightOn_SpendsBattery()
        {
            var model = CreateModel(new[]
            {
                "#####",
                "#@..#",
                "#####"
            });

            model.MovePlayer(Direction.Right);
            Assert.Equal(99, model.BatteryCharge);
        }

        // ==================== БАТАРЕЙКА ====================

        [Fact]
        public void Battery_Pickup_RestoresCharge()
        {
            var model = CreateModel(new[]
            {
                "######",
                "#@..B#",
                "######"
            });

            model.MovePlayer(Direction.Right); // 99
            model.Step(); model.Step();

            model.MovePlayer(Direction.Right); // 98
            model.Step(); model.Step();

            model.MovePlayer(Direction.Right); // подбор батарейки и шаг

            Assert.Empty(model.Batteries);
            Assert.Equal(99, model.BatteryCharge); // 98 + 30 -> 100, минус 1 = 99
        }

        // ==================== ВРАГИ ====================

        [Fact]
        public void Enemy_MovesTwoSteps_PerPlayerStep()
        {
            var model = CreateModel(new[]
            {
                "#######",
                "#@....#",
                "#.....#",
                "#..E..#",
                "#######"
            });

            model.ToggleFlashlight(); // чтобы враг не замёрз

            model.MovePlayer(Direction.Right);
            Assert.Equal(2, model.PendingEnemySteps);

            int sx = model.Enemies[0].X;
            int sy = model.Enemies[0].Y;

            model.Step();
            Assert.Equal(1, model.PendingEnemySteps);
            Assert.Equal(1, Math.Abs(model.Enemies[0].X - sx) + Math.Abs(model.Enemies[0].Y - sy));

            model.Step();
            Assert.Equal(0, model.PendingEnemySteps);
            Assert.Equal(2, Math.Abs(model.Enemies[0].X - sx) + Math.Abs(model.Enemies[0].Y - sy));

            // Лишний тик таймера — враг стоит
            model.Step();
            Assert.Equal(2, Math.Abs(model.Enemies[0].X - sx) + Math.Abs(model.Enemies[0].Y - sy));
        }

        [Fact]
        public void Enemy_Freezes_WhenInLight()
        {
            var model = CreateModel(new[]
            {
                "#######",
                "#@...E#",
                "#######"
            });

            model.RotateFlashlight(true); // луч Up -> Right
            model.MovePlayer(Direction.Right);
            model.Step();

            Assert.True(model.Enemies[0].IsFrozen);
            Assert.Equal(5, model.Enemies[0].X);
            Assert.Equal(1, model.Enemies[0].Y);
        }

        [Fact]
        public void Enemy_TouchingPlayer_CausesDefeat()
        {
            var model = CreateModel(new[]
            {
                "######",
                "#@...#",
                "#....#",
                "#.E..#",
                "######"
            });

            model.ToggleFlashlight(); // выключаем свет
            model.MovePlayer(Direction.Right);
            model.Step(); // враг на (2,2)
            model.Step(); // враг на (2,1) — касание

            Assert.Equal(GameState.Defeat, model.State);
        }

        // ==================== ЗЕРКАЛА И ОТРАЖЕНИЕ ====================

        [Fact]
        public void Mirror_Push_MovesMirror()
        {
            var model = CreateModel(new[]
            {
                "######",
                "#@/..#",
                "######"
            });

            model.MovePlayer(Direction.Right);

            Assert.Equal(2, model.CurrentPlayer.X);
            Assert.Equal(3, model.Mirrors[0].X);
        }

        [Fact]
        public void Mirror_Push_BlockedByWall()
        {
            var model = CreateModel(new[]
            {
                "#####",
                "#@/##",
                "#####"
            });

            model.MovePlayer(Direction.Right);

            Assert.Equal(1, model.CurrentPlayer.X);
            Assert.Equal(2, model.Mirrors[0].X);
        }

        [Fact]
        public void Light_ReflectsOffMirror_AndFreezesEnemy()
        {
            var model = CreateModel(new[]
            {
                "#######",
                "#..E..#",
                "#@./..#",
                "#.....#",
                "#######"
            });

            model.RotateFlashlight(true); // луч Up -> Right
            model.MovePlayer(Direction.Right);
            model.Step();

            Assert.True(model.Enemies[0].IsFrozen);
            Assert.Equal(3, model.Enemies[0].X);
            Assert.Equal(1, model.Enemies[0].Y);
        }

        // ==================== ЭПИЗОДЫ И ПЕРЕХОДЫ ====================

        [Fact]
        public void Episode1_ReachingExit_ShowsCutscene()
        {
            var model = new GameModel();
            model.StartGame();

            model.CurrentPlayer.X = 18;
            model.CurrentPlayer.Y = 13;
            model.MovePlayer(Direction.Right); // шаг на выход (19, 13)

            Assert.Equal(GameState.Cutscene, model.State);
            Assert.Contains("Подвал пройден", model.CutsceneText);
        }

        [Fact]
        public void Cutscene_Advance_LoadsEpisode2()
        {
            var model = new GameModel();
            model.StartGame();

            model.CurrentPlayer.X = 18;
            model.CurrentPlayer.Y = 13;
            model.MovePlayer(Direction.Right); // Cutscene

            model.AdvanceCutscene();

            Assert.Equal(GameState.Playing, model.State);
            Assert.Equal(1, model.CurrentEpisodeIndex);
        }

        [Fact]
        public void AfterEpisode2_GameAsksForDifficulty()
        {
            var model = ReachDifficultySelect();

            Assert.Equal(GameState.DifficultySelect, model.State);
        }

        [Fact]
        public void ChooseDifficulty_LoadsDifferentFinalMaps()
        {
            var easy = ReachDifficultySelect();
            easy.ChooseDifficulty(Difficulty.Easy);

            var medium = ReachDifficultySelect();
            medium.ChooseDifficulty(Difficulty.Medium);

            var hard = ReachDifficultySelect();
            hard.ChooseDifficulty(Difficulty.Hard);

            Assert.True(easy.Enemies.Count < medium.Enemies.Count);
            Assert.True(medium.Enemies.Count < hard.Enemies.Count);
            Assert.Equal(GameState.Playing, easy.State);
            Assert.Equal(2, easy.CurrentEpisodeIndex);
        }

        [Fact]
        public void FullGame_ReachesVictory_ThroughDifficultySelect()
        {
            var model = new GameModel();
            model.StartGame();

            // Эпизод 1 -> Cutscene
            model.CurrentPlayer.X = 18;
            model.CurrentPlayer.Y = 13;
            model.MovePlayer(Direction.Right);
            model.AdvanceCutscene(); // Эпизод 2

            // Эпизод 2 -> Cutscene -> DifficultySelect
            model.CurrentPlayer.X = 22;
            model.CurrentPlayer.Y = 13;
            model.MovePlayer(Direction.Right);
            model.AdvanceCutscene(); // DifficultySelect
            Assert.Equal(GameState.DifficultySelect, model.State);

            model.ChooseDifficulty(Difficulty.Easy);
            Assert.Equal(GameState.Playing, model.State);
            Assert.Equal(2, model.CurrentEpisodeIndex);

            // Финал (Easy): выход в (23, 13)
            model.CurrentPlayer.X = 22;
            model.CurrentPlayer.Y = 13;
            model.MovePlayer(Direction.Right);

            Assert.Equal(GameState.Victory, model.State);
        }

        [Fact]
        public void RestartEpisode_ResetsState_AfterDefeat()
        {
            var model = CreateModel(new[]
            {
                "######",
                "#@E..#",
                "######"
            });

            model.ToggleFlashlight();
            model.MovePlayer(Direction.Right); // шаг на врага -> Defeat
            Assert.Equal(GameState.Defeat, model.State);

            model.RestartEpisode();

            Assert.Equal(GameState.Playing, model.State);
            Assert.Equal(100, model.BatteryCharge);
            Assert.True(model.IsFlashlightOn);
        }
    }
}