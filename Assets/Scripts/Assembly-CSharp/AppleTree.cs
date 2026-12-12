using UnityEngine;

public class AppleTree : MonoBehaviour
{
	[SerializeField]
	private Pickup apple;

	private bool dropped;

	private void Start()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!dropped && collision.gameObject.CompareTag("GrapplingHook"))
		{
			apple.transform.SetParent(null, worldPositionStays: true);
			apple.transform.position -= Vector3.up * (apple.transform.position.y - 5f);
			dropped = true;
		}
	}
}
