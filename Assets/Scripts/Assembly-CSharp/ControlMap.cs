using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ControlMap : MonoBehaviour
{
	public ControlMapper controlMapper;

	public InputAction action;

	public TMP_Text label;

	public TMP_Text inputsLabel;

	public void Load(InputAction action, string name, List<string> inputs)
	{
		this.action = action;
		label.text = name;
		string text = "";
		for (int i = 0; i < inputs.Count; i++)
		{
			text = ((i >= inputs.Count - 1) ? (text + inputs[i]) : (text + inputs[i] + ", "));
		}
		inputsLabel.text = text;
	}

	public void AssignInput()
	{
	}

	public void ResetToDefault()
	{
	}
}
