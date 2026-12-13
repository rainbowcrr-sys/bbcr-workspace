using UnityEngine;

public class PlusInfoImageScroll : MonoBehaviour
{
	public Transform[] trans = new Transform[0];

	public float speed = -10f;

	private void Update()
	{
		Transform[] array = trans;
		foreach (Transform transform in array)
		{
			transform.localPosition += Vector3.right * (Time.unscaledDeltaTime * speed);
			if (transform.localPosition.x < -1000f)
			{
				transform.localPosition += Vector3.right * 2400f;
			}
		}
	}
}
