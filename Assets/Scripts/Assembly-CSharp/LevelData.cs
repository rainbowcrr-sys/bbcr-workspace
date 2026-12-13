using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelData
{
	public Vector3 spawnPoint;

	public Direction spawnDirection;

	public IntVector2 levelSize;

	public TileData[] tile;

	public ExtraLevelData extraData = new ExtraLevelData();

	public List<RoomData> rooms = new List<RoomData>();

	public List<DoorData> doors = new List<DoorData>();

	public List<ExitData> exits = new List<ExitData>();

	public List<LightSourceData> lights = new List<LightSourceData>();

	public List<TileBasedObjectData> tbos = new List<TileBasedObjectData>();

	public List<ObjectBuilderData> builders = new List<ObjectBuilderData>();

	public List<PosterData> posters = new List<PosterData>();

	public List<WindowData> windows = new List<WindowData>();

	public List<ButtonData> buttons = new List<ButtonData>();

	public List<RandomEvent> events = new List<RandomEvent>();

	public static LevelData ConvertFromAsset(LevelAsset asset)
	{
		LevelData levelData = new LevelData();
		levelData.spawnPoint = asset.spawnPoint;
		levelData.spawnDirection = asset.spawnDirection;
		levelData.levelSize = asset.levelSize;
		levelData.tile = asset.tile;
		levelData.rooms = new List<RoomData>(asset.rooms);
		foreach (RoomData room in levelData.rooms)
		{
			room.basicObjects = new List<BasicObjectData>(room.basicObjects);
			room.items = new List<ItemData>(room.items);
		}
		levelData.doors = new List<DoorData>(asset.doors);
		levelData.exits = new List<ExitData>(asset.exits);
		levelData.lights = new List<LightSourceData>(asset.lights);
		levelData.tbos = new List<TileBasedObjectData>(asset.tbos);
		levelData.builders = new List<ObjectBuilderData>(asset.builders);
		levelData.posters = new List<PosterData>(asset.posters);
		levelData.windows = new List<WindowData>(asset.windows);
		levelData.buttons = new List<ButtonData>(asset.buttons);
		levelData.events = new List<RandomEvent>(asset.events);
		return levelData;
	}

	public void ConvertToAsset(LevelAsset asset)
	{
		asset.spawnPoint = spawnPoint;
		asset.spawnDirection = spawnDirection;
		asset.levelSize = levelSize;
		asset.tile = tile;
		asset.rooms = new List<RoomData>(rooms);
		asset.doors = new List<DoorData>(doors);
		asset.exits = new List<ExitData>(exits);
		asset.lights = new List<LightSourceData>(lights);
		asset.tbos = new List<TileBasedObjectData>(tbos);
		asset.builders = new List<ObjectBuilderData>(builders);
		asset.posters = new List<PosterData>(posters);
		asset.windows = new List<WindowData>(windows);
		asset.buttons = new List<ButtonData>(buttons);
		asset.events = new List<RandomEvent>(events);
	}

	public static LevelData ConvertFromContainer(LevelDataContainer container)
	{
		LevelData levelData = new LevelData();
		levelData.spawnPoint = container.spawnPoint;
		levelData.spawnDirection = container.spawnDirection;
		levelData.levelSize = container.levelSize;
		levelData.tile = container.tile;
		levelData.extraData = container.extraData;
		levelData.rooms = new List<RoomData>(container.rooms);
		foreach (RoomData room in levelData.rooms)
		{
			room.basicObjects = new List<BasicObjectData>(room.basicObjects);
			room.items = new List<ItemData>(room.items);
		}
		levelData.doors = new List<DoorData>(container.doors);
		levelData.exits = new List<ExitData>(container.exits);
		levelData.lights = new List<LightSourceData>(container.lights);
		levelData.tbos = new List<TileBasedObjectData>(container.tbos);
		levelData.builders = new List<ObjectBuilderData>(container.builders);
		levelData.posters = new List<PosterData>(container.posters);
		levelData.windows = new List<WindowData>(container.windows);
		levelData.buttons = new List<ButtonData>(container.buttons);
		levelData.events = new List<RandomEvent>(container.events);
		return levelData;
	}

	public void ConvertToContainer(LevelDataContainer container, LevelDataContainer parent)
	{
		container.spawnPoint = spawnPoint;
		container.spawnDirection = spawnDirection;
		container.levelSize = levelSize;
		if (parent == null)
		{
			container.tile = tile;
		}
		else
		{
			List<TileData> list = new List<TileData>();
			list.AddRange(parent.tile);
			TileData[] array = tile;
			foreach (TileData tileData in array)
			{
				bool flag = true;
				foreach (TileData item in list)
				{
					if (item.pos == tileData.pos)
					{
						item.type = tileData.type;
						item.roomId = tileData.roomId;
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list.Add(tileData);
				}
			}
			container.tile = list.ToArray();
		}
		container.extraData = extraData;
		container.rooms = new List<RoomData>(rooms);
		container.doors = new List<DoorData>(doors);
		container.exits = new List<ExitData>(exits);
		container.lights = new List<LightSourceData>(lights);
		container.tbos = new List<TileBasedObjectData>(tbos);
		container.builders = new List<ObjectBuilderData>(builders);
		container.posters = new List<PosterData>(posters);
		container.windows = new List<WindowData>(windows);
		container.buttons = new List<ButtonData>(buttons);
		container.events = new List<RandomEvent>(events);
	}
}
