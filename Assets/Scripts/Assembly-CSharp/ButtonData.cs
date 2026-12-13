using System;
using System.Collections.Generic;

[Serializable]
public class ButtonData
{
	public GameButtonBase prefab;

	public IntVector2 position;

	public Direction direction;

	public List<ButtonReceiverData> receivers = new List<ButtonReceiverData>();
}
