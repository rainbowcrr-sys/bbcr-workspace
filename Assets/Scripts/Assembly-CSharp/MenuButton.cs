using UnityEngine;
using UnityEngine.Events;

public class MenuButton : MonoBehaviour
{
	public UnityEvent OnPress;

	public virtual void Press()
	{
		OnPress.Invoke();
	}

	public virtual void Highlight()
	{
	}

	public virtual void UnHold()
	{
	}
}
