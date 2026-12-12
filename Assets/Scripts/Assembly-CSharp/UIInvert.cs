using UnityEngine;
using UnityEngine.UI;

public class UIInvert : MonoBehaviour
{
	public Image image;

	public void InvertColors(bool invert)
	{
		if (invert)
		{
			image.material.SetInt("_InvertColors", 1);
		}
		else
		{
			image.material.SetInt("_InvertColors", 0);
		}
	}
}
