using System.Collections.Generic;
using UnityEngine;

public class PlaygroundSpecialRoom : SpecialRoomCreator
{
	private List<PlayerMovement> players = new List<PlayerMovement>();

	private List<PlayerManager> playerManagers = new List<PlayerManager>();

	[SerializeField]
	private RoomBuilder builder;

	[SerializeField]
	private ObjectPlacer hoopBuilder;

	[SerializeField]
	private Door doorPre;

	[SerializeField]
	private BoxCollider trigger;

	[SerializeField]
	private Skybox skybox;

	private void Update()
	{
		foreach (PlayerMovement player in players)
		{
			player.AddStamina(player.staminaDrop * Time.deltaTime * player.pm.PlayerTimeScale, limited: true);
		}
		foreach (PlayerManager playerManager in playerManagers)
		{
			playerManager.ClearGuilt();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			players.Add(other.GetComponent<PlayerMovement>());
			playerManagers.Add(other.GetComponent<PlayerManager>());
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			players.Remove(other.GetComponent<PlayerMovement>());
			playerManagers.Remove(other.GetComponent<PlayerManager>());
		}
	}

	public override void Initialize(EnvironmentController ec)
	{
		base.Initialize(ec);
		lg.AddSpecialRoomToExpand(room);
	}

	public override void BeforeUpdatingTiles()
	{
		base.BeforeUpdatingTiles();
		SetDoorsForOppositeSides(doorPre);
		for (int i = 0; i < 2; i++)
		{
			lg.AddRandomDoor(room, doorPre, oneDoorPerRoom: false, oneDirPerRoom: true);
		}
	}

	public override void AfterUpdatingTiles()
	{
		base.AfterUpdatingTiles();
		hoopBuilder.Build(lg.Ec, room, cRNG);
		float num = lg.Ec.RealRoomMax(room).x - lg.Ec.RealRoomMin(room).x;
		float num2 = lg.Ec.RealRoomMax(room).z - lg.Ec.RealRoomMin(room).z;
		Vector3 vector = new Vector3(num, 10f, num2);
		trigger.size = vector;
		Vector3 vector2 = new Vector3(lg.Ec.RealRoomMax(room).x - num / 2f, 5f, lg.Ec.RealRoomMax(room).z - num2 / 2f);
		trigger.center = vector2;
		skybox.transform.position = vector2 + Vector3.up * 20f;
		Vector3 vector3 = default;
		vector3 = lg.Ec.RealRoomSize(room);
		vector3.x /= 10f;
		vector3.z /= 10f;
		vector3.y = 1f;
		skybox.transform.localScale = vector3;
		skybox.InitializeMaterials(room.wallTex, room.size.x, room.size.z);
		lg.IntegrateRoomBuilder(room, builder);
		for (int i = 0; i < room.TileCount; i++)
		{
			room.TileAtIndex(i).permanentLight = true;
			room.ec.GenerateLight(room.TileAtIndex(i), Color.white, 1);
		}
	}
}
