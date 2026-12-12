using UnityEngine;

public class PauseReset : MonoBehaviour
{
	[SerializeField]
	private GameObject[] main = new GameObject[0];

	[SerializeField]
	private GameObject[] close = new GameObject[0];

	[SerializeField]
	private GameObject debugButton;

	private void OnEnable()
	{
		GameObject[] array = main;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: true);
		}
		array = close;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
		if (Singleton<PlayerFileManager>.Instance.debugMode)
		{
			debugButton.SetActive(value: true);
		}
		else
		{
			debugButton.SetActive(value: false);
		}
	}
}
