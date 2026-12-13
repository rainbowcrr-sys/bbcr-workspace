using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public class EnvironmentController : MonoBehaviour
{
	public delegate void TempObstacleManagement();

	public const float tileSize = 10f;

	public const float tileOffset = 5f;

	public TileController[] tileControllerPre;

	[SerializeField]
	private MapTile[] windowMapTiles = new MapTile[4];

	private List<IntVector2> windowMapPositions = new List<IntVector2>();

	private List<Direction> windowMapDirections = new List<Direction>();

	[SerializeField]
	private TextTextureGenerator TextTextureGenerator;

	public List<PosterObject> loadedPosters = new List<PosterObject>();

	public List<Texture2D> posterTextures = new List<Texture2D>();

	public NavMeshSurface nms;

	public Transform navMeshTransform;

	private Transform _objectBase;

	[SerializeField]
	private Pickup pickupPre;

	[SerializeField]
	public TileController[,] tiles;

	private LightController[,] lightMap = new LightController[0, 0];

	public Color standardDarkLevel;

	public List<RoomController> rooms = new List<RoomController>();

	private List<List<TileController>> _trapCheckList = new List<List<TileController>>();

	private List<TileController> allTiles = new List<TileController>();

	public List<TileController> lights = new List<TileController>();

	public List<TileController> lightsToFlicker = new List<TileController>();

	private List<TileController> _reLights = new List<TileController>();

	private IEnumerator reLighter;

	private bool restoringFlickers;

	public List<Pickup> items = new List<Pickup>();

	public List<Obstacle> obstacles = new List<Obstacle>();

	private List<Fog> fogs = new List<Fog>();

	public IntVector2 levelSize;

	private IntVector2 _lightPos;

	public Vector3 spawnPoint;

	[SerializeField]
	private float height;

	private float npcSpawnBufferRadius = 75f;

	private float npcSpawnBufferWidth = 30f;

	public Quaternion spawnRotation;

	public Map map;

	public List<RoomController> offices = new List<RoomController>();

	public RoomController mainHall;

	private PlayerManager[] players = new PlayerManager[4];

	public List<Door> standardDoors = new List<Door>();

	public List<Elevator> elevators = new List<Elevator>();

	public List<Notebook> notebooks = new List<Notebook>();

	public List<Activity> activities = new List<Activity>();

	private List<NPC> npcs = new List<NPC>();

	public List<NPC> npcsToSpawn = new List<NPC>();

	public List<NPC> npcsLeftToSpawn = new List<NPC>();

	public TileController[] npcSpawnTile;

	private List<TileController> npcSpawnTiles = new List<TileController>();

	public List<ItemObject> tripItems = new List<ItemObject>();

	[SerializeField]
	private List<RandomEvent> events = new List<RandomEvent>();

	[SerializeField]
	private List<float> eventTimes = new List<float>();

	private List<RandomEvent> currentEvents = new List<RandomEvent>();

	private List<RandomEventType> currentEventTypes = new List<RandomEventType>();

	private TileController _currentTile;

	private List<TileController> _path = new List<TileController>();

	private List<TileController> _lightPath = new List<TileController>();

	public List<TileController> _neighbors = new List<TileController>();

	public List<TileController> _nullPath = new List<TileController>();

	public List<TileController> _trapNeighbors = new List<TileController>();

	public List<TileController> _nearbyTiles = new List<TileController>();

	private Heap<TileController> _openSet;

	private List<List<TileController>> _hallways = new List<List<TileController>>();

	private HashSet<TileController> _closedSet = new HashSet<TileController>();

	private List<Direction> _tileDirs = new List<Direction>();

	private MaterialPropertyBlock _tilePropertyBlock;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audBell;

	private const float eventAnnounceTime = 3f;

	[SerializeField]
	private float maxRaycast = float.PositiveInfinity;

	private List<TimeScaleModifier> timeScaleModifiers = new List<TimeScaleModifier>();

	private TimeScaleModifier pauseScale = new TimeScaleModifier();

	public TileController[] tilesToFill;

	[SerializeField]
	private bool fillOnStart;

	[SerializeField]
	private bool initializeLightsOnStart;

	private IEnumerator silentTimer;

	private float silentTime;

	private float surpassedGameTime;

	private float surpassedRealTime;

	public int notebookTotal;

	private bool silent;

	private bool updateNavigation;

	private bool freezeNavigationUpdates;

	private bool active;

	private bool flickerLights;

	public bool angerOnSpawn;

	private Color lighting = Color.white;

	public LightMode lightMode;

	public bool lightingOverride;

	public float flickerSpeed = 0.1f;

	private float flickerDelay;

	public TempObstacleManagement tempOpenWindows;

	public TempObstacleManagement tempCloseWindows;

	public float NpcTimeScale
	{
		get
		{
			float num = 1f;
			for (int i = 0; i < timeScaleModifiers.Count; i++)
			{
				num *= timeScaleModifiers[i].npcTimeScale;
			}
			return num;
		}
	}

	public float EnvironmentTimeScale
	{
		get
		{
			float num = 1f;
			for (int i = 0; i < timeScaleModifiers.Count; i++)
			{
				num *= timeScaleModifiers[i].environmentTimeScale;
			}
			return num;
		}
	}

	public List<NPC> Npcs => npcs;

	public float MaxRaycast
	{
		get
		{
			return maxRaycast;
		}
		set
		{
			maxRaycast = value;
		}
	}

	public PlayerManager[] Players => players;

	public bool Active
	{
		get
		{
			return active;
		}
		set
		{
			active = value;
		}
	}

	public int EventsCount => events.Count;

	public float Height => height;

	public float SurpassedGameTime => surpassedGameTime;

	public float SurpassedRealTime => surpassedRealTime;

	public List<RandomEventType> CurrentEventTypes => currentEventTypes;

	private void Awake()
	{
		pauseScale.npcTimeScale = 0f;
		pauseScale.environmentTimeScale = 0f;
		_tilePropertyBlock = new MaterialPropertyBlock();
	}

	private void Update()
	{
		surpassedGameTime += Time.deltaTime * EnvironmentTimeScale;
		surpassedRealTime += Time.unscaledDeltaTime;
		if (updateNavigation)
		{
			updateNavigation = false;
			for (int i = 0; i < npcs.Count; i++)
			{
				if (npcs[i].Navigator.enabled)
				{
					npcs[i].Navigator.CheckPath();
				}
			}
		}
		if (!flickerLights)
		{
			return;
		}
		if (flickerDelay <= 0f)
		{
			if (lightsToFlicker.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, lightsToFlicker.Count);
				SetLight(!lightsToFlicker[index].lightOn, lightsToFlicker[index]);
			}
			flickerDelay = flickerSpeed;
		}
		else
		{
			flickerDelay -= Time.deltaTime * EnvironmentTimeScale;
		}
	}

	private void Start()
	{
		if (fillOnStart)
		{
			LoadSerializedTiles();
		}
		if (initializeLightsOnStart)
		{
			InitializeLighting();
			LoadExistingLights();
		}
		UpdateFog();
	}

	public void InitializeHeap()
	{
		_openSet = new Heap<TileController>(levelSize.x * levelSize.z);
	}

	public void SetSpawn(Vector3 position, Quaternion rotation)
	{
		spawnPoint = position + Vector3.up * 5f;
		spawnRotation = rotation;
	}

	public void LoadSerializedTiles()
	{
		tiles = new TileController[levelSize.x, levelSize.z];
		TileController[] array = tilesToFill;
		foreach (TileController tileController in array)
		{
			tiles[tileController.position.x, tileController.position.z] = tileController;
		}
		InitializeHeap();
	}

	public void BuildNavMesh()
	{
		nms.BuildNavMesh();
	}

	public void CreateTile(int tileBin, Transform parent, IntVector2 position, RoomController room)
	{
		CreateTile(tileBin, parent, position, room, destroyExisting: false);
	}

	public void CreateTile(int tileBin, Transform parent, IntVector2 position, RoomController room, bool destroyExisting)
	{
		if (tiles[position.x, position.z] != null)
		{
			if (!destroyExisting)
			{
				SwapTile(position, tileBin);
				return;
			}
			DestroyTile(position, tiles[position.x, position.z]);
		}
		tiles[position.x, position.z] = UnityEngine.Object.Instantiate(tileControllerPre[tileBin], parent);
		TileController tileController = tiles[position.x, position.z];
		tileController.transform.localPosition = new Vector3(position.x * 10 + 5, 0f, position.z * 10 + 5);
		tileController.position = position;
		tileController.room = room;
		tileController.room.AddTile(tileController);
		tileController.SetBase(room.baseMat);
	}

	public void DestroyTile(IntVector2 position, TileController tile)
	{
		tiles[position.x, position.z] = null;
		tile.room.RemoveTile(tile);
		UnityEngine.Object.Destroy(tile.gameObject);
	}

	public void SwapTile(IntVector2 position, int tileType)
	{
		RoomController room = tiles[position.x, position.z].room;
		TileController tileController = tiles[position.x, position.z];
		int navBin = tiles[position.x, position.z].NavBin;
		bool keepBin = tiles[position.x, position.z].keepBin;
		bool doorHere = tileController.doorHere;
		bool containsObject = tileController.containsObject;
		bool flag = tileController.silent;
		bool excludeFromOpen = tileController.excludeFromOpen;
		bool offLimits = tileController.offLimits;
		List<Direction> doorDirs = tileController.doorDirs;
		_objectBase = null;
		if (tileController.HasObjectBase)
		{
			_objectBase = tileController.ObjectBase;
			_objectBase.SetParent(null);
		}
		DestroyTile(position, tiles[position.x, position.z]);
		CreateTile(tileType, room.transform, position, room);
		tileController = tiles[position.x, position.z];
		tileController.doorHere = doorHere;
		tileController.containsObject = containsObject;
		tileController.silent = flag;
		tileController.doorDirs = doorDirs;
		tileController.excludeFromOpen = excludeFromOpen;
		tileController.offLimits = offLimits;
		if (keepBin)
		{
			tileController.NavBin = navBin;
		}
		tileController.keepBin = keepBin;
		tileController.offLimits = offLimits;
		if (_objectBase != null)
		{
			tileController.ObjectBase = _objectBase;
			_objectBase.SetParent(tileController.transform);
		}
	}

	public void UpdateTile(IntVector2 position)
	{
		int num = 0;
		TileController tileController = tiles[position.x, position.z];
		List<Direction> list = new List<Direction>();
		if (tileController.keepBin)
		{
			num = tileController.ConstBin;
		}
		else
		{
			List<Direction> list2 = new List<Direction>
			{
				Direction.North,
				Direction.East,
				Direction.South,
				Direction.West
			};
			RoomController room = tiles[position.x, position.z].room;
			for (int i = 0; i < list2.Count; i++)
			{
				IntVector2 intVector = list2[i].ToIntVector2();
				IntVector2 coordinate = new IntVector2(position.x + intVector.x, position.z + intVector.z);
				if (ContainsCoordinates(coordinate) && tiles[coordinate.x, coordinate.z] != null)
				{
					RoomController room2 = tiles[coordinate.x, coordinate.z].room;
					TileController tileController2 = tiles[coordinate.x, coordinate.z];
					if ((room != room2 && (!tileController.doorHere || !tileController.doorDirs.Contains(list2[i]))) || (Directions.ClosedDirectionsFromBin(tileController2.ConstBin).Contains(list2[i].GetOpposite()) && (!tileController.doorHere || !tileController.doorDirs.Contains(list2[i]))) || tileController2.ConstBin == 16)
					{
						num += 1 << i;
					}
					else if (tileController.doorHere && tileController.doorDirs.Contains(list2[i]) && !tileController.doorDirsSpace.Contains(list2[i]))
					{
						list.Add(list2[i]);
					}
				}
				else
				{
					num += 1 << i;
				}
			}
		}
		SwapTile(position, num);
	}

	public void ConnectTiles(IntVector2 position, Direction dir, bool keepContents)
	{
		TileController tileController = TileFromPos(position);
		TileController tileController2 = TileFromPos(position + dir.ToIntVector2());
		bool flag = false;
		bool flag2 = false;
		if (keepContents && tileController.HasPoster)
		{
			tileController.mesh.GetPropertyBlock(_tilePropertyBlock);
			flag = true;
		}
		if (tileController.ConstBin.ContainsDirection(dir))
		{
			CreateTile(tileController.ConstBin - (1 << (int)dir), tileController.room.transform, tileController.position, tileController.room);
		}
		tileController = TileFromPos(position);
		if (flag)
		{
			tileController.PrepareForPoster();
			tileController.mesh.SetPropertyBlock(_tilePropertyBlock);
		}
		if (keepContents && tileController2.HasPoster)
		{
			tileController2.mesh.GetPropertyBlock(_tilePropertyBlock);
			flag2 = true;
		}
		if (ContainsCoordinates(position + dir.ToIntVector2()))
		{
			if (tileController2.ConstBin.ContainsDirection(dir.GetOpposite()))
			{
				CreateTile(tileController2.ConstBin - (1 << (int)dir.GetOpposite()), tileController2.room.transform, tileController2.position, tileController2.room);
			}
			tileController2 = TileFromPos(position + dir.ToIntVector2());
			if (flag2)
			{
				tileController2.PrepareForPoster();
				tileController2.mesh.SetPropertyBlock(_tilePropertyBlock);
			}
		}
		else
		{
			UnityEngine.Debug.LogWarning("Failed to connect tile at " + position.x + "," + position.z + " to the tile " + dir.ToString() + " of it because that is out of bounds. Target tile was still opened in the desired direction.");
		}
	}

	public void CloseTile(IntVector2 position, Direction dir)
	{
		TileController tileController = TileFromPos(position);
		if (!tileController.ConstBin.ContainsDirection(dir))
		{
			CreateTile(tileController.ConstBin + (1 << (int)dir), tileController.room.transform, tileController.position, tileController.room);
		}
	}

	public void CloseSurroundingTiles(IntVector2 position)
	{
		foreach (Direction item in Directions.All())
		{
			IntVector2 intVector = position + item.ToIntVector2();
			if (ContainsCoordinates(intVector) && tiles[intVector.x, intVector.z] != null)
			{
				CloseTile(intVector, item.GetOpposite());
			}
		}
	}

	public bool BuildPoster(PosterObject poster, TileController tile, Direction dir)
	{
		return BuildPoster(poster, tile, dir, allowMultiPoster: true);
	}

	public bool BuildPoster(PosterObject poster, TileController tile, Direction dir, bool allowMultiPoster)
	{
		if (allowMultiPoster && poster.multiPosterArray.Length > 1)
		{
			return BuildMultiPoster(poster, tile, dir);
		}
		if (poster.baseTexture != null)
		{
			if (poster.textData.Length != 0)
			{
				for (int i = 0; i < loadedPosters.Count; i++)
				{
					if (loadedPosters[i] == poster)
					{
						tile.AddPoster(dir, posterTextures[i]);
						return false;
					}
				}
				posterTextures.Add(TextTextureGenerator.GenerateTextTexture(poster));
				loadedPosters.Add(poster);
				tile.AddPoster(dir, posterTextures[posterTextures.Count - 1]);
				return true;
			}
			tile.AddPoster(dir, poster.baseTexture);
			return false;
		}
		UnityEngine.Debug.Log("Poster " + poster.name + " using outdated material. Update to use texture.");
		tile.AddPoster(dir, poster.GetMaterial(0).mainTexture);
		return false;
	}

	public bool BuildPoster(PosterObject poster, TileController tile, Direction dir, System.Random rng)
	{
		if (poster.multiPosterArray.Length > 1)
		{
			return BuildMultiPoster(poster, tile, dir, rng);
		}
		if (poster.baseTexture != null)
		{
			if (poster.textData.Length != 0)
			{
				for (int i = 0; i < loadedPosters.Count; i++)
				{
					if (loadedPosters[i] == poster)
					{
						tile.AddPoster(dir, posterTextures[i]);
						return false;
					}
				}
				posterTextures.Add(TextTextureGenerator.GenerateTextTexture(poster));
				loadedPosters.Add(poster);
				tile.AddPoster(dir, posterTextures[posterTextures.Count - 1]);
				return true;
			}
			tile.AddPoster(dir, poster.baseTexture);
			return false;
		}
		UnityEngine.Debug.Log("Poster " + poster.name + " using outdated material. Update to use texture.");
		tile.AddPoster(dir, poster.GetMaterial(0).mainTexture);
		return false;
	}

	public List<TileController> TilesLeftToRight(TileController tile, Direction dir)
	{
		Direction direction = Direction.Null;
		Direction direction2 = Direction.Null;
		switch (dir)
		{
		case Direction.North:
			direction = Direction.West;
			direction2 = Direction.East;
			break;
		case Direction.East:
			direction = Direction.North;
			direction2 = Direction.South;
			break;
		case Direction.South:
			direction = Direction.East;
			direction2 = Direction.West;
			break;
		case Direction.West:
			direction = Direction.South;
			direction2 = Direction.North;
			break;
		}
		IntVector2 position = tile.position;
		TileController tileController = tiles[position.x, position.z];
		TileController tileController2 = tileController;
		while (tileController != null && tileController.room == tile.room && !tileController.WallCovered(dir))
		{
			tileController2 = tileController;
			if (!Directions.OpenDirectionsFromBin(tileController.ConstBin).Contains(direction))
			{
				break;
			}
			position += direction.ToIntVector2();
			tileController = tiles[position.x, position.z];
		}
		List<TileController> list = new List<TileController>();
		tileController = tileController2;
		position = tileController2.position;
		while (tileController != null && tileController.room == tile.room && !tileController.WallCovered(dir))
		{
			list.Add(tileController);
			if (!Directions.OpenDirectionsFromBin(tileController.ConstBin).Contains(direction2))
			{
				break;
			}
			position += direction2.ToIntVector2();
			tileController = tiles[position.x, position.z];
		}
		return list;
	}

	protected bool BuildMultiPoster(PosterObject poster, TileController tile, Direction dir)
	{
		bool flag = false;
		List<TileController> list = TilesLeftToRight(tile, dir);
		if (poster.multiPosterArray.Length <= list.Count)
		{
			_ = list.Count;
			_ = poster.multiPosterArray.Length;
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				if (tile == list[i])
				{
					num = i;
					break;
				}
			}
			for (int j = 0; j < poster.multiPosterArray.Length && j + num < list.Count; j++)
			{
				flag = BuildPoster(poster.multiPosterArray[j], list[j + num], dir, allowMultiPoster: false) | flag;
			}
		}
		return flag;
	}

	protected bool BuildMultiPoster(PosterObject poster, TileController tile, Direction dir, System.Random rng)
	{
		bool flag = false;
		List<TileController> list = TilesLeftToRight(tile, dir);
		if (poster.multiPosterArray.Length <= list.Count)
		{
			int maxValue = list.Count - poster.multiPosterArray.Length + 1;
			int num = rng.Next(0, maxValue);
			for (int i = 0; i < poster.multiPosterArray.Length && i + num < list.Count; i++)
			{
				flag = BuildPoster(poster.multiPosterArray[i], list[i + num], dir, allowMultiPoster: false) | flag;
			}
		}
		return flag;
	}

	public void BuildWindow(TileController tile, Direction dir, WindowObject wObject)
	{
		BuildWindow(tile, dir, wObject, keepContents: false, editorMode: false);
	}

	public void BuildWindow(TileController tile, Direction dir, WindowObject wObject, bool keepContents, bool editorMode)
	{
		if (!ContainsCoordinates(tile.position + dir.ToIntVector2()))
		{
			return;
		}
		TileController tileController = TileFromPos(tile.position + dir.ToIntVector2());
		if (tileController != null && Directions.ClosedDirectionsFromBin(tileController.ConstBin).Contains(dir.GetOpposite()) && tileController.ConstBin != 16)
		{
			IntVector2 position = tile.position;
			Window window = UnityEngine.Object.Instantiate(wObject.windowPre, tile.room.transform);
			if (!editorMode)
			{
				ConnectTiles(tile.position, dir, keepContents);
				TileController tileController2 = TileFromPos(position);
				window.Initialize(this, tile.position, dir, wObject);
				tileController2.containsWallObject = true;
				tileController = TileFromPos(tile.position + dir.ToIntVector2());
				tileController.containsWallObject = true;
				windowMapPositions.Add(tile.position);
				windowMapDirections.Add(dir);
			}
			else
			{
				window.transform.position = tile.transform.position;
				window.transform.rotation = dir.ToRotation();
			}
		}
	}

	public void AddWindowsToMap()
	{
		for (int i = 0; i < windowMapPositions.Count; i++)
		{
			UnityEngine.Object.Instantiate(windowMapTiles[(int)windowMapDirections[i]], map.tiles[windowMapPositions[i].x, windowMapPositions[i].z].transform).gameObject.SetActive(value: true);
			UnityEngine.Object.Instantiate(windowMapTiles[(int)windowMapDirections[i].GetOpposite()], map.tiles[windowMapPositions[i].x + windowMapDirections[i].ToIntVector2().x, windowMapPositions[i].z + windowMapDirections[i].ToIntVector2().z].transform).gameObject.SetActive(value: true);
		}
	}

	public bool ContainsCoordinates(IntVector2 coordinate)
	{
		if (coordinate.x >= 0 && coordinate.x < levelSize.x && coordinate.z >= 0)
		{
			return coordinate.z < levelSize.z;
		}
		return false;
	}

	public void FindPath(TileController startTile, TileController targetTile, PathType pathType, out List<TileController> path, out bool success)
	{
		_openSet.Clear();
		_closedSet.Clear();
		_openSet.Add(startTile);
		if (startTile == null || targetTile == null)
		{
			success = false;
			path = null;
			return;
		}
		while (_openSet.Count > 0)
		{
			_currentTile = _openSet.RemoveFirst();
			_closedSet.Add(_currentTile);
			if (_currentTile == targetTile)
			{
				path = GetPath(startTile, targetTile);
				success = true;
				return;
			}
			GetNavNeighbors(_currentTile, _neighbors, pathType);
			foreach (TileController neighbor in _neighbors)
			{
				if (_closedSet.Contains(neighbor))
				{
					continue;
				}
				int num = _currentTile.gCost + GetDistance(_currentTile, neighbor);
				if (num < neighbor.gCost || !_openSet.Contains(neighbor))
				{
					neighbor.gCost = num;
					neighbor.hCost = GetDistance(neighbor, targetTile);
					neighbor.parent = _currentTile;
					if (!_openSet.Contains(neighbor))
					{
						_openSet.Add(neighbor);
					}
				}
			}
		}
		path = null;
		success = false;
	}

	public int NavigableDistance(TileController start, TileController end, PathType pathType)
	{
		FindPath(start, end, pathType, out _lightPath, out var success);
		if (success)
		{
			return _lightPath.Count;
		}
		return -1;
	}

	public int NavigableDistance(Vector3 startPos, Vector3 endPos, PathType pathType)
	{
		return NavigableDistance(TileFromPos(startPos), TileFromPos(endPos), pathType);
	}

	public bool CheckPath(TileController startTile, TileController targetTile, PathType pathType)
	{
		FindPath(startTile, targetTile, pathType, out _nullPath, out var success);
		return success;
	}

	private List<TileController> GetPath(TileController startTile, TileController targetTile)
	{
		_path.Clear();
		TileController tileController = targetTile;
		while (tileController != startTile)
		{
			_path.Add(tileController);
			tileController = tileController.parent;
		}
		_path.Add(tileController);
		_path.Reverse();
		return _path;
	}

	public void FindLoop(TileController tile, Direction directionA, Direction directionB, out List<TileController> finalList)
	{
		if (!TrapCheck(tile))
		{
			int navBin = tile.NavBin;
			TileController startTile = TileFromPos(tile.position + directionA.ToIntVector2());
			TileController targetTile = TileFromPos(tile.position + directionB.ToIntVector2());
			tile.NavBin = 15;
			finalList = GetPath(startTile, targetTile);
			tile.NavBin = navBin;
		}
		else
		{
			finalList = new List<TileController>();
		}
	}

	public void TempOpenWindows()
	{
		tempOpenWindows?.Invoke();
	}

	public void TempCloseWindows()
	{
		tempCloseWindows?.Invoke();
	}

	public void InitializeLighting()
	{
		lightMap = new LightController[levelSize.x, levelSize.z];
		IntVector2 pos = default;
		for (int i = 0; i < levelSize.x; i++)
		{
			for (int j = 0; j < levelSize.z; j++)
			{
				lightMap[i, j] = new LightController();
				lightMap[i, j].Initialize(this);
				pos.x = i;
				pos.z = j;
				Singleton<CoreGameManager>.Instance.UpdateLighting(standardDarkLevel, pos);
			}
		}
	}

	public void LoadExistingLights()
	{
		for (int i = 0; i < levelSize.x; i++)
		{
			for (int j = 0; j < levelSize.z; j++)
			{
				if (tiles[i, j] != null && tiles[i, j].hasLight)
				{
					GenerateLight(tiles[i, j], tiles[i, j].lightColor, tiles[i, j].lightStrength);
				}
			}
		}
	}

	public void GenerateLight(TileController tile, Color color, int strength)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		tile.hasLight = true;
		tile.lightOn = true;
		tile.lightStrength = strength;
		tile.lightColor = color;
		for (int i = -tile.lightStrength; i <= tile.lightStrength; i++)
		{
			for (int j = -tile.lightStrength; j <= tile.lightStrength; j++)
			{
				_lightPos.x = i + tile.position.x;
				_lightPos.z = j + tile.position.z;
				if (Mathf.Abs(tile.position.x - _lightPos.x) + Mathf.Abs(tile.position.z - _lightPos.z) < tile.lightStrength && ContainsCoordinates(_lightPos) && tiles[_lightPos.x, _lightPos.z] != null)
				{
					int num = NavigableDistance(tile, tiles[_lightPos.x, _lightPos.z], PathType.Const) - 1;
					if (num > -1 && num <= tile.lightStrength)
					{
						lightMap[_lightPos.x, _lightPos.z].AddSource(tile, num);
						Singleton<CoreGameManager>.Instance.UpdateLighting(lightMap[_lightPos.x, _lightPos.z].Color, _lightPos);
					}
				}
			}
		}
		if (!tile.permanentLight)
		{
			lights.Add(tile);
		}
		stopwatch.Stop();
	}

	public void Restore()
	{
		IntVector2 pos = default;
		for (int i = 0; i < levelSize.x; i++)
		{
			for (int j = 0; j < levelSize.z; j++)
			{
				pos.x = i;
				pos.z = j;
				Singleton<CoreGameManager>.Instance.UpdateLighting(lightMap[i, j].Color, pos);
			}
		}
		UpdateFog();
	}

	public void SetLight(bool on, TileController tile)
	{
		if (!tile.hasLight || lightingOverride)
		{
			return;
		}
		tile.lightOn = on;
		for (int i = -tile.lightStrength; i <= tile.lightStrength; i++)
		{
			for (int j = -tile.lightStrength; j <= tile.lightStrength; j++)
			{
				_lightPos.x = i + tile.position.x;
				_lightPos.z = j + tile.position.z;
				if (Mathf.Abs(tile.position.x - _lightPos.x) + Mathf.Abs(tile.position.z - _lightPos.z) < tile.lightStrength && ContainsCoordinates(_lightPos) && tiles[_lightPos.x, _lightPos.z] != null)
				{
					lightMap[_lightPos.x, _lightPos.z].UpdateLighting();
					Singleton<CoreGameManager>.Instance.UpdateLighting(lightMap[_lightPos.x, _lightPos.z].Color, _lightPos);
				}
			}
		}
	}

	public void SetAllLights(bool on)
	{
		foreach (TileController light in lights)
		{
			SetLight(on, light);
		}
	}

	private IEnumerator SweepLights(bool on)
	{
		float time = 0.2f;
		for (int x = 0; x < levelSize.x; x++)
		{
			for (int i = 0; i < levelSize.z; i++)
			{
				if (tiles[x, i] != null && tiles[x, i].hasLight && !tiles[x, i].permanentLight)
				{
					SetLight(on, tiles[x, i]);
				}
			}
			while (time > 0f)
			{
				time -= Time.deltaTime;
				yield return null;
			}
			time = 0.2f;
			yield return null;
		}
	}

	public void AddFog(Fog fog)
	{
		if (!fogs.Contains(fog))
		{
			fogs.Add(fog);
			UpdateFog();
		}
	}

	public void RemoveFog(Fog fog)
	{
		fogs.Remove(fog);
		UpdateFog();
	}

	public void UpdateFog()
	{
		if (fogs.Count > 0)
		{
			Fog fog = fogs[0];
			Shader.SetGlobalInt("_FogActive", 1);
			for (int i = 0; i < fogs.Count; i++)
			{
				if (fogs[i].priority > fog.priority)
				{
					fog = fogs[i];
				}
				else if (fogs[i].priority == fog.priority && fogs[i].startDist < fog.startDist)
				{
					fog = fogs[i];
				}
			}
			Shader.SetGlobalColor("_FogColor", fog.color);
			Shader.SetGlobalFloat("_FogStartDistance", fog.startDist);
			Shader.SetGlobalFloat("_FogMaxDistance", fog.maxDist);
			Shader.SetGlobalFloat("_FogStrength", fog.strength);
		}
		else
		{
			Shader.SetGlobalFloat("_FogStrength", 0f);
			Shader.SetGlobalInt("_FogActive", 0);
		}
	}

	public bool TrapCheck(TileController tile)
	{
		return TrapCheck(tile, checkAllPaths: false, out _trapCheckList);
	}

	public bool TrapCheck(TileController tile, bool checkAllPaths, out List<List<TileController>> paths)
	{
		paths = new List<List<TileController>>();
		bool flag = false;
		int navBin = tile.NavBin;
		GetNavNeighbors(tile, _trapNeighbors, PathType.Nav);
		tile.NavBin = 15;
		for (int i = 0; i < _trapNeighbors.Count; i++)
		{
			if (!checkAllPaths && flag)
			{
				break;
			}
			for (int j = 0; j < _trapNeighbors.Count; j++)
			{
				if (!checkAllPaths && flag)
				{
					break;
				}
				if (!CheckPath(_trapNeighbors[i], _trapNeighbors[j], PathType.Nav))
				{
					tile.NavBin = navBin;
					UnityEngine.Debug.LogWarning("Potential trap detected at " + tile.position.x + "," + tile.position.z);
					flag = true;
				}
			}
		}
		tile.NavBin = navBin;
		return flag;
	}

	public void SpawnNPCs()
	{
		npcSpawnTiles.Clear();
		npcSpawnTiles.AddRange(npcSpawnTile);
		npcsLeftToSpawn.Clear();
		npcsLeftToSpawn.AddRange(npcsToSpawn);
		StartCoroutine(NPCSpawner());
	}

	private IEnumerator NPCSpawner()
	{
		while (npcsLeftToSpawn.Count > 0)
		{
			if (Singleton<CoreGameManager>.Instance.GetPlayer(0) != null)
			{
				Vector3 position = Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position;
				for (int i = 0; i < npcsLeftToSpawn.Count; i++)
				{
					Vector3 position2 = TileFromPos(npcSpawnTiles[i].position).transform.position;
					if (npcsLeftToSpawn[i].IgnorePlayerOnSpawn || (Vector3.Distance(position2, position) > npcSpawnBufferRadius && (position2.x > position.x + npcSpawnBufferWidth / 2f || position2.x < position.x - npcSpawnBufferWidth / 2f) && (position2.z > position.z + npcSpawnBufferWidth / 2f || position2.z < position.z - npcSpawnBufferWidth / 2f)))
					{
						SpawnNPC(npcsLeftToSpawn[i], npcSpawnTiles[i].position);
						if (npcsLeftToSpawn[i].Character == Character.Baldi && angerOnSpawn)
						{
							Singleton<BaseGameManager>.Instance.AngerBaldi(Singleton<BaseGameManager>.Instance.NotebookAngerVal);
						}
						if (npcsLeftToSpawn[i].Character == Character.Principal && Singleton<CoreGameManager>.Instance.lightsOut)
						{
							Singleton<CoreGameManager>.Instance.lanternMode.AddSource(npcs[npcs.Count - 1].transform, 4f, Color.white);
						}
						npcsLeftToSpawn.RemoveAt(i);
						npcSpawnTiles.RemoveAt(i);
						i--;
					}
				}
			}
			yield return null;
		}
	}

	public void SpawnNPC(NPC npc, IntVector2 position)
	{
		NPC nPC = UnityEngine.Object.Instantiate(npc, base.transform);
		npcs.Add(nPC);
		nPC.ec = this;
		nPC.Navigator.ec = this;
		nPC.transform.localPosition = new Vector3((float)position.x * 10f + 5f, 5f, (float)position.z * 10f + 5f);
		nPC.Initialize();
		nPC.gameObject.SetActive(value: true);
		for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
		{
			nPC.players.Add(Singleton<CoreGameManager>.Instance.GetPlayer(i));
		}
	}

	public TileController TileFromPos(IntVector2 position)
	{
		if (ContainsCoordinates(position))
		{
			return tiles[position.x, position.z];
		}
		int num = position.x;
		int num2 = position.z;
		if (position.x >= levelSize.x)
		{
			num = levelSize.x - 1;
		}
		else if (position.x < 0)
		{
			num = 0;
		}
		if (position.z >= levelSize.z)
		{
			num2 = levelSize.z - 1;
		}
		else if (position.z < 0)
		{
			num2 = 0;
		}
		return tiles[num, num2];
	}

	public TileController TileFromPos(Vector3 position)
	{
		return TileFromPos(IntVector2.GetGridPosition(position));
	}

	public TileController ClosestTileFromPos(IntVector2 position)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 1;
		int num4 = 0;
		int num5 = 1;
		int num6 = 0;
		IntVector2 intVector = default;
		TileController tileController = TileFromPos(position);
		while ((tileController == null || (tileController != null && tileController.ConstBin == 16)) && num6 < levelSize.x * levelSize.z)
		{
			intVector.x = num2;
			intVector.z = num4;
			tileController = TileFromPos(position + intVector);
			if (ContainsCoordinates(position + intVector))
			{
				num6++;
			}
			if (num2 == 0 && num4 == num)
			{
				num++;
				num4 = num;
			}
			if (Mathf.Abs(num2) >= num)
			{
				num3 *= -1;
			}
			if (Mathf.Abs(num4) >= num)
			{
				num5 *= -1;
			}
			num2 += num3;
			num4 += num5;
		}
		return tileController;
	}

	public List<TileController> AllTiles()
	{
		List<TileController> list = new List<TileController>();
		IntVector2 position = default;
		for (int i = 0; i < levelSize.x; i++)
		{
			for (int j = 0; j < levelSize.z; j++)
			{
				position.x = i;
				position.z = j;
				TileController tileController = TileFromPos(position);
				if (tileController != null)
				{
					list.Add(tileController);
				}
			}
		}
		return list;
	}

	public TileController RandomTile(bool includeOffLimits, bool includeWithObjects, bool checkForObstruction)
	{
		AllTilesNoGarbage(includeOffLimits, includeWithObjects);
		if (allTiles.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, allTiles.Count);
			if (checkForObstruction)
			{
				bool flag = false;
				while (!flag && allTiles.Count > 0)
				{
					if (TileObstructed(allTiles[index]))
					{
						allTiles.RemoveAt(index);
						if (allTiles.Count > 0)
						{
							index = UnityEngine.Random.Range(0, allTiles.Count);
						}
					}
					else
					{
						flag = true;
					}
				}
			}
			if (allTiles.Count > 0)
			{
				return allTiles[index];
			}
			return null;
		}
		return null;
	}

	public bool TileObstructed(TileController tile)
	{
		return Physics.CheckSphere(tile.transform.position + Vector3.up * 5f, 3f, 5, QueryTriggerInteraction.Ignore);
	}

	public List<TileController> TilesFromPerimeter(IntVector2 center, int size)
	{
		IntVector2 position = default;
		List<TileController> list = new List<TileController>();
		for (int i = -size; i < size + 1; i++)
		{
			for (int j = -size; j < size + 1; j++)
			{
				if (Mathf.Abs(i) == size || Mathf.Abs(j) == size)
				{
					position.x = i + center.x;
					position.z = j + center.z;
					if (TileFromPos(position) != null)
					{
						list.Add(TileFromPos(position));
					}
				}
			}
		}
		return list;
	}

	public void GetNavNeighbors(TileController tile, List<TileController> list, PathType pathType)
	{
		list.Clear();
		for (int i = 0; i < 4; i++)
		{
			if (tile.Navigable(Directions.FromInt(i), pathType) && ContainsCoordinates(tile.position + Directions.Vectors[i]) && TileFromPos(tile.position + Directions.Vectors[i]) != null)
			{
				list.Add(TileFromPos(tile.position + Directions.Vectors[i]));
			}
		}
	}

	public List<TileController> GetTileNeighbors(IntVector2 position)
	{
		List<TileController> list = new List<TileController>();
		for (int i = 0; i < 4; i++)
		{
			if (TileFromPos(position + ((Direction)i).ToIntVector2()) != null)
			{
				list.Add(TileFromPos(position + ((Direction)i).ToIntVector2()));
			}
		}
		return list;
	}

	public int GetDistance(TileController tileA, TileController tileB)
	{
		int num = Mathf.Abs(tileA.position.x - tileB.position.x);
		int num2 = Mathf.Abs(tileA.position.z - tileB.position.z);
		if (num > num2)
		{
			return 14 * num2 + 10 * (num - num2);
		}
		return 14 * num + 10 * (num2 - num);
	}

	public void SetElevators(bool enable)
	{
		if (enable)
		{
			foreach (Elevator elevator in elevators)
			{
				elevator.Door.Open(cancelTimer: true, makeNoise: false);
				elevator.ColliderGroup.Enable(enable: true);
			}
			return;
		}
		foreach (Elevator elevator2 in elevators)
		{
			elevator2.Door.Shut();
			elevator2.ColliderGroup.Enable(enable: false);
		}
	}

	public void AddNotebook(Notebook book)
	{
		notebooks.Add(book);
	}

	public void AddActivity(Activity activity)
	{
		if (!activities.Contains(activity))
		{
			activities.Add(activity);
		}
	}

	public void AddEvent(RandomEvent randomEvent, float time)
	{
		events.Add(randomEvent);
		eventTimes.Add(time);
	}

	public void RandomizeEvents(int numberOfEvents, float initialGap, float minGap, float maxGap, System.Random cRng)
	{
		List<RandomEvent> list = new List<RandomEvent>(events);
		events.Clear();
		eventTimes.Clear();
		float num = initialGap;
		for (int i = 0; i < numberOfEvents; i++)
		{
			if (list.Count <= 0)
			{
				break;
			}
			num += (float)cRng.NextDouble() * (maxGap - minGap) + minGap;
			RandomEvent randomEvent = list[cRng.Next(0, list.Count)];
			randomEvent.SetEventTime(cRng);
			AddEvent(randomEvent, num);
			num += randomEvent.EventTime;
			list.Remove(randomEvent);
		}
	}

	public void StartEventTimers()
	{
		for (int i = 0; i < events.Count; i++)
		{
			StartCoroutine(EventTimer(events[i], eventTimes[i]));
		}
	}

	public void PauseEvents(bool val)
	{
		if (val)
		{
			foreach (RandomEvent @event in events)
			{
				if (@event.Active)
				{
					@event.Pause();
				}
			}
			return;
		}
		foreach (RandomEvent event2 in events)
		{
			if (event2.Active)
			{
				event2.Unpause();
			}
		}
	}

	public RandomEvent GetEvent(RandomEventType type)
	{
		foreach (RandomEvent currentEvent in currentEvents)
		{
			if (currentEvent.Type == type)
			{
				return currentEvent;
			}
		}
		return null;
	}

	public bool TileInDirectionCheck(IntVector2 pos, Direction dir, int distance)
	{
		bool result = false;
		for (int i = 1; i <= distance; i++)
		{
			if (TileFromPos(pos + dir.ToIntVector2() * i) != null && TileFromPos(pos + dir.ToIntVector2() * i).ConstBin != 16)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void MakeNoise(Vector3 position, int value)
	{
		if (silent || TileFromPos(IntVector2.GetGridPosition(position)).silent)
		{
			return;
		}
		foreach (NPC npc in npcs)
		{
			npc.Hear(position, value);
		}
	}

	public void MakeSilent(float time)
	{
		silent = true;
		if (time > silentTime)
		{
			if (silentTime > 0f)
			{
				StopCoroutine(silentTimer);
			}
			silentTimer = SilentTimer(time);
			StartCoroutine(silentTimer);
		}
	}

	public void AddTimeScale(TimeScaleModifier scale)
	{
		if (!timeScaleModifiers.Contains(scale))
		{
			timeScaleModifiers.Add(scale);
		}
	}

	public void RemoveTimeScale(TimeScaleModifier scale)
	{
		timeScaleModifiers.Remove(scale);
	}

	public void PauseEnvironment(bool val)
	{
		if (val)
		{
			timeScaleModifiers.Add(pauseScale);
		}
		else
		{
			timeScaleModifiers.Remove(pauseScale);
		}
	}

	public void AssignPlayers()
	{
		for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(i).ec = this;
			players[i] = Singleton<CoreGameManager>.Instance.GetPlayer(i);
		}
	}

	public void CountConsecutiveTiles(IntVector2 startPos, Direction dir, out int length, out IntVector2 end)
	{
		_currentTile = TileFromPos(startPos);
		length = 0;
		end = _currentTile.position;
		while (_currentTile != null && !_currentTile.NavBin.ContainsDirection(dir))
		{
			_currentTile = TileFromPos(_currentTile.position + dir.ToIntVector2());
			length++;
			end = _currentTile.position;
		}
	}

	public void FurthestTileInDir(IntVector2 startPos, Direction dir, out IntVector2 end)
	{
		end = startPos;
		CountConsecutiveTiles(startPos, dir, out var _, out end);
	}

	public List<List<TileController>> FindHallways()
	{
		_hallways.Clear();
		bool flag = false;
		for (int i = 0; i < levelSize.x; i++)
		{
			for (int j = 0; j < levelSize.z; j++)
			{
				TileController tileController = tiles[i, j];
				if (!(tileController != null))
				{
					continue;
				}
				if (tileController.Navigable(Direction.North, PathType.Nav) && tileController.Navigable(Direction.South, PathType.Nav) && !tileController.open && tileController.room.type == RoomType.Hall)
				{
					if (flag)
					{
						_hallways[_hallways.Count - 1].Add(tileController);
						continue;
					}
					flag = true;
					_hallways.Add(new List<TileController>());
					_hallways[_hallways.Count - 1].Add(tileController);
				}
				else
				{
					flag = false;
				}
			}
		}
		flag = false;
		for (int k = 0; k < levelSize.z; k++)
		{
			for (int l = 0; l < levelSize.x; l++)
			{
				TileController tileController2 = tiles[l, k];
				if (!(tileController2 != null))
				{
					continue;
				}
				if (tileController2.Navigable(Direction.East, PathType.Nav) && tileController2.Navigable(Direction.West, PathType.Nav) && !tileController2.open && tileController2.room.type == RoomType.Hall)
				{
					if (flag)
					{
						_hallways[_hallways.Count - 1].Add(tileController2);
						continue;
					}
					flag = true;
					_hallways.Add(new List<TileController>());
					_hallways[_hallways.Count - 1].Add(tileController2);
				}
				else
				{
					flag = false;
				}
			}
		}
		return _hallways;
	}

	public List<TileController> FindNearbyTiles(IntVector2 cornerA, IntVector2 cornerB, int range)
	{
		_nearbyTiles.Clear();
		int x;
		int x2;
		if (cornerB.x - cornerA.x >= 0)
		{
			x = cornerA.x;
			x2 = cornerB.x;
		}
		else
		{
			x = cornerB.x;
			x2 = cornerA.x;
		}
		int z;
		int z2;
		if (cornerB.z - cornerA.z >= 0)
		{
			z = cornerA.z;
			z2 = cornerB.z;
		}
		else
		{
			z = cornerB.z;
			z2 = cornerA.z;
		}
		IntVector2 coordinate = default;
		for (int i = x - range; i <= x2 + range; i++)
		{
			for (int j = z - range; j <= z2 + range; j++)
			{
				coordinate.x = i;
				coordinate.z = j;
				if (ContainsCoordinates(coordinate) && tiles[i, j] != null)
				{
					_nearbyTiles.Add(tiles[i, j]);
				}
			}
		}
		return _nearbyTiles;
	}

	public void BuildBuffer(RoomController room, Vector3 size)
	{
		BoxCollider boxCollider = new GameObject().AddComponent<BoxCollider>();
		boxCollider.transform.parent = room.transform;
		boxCollider.gameObject.layer = 12;
		boxCollider.transform.position = RealRoomMid(room) + Vector3.up * 5f;
		boxCollider.size = size;
	}

	public void SetupDoor(Door door, TileController tile, Direction dir)
	{
		TileController tileController = tiles[tile.position.x + dir.ToIntVector2().x, tile.position.z + dir.ToIntVector2().z];
		door.ec = this;
		door.direction = dir;
		door.transform.parent = tile.ObjectBase;
		door.transform.localPosition = new Vector3(0f, 0f, 0f);
		door.transform.rotation = dir.ToRotation();
		tile.room.doors.Add(door);
		tile.doorDirsSpace.Add(dir);
		tile.doorHere = true;
		if (!tile.doorDirs.Contains(dir))
		{
			tile.doorDirs.Add(dir);
		}
		tile.doors.Add(door);
		door.position = tile.position;
		tile.containsObject = true;
		tileController.room.doors.Add(door);
		tileController.doorDirsSpace.Add(dir.GetOpposite());
		tileController.doorHere = true;
		if (!tileController.doorDirs.Contains(dir.GetOpposite()))
		{
			tileController.doorDirs.Add(dir.GetOpposite());
		}
		tileController.doors.Add(door);
		door.bOffset = dir.ToIntVector2();
		tileController.containsObject = true;
	}

	public void ApplyMap()
	{
		for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
		{
			PlayerManager player = Singleton<CoreGameManager>.Instance.GetPlayer(i);
			map.targets.Add(player.transform);
		}
	}

	public void CreateItem(RoomController room, ItemObject item, System.Random cRng)
	{
		if (room.itemSpawnPoints.Count > 0)
		{
			Pickup pickup = UnityEngine.Object.Instantiate(pickupPre, room.transform);
			pickup.item = item;
			int index = cRng.Next(0, room.itemSpawnPoints.Count);
			pickup.transform.position = new Vector3(room.itemSpawnPoints[index].x, 5f, room.itemSpawnPoints[index].z);
			room.itemSpawnPoints.RemoveAt(index);
			items.Add(pickup);
		}
	}

	public void CreateDecorations(RoomController room, System.Random cRng)
	{
		if (room.decorations.Length == 0)
		{
			return;
		}
		for (int i = 0; i < room.itemSpawnPoints.Count; i++)
		{
			if (room.decorSpawnChane > (float)cRng.NextDouble() * 100f)
			{
				WeightedSelection<Transform>[] decorations = room.decorations;
				UnityEngine.Object.Instantiate(WeightedSelection<Transform>.ControlledRandomSelection(decorations, cRng), room.transform).position = room.itemSpawnPoints[i];
				room.itemSpawnPoints.RemoveAt(i);
				i--;
			}
		}
	}

	public void CreateItem(RoomController room, ItemObject item, Vector3 pos)
	{
		Pickup pickup = UnityEngine.Object.Instantiate(pickupPre, room.transform);
		pickup.item = item;
		pickup.transform.position = pos;
		items.Add(pickup);
	}

	public Vector3 RealRoomMin(RoomController room)
	{
		return new Vector3((float)room.position.x * 10f, 0f, (float)room.position.z * 10f);
	}

	public Vector3 RealRoomMax(RoomController room)
	{
		return new Vector3((float)room.position.x * 10f + (float)room.size.x * 10f, 0f, (float)room.position.z * 10f + (float)room.size.z * 10f);
	}

	public Vector3 RealRoomSize(RoomController room)
	{
		return RealRoomMax(room) - RealRoomMin(room);
	}

	public Vector3 RealRoomMid(RoomController room)
	{
		return RealRoomSize(room) / 2f + RealRoomMin(room);
	}

	public Vector3 RealRoomRand(RoomController room)
	{
		return new Vector3(UnityEngine.Random.Range(RealRoomMin(room).x, RealRoomMax(room).x), 0f, UnityEngine.Random.Range(RealRoomMin(room).z, RealRoomMax(room).z));
	}

	public void ResetEvents()
	{
		foreach (RandomEvent currentEvent in currentEvents)
		{
			currentEvent.ResetConditions();
		}
	}

	private IEnumerator EventTimer(RandomEvent randomEvent, float time)
	{
		while (time > 3f)
		{
			time -= Time.deltaTime * EnvironmentTimeScale;
			yield return null;
		}
		audMan.PlaySingle(audBell);
		while (time > 0f)
		{
			time -= Time.deltaTime * EnvironmentTimeScale;
			yield return null;
		}
		randomEvent.Begin();
		currentEvents.Add(randomEvent);
		currentEventTypes.Add(randomEvent.Type);
	}

	public void EventOver(RandomEvent randomEvent)
	{
		currentEvents.Remove(randomEvent);
		currentEventTypes.Remove(randomEvent.Type);
	}

	public Baldi GetBaldi()
	{
		foreach (NPC npc in npcs)
		{
			if (npc.Character == Character.Baldi)
			{
				return npc.GetComponent<Baldi>();
			}
		}
		return null;
	}

	public GameObject InstatiateEnvironmentObject(GameObject prefab, TileController tile, Direction dir)
	{
		GameObject obj = UnityEngine.Object.Instantiate(prefab, tile.room.transform);
		EnvironmentObject.GiveController(obj.transform, this);
		obj.transform.position = tile.transform.position;
		obj.transform.rotation = dir.ToRotation();
		return obj;
	}

	private IEnumerator SilentTimer(float time)
	{
		if (time > silentTime)
		{
			silentTime = time;
		}
		while (silentTime > 0f)
		{
			silentTime -= Time.deltaTime * EnvironmentTimeScale;
			yield return null;
		}
		silent = false;
	}

	public void RecalculateNavigation()
	{
		if (!freezeNavigationUpdates)
		{
			updateNavigation = true;
		}
	}

	public void FreezeNavigationUpdates(bool freeze)
	{
		freezeNavigationUpdates = freeze;
	}

	public List<TileController> AllTilesNoGarbage(bool includeOffLimits, bool includeWithObjects)
	{
		allTiles.Clear();
		for (int i = 0; i < levelSize.x; i++)
		{
			for (int j = 0; j < levelSize.z; j++)
			{
				if (tiles[i, j] != null && (includeOffLimits || (!tiles[i, j].room.offLimits && !tiles[i, j].offLimits)) && (includeWithObjects || !tiles[i, j].containsObject))
				{
					allTiles.Add(tiles[i, j]);
				}
			}
		}
		return allTiles;
	}

	public void FillUnfilledDirections(TileController tile, List<Direction> list)
	{
		list.Clear();
		for (int i = 0; i < 4; i++)
		{
			if (ContainsCoordinates(tile.position + ((Direction)i).ToIntVector2()) && tiles[tile.position.x + ((Direction)i).ToIntVector2().x, tile.position.z + ((Direction)i).ToIntVector2().z] == null)
			{
				list.Add((Direction)i);
			}
		}
	}

	public void FlickerLights(bool val)
	{
		flickerLights = val;
		lightsToFlicker.Clear();
		foreach (TileController light in lights)
		{
			if (light.lightStrength > 1)
			{
				lightsToFlicker.Add(light);
			}
		}
		if (!val)
		{
			reLighter = ReLight();
			StartCoroutine(reLighter);
		}
		else if (restoringFlickers)
		{
			StopCoroutine(reLighter);
			restoringFlickers = false;
		}
	}

	private IEnumerator ReLight()
	{
		restoringFlickers = true;
		_reLights.Clear();
		_reLights.AddRange(lights);
		while (_reLights.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, _reLights.Count);
			SetLight(on: true, _reLights[index]);
			_reLights.RemoveAt(index);
			yield return null;
		}
		restoringFlickers = false;
	}
}
