using System;
using System.Collections.Generic;
using UnityEngine;

public class SpecialRoomCreator : MonoBehaviour
{
	[SerializeField]
	protected RoomController room;

	protected System.Random cRNG;

	[SerializeField]
	protected RoomCategory roomCategory;

	public Obstacle obstacle;

	protected LevelBuilder lg;

	[SerializeField]
	protected IntVector2 minSize;

	[SerializeField]
	protected IntVector2 maxSize;

	protected IntVector2 size;

	[SerializeField]
	protected bool stickToHalls = true;

	protected bool readyToContinue = true;

	protected bool postExpansionFinished = true;

	public RoomController Room => room;

	public bool StickToHalls => stickToHalls;

	public bool ReadyToContinue => readyToContinue;

	public bool PostExpansionFinished => postExpansionFinished;

	public virtual void SetRandomValues(System.Random rng)
	{
		cRNG = new System.Random(rng.Next());
	}

	public virtual void Initialize(EnvironmentController ec)
	{
		room.ec = ec;
		SetSize();
		lg.AddNewArea(room, lg.RandomRoomSpawn);
		room.GenerateTextureAtlas();
	}

	public virtual void AfterExpansion()
	{
	}

	public virtual void AfterHalls()
	{
	}

	public virtual void BeforeUpdatingTiles()
	{
	}

	public virtual void AfterUpdatingTiles()
	{
	}

	public RoomCategory GetCategory()
	{
		return roomCategory;
	}

	public void SetReferences(LevelBuilder lg)
	{
		this.lg = lg;
	}

	public void SetSize()
	{
		if (size.x == 0)
		{
			room.maxSize.x = cRNG.Next(minSize.x, maxSize.x);
			room.maxSize.z = cRNG.Next(minSize.z, maxSize.z);
			if (cRNG.Next(0, 2) == 1)
			{
				int x = room.maxSize.x;
				room.maxSize.x = room.maxSize.z;
				room.maxSize.z = x;
			}
		}
	}

	protected void SetDoorsForOppositeSides(Door doorPre)
	{
		List<Direction> list = new List<Direction>();
		foreach (Direction item in Directions.All())
		{
			room.doorDirs.Clear();
			room.doorDirs.AddRange(Directions.All());
			room.doorDirs.Remove(item);
			if (lg.FilterDoorPotents(lg.roomProximityList(room, 0), room, doorPre, oneDoorPerRoom: false, oneDirPerRoom: true).Count > 0)
			{
				list.Add(item);
			}
		}
		room.doorDirs.Clear();
		if (list.Count == 3)
		{
			foreach (Direction item2 in list)
			{
				if (!list.Contains(item2.GetOpposite()))
				{
					room.doorDirs.Add(item2);
					break;
				}
			}
			return;
		}
		if (list.Count == 4)
		{
			int index = cRNG.Next(list.Count);
			room.doorDirs.Add(list[index]);
			room.doorDirs.Add(list[index].GetOpposite());
		}
	}
}
