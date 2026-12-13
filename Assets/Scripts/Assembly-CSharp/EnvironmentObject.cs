using UnityEngine;

public class EnvironmentObject : MonoBehaviour
{
	[SerializeField]
	protected EnvironmentController ec;

	public EnvironmentController Ec
	{
		get
		{
			return ec;
		}
		set
		{
			ec = value;
		}
	}

	public static void GiveController(Transform currentObject, EnvironmentController currentController)
	{
		EnvironmentObject[] components = currentObject.GetComponents<EnvironmentObject>();
		if (currentObject != null)
		{
			for (int i = 0; i < components.Length; i++)
			{
				components[i].Ec = currentController;
			}
		}
	}
}
