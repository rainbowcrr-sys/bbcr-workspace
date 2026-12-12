using UnityEngine;

public class ClickableSpecialFunctionTrigger : MonoBehaviour, IClickable<int>
{
	[SerializeField]
	private int functionToTrigger;

	public void Clicked(int player)
	{
		if (Singleton<BaseGameManager>.Instance != null)
		{
			Singleton<BaseGameManager>.Instance.CallSpecialManagerFunction(functionToTrigger, base.gameObject);
		}
	}
}
