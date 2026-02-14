using UnityEngine;

public class SimpleElectronicsBot : MonoBehaviour
{
	public string GetReply(string question)
	{
		string q = question.ToLower();

		if (q.Contains("resistencia") || q.Contains("ohm"))
			return "Una resistencia limita corriente. Ley de Ohm: V = I·R. Si tienes V y quieres I, R = V/I.";

		if (q.Contains("led"))
			return "Un LED necesita resistencia en serie. Típico: Vf ~2V (rojo) y 10–20 mA. R ≈ (Vfuente - Vf)/I.";

		if (q.Contains("serie"))
			return "En serie: la corriente es la misma en todos. Voltajes se reparten.";

		if (q.Contains("paralelo"))
			return "En paralelo: el voltaje es el mismo en ramas. Corrientes se suman.";

		if (q.Contains("protoboard") || q.Contains("breadboard"))
			return "En un protoboard, cada fila de 5 huecos suele estar conectada. Las líneas laterales son buses (+ y -).";

		return "Dime el circuito que estás armando (fuente, valores y cómo conectas) y te guío paso a paso.";
	}
}
