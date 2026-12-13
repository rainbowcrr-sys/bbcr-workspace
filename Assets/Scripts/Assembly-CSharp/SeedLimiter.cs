using System;
using TMPro;
using UnityEngine;

public class SeedLimiter : MonoBehaviour
{
	public TMP_InputField input;

	public void CheckValue()
	{
		if (input.text != "" && input.text != "-" && (Convert.ToInt64(input.text) > 2147483615 || Convert.ToInt64(input.text) < -2147483615))
		{
			input.text = input.text.Remove(input.text.Length - 1);
		}
	}
}
