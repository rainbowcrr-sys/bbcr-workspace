using System;
using System.Collections.Generic;

[Serializable]
public class WeightedItemObject : WeightedSelection<ItemObject>
{
	public static List<WeightedSelection<ItemObject>> Convert(List<WeightedItemObject> list)
	{
		List<WeightedSelection<ItemObject>> list2 = new List<WeightedSelection<ItemObject>>();
		foreach (WeightedItemObject item in list)
		{
			list2.Add(item);
		}
		return list2;
	}
}
