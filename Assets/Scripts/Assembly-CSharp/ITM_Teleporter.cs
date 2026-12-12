using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ITM_Teleporter : Item
{
	[SerializeField]
	private SoundObject audTeleport;

	[SerializeField]
	private MovementModifier moveMod;

	private List<TileController> tiles = new List<TileController>();

	public override bool Use(PlayerManager pm)
	{
		base.pm = pm;
		if (Singleton<CoreGameManager>.Instance.environmentToSpawn != null)
		{
			pm.ec = Singleton<CoreGameManager>.Instance.environmentToSpawn;
			pm.plm.height = 5f;
		}
		tiles = new List<TileController>(pm.ec.AllTilesNoGarbage(includeOffLimits: false, includeWithObjects: true));
		StartCoroutine(Teleporter());
		return true;
	}

	private IEnumerator Teleporter()
	{
		pm.plm.am.moveMods.Add(moveMod);
		pm.Hide(val: true);
		int teleports = Random.Range(12, 16);
		int teleportCount = 0;
		float baseTime = 0.2f;
		float currentTime = baseTime;
		float increaseFactor = 1.1f;
		while (teleportCount < teleports)
		{
			currentTime -= Time.deltaTime;
			if (currentTime <= 0f)
			{
				Teleport();
				teleportCount++;
				baseTime *= increaseFactor;
				currentTime = baseTime;
			}
			yield return null;
		}
		pm.plm.am.moveMods.Remove(moveMod);
		pm.Hide(val: false);
		Object.Destroy(base.gameObject);
	}

	private void Teleport()
	{
		pm.transform.position = pm.ec.RandomTile(includeOffLimits: false, includeWithObjects: false, checkForObstruction: true).transform.position + Vector3.up * 5f;
		Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audTeleport);
	}
}
