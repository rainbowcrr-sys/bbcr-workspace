using System;
using System.Collections.Generic;

[Serializable]
public class ObjectBuilderData
{
	public ObjectBuilder builder;

	public List<IntVector2> pos = new List<IntVector2>();

	public List<Direction> dir = new List<Direction>();
}
