using System;
using System.Collections.Generic;
using UnityEngine;

public class TileController : MonoBehaviour, IHeapItem<TileController>, IComparable<TileController>
{
	public RoomController room;

	public IntVector2 position;

	public Color lightColor;

	public int label;

	public int lightStrength;

	public bool labeled;

	public bool containsObject;

	public bool containsWallObject;

	public bool keepBin;

	public bool open;

	public bool silent;

	public bool hasLight;

	public bool lightOn;

	public bool permanentLight;

	public bool excludeFromOpen;

	public bool offLimits;

	private bool hasPoster;

	[SerializeField]
	private bool[] wallCovered = new bool[4];

	private Transform objectBase;

	public bool doorHere;

	public List<Direction> doorDirs;

	public List<Door> doors = new List<Door>();

	public List<Direction> doorDirsSpace;

	[SerializeField]
	private int constBin;

	public TileShape shape;

	public MeshRenderer mesh;

	public MeshCollider[] wallCollider;

	public Direction[] wallDirections;

	[SerializeField]
	private List<Direction> freeWallDirections;

	public int nearbyTiles;

	private int[] dirVal = new int[4];

	public TileController parent;

	private List<Direction> _openDirs = new List<Direction>();

	public List<TileController> openTiles = new List<TileController>();

	public OpenTileGroup openTileGroup;

	[SerializeField]
	private int navBin;

	[SerializeField]
	private int heapIndex;

	public int[] blocks = new int[4];

	public int gCost;

	public int hCost;

	public List<Direction> AllOpenNavDirections
	{
		get
		{
			Directions.FillOpenDirectionsFromBin(_openDirs, navBin);
			return _openDirs;
		}
	}

	public int ConstBin => constBin;

	public int NavBin
	{
		get
		{
			return navBin;
		}
		set
		{
			navBin = value;
		}
	}

	public int fCost => gCost + hCost;

	public int HeapIndex
	{
		get
		{
			return heapIndex;
		}
		set
		{
			heapIndex = value;
		}
	}

