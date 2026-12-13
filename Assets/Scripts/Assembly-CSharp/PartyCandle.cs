using UnityEngine;

public class PartyCandle : MonoBehaviour, IClickable<int>
{
	public ClassicPartyManager cpm;

	public void Clicked(int playerNum)
	{
		base.gameObject.SetActive(value: false);
		cpm.CandleClicked();
	}
}
