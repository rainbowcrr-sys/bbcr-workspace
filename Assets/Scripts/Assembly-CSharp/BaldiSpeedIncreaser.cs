using System.Collections;
using UnityEngine;

public class BaldiSpeedIncreaser : MonoBehaviour
{
	private EnvironmentController ec;

	[SerializeField]
	private float speedIncreaseRate = 1f;

	[SerializeField]
	private float angerRate = 0.01f;

	[SerializeField]
	private float angerRateRate = 0.00025f;

	public float AngerPerIncrease => angerRate;

	public void Initialize(EnvironmentController ec)
	{
		this.ec = ec;
		StartCoroutine(BaldiWait());
	}

	private IEnumerator BaldiWait()
	{
		while (ec.GetBaldi() == null)
		{
			yield return null;
		}
		StartCoroutine(SpeedIncreaser());
	}

	private IEnumerator SpeedIncreaser()
	{
		float time = speedIncreaseRate;
		while (true)
		{
			if (time > 0f)
			{
				time -= Time.deltaTime * ec.NpcTimeScale;
				yield return null;
			}
			else
			{
				time = speedIncreaseRate;
				Singleton<BaseGameManager>.Instance.AngerBaldi(angerRate);
				angerRate += angerRateRate;
			}
		}
	}
}
