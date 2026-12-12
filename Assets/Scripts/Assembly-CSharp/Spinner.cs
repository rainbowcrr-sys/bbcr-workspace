using UnityEngine;

public class Spinner : EnvironmentObject
{
	[SerializeField]
	private Transform target;

	[SerializeField]
	private Vector3 axis = Vector3.up;

	[SerializeField]
	private float rotationSpeed = 90f;

	private void Update()
	{
		if (ec != null)
		{
			target.Rotate(axis, rotationSpeed * Time.deltaTime * ec.EnvironmentTimeScale);
		}
		else
		{
			target.Rotate(axis, rotationSpeed * Time.deltaTime);
		}
	}
}
