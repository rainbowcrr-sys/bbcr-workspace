using UnityEngine;

public class TileDebugScript : MonoBehaviour
{
	public Material poster;

	public Material windowMask;

	public Material windowCover;

	public TileController tile;

	public void AddPoster()
	{
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(200f, 100f, 100f, 30f), "Add Poster"))
		{
			AddPoster();
		}
	}
}
