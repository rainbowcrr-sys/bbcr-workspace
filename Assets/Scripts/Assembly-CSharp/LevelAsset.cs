using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelAsset : ScriptableObject
{
	public Vector3 spawnPoint;

	public Direction spawnDirection;

	public IntVector2 levelSize;

	public TileData[] tile;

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
}
