using System;
using System.Text;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class OllamaBehaviorInterpreter : MonoBehaviour
{
    public TMP_InputField promptInput;
    public TMP_Text responseText;
    public GameBehaviorController behaviorController;

    public string model = "llama3.2";
    public string ollamaUrl = "http://localhost:11434/api/generate";

    public void SendPrompt()
    {
        if (promptInput == null || string.IsNullOrWhiteSpace(promptInput.text))
        {
            SetFeedback("Write a situation first, for example: a visitor runs toward the artifact.");
            return;
        }

        StartCoroutine(CallOllama(promptInput.text));
    }

    IEnumerator CallOllama(string userDescription)
    {
        string prompt =
            "You control an AI security drone in a small Unity scene.\n" +
            "A player describes what is happening near a protected magical artifact.\n" +
            "Choose exactly one Unity behavior mode from this list:\n" +
            "calm, fast, aggressive, chase, flee, orbit, giant, tiny, beacon, scan, shield, overload.\n\n" +
            "Mode meanings:\n" +
            "- calm: safe situation, slow blue movement.\n" +
            "- fast: urgent but not hostile.\n" +
            "- aggressive: danger, red fast movement.\n" +
            "- chase: follow the target.\n" +
            "- flee: move away from the target.\n" +
            "- orbit: circle around the target.\n" +
            "- giant: become large and heavy.\n" +
            "- tiny: become small and quick.\n" +
            "- beacon: alarm, signal, light, warning, pulse, or alert.\n\n" +
            "- scan: inspect, search, analyze, or detect something.\n" +
            "- shield: protect, defend, block, or create a barrier.\n" +
            "- overload: unstable energy, chaos, emergency power, or spectacular reaction.\n\n" +
            "Important examples:\n" +
            "- If the user mentions an alarm signal, answer beacon.\n" +
            "- If the user mentions an intruder attacking, answer aggressive.\n" +
            "- If the user mentions becoming small or sneaking, answer tiny.\n\n" +
            "- If the user mentions scanning the area, answer scan.\n" +
            "- If the user mentions a protective barrier, answer shield.\n" +
            "- If the user mentions unstable energy or overload, answer overload.\n\n" +
            "User situation:\n" +
            "\"" + userDescription + "\"\n\n" +
            "Answer with only one word.";

        string jsonBody =
            "{ \"model\": \"" + model + "\", " +
            "\"prompt\": \"" + EscapeJson(prompt) + "\", " +
            "\"stream\": false }";

        using (UnityWebRequest request = new UnityWebRequest(ollamaUrl, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            SetFeedback("Sending to Ollama...\nInput: " + userDescription);
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                string fallbackMode = ChooseFallbackMode(userDescription);
                string fallbackFeedback =
                    "Ollama error: " + request.error +
                    "\nFallback mode: " + fallbackMode +
                    "\nInput: " + userDescription;
                ApplyMode(fallbackMode);
                SetFeedback(fallbackFeedback);
                yield break;
            }

            string rawJson = request.downloadHandler.text;
            string aiText = ExtractResponse(rawJson);
            string mode = NormalizeMode(aiText, userDescription);

            string feedback =
                "Input: " + userDescription +
                "\nAI response: " + aiText +
                "\nUnity mode: " + mode;

            ApplyMode(mode);
            SetFeedback(feedback);
        }
    }

    string ExtractResponse(string json)
    {
        try
        {
            OllamaGenerateResponse response = JsonUtility.FromJson<OllamaGenerateResponse>(json);
            return response != null && response.response != null ? response.response.Trim() : "";
        }
        catch (Exception)
        {
            return "";
        }
    }

    string EscapeJson(string text)
    {
        return text.Replace("\\", "\\\\")
                   .Replace("\"", "\\\"")
                   .Replace("\n", "\\n");
    }

    string NormalizeMode(string aiText, string userDescription)
    {
        string userValue = userDescription.ToLower();
        string aiValue = aiText.ToLower();
        string[] modes = { "calm", "fast", "aggressive", "chase", "flee", "orbit", "giant", "tiny", "beacon", "scan", "shield", "overload" };

        if (userValue.Contains("alarm") || userValue.Contains("light") || userValue.Contains("signal") || userValue.Contains("alert") || userValue.Contains("warning"))
            return "beacon";

        if (userValue.Contains("small") || userValue.Contains("sneak") || userValue.Contains("tiny"))
            return "tiny";

        if (userValue.Contains("scan") || userValue.Contains("search") || userValue.Contains("detect") || userValue.Contains("analyze") || userValue.Contains("inspect"))
            return "scan";

        if (userValue.Contains("shield") || userValue.Contains("protect") || userValue.Contains("defend") || userValue.Contains("barrier"))
            return "shield";

        if (userValue.Contains("overload") || userValue.Contains("unstable") || userValue.Contains("chaos") || userValue.Contains("spectacular") || userValue.Contains("power surge"))
            return "overload";

        foreach (string mode in modes)
        {
            if (aiValue.Contains(mode))
                return mode;
        }

        return ChooseFallbackMode(userDescription);
    }

    string ChooseFallbackMode(string userDescription)
    {
        string value = userDescription.ToLower();

        if (value.Contains("alarm") || value.Contains("light") || value.Contains("signal") || value.Contains("alert") || value.Contains("warning"))
            return "beacon";

        if (value.Contains("scan") || value.Contains("search") || value.Contains("detect") || value.Contains("analyze") || value.Contains("inspect"))
            return "scan";

        if (value.Contains("shield") || value.Contains("protect") || value.Contains("defend") || value.Contains("barrier"))
            return "shield";

        if (value.Contains("overload") || value.Contains("unstable") || value.Contains("chaos") || value.Contains("spectacular") || value.Contains("power surge"))
            return "overload";

        if (value.Contains("run") || value.Contains("urgent") || value.Contains("quick"))
            return "fast";

        if (value.Contains("follow") || value.Contains("chase") || value.Contains("approach"))
            return "chase";

        if (value.Contains("escape") || value.Contains("hide") || value.Contains("away"))
            return "flee";

        if (value.Contains("circle") || value.Contains("around"))
            return "orbit";

        if (value.Contains("big") || value.Contains("strong") || value.Contains("block"))
            return "giant";

        if (value.Contains("small") || value.Contains("sneak"))
            return "tiny";

        if (value.Contains("attack") || value.Contains("danger") || value.Contains("enemy") || value.Contains("intruder"))
            return "aggressive";

        return "calm";
    }

    void ApplyMode(string mode)
    {
        if (behaviorController != null)
            behaviorController.ApplyMode(mode);
    }

    void SetFeedback(string message)
    {
        if (responseText != null)
            responseText.text = message;

        if (behaviorController != null)
            behaviorController.UpdateStatus(message);
    }

    [Serializable]
    class OllamaGenerateResponse
    {
        public string response;
    }
}
