using System;
using System.Collections.Generic;
using UnityEngine;

public class RotoHallBuilder : ObjectBuilder
{
	[SerializeField]
	private RotoHall rotoHallPre;

	private RotoHall rotoHall;

	[SerializeField]
	private MeshRenderer cornerCylinderPre;

	[SerializeField]
	private MeshRenderer straightCylinderPre;

	[SerializeField]
	private GameButton buttonPre;

	[SerializeField]
	private int buttonRange = 6;

	public override void Build(EnvironmentController ec, RoomController room, System.Random cRng)
	{
		List<TileController> list = new List<TileController>();
		List<TileShape> list2 = new List<TileShape>();
		list2.Add(TileShape.Open);
		list = room.GetTilesOfShape(list2, includeOpen: false);
		for (int i = 0; i < list.Count; i++)
		{
			if (ec.TrapCheck(list[i]))
			{
				list.RemoveAt(i);
				i--;
			}
		}
		if (list.Count == 0)
		{
			list2.Clear();
			list2.Add(TileShape.Single);
			list = room.GetTilesOfShape(list2, includeOpen: false);
		}
		TileController tileController = null;
		while (list.Count > 0 && tileController == null)
		{
			int index = cRng.Next(0, list.Count);
			if (list[index].containsObject || list[index].containsWallObject || ec.TrapCheck(list[index]))
			{
				list.RemoveAt(index);
			}
			else
			{
				tileController = list[index];
			}
		}
		if (tileController != null)
		{
			rotoHall = UnityEngine.Object.Instantiate(rotoHallPre, tileController.transform);
			rotoHall.Ec = ec;
			MeshRenderer newCylinder = straightCylinderPre;
			CylinderShape shape = CylinderShape.Straight;
			if (cRng.Next(0, 2) == 1 || tileController.shape == TileShape.Single)
			{
				newCylinder = cornerCylinderPre;
				shape = CylinderShape.Corner;
			}
			bool spinClockwise = true;
			if (cRng.Next(0, 2) == 1)
			{
				spinClockwise = false;
			}
			rotoHall.Setup((Direction)cRng.Next(0, 4), newCylinder, shape, tileController, spinClockwise);
			tileController.containsObject = true;
			if (GameButton.BuildInArea(ec, tileController.position, tileController.position, buttonRange, rotoHall.gameObject, buttonPre, cRng) == null)
			{
				Debug.LogWarning("No suitable location for a roto hall button was found. Destroying the roto hall");
				UnityEngine.Object.Destroy(rotoHall);
			}
		}
	}
}
