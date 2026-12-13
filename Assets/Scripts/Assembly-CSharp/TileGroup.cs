using UnityEngine;

public class TileGroup : MonoBehaviour
{
	public TileController[] tile;

	public IntVector2[] offset;

	public bool Fits(IntVector2 position, EnvironmentController ec)
	{
		bool result = true;
		for (int i = 0; i < tile.Length; i++)
		{
			IntVector2 coordinate = position + offset[i];
			if (!ec.ContainsCoordinates(coordinate) || ec.tiles[coordinate.x, coordinate.z] != null)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public void AddToTiles(IntVector2 position, RoomController room, EnvironmentController ec, bool updateMaterials)
	{
		for (int i = 0; i < tile.Length; i++)
		{
			IntVector2 intVector = position + offset[i];
			if (ec.ContainsCoordinates(intVector) && ec.tiles[intVector.x, intVector.z] == null)
			{
				ec.tiles[intVector.x, intVector.z] = tile[i];
				if (tile[i].room == null)
				{
					tile[i].room = room;
					tile[i].position = intVector;
				}
				if (!updateMaterials)
				{
				}
			}
			else
			{
				Debug.LogWarning("There was no room for tile " + i + " at position " + intVector.x + " " + position.z);
			}
		}
	}
}
