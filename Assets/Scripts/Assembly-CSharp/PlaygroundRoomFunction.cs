using UnityEngine;

public class PlaygroundRoomFunction : RuleFreeZone
{
	public Skybox skybox;

	public override void VirtualUpdate()
	{
		base.VirtualUpdate();
		foreach (PlayerManager playerManager in playerManagers)
		{
			playerManager.plm.AddStamina(playerManager.plm.staminaDrop * Time.deltaTime * playerManager.PlayerTimeScale, limited: true);
		}
	}

	public override void Initialize(RoomController room)
	{
		base.Initialize(room);
		float num = room.ec.RealRoomMax(room).x - room.ec.RealRoomMin(room).x;
		float num2 = room.ec.RealRoomMax(room).z - room.ec.RealRoomMin(room).z;
		Vector3 vector = new Vector3(room.ec.RealRoomMax(room).x - num / 2f, 5f, room.ec.RealRoomMax(room).z - num2 / 2f);
		skybox.transform.position = vector + Vector3.up * 20f;
		Vector3 vector2 = default;
		vector2 = room.ec.RealRoomSize(room);
		vector2.x /= 10f;
		vector2.z /= 10f;
		vector2.y = 1f;
		skybox.transform.localScale = vector2;
		skybox.InitializeMaterials(room.wallTex, room.size.x, room.size.z);
	}
}
