using UnityEngine;

public class DetentionManager : MonoBehaviour
{
	private EnvironmentController ec;

	private float time;

	private void Update()
	{
		time -= Time.deltaTime * ec.EnvironmentTimeScale * 1.25f;
		if (time <= 0f)
		{
			Object.Destroy(this);
		}
	}

	public void Initialize(float time, EnvironmentController ec)
	{
		this.time = time;
		this.ec = ec;
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			other.GetComponent<PlayerManager>().RuleBreak("Escaping", time);
		}
	}
}
