using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelBuilder : MonoBehaviour
{
	protected int placeholderTileVal;

	public LevelObject ld;

	public LevelAsset levelAsset;

	public ExtraLevelDataAsset extraAsset;

	public LevelDataContainer levelContainer;

	public int seed;

	public int seedOffset;

	public bool useSeed;

	public bool generateOnStart;

	public float generationDelay;

	public float mapSize;

	public Map mapPref;

	protected Map map;

	public System.Random controlledRNG;

	public EnvironmentController environmentControllerPre;

	protected EnvironmentController ec;

	public Transform navQuadPre;

	public RoomController roomControllerPre;

	public List<RoomController> rooms;

	public List<RoomController> plots;

	public List<RoomController> halls;

	public List<RoomController> specialRooms;

	protected List<RoomController> roomsToExpand;

	public List<RoomBuilder> activeRoomBuilders = new List<RoomBuilder>();

	protected List<SpecialRoomCreator> specialRoomCreators;

	protected List<RoomController> specialRoomsToExpand = new List<RoomController>();

	public List<WeightedIntVector2> potentialRoomSpawns;

	public List<Pickup> pickups;

	protected List<IntVector2> tilesToBlock = new List<IntVector2>();

	protected List<Direction> dirsToBlock = new List<Direction>();

	public Pickup pickupPre;

	public Notebook notebookPre;

	public Door nullDoorPre;

	protected List<DoorPlacement> doorPlacements = new List<DoorPlacement>();

	protected List<Door> standardDoors = new List<Door>();

	public MapTile[] mapTiles;

	public IntVector2 levelSize;

	public bool levelCreated;

	public bool levelInProgress;

	public bool doorsFinished;

	public TMP_Text debugTileInfo;

	public List<TMP_Text> debugTexts;

	protected bool updateLighting = true;

	public IntVector2 RandomRoomSpawn => WeightedSelection<IntVector2>.ControlledRandomSelectionList(WeightedIntVector2.Convert(potentialRoomSpawns), controlledRNG);

	public EnvironmentController Ec
	{
		get
		{
			return ec;
		}
		set
		{
			ec = value;
		}
	}

	public bool DoorsFinished => doorsFinished;

	public bool UpdateLighting
	{
		get
		{
			return updateLighting;
		}
		set
		{
			updateLighting = value;
		}
	}

	public void Start()
	{
		if (generateOnStart)
		{
			StartGenerate();
		}
	}

	public virtual void StartGenerate()
	{
		if (levelInProgress || levelCreated)
		{
			StopAllCoroutines();
		}
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = -1;
		AudioListener.pause = true;
		if (Singleton<CoreGameManager>.Instance.GetCamera(0) != null)
		{
			Singleton<CoreGameManager>.Instance.GetCamera(0).StopRendering(val: true);
		}
		if (ld != null)
		{
			ec.transform.name = "EC_" + Singleton<CoreGameManager>.Instance.Seed() + "_" + ld.name;
		}
		else if (levelAsset != null)
		{
			ec.transform.name = "EC_" + levelAsset.name;
		}
	}

	protected void CreateMap()
	{
		if (map != null)
		{
			UnityEngine.Object.Destroy(map.gameObject);
		}
		map = UnityEngine.Object.Instantiate(mapPref, ec.transform);
		map.tiles = new MapTile[levelSize.x, levelSize.z];
		map.foundTiles = new bool[levelSize.x, levelSize.z];
		map.size.x = levelSize.x;
		map.size.z = levelSize.z;
		ec.map = map;
	}

	public void UpdatePotentialRoomSpawns(bool stickToHalls)
	{
		potentialRoomSpawns = new List<WeightedIntVector2>();
		for (int i = ld.edgeBuffer; i < levelSize.x - ld.edgeBuffer; i++)
		{
			for (int j = ld.edgeBuffer; j < levelSize.z - ld.edgeBuffer; j++)
			{
				IntVector2 intVector = new IntVector2(i, j);
				if (!stickToHalls)
				{
					if (!ProximityCheck(intVector, RoomType.Hall, ld.hallBuffer) && !ProximityCheck(intVector, RoomType.Room, ld.roomBuffer) && !ProximityCheck(intVector, RoomType.Null, ld.edgeBuffer))
					{
						potentialRoomSpawns.Add(new WeightedIntVector2());
						potentialRoomSpawns[potentialRoomSpawns.Count - 1].selection = intVector;
						potentialRoomSpawns[potentialRoomSpawns.Count - 1].weight = 1;
					}
					continue;
				}
				List<TileController> tileNeighbors = ec.GetTileNeighbors(intVector);
				if (!(ec.TileFromPos(intVector) == null) || tileNeighbors.Count <= 0 || !FreeSpaceCheck(intVector, ld.minRoomSize.x))
				{
					continue;
				}
				bool flag = true;
				foreach (TileController item in tileNeighbors)
				{
					if (item.containsObject || item.room.category == RoomCategory.FieldTrip || item.ConstBin == 16)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					potentialRoomSpawns.Add(new WeightedIntVector2());
					potentialRoomSpawns[potentialRoomSpawns.Count - 1].selection = intVector;
					potentialRoomSpawns[potentialRoomSpawns.Count - 1].weight = WeightFromPos(intVector);
				}
			}
		}
	}

	protected int WeightFromPos(IntVector2 pos)
	{
		return 1 + Mathf.RoundToInt((0.5f - Mathf.Abs(((float)pos.x - (float)levelSize.x * 0.5f) / (float)levelSize.x) + (0.5f - Mathf.Abs(((float)pos.z - (float)levelSize.z * 0.5f) / (float)levelSize.z))) * ld.centerWeightMultiplier) + Mathf.RoundToInt(Mathf.Pow(ld.perimeterBase, ec.TilesFromPerimeter(pos, 1).Count));
	}

	public bool ProximityCheck(IntVector2 position, RoomType type, int buffer)
	{
		bool result = false;
		bool flag = false;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < buffer; i++)
		{
			if (flag)
			{
				num2++;
			}
			else
			{
				num++;
			}
			flag = !flag;
		}
		for (int j = position.x - num; j <= position.x + num2; j++)
		{
			for (int k = position.z - num; k <= position.z + num2; k++)
			{
				if (ec.ContainsCoordinates(new IntVector2(j, k)) && ec.tiles[j, k] != null && ec.tiles[j, k].room.type == type)
				{
					result = true;
				}
			}
		}
		return result;
	}

	public bool FreeSpaceCheck(IntVector2 position, int buffer)
	{
		bool flag = false;
		bool flag2 = false;
		IntVector2 intVector = default;
		IntVector2 position2 = default;
		intVector.x = 0;
		while (intVector.x > -buffer && !flag)
		{
			intVector.z = 0;
			while (intVector.z > -buffer && !flag)
			{
				for (int i = intVector.x; i < buffer + intVector.x; i++)
				{
					if (flag2)
					{
						break;
					}
					for (int j = intVector.z; j < buffer + intVector.z; j++)
					{
						if (flag2)
						{
							break;
						}
						position2.x = position.x + i;
						position2.z = position.z + j;
						if (ec.TileFromPos(position2) != null)
						{
							flag2 = true;
						}
					}
				}
				if (!flag2)
				{
					flag = true;
				}
				flag2 = false;
				intVector.z--;
			}
			intVector.x--;
		}
		return flag;
	}

	public List<IntVector2> ProximityList(IntVector2 position, int buffer)
	{
		List<IntVector2> list = new List<IntVector2>();
		for (int i = position.x - buffer; i <= position.x + buffer; i++)
		{
			for (int j = position.z - buffer; j <= position.z + buffer; j++)
			{
				list.Add(new IntVector2(i, j));
			}
		}
		return list;
	}

	public void CreateArea(List<RoomController> list, RoomType type, RoomCategory category, int value, IntVector2 position, IntVector2 maxSize, bool createTile)
	{
		list[value] = UnityEngine.Object.Instantiate(roomControllerPre, ec.transform);
		list[value].ec = ec;
		list[value].transform.position = ec.transform.position;
		list[value].type = type;
		list[value].category = category;
		list[value].value = value;
		list[value].position = position;
		list[value].size = new IntVector2(1, 1);
		list[value].maxSize = maxSize;
		list[value].transform.name = type.ToString() + "Controller(" + value + ")";
		list[value].expandable = true;
		if (createTile)
		{
			ec.CreateTile(placeholderTileVal, list[value].transform, position, list[value]);
		}
	}

	public void AddNewArea(RoomController room, IntVector2 position)
	{
		room.transform.position = ec.transform.position;
		room.position = position;
		room.size = new IntVector2(1, 1);
		ec.CreateTile(placeholderTileVal, room.transform, position, room);
	}

	protected void TextureArea(RoomController room, Texture2D wallTex, Texture2D floorTex, Texture2D ceilingTex)
	{
		room.wallTex = wallTex;
		room.floorTex = floorTex;
		room.ceilingTex = ceilingTex;
		room.GenerateTextureAtlas();
	}

	public List<Direction> GetPossibleDirections(RoomController room, int buffer)
	{
		List<Direction> list = new List<Direction>
		{
			Direction.North,
			Direction.East,
			Direction.South,
			Direction.West
		};
		IntVector2 intVector = room.position;
		IntVector2 intVector2 = room.size;
		for (int i = 0; i < list.Count; i++)
		{
			bool flag = false;
			IntVector2 intVector3 = list[i].ToIntVector2();
			for (int j = Mathf.Max(intVector2.x * intVector3.x + -1 * intVector3.x - buffer * Mathf.Abs(intVector3.z), -(buffer * Mathf.Abs(intVector3.z))); j < Mathf.Max(intVector2.x * (Mathf.Abs(intVector3.z) + intVector3.x) + buffer * Mathf.Abs(intVector3.z), 1); j++)
			{
				for (int k = Mathf.Max(intVector2.z * intVector3.z + -1 * intVector3.z - buffer * Mathf.Abs(intVector3.x), -(buffer * Mathf.Abs(intVector3.x))); k < Mathf.Max(intVector2.z * (Mathf.Abs(intVector3.x) + intVector3.z) + buffer * Mathf.Abs(intVector3.x), 1); k++)
				{
					IntVector2 coordinate = new IntVector2(intVector.x + j + intVector3.x + buffer * intVector3.x, intVector.z + k + intVector3.z + buffer * intVector3.z);
					if (!ec.ContainsCoordinates(coordinate) || ec.tiles[coordinate.x, coordinate.z] != null)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				list.RemoveAt(i);
				i--;
			}
		}
		if (room.size.x >= room.maxSize.x)
		{
			list.Remove(Direction.East);
			list.Remove(Direction.West);
		}
		if (room.size.z >= room.maxSize.z)
		{
			list.Remove(Direction.North);
			list.Remove(Direction.South);
		}
		new List<Direction>();
		List<Direction> list2 = new List<Direction>(list);
		List<Direction> list3 = new List<Direction>();
		if (list.Count > 1 && (list.Count != 2 || list[0].GetOpposite() != list[1]))
		{
			for (int l = 0; l < list.Count; l++)
			{
				Direction direction = list[l];
				list3 = new List<Direction>(list);
				list3.Remove(direction);
				switch (direction)
				{
				case Direction.North:
					intVector = room.position;
					intVector2 = room.size + direction.ToIntVector2();
					break;
				case Direction.East:
					intVector = room.position;
					intVector2 = room.size + direction.ToIntVector2();
					break;
				case Direction.South:
					intVector = room.position + direction.ToIntVector2();
					intVector2 = room.size - direction.ToIntVector2();
					break;
				case Direction.West:
					intVector = room.position + direction.ToIntVector2();
					intVector2 = room.size - direction.ToIntVector2();
					break;
				}
				for (int m = 0; m < list3.Count; m++)
				{
					bool flag = false;
					IntVector2 intVector4 = list3[m].ToIntVector2();
					for (int n = Mathf.Max(intVector2.x * intVector4.x + -1 * intVector4.x - buffer * Mathf.Abs(intVector4.z), -(buffer * Mathf.Abs(intVector4.z))); n < Mathf.Max(intVector2.x * (Mathf.Abs(intVector4.z) + intVector4.x) + buffer * Mathf.Abs(intVector4.z), 1); n++)
					{
						for (int num = Mathf.Max(intVector2.z * intVector4.z + -1 * intVector4.z - buffer * Mathf.Abs(intVector4.x), -(buffer * Mathf.Abs(intVector4.x))); num < Mathf.Max(intVector2.z * (Mathf.Abs(intVector4.x) + intVector4.z) + buffer * Mathf.Abs(intVector4.x), 1); num++)
						{
							IntVector2 coordinate2 = new IntVector2(intVector.x + n + intVector4.x + buffer * intVector4.x, intVector.z + num + intVector4.z + buffer * intVector4.z);
							if (!ec.ContainsCoordinates(coordinate2) || ec.tiles[coordinate2.x, coordinate2.z] != null)
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						list2.Remove(direction);
						break;
					}
				}
			}
			if (list2.Count > 0)
			{
				list.Clear();
				list.AddRange(list2);
			}
		}
		if (room.size.x > room.size.z && (list.Contains(Direction.North) || list.Contains(Direction.South)))
		{
			list.Remove(Direction.East);
			list.Remove(Direction.West);
		}
		else if (room.size.z > room.size.x && (list.Contains(Direction.East) || list.Contains(Direction.West)))
		{
			list.Remove(Direction.North);
			list.Remove(Direction.South);
		}
		return list;
	}

	public List<TileController> roomProximityList(RoomController room, int buffer)
	{
		List<TileController> list = new List<TileController>();
		List<Direction> list2 = new List<Direction>
		{
			Direction.North,
			Direction.East,
			Direction.South,
			Direction.West
		};
		IntVector2 position = room.position;
		IntVector2 size = room.size;
		for (int i = 0; i < list2.Count; i++)
		{
			IntVector2 intVector = list2[i].ToIntVector2();
			for (int j = Mathf.Max(size.x * intVector.x + -1 * intVector.x - buffer * Mathf.Abs(intVector.z), -(buffer * Mathf.Abs(intVector.z))); j < Mathf.Max(size.x * (Mathf.Abs(intVector.z) + intVector.x) + buffer * Mathf.Abs(intVector.z), 1); j++)
			{
				for (int k = Mathf.Max(size.z * intVector.z + -1 * intVector.z - buffer * Mathf.Abs(intVector.x), -(buffer * Mathf.Abs(intVector.x))); k < Mathf.Max(size.z * (Mathf.Abs(intVector.x) + intVector.z) + buffer * Mathf.Abs(intVector.x), 1); k++)
				{
					IntVector2 coordinate = new IntVector2(position.x + j + intVector.x + buffer * intVector.x, position.z + k + intVector.z + buffer * intVector.z);
					if (ec.ContainsCoordinates(coordinate) && ec.tiles[coordinate.x, coordinate.z] != null)
					{
						list.Add(ec.tiles[coordinate.x, coordinate.z]);
					}
				}
			}
		}
		return list;
	}

	public void ExpandArea(RoomController room, Direction direction)
	{
		IntVector2 intVector = direction.ToIntVector2();
		IntVector2 size = room.size;
		IntVector2 position = room.position;
		for (int i = Mathf.Max(size.x * intVector.x + -1 * intVector.x, 0); i < Mathf.Max(size.x * (Mathf.Abs(intVector.z) + intVector.x), 1); i++)
		{
			for (int j = Mathf.Max(size.z * intVector.z + -1 * intVector.z, 0); j < Mathf.Max(size.z * (Mathf.Abs(intVector.x) + intVector.z), 1); j++)
			{
				IntVector2 position2 = new IntVector2(position.x + i + intVector.x, position.z + j + intVector.z);
				ec.CreateTile(placeholderTileVal, room.transform, position2, room);
			}
		}
		room.position = new IntVector2(room.position.x + Mathf.Min(intVector.x, 0), room.position.z + Mathf.Min(intVector.z, 0));
		room.size += new IntVector2(Mathf.Abs(intVector.x), Mathf.Abs(intVector.z));
	}

	public void AddDoor(TileController doorTile, Door doorPre, Direction dir, bool addDirToRoom)
	{
		doorPlacements.Add(new DoorPlacement(doorTile.room, doorTile.room.doorPre, doorTile.position, dir));
		TileController tileController = ec.tiles[doorTile.position.x + dir.ToIntVector2().x, doorTile.position.z + dir.ToIntVector2().z];
		doorTile.doorHere = true;
		tileController.doorHere = true;
		doorTile.doorDirs.Add(dir);
		tileController.doorDirs.Add(dir.GetOpposite());
		if (addDirToRoom)
		{
			doorTile.room.doorDirs.Add(dir);
			tileController.room.doorDirs.Add(dir.GetOpposite());
		}
	}

	public List<TileController> FilterDoorPotents(List<TileController> list, RoomController room, Door doorPre, bool oneDoorPerRoom, bool oneDirPerRoom)
	{
		List<TileController> list2 = new List<TileController>(list);
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < list2.Count; i++)
		{
			if ((room.adjConnectedRooms.Contains(list2[i].room) & oneDoorPerRoom) || list2[i].keepBin)
			{
				list2.RemoveAt(i);
				i--;
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			if (list2[j].room.type == RoomType.Hall)
			{
				flag = true;
			}
			else if (list2[j].room.connectedToHall)
			{
				flag2 = true;
			}
		}
		if (oneDirPerRoom)
		{
			for (int k = 0; k < list2.Count; k++)
			{
				foreach (Direction doorDir in room.doorDirs)
				{
					IntVector2 intVector = list2[k].position + doorDir.GetOpposite().ToIntVector2();
					if (ec.tiles[intVector.x, intVector.z] != null && ec.tiles[intVector.x, intVector.z].room == room)
					{
						list2.RemoveAt(k);
						k--;
						break;
					}
				}
			}
		}
		if (flag)
		{
			for (int l = 0; l < list2.Count; l++)
			{
				if (list2[l].room.type != RoomType.Hall)
				{
					list2.RemoveAt(l);
					l--;
				}
			}
		}
		else if (flag2)
		{
			for (int m = 0; m < list2.Count; m++)
			{
				if (!list2[m].room.connectedToHall && !room.connectedToHall)
				{
					list2.RemoveAt(m);
					m--;
				}
			}
		}
		return list2;
	}

	public void AddRandomDoor(RoomController room, Door doorPre, bool oneDoorPerRoom, bool oneDirPerRoom)
	{
		List<TileController> list = new List<TileController>(roomProximityList(room, 0));
		if (list.Count <= 0)
		{
			return;
		}
		List<TileController> list2 = FilterDoorPotents(list, room, doorPre, oneDoorPerRoom, oneDirPerRoom);
		if (list2.Count <= 0)
		{
			return;
		}
		TileController tileController = list2[controlledRNG.Next(list2.Count)];
		tileController.doorHere = true;
		if (tileController.room.type != RoomType.Hall)
		{
			room.ConnectRooms(tileController.room);
		}
		else
		{
			room.ConnectToHall(connected: true);
		}
		room.adjConnectedRooms.Add(tileController.room);
		tileController.room.adjConnectedRooms.Add(room);
		List<Direction> list3 = new List<Direction>
		{
			Direction.North,
			Direction.East,
			Direction.South,
			Direction.West
		};
		for (int i = 0; i < list3.Count; i++)
		{
			IntVector2 intVector = list3[i].ToIntVector2();
			IntVector2 coordinate = new IntVector2(tileController.position.x + intVector.x, tileController.position.z + intVector.z);
			if (ec.ContainsCoordinates(coordinate) && ec.tiles[coordinate.x, coordinate.z] != null)
			{
				TileController tileController2 = ec.tiles[coordinate.x, coordinate.z];
				if (tileController2.TileMatches(room))
				{
					tileController2.doorHere = true;
					tileController.doorDirs.Add(list3[i]);
					tileController2.doorDirs.Add(list3[i].GetOpposite());
					tileController.room.doorDirs.Add(list3[i]);
					tileController2.room.doorDirs.Add(list3[i].GetOpposite());
					doorPlacements.Add(new DoorPlacement(room, doorPre, tileController.position + list3[i].ToIntVector2(), list3[i].GetOpposite()));
				}
			}
		}
	}

	public RoomBuilder CreateRoomBuilder(RoomController room, RoomBuilder builder)
	{
		RoomBuilder roomBuilder = UnityEngine.Object.Instantiate(builder, room.transform);
		roomBuilder.Setup(this, room, controlledRNG);
		roomBuilder.Build();
		return roomBuilder;
	}

	public void IntegrateRoomBuilder(RoomController room, RoomBuilder builder)
	{
		builder.Setup(this, room, controlledRNG);
		builder.Build();
		activeRoomBuilders.Add(builder);
	}

	protected void BuildDoorPlacement(DoorPlacement placement)
	{
		if (placement.doorPre == null)
		{
			if (placement.room.doorPre != null)
			{
				Door door = UnityEngine.Object.Instantiate(placement.room.doorPre);
				ec.SetupDoor(door, ec.tiles[placement.position.x, placement.position.z], placement.dir);
			}
			else
			{
				Door door2 = UnityEngine.Object.Instantiate(nullDoorPre);
				ec.SetupDoor(door2, ec.tiles[placement.position.x, placement.position.z], placement.dir);
			}
		}
		else
		{
			Door door3 = UnityEngine.Object.Instantiate(placement.doorPre);
			ec.SetupDoor(door3, ec.tiles[placement.position.x, placement.position.z], placement.dir);
		}
	}

	protected void AddMapTile(IntVector2 position)
	{
		TileController tileController = ec.tiles[position.x, position.z];
		if (tileController != null)
		{
			RoomController room = tileController.room;
			if (map.tiles[position.x, position.z] != null)
			{
				UnityEngine.Object.Destroy(map.tiles[position.x, position.z]);
			}
			MapTile mapTile = UnityEngine.Object.Instantiate(mapTiles[tileController.ConstBin], map.transform);
			map.tiles[position.x, position.z] = mapTile;
			map.Ec = ec;
			mapTile.position = position;
			mapTile.transform.position = new Vector3(position.x, position.z, 0f);
			switch (room.category)
			{
			case RoomCategory.Hall:
				mapTile.SpriteRenderer.color = Color.green;
				break;
			case RoomCategory.Class:
				mapTile.SpriteRenderer.color = Color.red;
				break;
			case RoomCategory.Faculty:
				mapTile.SpriteRenderer.color = Color.yellow;
				break;
			case RoomCategory.Office:
				mapTile.SpriteRenderer.color = Color.grey;
				break;
			case RoomCategory.Null:
				mapTile.SpriteRenderer.color = Color.black;
				break;
			}
		}
	}

	public List<TileController> MatchingAdjacentTiles(TileController tile)
	{
		List<TileController> list = new List<TileController>();
		for (int i = 0; i < 4; i++)
		{
			IntVector2 coordinate = tile.position + Directions.FromInt(i).ToIntVector2();
			if (ec.ContainsCoordinates(coordinate) && ec.tiles[coordinate.x, coordinate.z] != null)
			{
				TileController tileController = ec.tiles[coordinate.x, coordinate.z];
				if (tileController.room == tile.room)
				{
					list.Add(tileController);
				}
			}
		}
		return list;
	}

	public List<Direction> DirectionsToDestination(IntVector2 start, IntVector2 end)
	{
		List<Direction> list = new List<Direction>();
		if (start.x > end.x)
		{
			list.Add(Direction.West);
		}
		else if (start.x < end.x)
		{
			list.Add(Direction.East);
		}
		if (start.z > end.z)
		{
			list.Add(Direction.South);
		}
		else if (start.z < end.z)
		{
			list.Add(Direction.North);
		}
		return list;
	}

	public List<Direction> PotentialPathDirections(IntVector2 pos)
	{
		List<Direction> list = new List<Direction>();
		for (int i = 0; i < 4; i++)
		{
			IntVector2 coordinate = pos + Directions.FromInt(i).ToIntVector2();
			if (ec.ContainsCoordinates(coordinate) && ec.tiles[coordinate.x, coordinate.z] == null && DirectionSafe(pos, (Direction)i, ((Direction)i).GetOpposite()))
			{
				list.Add(Directions.FromInt(i));
			}
		}
		return list;
	}

	public Queue<IntVector2> GetRandomPath(IntVector2 start, int turnChance, out bool success, out TileController tileToConnect, out Direction connectDir)
	{
		Queue<IntVector2> queue = new Queue<IntVector2>();
		tileToConnect = null;
		connectDir = Direction.Null;
		success = false;
		List<Direction> list = new List<Direction>(PotentialPathDirections(start));
		CheckDirections(start, list, Direction.Null);
		if (list.Count > 0)
		{
			Direction direction = list[controlledRNG.Next(0, list.Count)];
			Direction opposite = direction.GetOpposite();
			IntVector2 intVector = start + direction.ToIntVector2();
			int num = 0;
			while (ec.tiles[intVector.x, intVector.z] == null)
			{
				queue.Enqueue(intVector);
				list = new List<Direction>();
				for (int i = 0; i < 4; i++)
				{
					if (Directions.FromInt(i) != opposite && Directions.FromInt(i) != direction.GetOpposite())
					{
						list.Add(Directions.FromInt(i));
					}
				}
				CheckDirections(intVector, list, opposite);
				if (list.Contains(direction))
				{
					if (list.Count > 1 && num * turnChance > controlledRNG.Next(0, 100) + 1)
					{
						list.Remove(direction);
						direction = list[controlledRNG.Next(0, list.Count)];
						num = 0;
					}
				}
				else if (list.Count > 0)
				{
					direction = list[controlledRNG.Next(0, list.Count)];
				}
				if (list.Count <= 0)
				{
					break;
				}
				intVector += direction.ToIntVector2();
				num++;
			}
			if (ec.tiles[intVector.x, intVector.z] != null && ec.tiles[intVector.x, intVector.z].room.category != RoomCategory.Buffer)
			{
				success = true;
				tileToConnect = ec.tiles[intVector.x, intVector.z];
				connectDir = direction;
			}
		}
		return queue;
	}

	public bool DirectionSafe(IntVector2 initPos, Direction dir, Direction noDir)
	{
		bool flag = false;
		IntVector2 intVector = dir.ToIntVector2();
		IntVector2 intVector2 = initPos + intVector;
		if (ec.ContainsCoordinates(intVector2) && ((ec.TileFromPos(intVector2) != null && ec.TileFromPos(intVector2).room.category != RoomCategory.Buffer) || ec.TileFromPos(intVector2) == null))
		{
			int num = Mathf.Max(0, intVector2.x * intVector.x);
			int num2 = Mathf.Max(intVector2.x, (levelSize.x - 1) * (intVector.x + Mathf.Abs(intVector.z)));
			int num3 = Mathf.Max(0, intVector2.z * intVector.z);
			int num4 = Mathf.Max(intVector2.z, (levelSize.z - 1) * (intVector.z + Mathf.Abs(intVector.x)));
			switch (noDir)
			{
			case Direction.North:
				num4 = intVector2.z;
				break;
			case Direction.East:
				num2 = intVector2.x;
				break;
			case Direction.South:
				num3 = intVector2.z;
				break;
			case Direction.West:
				num = intVector2.x;
				break;
			}
			for (int i = num; i <= num2; i++)
			{
				for (int j = num3; j <= num4; j++)
				{
					if (ec.ContainsCoordinates(new IntVector2(i, j)) && ec.tiles[i, j] != null)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	protected void CheckDirections(IntVector2 pos, List<Direction> dirs, Direction noDir)
	{
		for (int i = 0; i < dirs.Count; i++)
		{
			if (!DirectionSafe(pos, dirs[i], noDir))
			{
				dirs.RemoveAt(i);
				i--;
			}
		}
	}

	protected void CreateElevator(IntVector2 pos, Direction dir, Elevator elevatorPrefab, bool isSpawn)
	{
		Elevator elevator = UnityEngine.Object.Instantiate(elevatorPrefab, ec.transform);
		elevator.transform.localPosition = new Vector3((float)pos.x * 10f + 5f, 0f, (float)pos.z * 10f + 5f);
		if (elevator.LobbyBlocksNpcs)
		{
			IntVector2[] offset = elevator.TileGroup.offset;
			foreach (IntVector2 intVector in offset)
			{
				tilesToBlock.Add(intVector + pos + dir.ToIntVector2());
				dirsToBlock.Add(elevator.dir.GetOpposite());
			}
		}
		elevator.TileGroup.AddToTiles(pos, ec.TileFromPos(pos + dir.ToIntVector2()).room, ec, updateMaterials: true);
		elevator.Door.ec = ec;
		elevator.Door.position = pos;
		elevator.Door.bOffset = dir.GetOpposite().ToIntVector2();
		elevator.Door.direction = dir;
		elevator.IsSpawn = isSpawn;
		ec.elevators.Add(elevator);
	}

	protected void BlockTilesToBlock()
	{
		for (int i = 0; i < tilesToBlock.Count; i++)
		{
			ec.TileFromPos(tilesToBlock[i]).Block(dirsToBlock[i], block: true);
		}
	}

	public void AddSpecialRoomToExpand(RoomController room)
	{
		specialRoomsToExpand.Add(room);
	}

	public TileController[] edgeTilesNorth()
	{
		TileController[] array = new TileController[levelSize.x];
		for (int num = levelSize.z - 1; num > 0; num--)
		{
			for (int i = 0; i < levelSize.x; i++)
			{
				if (ec.tiles[i, num] != null && array[i] == null)
				{
					array[i] = ec.tiles[i, num];
				}
			}
		}
		return array;
	}

	public TileController[] edgeTilesSouth()
	{
		TileController[] array = new TileController[levelSize.x];
		for (int i = 0; i < levelSize.z; i++)
		{
			for (int j = 0; j < levelSize.x; j++)
			{
				if (ec.tiles[j, i] != null && array[j] == null)
				{
					array[j] = ec.tiles[j, i];
				}
			}
		}
		return array;
	}

	public TileController[] edgeTilesEast()
	{
		TileController[] array = new TileController[levelSize.z];
		for (int num = levelSize.x - 1; num > 0; num--)
		{
			for (int i = 0; i < levelSize.z; i++)
			{
				if (ec.tiles[num, i] != null && array[i] == null)
				{
					array[i] = ec.tiles[num, i];
				}
			}
		}
		return array;
	}

	public TileController[] edgeTilesWest()
	{
		TileController[] array = new TileController[levelSize.z];
		for (int i = 0; i < levelSize.x; i++)
		{
			for (int j = 0; j < levelSize.z; j++)
			{
				if (ec.tiles[i, j] != null && array[j] == null)
				{
					array[j] = ec.tiles[i, j];
				}
			}
		}
		return array;
	}

	public void AddItemsToRoom(RoomController room, WeightedItemObject[] itemArray, int value)
	{
		List<WeightedItemObject> list = new List<WeightedItemObject>();
		foreach (WeightedItemObject weightedItemObject in itemArray)
		{
			if (weightedItemObject.selection.cost <= value)
			{
				list.Add(weightedItemObject);
			}
		}
		while (list.Count > 0)
		{
			ItemObject itemObject = WeightedSelection<ItemObject>.ControlledRandomSelectionList(WeightedItemObject.Convert(list), controlledRNG);
			ec.CreateItem(room, itemObject, controlledRNG);
			value -= itemObject.cost;
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].selection.cost > value)
				{
					list.RemoveAt(j);
					j--;
				}
			}
		}
	}

	protected void ClearDebugText()
	{
		while (debugTexts.Count > 0)
		{
			UnityEngine.Object.Destroy(debugTexts[0]);
			debugTexts.RemoveAt(0);
		}
	}
}
