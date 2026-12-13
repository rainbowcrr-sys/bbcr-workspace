using UnityEngine;

public class PartyPuzzle : MonoBehaviour
{
	public static int blueVal;

	public static int purpleVal;

	public static int greenVal;

	public static int orangeVal;

	public PartyPuzzleButton blueButton;

	public PartyPuzzleButton orangeButton;

	public PartyPuzzleButton greenButton;

	public PartyPuzzleButton purpleButton;

	public GameObject wall;

	public SoundObject audWow;

	private bool opened;

	public void UpdateState()
	{
		if (blueButton.value == blueVal && greenButton.value == greenVal && purpleButton.value == purpleVal && orangeButton.value == orangeVal)
		{
			Open();
		}
	}

	private void Open()
	{
		if (!opened)
		{
			wall.SetActive(value: false);
			Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audWow);
			opened = true;
		}
	}
}