	public bool HasFreeWall
	{
		get
		{
			Direction[] array = wallDirections;
			foreach (Direction direction in array)
			{
				if (!wallCovered[dirVal[(int)direction]])
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool HasPoster => hasPoster;

	public Color CurrentColor
	{
		get
		{
			if (lightOn)
			{
				return lightColor;
			}
			return Color.black;
		}
	}

	public bool HasObjectBase => objectBase != null;

	public Transform ObjectBase
	{
		get
		{
			if (objectBase == null)
			{
				objectBase = new GameObject().transform;
				objectBase.name = "ObjectBase";
				objectBase.transform.SetParent(base.transform, worldPositionStays: false);
			}
			return objectBase;
		}
		set
		{
			objectBase = value;
		}
	}

	private void Awake()
	{
		for (int i = 0; i < wallCollider.Length; i++)
		{
			dirVal[(int)wallDirections[i]] = i;
		}
		freeWallDirections = new List<Direction>(wallDirections);
	}

	public void SetBase(Material mat)
	{
		mesh.sharedMaterial = mat;
	}

	public void PrepareForPoster()
	{
		if (mesh.sharedMaterial.shader.name != "Shader Graphs/TileStandardWPoster")
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			mesh.sharedMaterial = room.posterMat;
			mesh.GetPropertyBlock(materialPropertyBlock);
			materialPropertyBlock.SetTexture("_PosterN", room.defaultPoster);
			materialPropertyBlock.SetTexture("_PosterE", room.defaultPoster);
			materialPropertyBlock.SetTexture("_PosterS", room.defaultPoster);
			materialPropertyBlock.SetTexture("_PosterW", room.defaultPoster);
			mesh.SetPropertyBlock(materialPropertyBlock);
		}
	}

	public void AddPoster(Direction dir, Texture overlay)
	{
		PrepareForPoster();
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		mesh.GetPropertyBlock(materialPropertyBlock);
		switch (dir)
		{
		case Direction.North:
			materialPropertyBlock.SetTexture("_PosterN", overlay);
			break;
		case Direction.East:
			materialPropertyBlock.SetTexture("_PosterE", overlay);
			break;
		case Direction.South:
			materialPropertyBlock.SetTexture("_PosterS", overlay);
			break;
		case Direction.West:
			materialPropertyBlock.SetTexture("_PosterW", overlay);
			break;
		}
		mesh.SetPropertyBlock(materialPropertyBlock);
		CoverWall(dir, covered: true);
	}

	public void SetCollision(Direction dir, bool enabled)
	{
		wallCollider[dirVal[(int)dir]].enabled = enabled;
	}

	public bool TileMatches(RoomController checkRoom)
	{
		if (room == checkRoom)
		{
			return true;
		}
		return false;
	}

	public Direction RandomDirection(System.Random rng)
	{
		Direction result = Direction.Null;
		if (wallDirections.Length != 0)
		{
			result = wallDirections[rng.Next(0, wallDirections.Length)];
		}
		return result;
	}

	public Direction RandomFreeDirection(System.Random rng)
	{
		Direction result = Direction.Null;
		if (freeWallDirections.Count > 0)
		{
			result = freeWallDirections[rng.Next(0, freeWallDirections.Count)];
		}
		return result;
	}

	public List<Direction> AllWallDirections()
	{
		List<Direction> list = new List<Direction>();
		Direction[] array = wallDirections;
		foreach (Direction item in array)
		{
			list.Add(item);
		}
		return list;
	}

	public int CompareTo(TileController tileToCompare)
	{
		int num = fCost.CompareTo(tileToCompare.fCost);
		if (num == 0)
		{
			num = hCost.CompareTo(tileToCompare.hCost);
		}
		return -num;
	}

	public bool Navigable(Direction dir, PathType pathType)
	{
		switch (pathType)
		{
		case PathType.Nav:
			Directions.FillOpenDirectionsFromBin(_openDirs, navBin);
			break;
		case PathType.Const:
			Directions.FillOpenDirectionsFromBin(_openDirs, constBin);
			break;
		}
		if (_openDirs.Contains(dir))
		{
			return true;
		}
		return false;
	}

	public bool ConstNavigable(Direction dir)
	{
		Directions.FillOpenDirectionsFromBin(_openDirs, constBin);
		if (_openDirs.Contains(dir))
		{
			return true;
		}
		return false;
	}

	public bool WallCovered(Direction dir)
	{
		return !freeWallDirections.Contains(dir);
	}

	public void CoverWall(Direction dir, bool covered)
	{
		wallCovered[dirVal[(int)dir]] = covered;
		if (covered)
		{
			freeWallDirections.Remove(dir);
		}
		else if (!freeWallDirections.Contains(dir))
		{
			freeWallDirections.Add(dir);
		}
		hasPoster = true;
	}

	public void Block(Direction dir, bool block)
	{
		if (block)
		{
			blocks[(int)dir]++;
			if ((navBin & (1 << (int)dir)) == 0)
			{
				navBin += 1 << (int)dir;
				room.ec.RecalculateNavigation();
			}
			return;
		}
		blocks[(int)dir]--;
		if (blocks[(int)dir] < 0)
		{
			blocks[(int)dir] = 0;
		}
		if ((navBin & (1 << (int)dir)) > 0 && blocks[(int)dir] <= 0)
		{
			navBin -= 1 << (int)dir;
			room.ec.RecalculateNavigation();
		}
	}

	public void SilentBlock(Direction dir, bool block)
	{
		if (block)
		{
			if ((navBin & (1 << (int)dir)) == 0)
			{
				navBin += 1 << (int)dir;
			}
		}
		else if ((navBin & (1 << (int)dir)) > 0)
		{
			navBin -= 1 << (int)dir;
		}
	}
}
