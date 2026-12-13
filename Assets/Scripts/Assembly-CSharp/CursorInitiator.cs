using UnityEngine;
using UnityEngine.UI;

public class CursorInitiator : MonoBehaviour
{
	public CursorController cursorPre;

	public CursorController currentCursor;

	public GraphicRaycaster graphicRaycaster;

	public Sprite cursorSprite;

	[SerializeField]
	private Color cursorColor = Color.white;

	public Vector2 screenSize = new Vector2(480f, 360f);

	public bool useInGameControls;

	public bool useRawPosition;

	private void OnEnable()
	{
		Inititate();
	}

	public void Inititate()
	{
		CursorController cursorController = Object.Instantiate(cursorPre, base.transform);
		cursorController.transform.SetSiblingIndex(base.transform.childCount - 2);
		cursorController.graphicRaycaster = graphicRaycaster;
		cursorController.rectTransform.anchoredPosition = new Vector3(screenSize.x / 2f * -1f, screenSize.y / 2f, 0f);
		cursorController.initPosition.x = screenSize.x / 2f;
		cursorController.initPosition.y = screenSize.y / 2f * -1f;
		cursorController.minRange.x = 0f;
		cursorController.minRange.y = screenSize.y * -1f;
		cursorController.maxRange.x = screenSize.x;
		cursorController.maxRange.y = 0f;
		currentCursor = cursorController;
		cursorController.SetInputMode(useInGameControls);
		cursorController.SetPositionMode(useRawPosition);
		if (cursorSprite != null)
		{
			cursorController.SetSprite(cursorSprite);
		}
		cursorController.SetColor(cursorColor);
		cursorController.Initialize();
		Singleton<CursorManager>.Instance.LockCursor();
	}
}
