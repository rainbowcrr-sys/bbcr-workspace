using System.Collections.Generic;
using UnityEngine;

public class MysteryRoom : RandomEvent
{
	[SerializeField]
	private RoomController room;

	[SerializeField]
	private MysteryDoor mysteryDoorPre;

	[SerializeField]
	private List<MysteryDoor> mysteryDoors = new List<MysteryDoor>();

	[SerializeField]
	private WeightedItemObject[] items = new WeightedItemObject[0];

	[SerializeField]
	private Texture2D roomTex;

	[SerializeField]
	private StandardDoorMats doorMats;

	public override void ClaimARoom(List<WeightedRoomController> weightedRooms)
	{
		List<WeightedRoomController> list = new List<WeightedRoomController>(weightedRooms);
		while (list.Count > 0 && room == null)
		{
			int index = crng.Next(0, list.Count);
			room = list[index].selection;
			list.RemoveAt(index);
			if (room.connectedRooms.Count > 1)
			{
				room = null;
			}
		}
		if (room != null)
		{
			room.category = RoomCategory.Test;
			room.floorTex = roomTex;
			room.wallTex = roomTex;
			room.ceilingTex = roomTex;
			room.GenerateTextureAtlas();
			room.doorPre = mysteryDoorPre.Door;
			room.doorMats = doorMats;
			for (int i = 0; i < weightedRooms.Count; i++)
			{
				if (weightedRooms[i].selection == room)
				{
					weightedRooms.RemoveAt(i);
					break;
				}
			}
		}
		else
		{
			Debug.LogWarning("Mystery room event could not find a suitable room to claim!");
		}
	}

	public override void PremadeSetup()
	{
		foreach (RoomController room in ec.rooms)
		{
			if (room.category == RoomCategory.Mystery)
			{
				this.room = room;
				break;
			}
		}
		UpdateDoor();
	}

	public override void AfterUpdateSetup()
	{
		foreach (TileController newTile in room.GetNewTileList())
		{
			newTile.containsObject = true;
			for (int i = 0; i < newTile.wallDirections.Length; i++)
			{
				newTile.CoverWall(newTile.wallDirections[i], covered: true);
			}
		}
		UpdateDoor();
		SpawnItem();
	}

	public void UpdateDoor()
	{
		if (!(room != null))
		{
			return;
		}
		foreach (Door door in room.doors)
		{
			mysteryDoors.Add(door.GetComponent<MysteryDoor>());
			MaterialModifier.SetBase(mysteryDoors[mysteryDoors.Count - 1].Cover, door.bTile.room.wallTex);
			mysteryDoors[mysteryDoors.Count - 1].HideDoor(hide: true);
			door.bTile.Block(door.direction.GetOpposite(), block: true);
		}
	}

	public void SpawnItem()
	{
		EnvironmentController environmentController = ec;
		RoomController roomController = room;
		WeightedSelection<ItemObject>[] array = items;
		environmentController.CreateItem(roomController, WeightedSelection<ItemObject>.ControlledRandomSelection(array, crng), ec.RealRoomMid(room) + Vector3.up * 5f);
	}

	public override void Begin()
	{
		if (!(room != null))
		{
			return;
		}
		base.Begin();
		foreach (MysteryDoor mysteryDoor in mysteryDoors)
		{
			mysteryDoor.HideDoor(hide: false);
			mysteryDoor.Door.Unlock();
		}
	}

	public override void End()
	{
		if (!(room != null))
		{
			return;
		}
		base.End();
		foreach (MysteryDoor mysteryDoor in mysteryDoors)
		{
			mysteryDoor.HideDoor(hide: true);
			mysteryDoor.Door.Lock(cancelTimer: true);
		}
	}
}
