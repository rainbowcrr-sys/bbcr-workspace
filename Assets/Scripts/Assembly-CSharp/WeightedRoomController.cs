using System;
using System.Collections.Generic;

[Serializable]
public class WeightedRoomController : WeightedSelection<RoomController>
{
	public static List<WeightedSelection<RoomController>> Convert(List<WeightedRoomController> list)
	{
		List<WeightedSelection<RoomController>> list2 = new List<WeightedSelection<RoomController>>();
		foreach (WeightedRoomController item in list)
		{
			list2.Add(item);
		}
		return list2;
	}
}
