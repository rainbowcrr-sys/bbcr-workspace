using System.Collections.Generic;
using UnityEngine;

public class RoomController : MonoBehaviour
{
	public EnvironmentController ec;

	public RoomType type;

	public RoomCategory category;

	public Direction dir;

	public float itemValue;

	public int value = 25;

	public IntVector2 position;

	public IntVector2 size;

	public IntVector2 maxSize;

	public int nearbyRooms;

	public bool connectedToHall;

	public bool expandable;

	public bool acceptsExits;

	public bool acceptsPosters = true;

	public bool offLimits;

	[SerializeField]
	private List<TileController> tiles = new List<TileController>();

	private List<TileController> _allTiles = new List<TileController>();

	public List<RoomController> connectedRooms;

	public List<RoomController> adjConnectedRooms;

	public GameObject functionObject;

	public GameObject objectObject;

	public Door doorPre;

	public Transform lightPre;

	public StandardDoorMats doorMats;

	public List<Door> doors;

	public List<Direction> doorDirs;

	public List<Vector3> itemSpawnPoints = new List<Vector3>();

	public WeightedTransform[] decorations = new WeightedTransform[0];

	public float decorSpawnChane = 20f;

	public bool spawnItems = true;

	public Material defaultMat;

	public Material defaultPosterMat;

	public Material baseMat;

	public Material posterMat;

	public Material wallMat;

	public Material floorMat;

	public Material ceilingMat;

	public Texture2D wallTex;

	public Texture2D floorTex;

	public Texture2D ceilingTex;

	public Texture2D textureAtlas;

	public Texture2D defaultPoster;

	public Texture2D TextureAtlas => textureAtlas;

	public int TileCount => tiles.Count;

	private void Awake()
	{
		baseMat = new Material(defaultMat);
		posterMat = new Material(defaultPosterMat);
	}

	private void Start()
	{
		connectedRooms.Add(this);
	}

	public void ConnectRooms(RoomController room)
	{
		List<RoomController> list = new List<RoomController>(room.connectedRooms);
		list.AddRange(connectedRooms);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].connectedToHall)
			{
				connectedToHall = true;
				break;
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j].connectedRooms = new List<RoomController>(list);
			list[j].connectedToHall = connectedToHall;
		}
	}

	public void ConnectToHall(bool connected)
	{
		connectedToHall = connected;
		for (int i = 0; i < connectedRooms.Count; i++)
		{
			connectedRooms[i].connectedToHall = connected;
		}
	}

	public void AddTile(TileController tile)
	{
		tiles.Add(tile);
	}

	public void RemoveTile(TileController tile)
	{
		tiles.Remove(tile);
	}

	public void AddItemSpawn(Vector3 pos)
	{
		itemSpawnPoints.Add(pos);
	}

	public void AddItemSpawns(List<Transform> transforms)
	{
		foreach (Transform transform in transforms)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				if (transform.GetChild(i).tag == "ItemSpawn")
				{
					AddItemSpawn(transform.GetChild(i).position);
				}
			}
		}
	}

	public void GenerateTextureAtlas()
	{
		textureAtlas = new Texture2D(512, 512, TextureFormat.RGBA32, mipChain: false);
		textureAtlas.filterMode = FilterMode.Point;
		Color[] array = new Color[0];
		array = MaterialModifier.GetColorsForTileTexture(floorTex, 256);
		textureAtlas.SetPixels(0, 0, 256, 256, array);
		array = MaterialModifier.GetColorsForTileTexture(wallTex, 256);
		textureAtlas.SetPixels(256, 256, 256, 256, array);
		array = MaterialModifier.GetColorsForTileTexture(ceilingTex, 256);
		textureAtlas.SetPixels(0, 256, 256, 256, array);
		textureAtlas.Apply();
		baseMat.SetTexture("_MainTex", textureAtlas);
		posterMat.SetTexture("_MainTex", textureAtlas);
	}

	public List<TileController> GetNewTileList()
	{
		return new List<TileController>(tiles);
	}

	public List<TileController> AllTilesNoGarbage(bool includeOffLimits, bool includeWithObjects)
	{
		_allTiles.Clear();
		for (int i = 0; i < tiles.Count; i++)
		{
			if ((includeOffLimits || !tiles[i].offLimits) && (includeWithObjects || !tiles[i].containsObject))
			{
				_allTiles.Add(tiles[i]);
			}
		}
		return _allTiles;
	}

	public TileController RandomTileNoGarbage(bool includeOffLimits, bool includeWithObjects)
	{
		return AllTilesNoGarbage(includeOffLimits, includeWithObjects)[Random.Range(0, _allTiles.Count)];
	}

	public List<TileController> GetTilesOfShape(List<TileShape> shapes, bool includeOpen)
	{
		List<TileController> newTileList = GetNewTileList();
		for (int i = 0; i < newTileList.Count; i++)
		{
			if (!shapes.Contains(newTileList[i].shape) || newTileList[i].containsObject || (newTileList[i].open && !includeOpen))
			{
				newTileList.RemoveAt(i);
				i--;
			}
		}
		return newTileList;
	}

	public TileController TileAtIndex(int index)
	{
		return tiles[index];
	}

	public bool ContainsCoordinates(IntVector2 pos)
	{
		if (pos.x >= position.x && pos.x < position.x + size.x && pos.z >= position.z)
		{
			return pos.z < position.z + size.z;
		}
		return false;
	}

	public bool containsPosition(Vector3 position)
	{
		if (position.x > ec.RealRoomMax(this).x || position.x < ec.RealRoomMin(this).x || position.z > ec.RealRoomMax(this).z || position.z < ec.RealRoomMin(this).z)
		{
			return false;
		}
		return true;
	}
}
