using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class GeminiChatBot : MonoBehaviour
{
	[Header("UI")]
	public GameObject chatPanel;
	public TMP_InputField inputField;
	public TextMeshProUGUI chatLogText;

	[Header("Groq (OpenAI-compatible)")]
	[Tooltip("Pega tu GROQ API KEY en el Inspector. Empieza por 'gsk_'")]
	public string geminiApiKey = "PON_TU_KEY_AQUI"; // (deja el nombre para no romper inspector)

	[Tooltip("Modelo en Groq")]
	public string model = "openai/gpt-oss-120b";

	[Range(0f, 2f)]
	public float temperature = 0f;

	[Header("Instrucción del sistema")]
	[TextArea(2, 6)]
	public string systemInstruction =
		"Eres un tutor de electrónica. Responde claro, paso a paso y con ejemplos. " +
		"Si falta información, pregunta. Evita temas fuera de electrónica.";

	[Header("Opciones")]
	public int maxTurnsToKeep = 10;

	private readonly List<(string role, string content)> history = new();

	void Start()
	{
		Debug.Log("✅ CORRIENDO ChatBot (Groq)");
		if (chatPanel != null) chatPanel.SetActive(false);
		AppendLine("Tutor: Listo. Pregúntame sobre electrónica cuando quieras.");
	}

	public void ToggleChat()
	{
		if (chatPanel == null) return;
		chatPanel.SetActive(!chatPanel.activeSelf);
	}

	public void CloseChat()
	{
		if (chatPanel == null) return;
		chatPanel.SetActive(false);
	}

	public void Send()
	{
		if (inputField == null) return;

		string userText = inputField.text?.Trim();
		if (string.IsNullOrEmpty(userText)) return;

		inputField.text = "";
		inputField.ActivateInputField();

		AppendLine($"Tú: {userText}");

		history.Add(("user", userText));
		TrimHistory();

		StartCoroutine(SendToGroq());
	}

	private IEnumerator SendToGroq()
	{
		if (string.IsNullOrWhiteSpace(geminiApiKey) || geminiApiKey.Contains("PON_TU_KEY"))
		{
			AppendLine("⚠️ Falta tu GROQ API Key en el Inspector.");
			yield break;
		}

		// ✅ Base URL que te dieron + endpoint chat/completions
		string url = "https://api.groq.com/openai/v1/chat/completions";

		// ✅ JSON correcto para Groq (OpenAI chat completions)
		string jsonBody = BuildChatCompletionsJson();

		using (UnityWebRequest req = new UnityWebRequest(url, "POST"))
		{
			byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
			req.uploadHandler = new UploadHandlerRaw(bodyRaw);
			req.downloadHandler = new DownloadHandlerBuffer();

			req.SetRequestHeader("Content-Type", "application/json");
			req.SetRequestHeader("Authorization", "Bearer " + geminiApiKey.Trim()); // ✅ Groq sí usa Bearer

			yield return req.SendWebRequest();

			string raw = req.downloadHandler.text;
			Debug.Log("GROQ RAW:\n" + raw);

			if (req.result != UnityWebRequest.Result.Success)
			{
				AppendLine($"❌ Error: {req.responseCode} - {req.error}\n{raw}");
				Debug.Log("GROQ JSON:\n" + jsonBody);
				yield break;
			}

			string assistantText = TryExtractChatCompletionContent(raw);

			if (string.IsNullOrEmpty(assistantText))
			{
				AppendLine("⚠️ No pude leer la respuesta. Mira Console (raw).");
				yield break;
			}

			assistantText = assistantText.Trim();
			AppendLine($"Tutor: {assistantText}");

			history.Add(("assistant", assistantText));
			TrimHistory();
		}
	}

	private string BuildChatCompletionsJson()
	{
		var sb = new StringBuilder();
		sb.Append("{");
		sb.Append("\"model\":\"").Append(EscapeJson(model.Trim())).Append("\",");
		sb.Append("\"temperature\":").Append(temperature.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append(",");
		sb.Append("\"stream\":false,");
		sb.Append("\"messages\":[");

		// system primero
		sb.Append("{\"role\":\"system\",\"content\":\"").Append(EscapeJson(systemInstruction)).Append("\"}");

		// historial
		for (int i = 0; i < history.Count; i++)
		{
			var (role, content) = history[i];
			sb.Append(",{\"role\":\"").Append(EscapeJson(role)).Append("\",\"content\":\"")
			  .Append(EscapeJson(content)).Append("\"}");
		}

		sb.Append("]}");
		return sb.ToString();
	}

	private void TrimHistory()
	{
		int maxMsgs = Mathf.Max(2, maxTurnsToKeep * 2);
		if (history.Count > maxMsgs)
			history.RemoveRange(0, history.Count - maxMsgs);
	}

	private void AppendLine(string line)
	{
		if (chatLogText == null) return;
		chatLogText.text += "\n" + line;
	}

	private static string EscapeJson(string s)
	{
		if (s == null) return "";
		return s.Replace("\\", "\\\\")
				.Replace("\"", "\\\"")
				.Replace("\n", "\\n")
				.Replace("\r", "\\r")
				.Replace("\t", "\\t");
	}

	// Extrae choices[0].message.content del JSON de OpenAI-compatible chat/completions
	private static string TryExtractChatCompletionContent(string json)
	{
		if (string.IsNullOrEmpty(json)) return null;

		// Busca: "message":{"role":"assistant","content":"...."}
		const string marker = "\"message\"";
		int idx = json.IndexOf(marker, StringComparison.Ordinal);
		if (idx < 0) return null;

		int contentKey = json.IndexOf("\"content\":\"", idx, StringComparison.Ordinal);
		if (contentKey < 0) return null;

		int start = contentKey + "\"content\":\"".Length;

		bool escaped = false;
		var sb = new StringBuilder();
		for (int i = start; i < json.Length; i++)
		{
			char c = json[i];

			if (escaped)
			{
				if (c == 'n') sb.Append('\n');
				else if (c == 'r') sb.Append('\r');
				else if (c == 't') sb.Append('\t');
				else sb.Append(c);
				escaped = false;
				continue;
			}

			if (c == '\\') { escaped = true; continue; }
			if (c == '"') break;

			sb.Append(c);
		}

		return sb.ToString();
	}
}
