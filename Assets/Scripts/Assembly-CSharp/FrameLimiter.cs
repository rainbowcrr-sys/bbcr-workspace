using UnityEngine;

public class FrameLimiter : MonoBehaviour
{
	public int rate;

	public bool on;

	private void Awake()
	{
		Debug.Log("MaxDeltaTime = " + Time.maximumDeltaTime);
		if (on)
		{
			Application.targetFrameRate = rate;
		}
	}
}
