using System;
using System.Collections.Generic;

[Serializable]
public class WeightedNPC : WeightedSelection<NPC>
{
	public static List<WeightedSelection<NPC>> Convert(List<WeightedNPC> list)
	{
		List<WeightedSelection<NPC>> list2 = new List<WeightedSelection<NPC>>();
		foreach (WeightedNPC item in list)
		{
			list2.Add(item);
		}
		return list2;
	}
}
