using System;
using System.Collections.Generic;

[Serializable]
public class WeightedRandomEvent : WeightedSelection<RandomEvent>
{
	public static List<WeightedSelection<RandomEvent>> Convert(List<WeightedRandomEvent> list)
	{
		List<WeightedSelection<RandomEvent>> list2 = new List<WeightedSelection<RandomEvent>>();
		foreach (WeightedRandomEvent item in list)
		{
			list2.Add(item);
		}
		return list2;
	}
}
