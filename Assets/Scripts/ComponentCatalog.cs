using UnityEngine;

public class ComponentCatalog : MonoBehaviour
{
	[Header("Prefabs (arrástralos aquí en Inspector)")]
	public GameObject ledPrefab;
	public GameObject resistorPrefab;
	public GameObject transistorPrefab;
	public GameObject batteryPrefab;

	[Header("Tag para manipular")]
	public string selectableTag = "ARObject";

	[Header("Offset al spawnear (para que salga arriba del protoboard)")]
	public Vector3 spawnOffset = new Vector3(0f, 0.01f, 0f);

	private Transform spawnPoint;

	public void SetBoard(GameObject boardInstance)
	{
		if (boardInstance == null)
		{
			Debug.LogError("❌ SetBoard: boardInstance es NULL");
			return;
		}

		spawnPoint = boardInstance.transform.Find("SpawnPoint");
		Debug.Log($"✅ SetBoard -> SpawnPoint={(spawnPoint ? "OK" : "NULL")}");

		if (spawnPoint == null)
			Debug.LogError("❌ Falta hijo 'SpawnPoint' (nombre exacto) en el protoboard.");
	}

	// ===== Botones =====
	public void SpawnLED() => Spawn(ledPrefab, "LED");
	public void SpawnResistor() => Spawn(resistorPrefab, "Resistor");
	public void SpawnTransistor() => Spawn(transistorPrefab, "Transistor");
	public void SpawnBattery() => Spawn(batteryPrefab, "Battery");

	private void Spawn(GameObject prefab, string nameForLog)
	{
		Debug.Log($"🟢 Botón {nameForLog} presionado");

		if (prefab == null)
		{
			Debug.LogError($"❌ {nameForLog} Prefab NULL: no asignaste el prefab en el Inspector.");
			return;
		}

		if (spawnPoint == null)
		{
			Debug.LogError("❌ SetBoard no se ejecutó: primero coloca el protoboard (tap).");
			return;
		}

		Vector3 pos = spawnPoint.position + spawnOffset;
		Quaternion rot = spawnPoint.rotation;

		// ✅ SIN PADRE
		GameObject go = Instantiate(prefab, pos, rot);

		// ✅ Tag a todo
		SetTagRecursively(go.transform, selectableTag);

		// ✅ Collider: si no hay, se lo ponemos donde tenga mesh/renderer
		if (go.GetComponentInChildren<Collider>() == null)
		{
			Transform best = FindFirstWithRenderer(go.transform);
			if (best != null && best.GetComponent<Collider>() == null)
				best.gameObject.AddComponent<BoxCollider>();
			else
				go.AddComponent<BoxCollider>();
		}

		Debug.Log($"✅ Instanciado: {go.name} | pos={pos}");

		// ✅ AVISAR AL TUTOR
		FindObjectOfType<CircuitTutorIA>()?.OnSpawned(nameForLog.Trim());
	}

	private void SetTagRecursively(Transform root, string tag)
	{
		root.gameObject.tag = tag;
		foreach (Transform child in root)
			SetTagRecursively(child, tag);
	}

	private Transform FindFirstWithRenderer(Transform root)
	{
		if (root.GetComponent<Renderer>() != null) return root;
		foreach (Transform child in root)
		{
			var r = FindFirstWithRenderer(child);
			if (r != null) return r;
		}
		return null;
	}
}
