using TMPro;
using UnityEngine;

public class NullCanvas : MonoBehaviour
{
	[SerializeField]
	private TMP_Text timerTmp;

	public void UpdateTimer(int time)
	{
		string text = "";
		string text2 = time.ToString();
		for (int i = 0; i < text2.Length; i++)
		{
			text += $"<sprite={text2[i]}, tint=1>";
		}
		timerTmp.text = text;
	}
}
