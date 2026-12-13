using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravityEvent : RandomEvent
{
	[SerializeField]
	private GravityFlipper[] flipperPre = new GravityFlipper[0];

	private List<GravityFlipper> flippers = new List<GravityFlipper>();

	private List<GravityFlipper> _closestFlippers = new List<GravityFlipper>();

	[SerializeField]
	private CameraModifier camMod = new CameraModifier(Vector3.zero, Vector3.zero);

	private List<NPC> npcs = new List<NPC>();

	private List<TileController> tiles = new List<TileController>();

	[SerializeField]
	private float flipSpeed = 180f;

	[SerializeField]
	private float initialSpawnDelay = 10f;

	private float playerRotation;

	private float rotationLeft;

	[SerializeField]
	private int minFlippers = 15;

	[SerializeField]
	private int maxFlippers = 25;

	[SerializeField]
	private int minRespawnTime = 20;

	[SerializeField]
	private int maxRespawnTime = 40;

	private List<bool> npcFlipped = new List<bool>();

	private PlayerDetour npcDetour = new PlayerDetour(16);

	private bool playerFlipped;

	private bool playerSpinning;

	public override void Begin()
	{
		base.Begin();
		tiles = new List<TileController>(ec.mainHall.AllTilesNoGarbage(includeOffLimits: false, includeWithObjects: true));
		PlayerDetour playerDetour = npcDetour;
		playerDetour.GetPosition = (PlayerDetour.CalculatePosition)Delegate.Combine(playerDetour.GetPosition, new PlayerDetour.CalculatePosition(CalculatePlayerDetour));
		foreach (NPC npc in ec.Npcs)
		{
			npcs.Add(npc);
			npcFlipped.Add(item: false);
		}
		foreach (NPC npc2 in npcs)
		{
			FlipNPC(npc2);
		}
		FlipPlayer();
		StartCoroutine(InitialSpawnTimer(initialSpawnDelay));
		Singleton<CoreGameManager>.Instance.GetCamera(0).cameraModifiers.Add(camMod);
		Singleton<CoreGameManager>.Instance.GetPlayer(0).camMods.Add(camMod);
	}

	public override void End()
	{
		while (flippers.Count > 0)
		{
			DestroyFlipper(flippers[0]);
		}
		if (playerFlipped)
		{
			FlipPlayer();
		}
		else if (!playerSpinning)
		{
			Singleton<CoreGameManager>.Instance.GetCamera(0).cameraModifiers.Remove(camMod);
			Singleton<CoreGameManager>.Instance.GetPlayer(0).camMods.Remove(camMod);
		}
		for (int i = 0; i < npcs.Count; i++)
		{
			if (npcFlipped[i])
			{
				FlipNPC(npcs[i]);
			}
		}
		foreach (NPC npc in npcs)
		{
			Collider[] baseTrigger = npc.baseTrigger;
			for (int j = 0; j < baseTrigger.Length; j++)
			{
				Physics.IgnoreCollision(baseTrigger[j], Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.cc, ignore: false);
			}
		}
		base.End();
	}

	public override void ResetConditions()
	{
		base.ResetConditions();
		if (playerFlipped)
		{
			FlipPlayer();
		}
	}

	public void FlipPlayer()
	{
		if (base.Active)
		{
			playerFlipped = !playerFlipped;
			Singleton<CoreGameManager>.Instance.GetPlayer(0).Reverse();
			Singleton<SubtitleManager>.Instance.Reverse();
			rotationLeft += 180f;
			UpdateCollision();
			if (!playerSpinning)
			{
				StartCoroutine(FlipAnimation());
			}
		}
	}

	private IEnumerator FlipAnimation()
	{
		playerSpinning = true;
		while (rotationLeft > 0f)
		{
			yield return null;
			playerRotation += Time.deltaTime * ec.EnvironmentTimeScale * flipSpeed;
			rotationLeft -= Time.deltaTime * ec.EnvironmentTimeScale * flipSpeed;
			camMod.rotOffset.z = playerRotation;
		}
		if (playerFlipped)
		{
			playerRotation = 180f;
		}
		else
		{
			playerRotation = 0f;
		}
		camMod.rotOffset.z = playerRotation;
		playerSpinning = false;
		if (!active)
		{
			Singleton<CoreGameManager>.Instance.GetCamera(0).cameraModifiers.Remove(camMod);
			Singleton<CoreGameManager>.Instance.GetPlayer(0).camMods.Remove(camMod);
		}
	}

	public void FlipNPC(NPC npc)
	{
		if (!base.Active)
		{
			return;
		}
		for (int i = 0; i < npcs.Count; i++)
		{
			if (npcs[i] == npc)
			{
				npcFlipped[i] = !npcFlipped[i];
				if (npcFlipped[i])
				{
					npcs[i].SetSpriteRotation(180f);
				}
				else
				{
					npcs[i].SetSpriteRotation(0f);
				}
				break;
			}
		}
		UpdateCollision();
	}

	private Vector3 CalculatePlayerDetour(Vector3 npcPosition, out bool success)
	{
		Debug.Log("Calculating player detour.");
		_closestFlippers.Clear();
		foreach (GravityFlipper flipper in flippers)
		{
			float num = (flipper._npcDistance = Vector3.Distance(npcPosition, flipper.transform.position));
			int num2 = 0;
			for (num2 = 0; num2 < _closestFlippers.Count && !(num <= _closestFlippers[num2]._npcDistance); num2++)
			{
			}
			_closestFlippers.Insert(num2, flipper);
		}
		Vector3 result = Vector3.zero;
		bool flag = false;
		bool flag2 = false;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < 4 && i < _closestFlippers.Count; i++)
		{
			num4 = ec.NavigableDistance(npcPosition, _closestFlippers[i].transform.position, PathType.Nav);
			if (num4 >= 0 && (num4 < num3 || !flag2))
			{
				num3 = num4;
				result = _closestFlippers[i].transform.position;
				flag2 = true;
				flag = true;
			}
		}
		success = flag;
		return result;
	}

	private void SpawnFlippers()
	{
		if (!base.Active)
		{
			return;
		}
		int num = crng.Next(minFlippers, maxFlippers);
		for (int i = 0; i < num; i++)
		{
			if (tiles.Count <= 0)
			{
				break;
			}
			int index = crng.Next(0, tiles.Count);
			SpawnFlipper(tiles[index]);
			tiles.RemoveAt(index);
		}
		StartCoroutine(RespawnTimer());
	}

	private void SpawnFlipper(TileController tile)
	{
		GravityFlipper gravityFlipper = UnityEngine.Object.Instantiate(flipperPre[UnityEngine.Random.Range(0, flipperPre.Length)], tile.transform);
		gravityFlipper.transform.localPosition += Vector3.up * 5f;
		gravityFlipper.Initialize(this);
		flippers.Add(gravityFlipper);
	}

	public void DestroyFlipper(GravityFlipper flipper)
	{
		flippers.Remove(flipper);
		UnityEngine.Object.Destroy(flipper.gameObject);
	}

	private IEnumerator InitialSpawnTimer(float time)
	{
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.EnvironmentTimeScale;
			yield return null;
		}
		SpawnFlippers();
	}

	private IEnumerator RespawnTimer()
	{
		Debug.Log("Starting respawn timer");
		float time = UnityEngine.Random.Range(minRespawnTime, maxRespawnTime);
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.EnvironmentTimeScale;
			yield return null;
		}
		SpawnFlippers();
	}

	private void UpdateCollision()
	{
		for (int i = 0; i < npcFlipped.Count; i++)
		{
			Collider[] baseTrigger = npcs[i].baseTrigger;
			for (int j = 0; j < baseTrigger.Length; j++)
			{
				Physics.IgnoreCollision(baseTrigger[j], Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.cc, npcFlipped[i] != playerFlipped);
				if (npcFlipped[i] != playerFlipped)
				{
					if (!npcs[i].ContainsDetour(npcDetour))
					{
						npcs[i].AddDetour(npcDetour);
					}
				}
				else
				{
					npcs[i].RemoveDetour(npcDetour);
				}
			}
		}
	}
}
