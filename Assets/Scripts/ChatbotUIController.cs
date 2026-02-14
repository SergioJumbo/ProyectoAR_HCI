using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ChatbotUIController : MonoBehaviour
{
	[Header("UI")]
	public GameObject chatPanel;
	public Button btnOpenChat;
	public Button btnClose;
	public Button btnSend;
	public TMP_InputField inputField;
	public TextMeshProUGUI chatLogText;

	[Header("Scroll")]
	public ScrollRect scrollRect;           // <-- arrastra el Scroll View aquí

	[Header("Bot")]
	public SimpleElectronicsBot bot;

	void Awake()
	{
		if (chatPanel != null) chatPanel.SetActive(false);

		if (btnOpenChat != null) btnOpenChat.onClick.AddListener(OpenChat);
		if (btnClose != null) btnClose.onClick.AddListener(CloseChat);
		if (btnSend != null) btnSend.onClick.AddListener(SendMessage);

		if (inputField != null)
			inputField.onSubmit.AddListener(_ => SendMessage());
	}

	public void OpenChat()
	{
		if (chatPanel != null) chatPanel.SetActive(true);
		if (inputField != null)
		{
			inputField.text = "";
			inputField.ActivateInputField();
		}
		ForceScrollToBottom();
	}

	public void CloseChat()
	{
		if (chatPanel != null) chatPanel.SetActive(false);
	}

	public void SendMessage()
	{
		if (inputField == null || chatLogText == null) return;

		string userMsg = inputField.text.Trim();
		if (string.IsNullOrEmpty(userMsg)) return;

		Append($"Tú: {userMsg}\n");

		inputField.text = "";
		inputField.ActivateInputField();

		if (bot != null)
		{
			string reply = bot.GetReply(userMsg);
			Append($"IA: {reply}\n\n");
		}
		else
		{
			Append("IA: (No hay bot asignado)\n\n");
		}
	}

	void Append(string msg)
	{
		chatLogText.text += msg;
		ForceScrollToBottom();
	}

	void ForceScrollToBottom()
	{
		if (scrollRect == null) return;

		// Espera a que Unity recalculé el layout antes de scrollear
		Canvas.ForceUpdateCanvases();
		scrollRect.verticalNormalizedPosition = 0f;
		Canvas.ForceUpdateCanvases();
	}
}
