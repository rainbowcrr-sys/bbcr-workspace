using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cumulo : NPC
{
	[SerializeField]
	private BeltManager windManager;

	private List<List<TileController>> halls = new List<List<TileController>>();

	private List<TileController> currentHall = new List<TileController>();

	private TileController _tile;

	private TileController _oppositeTile;

	[SerializeField]
	private Transform windGraphicsParent;

	[SerializeField]
	private MeshRenderer[] windGraphics = new MeshRenderer[0];

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audBlowing;

	private Vector3 _startPos;

	private Direction dir;

	[SerializeField]
	private float minStay = 10f;

	[SerializeField]
	private float maxStay = 30f;

	[SerializeField]
	private int minHallLength = 5;

	private bool blowing;

	private void Start()
	{
		windManager.transform.parent = ec.transform;
		windManager.Initialize();
		MeshRenderer[] array = windGraphics;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sharedMaterial = windManager.newMaterial;
		}
	}

	private void Update()
	{
		if (!controlOverride && !blowing && !navigator.HasDestination)
		{
			FindDestination();
		}
	}

	private void FindDestination()
	{
		halls = ec.FindHallways();
		for (int i = 0; i < halls.Count; i++)
		{
			if (halls[i].Count < minHallLength)
			{
				halls.RemoveAt(i);
				i--;
			}
		}
		if (halls.Count > 0)
		{
			currentHall = halls[Random.Range(0, halls.Count)];
			if (Random.Range(0, 2) == 0)
			{
				_tile = currentHall[0];
				_oppositeTile = currentHall[currentHall.Count - 1];
			}
			else
			{
				_tile = currentHall[currentHall.Count - 1];
				_oppositeTile = currentHall[0];
			}
			if ((_tile.position - _oppositeTile.position).x == 0)
			{
				if ((_tile.position - _oppositeTile.position).z > 0)
				{
					dir = Direction.South;
				}
				else
				{
					dir = Direction.North;
				}
			}
			else if ((_tile.position - _oppositeTile.position).x > 0)
			{
				dir = Direction.West;
			}
			else
			{
				dir = Direction.East;
			}
			TargetPosition(_tile.transform.position);
		}
		else
		{
			Debug.LogWarning("Cumulo was unable to find a hallway big enough to blow in.");
		}
	}

	public override void DestinationEmpty()
	{
		base.DestinationEmpty();
		if (!controlOverride)
		{
			Blow();
		}
	}

	private void Blow()
	{
		windManager.SetDirection(dir);
		IntVector2 intVector = _tile.position - _oppositeTile.position;
		windManager.transform.position = new Vector3(((float)intVector.x / 2f + (float)_oppositeTile.position.x) * 10f + 5f, 5f, ((float)intVector.z / 2f + (float)_oppositeTile.position.z) * 10f + 5f);
		windManager.BoxCollider.size = new Vector3(Mathf.Abs((float)intVector.x * 10f) + 10f, 10f, Mathf.Abs((float)intVector.z * 10f) + 10f);
		MeshRenderer[] array = windGraphics;
		foreach (MeshRenderer meshRenderer in array)
		{
			meshRenderer.transform.localScale = Vector3.zero + Vector3.forward + Vector3.right * 10f;
			meshRenderer.transform.localScale = meshRenderer.transform.localScale + Vector3.up * (Mathf.Abs(intVector.x + intVector.z) + 1) * 10f;
		}
		windManager.newMaterial.SetVector("_Tiling", Vector2.one + Vector2.up * Mathf.Abs(intVector.x + intVector.z));
		windGraphicsParent.rotation = dir.ToRotation();
		windManager.gameObject.SetActive(value: true);
		StartCoroutine(BlowTimer(Random.Range(minStay, maxStay)));
		audMan.SetLoop(val: true);
		audMan.maintainLoop = true;
		audMan.QueueAudio(audBlowing);
	}

	private IEnumerator BlowTimer(float time)
	{
		blowing = true;
		_startPos = base.transform.position;
		while (time > 0f && Vector3.Distance(_startPos, base.transform.position) <= 0.1f)
		{
			time -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		blowing = false;
		windManager.gameObject.SetActive(value: false);
		audMan.FlushQueue(endCurrent: true);
	}
}
