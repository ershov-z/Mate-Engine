using System;
using UnityEngine;
using UnityEngine.UI;

public class LLMSettingsWindow : MonoBehaviour
{
    [Header("UI References")]
    public InputField apiEndpointInput;
    public InputField apiKeyInput;
    public InputField localModelPathInput;
    public Text guideText;

    [Header("LLM References")]
    public LLMUnity.LLM llm;
    public LLMUnity.LLMCharacter llmCharacter;

    void Start()
    {
        LoadSettings();
        ApplySettings();
    }

    public void LoadSettings()
    {
        var data = SaveLoadHandler.Instance.data;

        if (data == null)
            return;

        if (guideText != null)
        {
            guideText.text = "Удалённый доступ: вставьте URL и ключ API от стороннего сервиса. " +
                             "Локальный запуск: оставьте URL пустым и укажите путь к установленной модели .gguf." +
                             "\nФильтры и цензура не применяются.";
        }

        if (apiEndpointInput != null)
            apiEndpointInput.text = data.llmApiEndpoint ?? string.Empty;

        if (apiKeyInput != null)
            apiKeyInput.text = data.llmApiKey ?? string.Empty;

        if (localModelPathInput != null)
            localModelPathInput.text = data.llmLocalModelPath ?? (llm != null ? llm.model : string.Empty);
    }

    public void ApplySettings()
    {
        var data = SaveLoadHandler.Instance.data;
        if (data == null)
            return;

        string endpoint = apiEndpointInput != null ? apiEndpointInput.text.Trim() : data.llmApiEndpoint;
        string apiKey = apiKeyInput != null ? apiKeyInput.text.Trim() : data.llmApiKey;
        string localPath = localModelPathInput != null ? localModelPathInput.text.Trim() : data.llmLocalModelPath;

        data.llmApiEndpoint = endpoint;
        data.llmApiKey = apiKey;
        data.llmLocalModelPath = string.IsNullOrEmpty(localPath) && llm != null ? llm.model : localPath;

        ExtractEndpoint(endpoint, out string host, out int port);
        data.llmApiHost = host;
        data.llmApiPort = port;
        data.llmUseRemote = !string.IsNullOrWhiteSpace(endpoint);

        ApplyRuntime(data);
        SaveLoadHandler.Instance.SaveToDisk();
    }

    public void ResetToDefaults()
    {
        var data = SaveLoadHandler.Instance.data;
        if (data == null)
            return;

        string defaultModel = llm != null ? llm.model : "llama-3.2-3b-instruct-q4_k_m.gguf";

        data.llmApiEndpoint = string.Empty;
        data.llmApiKey = string.Empty;
        data.llmApiHost = "http://localhost";
        data.llmApiPort = 13333;
        data.llmUseRemote = false;
        data.llmLocalModelPath = defaultModel;

        LoadSettings();
        ApplyRuntime(data);
        SaveLoadHandler.Instance.SaveToDisk();
    }

    void ApplyRuntime(SaveLoadHandler.SettingsData data)
    {
        if (llm == null)
            llm = FindFirstObjectByType<LLMUnity.LLM>();

        if (llmCharacter == null)
            llmCharacter = FindFirstObjectByType<LLMUnity.LLMCharacter>();

        if (data.llmUseRemote)
        {
            if (llmCharacter != null)
            {
                llmCharacter.remote = true;
                llmCharacter.host = data.llmApiHost;
                llmCharacter.port = data.llmApiPort;
                llmCharacter.APIKey = data.llmApiKey;
            }
        }
        else
        {
            if (llmCharacter != null)
            {
                llmCharacter.remote = false;
                if (llm != null)
                    llmCharacter.llm = llm;
            }

            if (llm != null && !string.IsNullOrWhiteSpace(data.llmLocalModelPath))
                llm.model = data.llmLocalModelPath;
        }
    }

    static void ExtractEndpoint(string endpoint, out string host, out int port)
    {
        host = "http://localhost";
        port = 13333;
        if (string.IsNullOrWhiteSpace(endpoint))
            return;

        if (Uri.TryCreate(endpoint, UriKind.Absolute, out var uri))
        {
            host = uri.GetLeftPart(UriPartial.Authority);
            // Always persist the parsed port so HTTPS endpoints use 443 instead of the default local value.
            port = uri.Port;
            return;
        }

        var parts = endpoint.Split(':');
        if (parts.Length > 1 && int.TryParse(parts[^1], out var parsedPort))
        {
            port = parsedPort;
            host = string.Join(":", parts, 0, parts.Length - 1);
        }
        else
        {
            host = endpoint;
        }

        if (!host.StartsWith("http"))
            host = "http://" + host;
    }
}
