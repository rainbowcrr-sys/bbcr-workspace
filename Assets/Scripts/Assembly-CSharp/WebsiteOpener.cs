using UnityEngine;

public class WebsiteOpener : MonoBehaviour
{
	public string url;

	public void OpenPage()
	{
		Application.OpenURL(url);
	}
}
