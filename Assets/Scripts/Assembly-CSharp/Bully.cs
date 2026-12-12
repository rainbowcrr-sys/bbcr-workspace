using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bully : NPC
{
	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject[] callouts = new SoundObject[0];

	[SerializeField]
	private SoundObject[] takeouts = new SoundObject[0];

	[SerializeField]
	private SoundObject noItems;

	[SerializeField]
	private SoundObject bored;

	private List<TileController> tiles = new List<TileController>();

	[SerializeField]
	private List<Items> itemsToReject = new List<Items>();

	private List<int> slotsToSteal = new List<int>();

	private Vector3 intendedPos;

	[SerializeField]
	private float minDelay = 60f;

	[SerializeField]
	private float maxDelay = 180f;

	[SerializeField]
	private float maxStay = 180f;

	[SerializeField]
	private float playerBuffer = 20f;

	private float delay;

	private bool active;

	private bool spoken;

	private void Start()
	{
		StartCoroutine(SpawnTimer());
		Hide();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			PlayerManager component = other.GetComponent<PlayerManager>();
			if (!component.Tagged)
			{
				StealItem(component);
			}
			else
			{
				Hide();
			}
		}
	}

	public override void PlayerSighted(PlayerManager player)
	{
		if (!spoken && active)
		{
			audMan.PlaySingle(callouts[Random.Range(0, callouts.Length)]);
			spoken = true;
		}
	}

	public override void PlayerInSight(PlayerManager player)
	{
		if (active)
		{
			SetGuilt(10f, "Bullying");
		}
	}

	private void Spawn()
	{
		tiles.Clear();
		for (int i = 0; i < ec.levelSize.x; i++)
		{
			for (int j = 0; j < ec.levelSize.z; j++)
			{
				if (ec.tiles[i, j] != null && ec.tiles[i, j].room.type == RoomType.Hall && !ec.tiles[i, j].open && !ec.tiles[i, j].containsObject)
				{
					tiles.Add(ec.tiles[i, j]);
				}
			}
		}
		TileController tileController = tiles[Random.Range(0, tiles.Count)];
		bool flag = false;
		while (!flag)
		{
			tileController = tiles[Random.Range(0, tiles.Count)];
			flag = true;
			for (int k = 0; k < Singleton<CoreGameManager>.Instance.setPlayers; k++)
			{
				if (!flag)
				{
					break;
				}
				if ((tileController.transform.position + Vector3.up * 5f - Singleton<CoreGameManager>.Instance.GetPlayer(k).transform.position).magnitude <= playerBuffer || ec.TrapCheck(tileController))
				{
					flag = false;
				}
			}
		}
		base.transform.position = tileController.transform.position + Vector3.up * 5f;
		intendedPos = base.transform.position;
		active = true;
		StopAllCoroutines();
		StartCoroutine(Stay());
	}

	private void Hide()
	{
		base.transform.position -= Vector3.up * 10f;
		StopAllCoroutines();
		StartCoroutine(SpawnTimer());
		active = false;
		spoken = false;
		ClearGuilt();
	}

	private void StealItem(PlayerManager pm)
	{
		slotsToSteal.Clear();
		for (int i = 0; i < 6; i++)
		{
			if (!itemsToReject.Contains(pm.itm.items[i].itemType))
			{
				slotsToSteal.Add(i);
			}
		}
		if (slotsToSteal.Count > 0)
		{
			pm.itm.RemoveItem(slotsToSteal[Random.Range(0, slotsToSteal.Count)]);
			Hide();
			audMan.PlaySingle(takeouts[Random.Range(0, takeouts.Length)]);
		}
		else
		{
			audMan.PlaySingle(noItems);
		}
	}

	private IEnumerator SpawnTimer()
	{
		delay = Random.Range(minDelay, maxDelay);
		while (delay > 0f)
		{
			delay -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		Spawn();
	}

	private IEnumerator Stay()
	{
		float time = maxStay;
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.NpcTimeScale;
			if (base.transform.position != intendedPos)
			{
				time = 0f;
			}
			yield return null;
		}
		Hide();
		audMan.PlaySingle(bored);
	}
}
