using TMPro;
using UnityEngine;

public class SaveViewer : MonoBehaviour
{
	public TMP_Text type;

	public TMP_Text thing;

	public TMP_Text value;

	public int currentType;

	public int currentThing;

	private void Update()
	{
		if (Singleton<PlayerFileManager>.Instance != null)
		{
			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				currentType++;
				currentThing = 0;
			}
			else if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				currentType--;
				currentThing = 0;
			}
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				currentThing++;
			}
			else if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				currentThing--;
			}
		}
	}
}
