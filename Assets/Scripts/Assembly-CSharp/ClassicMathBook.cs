using UnityEngine;
using UnityEngine.UI;

public class ClassicMathBook : MonoBehaviour
{
	[SerializeField]
	private Image bookRenderer;

	[SerializeField]
	private Sprite closedBook;

	[SerializeField]
	private Sprite openBook;

	[SerializeField]
	private GameObject[] openContents = new GameObject[0];

	[SerializeField]
	private GameObject coverContents;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audTurn;

	[SerializeField]
	private int closeSpecialFunctionId = 2;

	private int page;

	public void Open(bool open)
	{
		if (open)
		{
			page = Mathf.Min(page + 1, openContents.Length);
			Singleton<GlobalCam>.Instance.Transition(UiTransition.SwipeLeft, 0.25f);
			if (page > 0)
			{
				bookRenderer.sprite = openBook;
			}
		}
		else
		{
			page = Mathf.Max(page - 1, 0);
			Singleton<GlobalCam>.Instance.Transition(UiTransition.SwipeRight, 0.25f);
			if (page <= 0)
			{
				bookRenderer.sprite = closedBook;
			}
		}
		audMan.PlaySingle(audTurn);
		for (int i = 0; i < openContents.Length; i++)
		{
			openContents[i].SetActive(i == page - 1);
		}
		coverContents.SetActive(page <= 0);
	}

	public void Close()
	{
		Object.Destroy(base.gameObject);
		Singleton<BaseGameManager>.Instance.CallSpecialManagerFunction(closeSpecialFunctionId, base.gameObject);
	}
}
