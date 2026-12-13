using UnityEngine;

public class FunSetting : MonoBehaviour
{
	public GameObject lockedText;

	public GameObject unlockedText;

	public GameObject checkMark;

	public void Enable()
	{
		lockedText.SetActive(value: false);
		unlockedText.SetActive(value: true);
	}

	public void Select(bool val)
	{
		checkMark.SetActive(val);
	}
}
