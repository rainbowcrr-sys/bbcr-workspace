using UnityEngine;

public class NullBlockerTrigger : MonoBehaviour
{
	[SerializeField]
	private NullBlocker blocker;

	[SerializeField]
	private Direction dir;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			blocker.Block(dir);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			blocker.PlayerIn();
		}
	}
}
