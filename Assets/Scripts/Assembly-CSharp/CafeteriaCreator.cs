using UnityEngine;

public class CafeteriaCreator : SpecialRoomCreator
{
	[SerializeField]
	protected RoomBuilder builder;

	[SerializeField]
	private ObjectPlacer sodaMachineBuilder;

	[SerializeField]
	private ObjectPlacer zestyMachineBuilder;

	[SerializeField]
	private Door doorPre;

	[SerializeField]
	private BoxCollider boxCollider;

	[SerializeField]
	private int lightSpacing = 5;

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
		sodaMachineBuilder.Build(lg.Ec, room, cRNG);
		zestyMachineBuilder.Build(lg.Ec, room, cRNG);
		boxCollider.size = lg.Ec.RealRoomSize(room) + Vector3.up * 10f;
		boxCollider.center = lg.Ec.RealRoomMid(room) + Vector3.up * 5f;
		lg.IntegrateRoomBuilder(room, builder);
		TileController tileController = null;
		for (int i = 0; i < room.size.x; i++)
		{
			for (int j = 0; j < room.size.z; j++)
			{
				if (i % lightSpacing == 0 && j % lightSpacing == 0)
				{
					tileController = room.ec.tiles[i + room.position.x, j + room.position.z];
					if (room.lightPre != null)
					{
						Object.Instantiate(room.lightPre, tileController.transform);
					}
					room.ec.GenerateLight(tileController, lg.ld.standardLightColor, lg.ld.standardLightStrength);
				}
			}
		}
	}
}
