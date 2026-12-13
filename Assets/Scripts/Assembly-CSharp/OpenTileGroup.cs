using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class OpenTileGroup
{
	public List<TileController> tiles = new List<TileController>();

	public List<TileController> exitTiles = new List<TileController>();

	private List<TileController> _possibleOpenTiles = new List<TileController>();

	public TileController randomOpenTile(TileController startTile)
	{
		_possibleOpenTiles.Clear();
		for (int i = 0; i < tiles.Count; i++)
		{
			if (tiles[i].shape == TileShape.Open && tiles[i] != startTile)
			{
				_possibleOpenTiles.Add(tiles[i]);
			}
		}
		if (_possibleOpenTiles.Count > 0)
		{
			return _possibleOpenTiles[UnityEngine.Random.Range(0, _possibleOpenTiles.Count)];
		}
		return tiles[UnityEngine.Random.Range(0, tiles.Count)];
	}
}
