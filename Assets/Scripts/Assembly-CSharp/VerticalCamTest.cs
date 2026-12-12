using UnityEngine;

public class VerticalCamTest : MonoBehaviour
{
	public Camera cam;

	private Matrix4x4 mat;

	private void Start()
	{
		mat = cam.projectionMatrix;
	}

	private void Update()
	{
		if (Input.GetKey(KeyCode.U))
		{
			mat[1, 2] += Time.deltaTime;
			cam.projectionMatrix = mat;
		}
		if (Input.GetKey(KeyCode.J))
		{
			mat[1, 2] -= Time.deltaTime;
			cam.projectionMatrix = mat;
		}
	}
}
