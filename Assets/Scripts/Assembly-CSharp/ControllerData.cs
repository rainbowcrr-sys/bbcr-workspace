using System;
using System.Collections.Generic;

[Serializable]
public class ControllerData
{
	public string id;

	public List<InputData> inputs = new List<InputData>();

	public ControllerData(string id)
	{
		this.id = id;
	}
}
