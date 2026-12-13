using UnityEngine;

public class WaterFountain : EnvironmentObject, IClickable<int>
{
	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audSip;

	public void Clicked(int playerNumber)
	{
		Singleton<CoreGameManager>.Instance.GetPlayer(playerNumber).plm.AddStamina(Singleton<CoreGameManager>.Instance.GetPlayer(playerNumber).plm.staminaMax, limited: true);
		audMan.PlaySingle(audSip);
	}
}
