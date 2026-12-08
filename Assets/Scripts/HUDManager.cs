using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text livesText;

    [Header("Iconos de vidas")]
    [SerializeField] private Image[] lifeIcons;
    [SerializeField] private Sprite dinosaurSprite;

    [Header("Marcador con imágenes")]
    [SerializeField] private ScoreDigitDisplay scoreDigitDisplay;

    [Header("Pantalla de pausa")]
    [SerializeField] private Sprite pauseSprite;

    [Header("Rectángulos normalizados: x/y inferiores y ancho/alto; rango 0 a 1")]
    [SerializeField] private Rect continueButtonRect = new Rect(0.27f, 0.56f, 0.46f, 0.10f);
    [SerializeField] private Rect restartButtonRect = new Rect(0.27f, 0.43f, 0.46f, 0.10f);
    [SerializeField] private Rect mainMenuButtonRect = new Rect(0.27f, 0.30f, 0.46f, 0.10f);
    [SerializeField] private Rect quitButtonRect = new Rect(0.27f, 0.17f, 0.46f, 0.10f);

    [SerializeField] private string gameOverSceneName = "GameOver";

    public int CurrentScore
    {
        get { return GameSession.Score; }
    }

    public int CurrentLives
    {
        get { return GameSession.Lives; }
    }

    public int CurrentLevel
    {
        get { return GameSession.Level; }
    }

    public static int MaximumScore
    {
        get { return HighScoreStore.MaximumScore(); }
    }

    public static bool IsHighScore(int score)
    {
        return HighScoreStore.EntersTopTen(score);
    }

    public static bool RegisterHighScore(string name, int level, int score)
    {
        if (GameSession.WasResultRegistered())
            return false;

        if (!HighScoreStore.AddEntry(name, level, score))
            return false;

        GameSession.RegisterFinalResult();
        return true;
    }

    public static bool WasFinalResultRegistered()
    {
        return GameSession.WasResultRegistered();
    }

    public static void MarkFinalResultRegistered()
    {
        GameSession.RegisterFinalResult();
    }

    public static System.Collections.Generic.List<HighScoreEntry> LoadHighScores()
    {
        return HighScoreStore.Load();
    }

    public void ResetLives()
    {
        GameSession.ResetLives();
        UpdateHUD();
    }

    public void AddScore(int amount)
    {
        GameSession.AddScore(amount);
        UpdateHUD();
    }

    public bool LoseLife()
    {
        bool canRespawn = GameSession.LoseLife();
        UpdateHUD();

        if (!canRespawn)
        {
            Time.timeScale = 1f;
            GameSession.PrepareFinalResult();
            StartCoroutine(LoadGameOverWithFade());
            Debug.Log("GameOver: vidas agotadas.");
            return false;
        }

        Debug.Log("Vida perdida. Vidas restantes: " + GameSession.Lives);
        return true;
    }

    public bool CanRespawn
    {
        get { return GameSession.Lives > 0; }
    }

    /* Legacy-compatible blocks are handled by GameSession. */

    private void OnValidate()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
            return;

        GamePauseMenu pauseMenu = FindFirstObjectByType<GamePauseMenu>();
        if (pauseMenu != null)
        {
            pauseMenu.SetPauseLayout(
                pauseSprite,
                continueButtonRect,
                restartButtonRect,
                mainMenuButtonRect,
                quitButtonRect);
        }
