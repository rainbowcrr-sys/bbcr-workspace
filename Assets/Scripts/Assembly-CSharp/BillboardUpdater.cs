using UnityEngine;

public class BillboardUpdater : MonoBehaviour
{
	public static Quaternion camRot;

	private void LateUpdate()
	{
		base.transform.LookAt(base.transform.position + camRot * Vector3.forward, base.transform.parent.up);
	}
}
