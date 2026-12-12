using UnityEngine;

public class ResolutionTest : MonoBehaviour
{
	private void Start()
	{
		Screen.SetResolution(480, 360, FullScreenMode.Windowed, 60);
	}
}
