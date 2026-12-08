using UnityEngine;

public static class GameSession
{
    public const string CurrentScoreKey = "Rexy2D.CurrentScore";
    public const string CurrentLivesKey = "Rexy2D.CurrentLives";
    public const string CurrentLevelKey = "Rexy2D.CurrentLevel";
    public const string ResultRegisteredKey = "Rexy2D.ResultRegistered";
    public const string PreserveLivesOnReloadKey = "Rexy2D.PreserveLivesOnReload";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ResetSessionRuntimeState()
    {
        score = PlayerPrefs.GetInt(CurrentScoreKey, 0);
        lives = Mathf.Clamp(PlayerPrefs.GetInt(CurrentLivesKey, 3), 0, 3);
        level = Mathf.Max(1, PlayerPrefs.GetInt(CurrentLevelKey, 1));
    }


    private static int score;
    private static int lives = 3;
    private static int level;

    public static int Score
    {
        get { return score; }
    }

    public static int Lives
    {
        get { return lives; }
    }

    public static int Level
    {
        get { return level; }
    }

    public static void BeginLevelLoad(bool preserveLives)
    {
        PlayerPrefs.SetInt(PreserveLivesOnReloadKey, preserveLives ? 1 : 0);

        if (preserveLives)
        {
            lives = Mathf.Clamp(PlayerPrefs.GetInt(CurrentLivesKey, 3), 1, 3);
        }
        else
        {
            lives = 3;
            PlayerPrefs.SetInt(CurrentLivesKey, lives);
        }

        PlayerPrefs.SetInt(ResultRegisteredKey, 0);
        PlayerPrefs.Save();
    }

    public static void EnsureLivesForLevelStart()
    {
        bool preserveLives = PlayerPrefs.GetInt(PreserveLivesOnReloadKey, 0) != 0;

        if (preserveLives)
        {
            lives = Mathf.Clamp(PlayerPrefs.GetInt(CurrentLivesKey, 3), 1, 3);
            PlayerPrefs.SetInt(PreserveLivesOnReloadKey, 0);
        }
        else
        {
            lives = 3;
            PlayerPrefs.SetInt(CurrentLivesKey, lives);
        }

        PlayerPrefs.Save();
    }

    public static void EnsureValidLives()
    {
        lives = Mathf.Clamp(lives, 0, 3);
        PlayerPrefs.SetInt(CurrentLivesKey, lives);
        PlayerPrefs.Save();
    }

    public static void RecoverLivesAfterUnexpectedReload()
    {
        if (lives == 0)
        {
            lives = 3;
            PlayerPrefs.SetInt(CurrentLivesKey, lives);
            PlayerPrefs.Save();
        }
    }

    public static void StartNewGame(int startingLevel)
    {
        BeginLevelLoad(false);
        score = 0;
        lives = 3;
        level = Mathf.Max(1, startingLevel);
        PlayerPrefs.SetInt(CurrentScoreKey, score);
        PlayerPrefs.SetInt(CurrentLivesKey, lives);
        PlayerPrefs.SetInt(CurrentLevelKey, level);
        PlayerPrefs.SetInt(ResultRegisteredKey, 0);
        PlayerPrefs.Save();
    }

    public static void StartLevel(int levelNumber, bool resetLives)
    {
        level = Mathf.Max(1, levelNumber);

        if (resetLives)
            lives = 3;

        PlayerPrefs.SetInt(ResultRegisteredKey, 0);
        PlayerPrefs.SetInt(CurrentLivesKey, lives);
        PlayerPrefs.SetInt(CurrentLevelKey, level);
        PlayerPrefs.Save();
    }

    public static void SetScore(int value)
    {
        score = Mathf.Max(0, value);
        PlayerPrefs.SetInt(CurrentScoreKey, score);
        PlayerPrefs.Save();
    }

    public static void AddScore(int amount)
    {
        SetScore(score + Mathf.Max(0, amount));
    }

    public static bool LoseLife()
    {
        lives = Mathf.Max(0, lives - 1);
        PlayerPrefs.SetInt(CurrentLivesKey, lives);
        PlayerPrefs.Save();
        return lives > 0;
    }

    public static void ResetLives()
    {
        lives = 3;
        PlayerPrefs.SetInt(CurrentLivesKey, lives);
        PlayerPrefs.Save();
    }

    public static void RestartLevel()
    {
        score = 0;
        lives = Mathf.Max(1, lives);
        PlayerPrefs.SetInt(CurrentScoreKey, score);
        PlayerPrefs.SetInt(CurrentLivesKey, lives);
        PlayerPrefs.SetInt(ResultRegisteredKey, 0);
        PlayerPrefs.Save();
    }

    public static void PrepareLevelRestart()
    {
        score = 0;
        lives = Mathf.Clamp(lives, 1, 3);
        PlayerPrefs.SetInt(CurrentScoreKey, score);
        PlayerPrefs.SetInt(CurrentLivesKey, lives);
        PlayerPrefs.SetInt(PreserveLivesOnReloadKey, 1);
        PlayerPrefs.SetInt(ResultRegisteredKey, 0);
        PlayerPrefs.Save();
    }

    public static void PrepareFinalResult()
    {
        PlayerPrefs.SetInt(ResultRegisteredKey, 0);
        PlayerPrefs.Save();
    }

    public static void RegisterFinalResult()
    {
        if (PlayerPrefs.GetInt(ResultRegisteredKey, 0) != 0)
            return;

        PlayerPrefs.SetInt(ResultRegisteredKey, 1);
        PlayerPrefs.Save();
    }

    public static bool WasResultRegistered()
    {
        return PlayerPrefs.GetInt(ResultRegisteredKey, 0) != 0;
    }
}
