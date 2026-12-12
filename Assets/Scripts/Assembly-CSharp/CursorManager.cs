using UnityEngine;

public class CursorManager : Singleton<CursorManager>
{
	public bool cursorLocked;

	public bool controlEnabled;

	public bool lockOnStart;

	private void Start()
	{
		if (lockOnStart)
		{
			LockCursor();
		}
	}

	public void LockCursor()
	{
		if (controlEnabled)
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			cursorLocked = true;
		}
	}

	public void UnlockCursor()
	{
		if (controlEnabled)
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			cursorLocked = false;
		}
	}
}
