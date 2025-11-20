using UnityEngine;
using UnityEngine.UI;

public class LLMSettingsModBootstrap : MonoBehaviour
{
    [Header("Optional Wiring")]
    public SettingsHandlerButtons settingsButtons;
    public Transform settingsPanelParent;

    [Tooltip("Name of the generated settings container so it can be detected or replaced.")]
    public string panelName = "LLM Settings Panel (Mod)";

    void Start()
    {
        if (settingsButtons == null)
            settingsButtons = FindFirstObjectByType<SettingsHandlerButtons>();

        if (settingsPanelParent == null)
            settingsPanelParent = ResolveSettingsParent();

        BuildPanelIfNeeded();
    }

    Transform ResolveSettingsParent()
    {
        var menu = FindFirstObjectByType<AvatarSettingsMenu>();
        if (menu != null && menu.menuPanel != null)
            return menu.menuPanel.transform;

        var legacy = GameObject.Find("SettingsMenuPanel") ?? GameObject.Find("SettingsMenu");
        if (legacy != null)
            return legacy.transform;

        var canvas = FindFirstObjectByType<Canvas>();
        return canvas != null ? canvas.transform : null;
    }

    void BuildPanelIfNeeded()
    {
        if (settingsPanelParent == null)
        {
            Debug.LogWarning("[LLM Mod] Could not locate settings parent; skipping UI injection.");
            return;
        }

        var existing = settingsPanelParent.Find(panelName);
        if (existing != null)
        {
            WireButtons(existing.GetComponent<LLMSettingsWindow>());
            return;
        }

        var panelGO = new GameObject(panelName, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        var rect = panelGO.GetComponent<RectTransform>();
        rect.SetParent(settingsPanelParent, false);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(520f, 0f);

        var bg = panelGO.GetComponent<Image>();
        bg.color = new Color(0.1f, 0.1f, 0.1f, 0.4f);

        var layout = panelGO.GetComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(16, 16, 16, 16);
        layout.spacing = 12f;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        var fitter = panelGO.GetComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var header = CreateText(panelGO.transform, "LLMHeader", "LLM НАСТРОЙКИ", 24, FontStyle.Bold);
        header.alignment = TextAnchor.MiddleCenter;

        var guide = CreateText(panelGO.transform, "LLMGuide",
            "Вставьте API endpoint и ключ, чтобы пользоваться сторонней LLM.\n" +
            "Оставьте URL пустым и укажите путь к локальной модели, если она уже установлена.\n" +
            "Безопасности и фильтры не применяются.",
            16, FontStyle.Normal);
        guide.alignment = TextAnchor.MiddleLeft;

        var apiField = CreateInput(panelGO.transform, "ApiEndpoint", "API Endpoint (оставьте пустым для локальной)");
        var keyField = CreateInput(panelGO.transform, "ApiKey", "API Key / Token");
        keyField.contentType = InputField.ContentType.Standard;

        var localField = CreateInput(panelGO.transform, "LocalModel", "Путь к локальной модели (.gguf)");

        var window = panelGO.AddComponent<LLMSettingsWindow>();
        window.apiEndpointInput = apiField;
        window.apiKeyInput = keyField;
        window.localModelPathInput = localField;
        window.guideText = guide;

        window.LoadSettings();
        window.ApplySettings();

        WireButtons(window);
    }

    void WireButtons(LLMSettingsWindow window)
    {
        if (window == null) return;
        if (settingsButtons == null)
            settingsButtons = FindFirstObjectByType<SettingsHandlerButtons>();

        if (settingsButtons != null)
            settingsButtons.llmSettingsHandler = window;
    }

    Text CreateText(Transform parent, string name, string content, int size, FontStyle style)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        var rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0, 0.5f);
        rect.anchorMax = new Vector2(1, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        var txt = go.GetComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        txt.fontSize = size;
        txt.fontStyle = style;
        txt.color = Color.white;
        txt.text = content;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;

        var layout = go.AddComponent<LayoutElement>();
        layout.preferredWidth = 0;
        layout.preferredHeight = -1;

        return txt;
    }

    InputField CreateInput(Transform parent, string name, string placeholder)
    {
        var row = new GameObject(name + "Row", typeof(RectTransform), typeof(LayoutElement));
        var rowRect = row.GetComponent<RectTransform>();
        rowRect.SetParent(parent, false);
        rowRect.anchorMin = new Vector2(0, 0.5f);
        rowRect.anchorMax = new Vector2(1, 0.5f);
        rowRect.pivot = new Vector2(0.5f, 0.5f);
        row.GetComponent<LayoutElement>().preferredHeight = 48f;

        var inputGO = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(InputField));
        var inputRect = inputGO.GetComponent<RectTransform>();
        inputRect.SetParent(row.transform, false);
        inputRect.anchorMin = Vector2.zero;
        inputRect.anchorMax = Vector2.one;
        inputRect.offsetMin = Vector2.zero;
        inputRect.offsetMax = Vector2.zero;

        var bg = inputGO.GetComponent<Image>();
        bg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

        var textGO = new GameObject("Text", typeof(RectTransform), typeof(Text));
        var textRect = textGO.GetComponent<RectTransform>();
        textRect.SetParent(inputGO.transform, false);
        textRect.anchorMin = new Vector2(0, 0);
        textRect.anchorMax = new Vector2(1, 1);
        textRect.offsetMin = new Vector2(10, 6);
        textRect.offsetMax = new Vector2(-10, -6);

        var text = textGO.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.color = Color.white;
        text.fontSize = 16;
        text.alignment = TextAnchor.MiddleLeft;

        var placeholderGO = new GameObject("Placeholder", typeof(RectTransform), typeof(Text));
        var placeholderRect = placeholderGO.GetComponent<RectTransform>();
        placeholderRect.SetParent(inputGO.transform, false);
        placeholderRect.anchorMin = new Vector2(0, 0);
        placeholderRect.anchorMax = new Vector2(1, 1);
        placeholderRect.offsetMin = new Vector2(10, 6);
        placeholderRect.offsetMax = new Vector2(-10, -6);

        var placeholderText = placeholderGO.GetComponent<Text>();
        placeholderText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        placeholderText.color = new Color(1, 1, 1, 0.4f);
        placeholderText.fontSize = 16;
        placeholderText.alignment = TextAnchor.MiddleLeft;
        placeholderText.text = placeholder;

        var input = inputGO.GetComponent<InputField>();
        input.textComponent = text;
        input.placeholder = placeholderText;
        input.lineType = InputField.LineType.SingleLine;

        return input;
    }
}
