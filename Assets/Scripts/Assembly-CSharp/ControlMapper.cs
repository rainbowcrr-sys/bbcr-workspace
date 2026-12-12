using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ControlMapper : MonoBehaviour
{
	public TMP_Text pageLabel;

	[SerializeField]
	private ControlMap[] controlMaps = new ControlMap[0];

	public List<InputPage> actionPages = new List<InputPage>();

	private InputPage _current;

	private int currentActionPage;

	private void Start()
	{
		Load(currentActionPage);
	}

	public void Load(int page)
	{
		_current = actionPages[page];
		List<string> output = new List<string>();
		pageLabel.text = _current.name;
		for (int i = 0; i < controlMaps.Length; i++)
		{
			if (i < _current.input.Length)
			{
				controlMaps[i].gameObject.SetActive(value: true);
				InputAction action = _current.input[i];
				Singleton<PlayerFileManager>.Instance.GetInputStringsForAction(action, "Test", out output);
				controlMaps[i].Load(_current.input[i], _current.inputName[i], output);
			}
			else
			{
				controlMaps[i].gameObject.SetActive(value: false);
			}
		}
	}

	public void ChangePage(int dir)
	{
		currentActionPage += dir;
		if (currentActionPage >= actionPages.Count)
		{
			currentActionPage = 0;
		}
		else if (currentActionPage < 0)
		{
			currentActionPage = actionPages.Count - 1;
		}
		Load(currentActionPage);
	}
}
