using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HighScoreScreenController : MonoBehaviour
{
    public enum ScreenMode
    {
        LevelClear,
        GameOver,
        GameComplete
    }

    [SerializeField] private ScreenMode mode;

    private InputField nameInput;
    private Button saveButton;

    private void Start()
    {
        Time.timeScale = 1f;

        if (mode == ScreenMode.LevelClear
            && SceneManager.GetActiveScene().name == "GameOver")
            mode = ScreenMode.GameOver;

        if (mode == ScreenMode.LevelClear
            && SceneManager.GetActiveScene().name == "GameComplete")
            mode = ScreenMode.GameComplete;

        GameSession.PrepareFinalResult();

        Canvas canvas = FindOrCreateCanvas();
        Transform parent = canvas.transform;

        if (mode == ScreenMode.LevelClear)
        {
            CreateText(parent, "PUNTOS", new Vector2(0.5f, 0.58f), new Vector2(600f, 90f), 42);
            CreateText(parent, GameSession.Score.ToString(), new Vector2(0.5f, 0.48f), new Vector2(600f, 110f), 58);
            CreateButton(parent, "SIGUIENTE NIVEL", new Vector2(0.5f, 0.23f), new Vector2(520f, 100f), LoadNextLevel);
            return;
        }

        int finalScore = GameSession.Score;
        CreateText(parent, "PUNTOS DE PARTIDA", new Vector2(0.5f, 0.66f), new Vector2(800f, 70f), 34);
        CreateText(parent, finalScore.ToString(), new Vector2(0.5f, 0.58f), new Vector2(800f, 90f), 52);
        CreateText(parent, "PUNTUACIÓN MÁXIMA", new Vector2(0.5f, 0.47f), new Vector2(800f, 70f), 34);
        CreateText(parent, Mathf.Max(finalScore, HUDManager.MaximumScore).ToString(), new Vector2(0.5f, 0.39f), new Vector2(800f, 90f), 52);

        bool alreadyRegistered = HUDManager.WasFinalResultRegistered();
        bool emptyTable = HighScoreStore.Load().Count == 0;
        bool canEnterRecords = !alreadyRegistered
            && finalScore > 0
            && (emptyTable || HUDManager.IsHighScore(finalScore));

        Debug.Log(string.Format(
            "HighScoreScreen: score={0}, level={1}, entersTop10={2}, alreadyRegistered={3}, json={4}",
            finalScore,
            GameSession.Level,
            canEnterRecords,
            alreadyRegistered,
            HighScoreStore.FilePath));

        if (!canEnterRecords)
            HUDManager.MarkFinalResultRegistered();

        // If the list is empty, a positive score always qualifies.

        if (canEnterRecords)
            Debug.Log("Se debe mostrar el formulario de nombre para el nuevo récord.");

        if (!canEnterRecords)
            Debug.Log("No se puede registrar: puntuación cero, fuera del Top 10 o partida ya registrada.");

        if (canEnterRecords)
        {
            CreateText(parent, "¡NUEVO RÉCORD! NOMBRE:", new Vector2(0.5f, 0.27f), new Vector2(800f, 60f), 30);

            nameInput = CreateInput(parent, new Vector2(0.5f, 0.20f), new Vector2(520f, 80f));
            saveButton = CreateButton(parent, "GUARDAR RÉCORD", new Vector2(0.5f, 0.105f), new Vector2(520f, 90f), SaveRecord);

            if (mode == ScreenMode.GameOver)
                CreateButton(parent, "REINTENTAR PARTIDA", new Vector2(0.5f, 0.025f), new Vector2(520f, 70f), RetryGame);

            if (mode == ScreenMode.GameComplete)
                CreateButton(parent, "MENÚ PRINCIPAL", new Vector2(0.5f, 0.025f), new Vector2(520f, 70f), LoadMainMenu);
        }
        else
        {
            if (mode == ScreenMode.GameOver)
                CreateButton(parent, "REINTENTAR PARTIDA", new Vector2(0.5f, 0.24f), new Vector2(520f, 90f), RetryGame);

            CreateButton(parent, "VER RÉCORDS", new Vector2(0.5f, 0.16f), new Vector2(520f, 90f), LoadRecords);
            CreateButton(parent, "MENÚ PRINCIPAL", new Vector2(0.5f, 0.08f), new Vector2(520f, 90f), LoadMainMenu);
        }
    }

    private Canvas FindOrCreateCanvas()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas != null)
            return canvas;

        GameObject canvasObject = new GameObject("ResultCanvas");
        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private Text CreateText(Transform parent, string text, Vector2 center, Vector2 size, int fontSize)
    {
        GameObject textObject = new GameObject("Text");
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchorMin = center;
        rect.anchorMax = center;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;

        Text label = textObject.AddComponent<Text>();
        label.text = text;
        label.font = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
        label.fontSize = fontSize;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;

        Shadow shadow = textObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
        shadow.effectDistance = new Vector2(3f, -3f);
        return label;
    }

    private InputField CreateInput(Transform parent, Vector2 center, Vector2 size)
    {
        GameObject inputObject = new GameObject("NameInput");
        inputObject.transform.SetParent(parent, false);

        RectTransform rect = inputObject.AddComponent<RectTransform>();
        rect.anchorMin = center;
        rect.anchorMax = center;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;

        Image image = inputObject.AddComponent<Image>();
        image.color = new Color(0.08f, 0.10f, 0.16f, 0.95f);

        InputField input = inputObject.AddComponent<InputField>();
        input.characterLimit = 18;

        GameObject textObject = new GameObject("Text");
        textObject.transform.SetParent(inputObject.transform, false);
        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12f, 6f);
        textRect.offsetMax = new Vector2(-12f, -6f);

        Text text = textObject.AddComponent<Text>();
        text.font = Font.CreateDynamicFontFromOSFont("Arial", 30);
        text.fontSize = 30;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.supportRichText = false;
        input.textComponent = text;

        GameObject placeholderObject = new GameObject("Placeholder");
        placeholderObject.transform.SetParent(inputObject.transform, false);
        RectTransform placeholderRect = placeholderObject.AddComponent<RectTransform>();
        placeholderRect.anchorMin = Vector2.zero;
        placeholderRect.anchorMax = Vector2.one;
        placeholderRect.offsetMin = new Vector2(12f, 6f);
        placeholderRect.offsetMax = new Vector2(-12f, -6f);

        Text placeholder = placeholderObject.AddComponent<Text>();
        placeholder.text = "INTRODUCE TU NOMBRE";
        placeholder.font = text.font;
        placeholder.fontSize = 24;
        placeholder.alignment = TextAnchor.MiddleCenter;
        placeholder.color = new Color(0.75f, 0.75f, 0.75f, 0.8f);
        input.placeholder = placeholder;

        return input;
    }

    private Button CreateButton(Transform parent, string text, Vector2 center, Vector2 size, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = new GameObject(text);
        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.AddComponent<RectTransform>();
        rect.anchorMin = center;
        rect.anchorMax = center;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.16f, 0.36f, 0.58f, 0.95f);

        Button button = buttonObject.AddComponent<Button>();
        button.onClick.AddListener(action);

        GameObject labelObject = new GameObject("Text");
        labelObject.transform.SetParent(buttonObject.transform, false);
        RectTransform labelRect = labelObject.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        Text label = labelObject.AddComponent<Text>();
        label.text = text;
        label.font = Font.CreateDynamicFontFromOSFont("Arial", 28);
        label.fontSize = 28;
        label.fontStyle = FontStyle.Bold;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;

        return button;
    }

    private void SaveRecord()
    {
        string name = nameInput != null ? nameInput.text : "ANÓNIMO";

        if (HUDManager.RegisterHighScore(name, GameSession.Level, GameSession.Score))
        {
            nameInput.gameObject.SetActive(false);
            saveButton.gameObject.SetActive(false);

            if (mode == ScreenMode.GameOver)
                CreateButton(saveButton.transform.parent, "REINTENTAR PARTIDA", new Vector2(0.5f, 0.24f), new Vector2(520f, 90f), RetryGame);

            CreateButton(saveButton.transform.parent, "VER RÉCORDS", new Vector2(0.5f, 0.16f), new Vector2(520f, 90f), LoadRecords);
            CreateButton(saveButton.transform.parent, "MENÚ PRINCIPAL", new Vector2(0.5f, 0.08f), new Vector2(520f, 90f), LoadMainMenu);
        }
    }

    private void LoadNextLevel()
    {
        SceneManager.LoadScene(ScreenMenuController.GetNextLevelSceneName());
    }

    private void RetryGame()
    {
        GameSession.StartNewGame(1);
        SceneManager.LoadScene("Level1_Bootstrap");
    }

    private void LoadRecords()
    {
        SceneManager.LoadScene("Records");
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
