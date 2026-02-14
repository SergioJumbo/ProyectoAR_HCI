using UnityEngine;

public class ObjectManipulator : MonoBehaviour
{
	[Header("Seleccion")]
	public Camera arCamera;
	public string tagARObjects = "ARObject";

	[Header("Movimiento (1 dedo)")]
	[Tooltip("Más bajo = más lento. Prueba 0.001 - 0.01")]
	public float dragSpeed = 0.003f;

	[Tooltip("Qué tan rápido sigue al dedo (0.05 - 0.4)")]
	[Range(0.01f, 1f)]
	public float followSmooth = 0.18f;

	[Header("Rotación (2 dedos)")]
	public float rotateSpeed = 0.2f;

	[Header("Escala (2 dedos)")]
	public float minScale = 0.02f;
	public float maxScale = 2.0f;

	private Transform selectedObject;

	private Vector2 lastTouchPos;

	private float initialDistance;
	private Vector2 initialTouchDiff;
	private Vector3 initialScale;

	void Update()
	{
		if (arCamera == null) return;

		// ===== 1 dedo: seleccionar + mover suave =====
		if (Input.touchCount == 1)
		{
			Touch touch = Input.GetTouch(0);

			if (touch.phase == TouchPhase.Began)
			{
				if (!CheckTouchOnARObject(touch.position))
					selectedObject = null;

				lastTouchPos = touch.position;
			}

			if (touch.phase == TouchPhase.Moved && selectedObject != null)
			{
				Vector2 delta = touch.position - lastTouchPos;

				// target calculado por delta (pero lo aplicamos suavizado)
				Vector3 target = selectedObject.position + new Vector3(
					delta.x * dragSpeed,
					0f,
					delta.y * dragSpeed
				);

				// suaviza para que siga el dedo sin “saltos”
				selectedObject.position = Vector3.Lerp(
					selectedObject.position,
					target,
					followSmooth
				);

				lastTouchPos = touch.position;
			}
		}

		// ===== 2 dedos: escalar + rotar =====
		if (Input.touchCount == 2 && selectedObject != null)
		{
			Touch t0 = Input.GetTouch(0);
			Touch t1 = Input.GetTouch(1);

			if (t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began)
			{
				initialTouchDiff = t1.position - t0.position;
				initialDistance = initialTouchDiff.magnitude;
				initialScale = selectedObject.localScale;
			}

			if (t0.phase == TouchPhase.Moved || t1.phase == TouchPhase.Moved)
			{
				Vector2 currentDiff = t1.position - t0.position;
				float currentDistance = currentDiff.magnitude;

				// Escala
				float scaleFactor = currentDistance / initialDistance;
				Vector3 newScale = initialScale * scaleFactor;

				float clamped = Mathf.Clamp(newScale.x, minScale, maxScale);
				selectedObject.localScale = new Vector3(clamped, clamped, clamped);

				// Rotación
				float angle = Vector2.SignedAngle(initialTouchDiff, currentDiff);
				selectedObject.Rotate(0f, -angle * rotateSpeed, 0f, Space.World);

				initialTouchDiff = currentDiff;
			}
		}
	}

	bool CheckTouchOnARObject(Vector2 touchPosition)
	{
		Ray ray = arCamera.ScreenPointToRay(touchPosition);

		if (Physics.Raycast(ray, out RaycastHit hit))
		{
			Transform t = hit.collider.transform;
			while (t != null && !t.CompareTag(tagARObjects))
				t = t.parent;

			if (t != null)
			{
				selectedObject = t;
				return true;
			}
		}

		return false;
	}
}
