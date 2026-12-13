using UnityEngine;

public class DirIntV2GarbageTest : MonoBehaviour
{
	public IntVector2 test;

	private void Update()
	{
		for (int i = 0; i < 4; i++)
		{
			test = Directions.Vectors[i];
		}
	}
}