#endif
    }

    private void Awake()
    {
        GamePauseMenu pauseMenu = FindFirstObjectByType<GamePauseMenu>();
        if (pauseMenu == null)
            pauseMenu = gameObject.AddComponent<GamePauseMenu>();

        pauseMenu.SetPauseLayout(
            pauseSprite,
            continueButtonRect,
            restartButtonRect,
            mainMenuButtonRect,
            quitButtonRect);

        FindLifeIcons();
        FindScoreText();
        FindScoreDigitDisplay();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        GameSession.EnsureLivesForLevelStart();
        UpdateHUD();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private void FindScoreDigitDisplay()
    {
        if (scoreDigitDisplay != null) return;

        if (scoreText != null)
        {
            scoreDigitDisplay = scoreText.GetComponent<ScoreDigitDisplay>();
            if (scoreDigitDisplay == null)
                scoreDigitDisplay = scoreText.gameObject.AddComponent<ScoreDigitDisplay>();
        }
    }

    private void FindScoreText()
    {
        if (scoreText != null) return;

        TMP_Text[] texts = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < texts.Length; i++)
        {
            if (texts[i].gameObject.name.Contains("Puntos")
                || texts[i].gameObject.name.Contains("PUNTOS"))
            {
                scoreText = texts[i];
                return;
            }
        }
    }

    private System.Collections.IEnumerator LoadGameOverWithFade()
    {
        GameObject fadeObject = new GameObject("GameOverFade");
        fadeObject.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        Canvas canvas = fadeObject.GetComponent<Canvas>();
        canvas.sortingOrder = 10000;

        CanvasScaler scaler = fadeObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        fadeObject.AddComponent<GraphicRaycaster>();

        Image fadeImage = fadeObject.AddComponent<Image>();
        fadeImage.raycastTarget = true;
        fadeImage.color = new Color(0f, 0f, 0f, 0f);

        RectTransform rect = fadeObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        float elapsed = 0f;
        float duration = 1.2f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = Mathf.Clamp01(elapsed / duration);
            fadeImage.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.25f);
        SceneManager.LoadScene(gameOverSceneName);
    }

    public bool HasLivesRemaining()
    {
        return GameSession.Lives > 0;
    }

    private void FindLifeIcons()
    {
        if (lifeIcons != null && lifeIcons.Length > 0) return;

        System.Collections.Generic.List<Image> foundIcons =
            new System.Collections.Generic.List<Image>();

        Image[] images = FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < images.Length; i++)
        {
            if (images[i].gameObject.name.StartsWith("dinosaur_")
                || images[i].gameObject.name.Contains("dinosaur"))
                foundIcons.Add(images[i]);
        }

        foundIcons.Sort((a, b) => a.gameObject.name.CompareTo(b.gameObject.name));

        if (foundIcons.Count > 0)
        {
            if (foundIcons.Count > 3)
                foundIcons = foundIcons.GetRange(0, 3);

            lifeIcons = foundIcons.ToArray();
            return;
        }

        Sprite iconSprite = dinosaurSprite;
        if (iconSprite == null)
        {
            SpriteRenderer[] worldIcons = FindObjectsByType<SpriteRenderer>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            for (int i = 0; i < worldIcons.Length; i++)
            {
                if (worldIcons[i].sprite == null) continue;

                if (worldIcons[i].gameObject.name.Contains("dinosaur"))
                {
                    iconSprite = worldIcons[i].sprite;
                    worldIcons[i].gameObject.SetActive(false);
                }
            }
        }

        if (iconSprite == null) return;

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        for (int i = 0; i < 3; i++)
        {
            GameObject iconObject = new GameObject("dinosaur_" + i);
            iconObject.layer = LayerMask.NameToLayer("UI");

            RectTransform rect = iconObject.AddComponent<RectTransform>();
            rect.SetParent(canvas.transform, false);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(-300f + i * 75f, 220f);
            rect.sizeDelta = new Vector2(48f, 48f);

            Image icon = iconObject.AddComponent<Image>();
            icon.sprite = iconSprite;
            icon.preserveAspect = true;
            foundIcons.Add(icon);
        }

        lifeIcons = foundIcons.ToArray();

        SpriteRenderer[] remainingIcons = FindObjectsByType<SpriteRenderer>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None);
        for (int i = 0; i < remainingIcons.Length; i++)
        {
            if (remainingIcons[i].gameObject.name.Contains("dinosaur"))
                remainingIcons[i].gameObject.SetActive(false);
        }
    }

    public void UpdateHUD()
    {
        FindLifeIcons();
        FindScoreText();

        if (scoreText != null)
        {
            scoreText.text = string.Empty;
            scoreText.enabled = false;
        }

        FindScoreDigitDisplay();
        if (scoreDigitDisplay != null)
            scoreDigitDisplay.SetScore(GameSession.Score);

        int lives = GameSession.Lives;

        if (livesText != null)
            livesText.text = "Vidas: " + lives;

        if (lifeIcons != null)
        {
            for (int i = 0; i < lifeIcons.Length; i++)
            {
                if (lifeIcons[i] != null)
                    lifeIcons[i].enabled = i < lives;
            }
        }

    }

    public void QuitApplication()
    {
        GamePauseMenu pauseMenu = FindFirstObjectByType<GamePauseMenu>();
        if (pauseMenu != null)
            pauseMenu.CloseApplication();
    }

    public void RestartLevel()
    {
        GamePauseMenu pauseMenu = FindFirstObjectByType<GamePauseMenu>();
        if (pauseMenu != null)
            pauseMenu.RestartLevel();
    }

    public void LoadMainMenu()
    {
        GamePauseMenu pauseMenu = FindFirstObjectByType<GamePauseMenu>();
        if (pauseMenu != null)
            pauseMenu.LoadMainMenu();
    }

    public void ResumeGame()
    {
        GamePauseMenu pauseMenu = FindFirstObjectByType<GamePauseMenu>();
        if (pauseMenu != null)
            pauseMenu.Resume();
    }

    public void PauseGame()
    {
        GamePauseMenu pauseMenu = FindFirstObjectByType<GamePauseMenu>();
        if (pauseMenu != null)
            pauseMenu.Pause();
    }

    public void TogglePause()
    {
        GamePauseMenu pauseMenu = FindFirstObjectByType<GamePauseMenu>();
        if (pauseMenu != null)
            pauseMenu.TogglePause();
    }
}
