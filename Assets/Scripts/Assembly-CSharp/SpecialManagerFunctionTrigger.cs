using UnityEngine;

public class SpecialManagerFunctionTrigger : MonoBehaviour
{
	[SerializeField]
	private int functionIndexVal;

	[SerializeField]
	private bool triggerOnce = true;

	private bool triggered;

	private void OnTriggerEnter(Collider other)
	{
		if ((!triggered || !triggerOnce) && other.CompareTag("Player"))
		{
			Singleton<BaseGameManager>.Instance.CallSpecialManagerFunction(functionIndexVal, base.gameObject);
			triggered = true;
		}
	}
}
