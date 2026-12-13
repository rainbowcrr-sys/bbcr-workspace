using UnityEngine;

public class BillboardManager : MonoBehaviour
{
	private Camera cam;

	private Camera camMain;

	private void LateUpdate()
	{
		if (camMain == null && Camera.main != null)
		{
			camMain = Camera.main;
		}
		if (camMain != null && camMain.transform.parent != null)
		{
			BillboardUpdater.camRot.eulerAngles = Vector3.up * camMain.transform.parent.rotation.eulerAngles.y + Vector3.right * camMain.transform.parent.rotation.eulerAngles.x;
		}
	}
}
