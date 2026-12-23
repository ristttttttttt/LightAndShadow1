namespace LightAndShadow.Model
{
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }

    public enum CellType
    {
        Wall,
        Floor,
        Exit
    }

    public enum MirrorOrientation
    {
        Slash,
        Backslash
    }

    public enum GameState
    {
        Menu,
        Prologue,
        Playing,
        Cutscene,
        DifficultySelect,
        Victory,
        Defeat
    }

    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }
}