using UnityEngine;

public enum GameDifficulty
{
    Normal = 0,
    Advanced = 1,
    Hard = 2
}

public static class DifficultyConfig
{
    private const string DifficultyKey = "GameDifficulty";

    public static GameDifficulty GetDifficulty()
    {
        int value = PlayerPrefs.GetInt(DifficultyKey, (int)GameDifficulty.Normal);
        if (!System.Enum.IsDefined(typeof(GameDifficulty), value))
        {
            value = (int)GameDifficulty.Normal;
        }

        return (GameDifficulty)value;
    }

    public static void SetDifficulty(GameDifficulty difficulty)
    {
        PlayerPrefs.SetInt(DifficultyKey, (int)difficulty);
        PlayerPrefs.Save();
    }

    public static float GetTreeMoveSpeedMultiplier()
    {
        switch (GetDifficulty())
        {
            case GameDifficulty.Advanced:
                // 进阶 = 原困难参数
                return 1.75f;
            case GameDifficulty.Hard:
                // 困难比进阶再快一倍
                return 3.5f;
            default:
                return 1f;
        }
    }

    public static float GetAppleDropRateMultiplier()
    {
        switch (GetDifficulty())
        {
            case GameDifficulty.Advanced:
                // 进阶 = 原困难参数
                return 1.9f;
            case GameDifficulty.Hard:
                return 1.9f;
            default:
                return 1f;
        }
    }

    public static int GetAppleSpawnCountPerDrop()
    {
        switch (GetDifficulty())
        {
            case GameDifficulty.Hard:
                return Random.Range(2, 6); // 2-5
            default:
                return 1;
        }
    }
}
