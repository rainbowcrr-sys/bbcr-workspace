using UnityEngine;

public class MenuCamera : MonoBehaviour
{
	public static MenuCamera mc;

	public Camera cam;

	private void Awake()
	{
		if (mc == null)
		{
			mc = this;
		}
		else if (mc != this)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
