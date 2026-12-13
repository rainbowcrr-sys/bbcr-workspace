using UnityEngine;

public class GravityFlipper : MonoBehaviour
{
	private GravityEvent gravityEvent;

	public float _npcDistance;

	public void Initialize(GravityEvent gravityEvent)
	{
		this.gravityEvent = gravityEvent;
	}

	private void Update()
	{
		base.transform.Rotate(Vector3.one * 25f * Time.deltaTime);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			gravityEvent.FlipPlayer();
			gravityEvent.DestroyFlipper(this);
		}
		else if (other.CompareTag("NPC"))
		{
			gravityEvent.FlipNPC(other.GetComponent<NPC>());
			gravityEvent.DestroyFlipper(this);
		}
	}
}
