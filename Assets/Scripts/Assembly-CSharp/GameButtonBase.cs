using System.Collections.Generic;
using UnityEngine;

public class GameButtonBase : MonoBehaviour, IClickable<int>
{
	protected List<IButtonReceiver> buttonReceivers = new List<IButtonReceiver>();

	[SerializeField]
	private bool triggerSpecialManagerFunction;

	[SerializeField]
	private int functionToTrigger;

	public void SetUp(IButtonReceiver newReceiver)
	{
		buttonReceivers.Add(newReceiver);
	}

	public void Clicked(int playerNumber)
	{
		Pressed(playerNumber);
	}

	protected virtual void Pressed(int playerNumber)
	{
		if (triggerSpecialManagerFunction)
		{
			Singleton<BaseGameManager>.Instance.CallSpecialManagerFunction(functionToTrigger, base.gameObject);
		}
	}
}
