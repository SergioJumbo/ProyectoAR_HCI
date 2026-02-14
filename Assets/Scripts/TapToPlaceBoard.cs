using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class TapToPlaceBoard : MonoBehaviour
{
	[Header("Asignar en Inspector")]
	public ARRaycastManager raycastManager;
	public ARPlaneManager planeManager;
	public GameObject boardPrefab;

	// ✅ NUEVO: referencia al tutor
	public CircuitTutorIA tutorIA;

	GameObject boardInstance;
	static List<ARRaycastHit> hits = new();

	void Update()
	{
		if (boardInstance != null) return;
		if (Input.touchCount == 0) return;

		Touch t = Input.GetTouch(0);
		if (t.phase != TouchPhase.Began) return;

		if (raycastManager.Raycast(t.position, hits, TrackableType.PlaneWithinPolygon))
		{
			Pose pose = hits[0].pose;

			// 1️⃣ Instanciar el protoboard
			boardInstance = Instantiate(boardPrefab, pose.position, pose.rotation);

			// 2️⃣ Anclar para estabilidad
			if (boardInstance.GetComponent<ARAnchor>() == null)
				boardInstance.AddComponent<ARAnchor>();

			// 3️⃣ 🔑 AVISAR al ComponentCatalog cuál es el protoboard
			FindObjectOfType<ComponentCatalog>()?.SetBoard(boardInstance);

			// ✅ 3.5 AVISAR al tutor que ya se colocó el protoboard
			if (tutorIA != null) tutorIA.OnBoardPlaced();
			else Debug.LogWarning("⚠️ TapToPlaceBoard: No asignaste tutorIA en el Inspector.");

			// 4️⃣ Ocultar planos (sin desactivar el manager)
			if (planeManager != null)
			{
				foreach (var p in planeManager.trackables)
					p.gameObject.SetActive(false);
			}
		}
	}
}
