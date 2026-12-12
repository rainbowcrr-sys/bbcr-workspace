using TMPro;
using UnityEngine;

public class TextLocalizer : MonoBehaviour
{
	private TMP_Text textBox;

	public string key;

	public bool encrypted;

	private void Awake()
	{
		textBox = GetComponent<TMP_Text>();
	}

	private void Start()
	{
		if (key != "")
		{
			GetLocalizedText(key);
		}
	}

	public void GetLocalizedText(string key)
	{
		textBox.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(key, encrypted);
	}
}
