using System.Collections;
using UnityEngine;

public class MenuInitializer : MonoBehaviour
{
	[SerializeField]
	private GameObject nameEntry;

	[SerializeField]
	private GameObject mainMenu;

	[SerializeField]
	private GameObject[] covers = new GameObject[0];

	private void Start()
	{
		mainMenu.SetActive(value: true);
		StartCoroutine(LoadFrameDelay());
	}

	private IEnumerator LoadFrameDelay()
	{
		yield return null;
		Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
		GameObject[] array = covers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(value: false);
		}
	}
}
