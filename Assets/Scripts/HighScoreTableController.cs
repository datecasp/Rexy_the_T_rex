using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HighScoreTableController : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1f;

        Canvas canvas = FindOrCreateCanvas();
        CreateTitle(canvas.transform);

        List<HighScoreEntry> entries = HighScoreStore.Load();

        for (int i = 0; i < 10; i++)
        {
            HighScoreEntry entry = i < entries.Count ? entries[i] : null;
            string row = entry == null
                ? string.Format("{0}. ---    Nivel -    Puntos -", i + 1)
                : string.Format("{0}. {1}    Nivel {2}    Puntos {3}", i + 1, entry.name, entry.level, entry.score);

            CreateRow(canvas.transform, row, i);
        }

        CreateButton(canvas.transform, "MENÚ PRINCIPAL", new Vector2(0.5f, 0.05f), new Vector2(520f, 90f), LoadMainMenu);
    }

    private Canvas FindOrCreateCanvas()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas != null)
            return canvas;

        GameObject canvasObject = new GameObject("RecordsCanvas");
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

    private void CreateTitle(Transform parent)
    {
        CreateText(parent, "MEJORES PARTIDAS", new Vector2(0.5f, 0.90f), new Vector2(1000f, 100f), 48);
    }

    private void CreateRow(Transform parent, string text, int index)
    {
        float y = 0.78f - index * 0.075f;
        CreateText(parent, text, new Vector2(0.5f, y), new Vector2(1500f, 70f), 30);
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

    private void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
