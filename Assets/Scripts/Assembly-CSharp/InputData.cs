using System;

[Serializable]
public class InputData
{
	public string name;

	public InputAction action;

	public InputData(string name, InputAction action)
	{
		this.name = name;
		this.action = action;
	}
}
