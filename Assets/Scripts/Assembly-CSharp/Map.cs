using System.Collections.Generic;
using UnityEngine;

public class Map : MonoBehaviour
{
	[SerializeField]
	private EnvironmentController ec;

	public List<Camera> cams = new List<Camera>();

	public List<Transform> targets = new List<Transform>();

	public MapTile[,] tiles = new MapTile[0, 0];

	public bool[,] foundTiles = new bool[0, 0];

	public IntVector2 size;

	public EnvironmentController Ec
	{
		set
		{
			ec = value;
		}
	}

	public void Find(int posX, int posZ)
	{
	}

	public void CompleteMap()
	{
	}

	public void LoadSerializedTiles()
	{
	}

	public void AddArrow(Transform target, Color color)
	{
	}

	public void OpenMap()
	{
	}

	public void CloseMap()
	{
	}

	private bool ContainsCoordinates(IntVector2 pos)
	{
		if (pos.x > 0 && pos.x < size.x && pos.z > 0)
		{
			return pos.z < size.z;
		}
		return false;
	}
}
