using UnityEngine;

public class AutoCursorLocker : MonoBehaviour
{
	public bool lockCursorOnEnable = true;

	public bool unlockCursorOnEnable;

	public bool lockCursorOnDisable;

	public bool unlockCursorOnDisable;

	private void OnEnable()
	{
		if (lockCursorOnEnable)
		{
			Singleton<CursorManager>.Instance.LockCursor();
		}
		else if (unlockCursorOnEnable)
		{
			Singleton<CursorManager>.Instance.UnlockCursor();
		}
	}

	private void OnDisable()
	{
		if (lockCursorOnDisable)
		{
			Singleton<CursorManager>.Instance.LockCursor();
		}
		else if (unlockCursorOnDisable)
		{
			Singleton<CursorManager>.Instance.UnlockCursor();
		}
	}
}
