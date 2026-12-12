using System;
using System.Collections.Generic;
using UnityEngine;

public class Chalkboard : MonoBehaviour
{
	private ChalkFace chalkFace;

	private RoomController room;

	[SerializeField]
	private GameObject chalkboard;

	private List<PlayerManager> players = new List<PlayerManager>();

	[SerializeField]
	private BoxCollider collider;

	private void Update()
	{
		for (int i = 0; i < players.Count; i++)
		{
			if (players[i].Tagged)
			{
				chalkFace.Cancel();
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			players.Add(other.GetComponent<PlayerManager>());
			if (!other.GetComponent<PlayerManager>().Tagged)
			{
				chalkFace.Teleport(chalkboard.transform.position + Vector3.up * 5f, chalkboard.transform.rotation, room);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			players.Remove(other.GetComponent<PlayerManager>());
			chalkFace.Cancel();
		}
	}

	public void Spawn(TileController tile, ChalkFace chalkFace)
	{
		this.chalkFace = chalkFace;
		room = tile.room;
		Direction direction = tile.RandomFreeDirection(new System.Random());
		chalkboard.transform.parent = tile.transform;
		chalkboard.transform.rotation = direction.ToRotation();
		tile.CoverWall(direction, covered: true);
		tile.containsObject = true;
		base.transform.position = tile.room.ec.RealRoomMid(tile.room) + Vector3.up * 5f;
		collider.size = tile.room.ec.RealRoomSize(tile.room) + Vector3.up * 10f;
	}
}
