using UnityEngine;

public class MenuToggle : MonoBehaviour
{
	private bool val;

	[SerializeField]
	private GameObject checkmark;

	[SerializeField]
	private GameObject disableCover;

	[SerializeField]
	private GameObject hotspot;

	private bool disabled;

	public bool Value => val;

	public void Toggle()
	{
		val = !val;
		UpdateCheck();
	}

	public void Set(bool set)
	{
		if (!disabled)
		{
			val = set;
			UpdateCheck();
		}
	}

	private void UpdateCheck()
	{
		checkmark.SetActive(val);
	}

	public void Disable(bool val)
	{
		disabled = val;
		disableCover.SetActive(val);
		hotspot.SetActive(!val);
	}
}
