using UnityEngine;

public class Demo2Win : MonoBehaviour
{
	[SerializeField]
	private Canvas canvas;

	private void Awake()
	{
		canvas.worldCamera = Singleton<GlobalCam>.Instance.Cam;
		Singleton<CursorManager>.Instance.UnlockCursor();
	}

	public void Quit()
	{
		Singleton<CoreGameManager>.Instance.Quit();
	}
}
