using UnityEngine;
using TMPro;

public class CircuitTutorIA : MonoBehaviour
{
	[Header("UI (arrastrar en Inspector)")]
	public TextMeshProUGUI instructionText;
	public TextMeshProUGUI progressText;

	[Header("Objetivo")]
	public int totalLEDs = 5;

	private int ledCount = 0;
	private int resistorCount = 0;

	// 0 = pide LED, 1 = pide Resistencia
	private int state = 0;

	// ✅ NUEVO: hasta que el protoboard no esté colocado, no inicia el circuito
	private bool boardPlaced = false;

	void Start()
	{
		ShowPlaceBoardMessage();
		Debug.Log("✅ CircuitTutorIA Start OK (esperando protoboard)");
	}

	// ✅ Llamar cuando el protoboard ya fue colocado
	public void OnBoardPlaced()
	{
		boardPlaced = true;

		// Resetea progreso por si reiniciaste
		ledCount = 0;
		resistorCount = 0;
		state = 0;

		// Mensaje tipo “escena ya lista”
		if (instructionText != null)
			instructionText.text = "✅ Protoboard colocado.\nCircuito: LEDs en serie con resistencias.\nEmpecemos 👇";

		UpdateUI();
		Debug.Log("✅ Tutor recibió: protoboard colocado");
	}

	// ✅ Si el protoboard todavía no está, ignora spawns
	public void OnSpawned(string type)
	{
		if (!boardPlaced)
		{
			ShowWarning("Primero coloca el protoboard (toca la mesa y presiona la pantalla).");
			return;
		}

		if (IsFinished()) return;

		string t = (type ?? "").Trim().ToLowerInvariant();
		Debug.Log("📩 OnSpawned recibido: " + t);

		if (state == 0)
		{
			if (t == "led")
			{
				ledCount++;
				state = 1;
				UpdateUI();
			}
			else
			{
				ShowWarning("Primero coloca un LED.");
			}
		}
		else
		{
			if (t == "resistor" || t == "resistencia")
			{
				resistorCount++;
				state = 0;
				UpdateUI();
			}
			else
			{
				ShowWarning("Ahora coloca una resistencia.");
			}
		}
	}

	private void UpdateUI()
	{
		if (instructionText == null)
		{
			Debug.LogError("❌ CircuitTutorIA: instructionText NO está asignado en el Inspector.");
			return;
		}

		if (!boardPlaced)
		{
			ShowPlaceBoardMessage();
			return;
		}

		if (IsFinished())
		{
			instructionText.text = $"🎉 Circuito completado: {totalLEDs} LEDs con {totalLEDs} resistencias en serie.";
		}
		else
		{
			int step = ledCount + resistorCount + 1;
			instructionText.text = (state == 0)
				? $"Paso {step}: Coloca el LED #{ledCount + 1}."
				: $"Paso {step}: Coloca la resistencia #{resistorCount + 1}.";
		}

		if (progressText != null)
			progressText.text = $"LEDs: {ledCount}/{totalLEDs} | Resistencias: {resistorCount}/{totalLEDs}";
	}

	private void ShowPlaceBoardMessage()
	{
		if (instructionText != null)
			instructionText.text = "📌 Apunta a una mesa/suelo y toca la pantalla para colocar el protoboard.";

		if (progressText != null)
			progressText.text = "";
	}

	private bool IsFinished()
	{
		return ledCount >= totalLEDs && resistorCount >= totalLEDs;
	}

	private void ShowWarning(string msg)
	{
		if (instructionText != null)
			instructionText.text = "⚠️ " + msg;

		Debug.LogWarning("⚠️ Tutor: " + msg);
	}
}
