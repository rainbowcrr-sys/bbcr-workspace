using UnityEngine;

public class PlaneDistance : MonoBehaviour
{
	[SerializeField]
	private float planeDistance = 0.31f;

	private void Awake()
	{
		GetComponent<Canvas>().planeDistance = planeDistance;
	}
}
