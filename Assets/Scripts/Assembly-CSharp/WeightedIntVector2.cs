using System;
using System.Collections.Generic;

[Serializable]
public class WeightedIntVector2 : WeightedSelection<IntVector2>
{
	public static List<WeightedSelection<IntVector2>> Convert(List<WeightedIntVector2> list)
	{
		List<WeightedSelection<IntVector2>> list2 = new List<WeightedSelection<IntVector2>>();
		foreach (WeightedIntVector2 item in list)
		{
			list2.Add(item);
		}
		return list2;
	}
}
