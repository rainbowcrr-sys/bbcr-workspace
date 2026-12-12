using System;
using System.Collections.Generic;

[Serializable]
public class RandomSelection<T>
{
	public T selectable;

	public float chance;

	public static List<T> ControlledRandomSelection(RandomSelection<T>[] items, Random rng)
	{
		List<T> list = new List<T>();
		foreach (RandomSelection<T> randomSelection in items)
		{
			if (rng.NextDouble() * 100.0 < (double)randomSelection.chance)
			{
				list.Add(randomSelection.selectable);
			}
		}
		return list;
	}

	public static List<T> ControlledRandomSelectionList(List<RandomSelection<T>> items, Random rng)
	{
		List<T> list = new List<T>();
		foreach (RandomSelection<T> item in items)
		{
			if (rng.NextDouble() * 100.0 < (double)item.chance)
			{
				list.Add(item.selectable);
			}
		}
		return list;
	}
}
