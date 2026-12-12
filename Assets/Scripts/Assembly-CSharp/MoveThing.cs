using UnityEngine;

public class MoveThing : MonoBehaviour
{
	public float distance;

	private void Update()
	{
		base.transform.position = base.transform.position + Vector3.forward * distance + Vector3.right * (distance / 10f);
	}
}
