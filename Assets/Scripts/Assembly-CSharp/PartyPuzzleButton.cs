using TMPro;
using UnityEngine;

public class PartyPuzzleButton : MonoBehaviour, IButtonReceiver
{
	public PartyPuzzle partyPuzzle;

	public GameButton button;

	public TMP_Text tmp;

	public int value;

	private void Start()
	{
		button.SetUp(this);
	}

	public void ButtonPressed(bool val)
	{
		value++;
		if (value >= 10)
		{
			value = 0;
		}
		tmp.text = value.ToString();
		partyPuzzle.UpdateState();
	}
}
