using System;
using System.Collections.Generic;

[Serializable]
public class WeightedItem : WeightedSelection<ItemObject>
{
	public static List<WeightedSelection<ItemObject>> Convert(List<WeightedItem> list)
	{
		List<WeightedSelection<ItemObject>> list2 = new List<WeightedSelection<ItemObject>>();
		foreach (WeightedItem item in list)
		{
			list2.Add(item);
		}
		return list2;
	}
}
