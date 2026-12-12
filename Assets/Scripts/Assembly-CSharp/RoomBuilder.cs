using System;
using System.Collections;
using UnityEngine;

public class RoomBuilder : MonoBehaviour
{
	protected System.Random cRNG;

	protected LevelBuilder lg;

	protected RoomController room;

	protected Transform objectsTransform;

	protected IEnumerator builder;

	protected bool building;

	[SerializeField]
	private WeightedTransform[] decorations = new WeightedTransform[0];

	[SerializeField]
	private float decorSpawnChance = 20f;

	[SerializeField]
	private bool spawnItems = true;

	public bool Building => building;

	public RoomController Room
	{
		get
		{
			return room;
		}
		set
		{
			room = value;
		}
	}

	public virtual void Setup(LevelBuilder lg, RoomController room, System.Random rng)
	{
		this.lg = lg;
		this.room = room;
		room.decorations = decorations;
		room.decorSpawnChane = decorSpawnChance;
		room.spawnItems = spawnItems;
		cRNG = new System.Random(rng.Next());
	}

	public virtual void Build()
	{
		building = true;
		GameObject gameObject = new GameObject("Object");
		gameObject.transform.parent = room.transform;
		gameObject.transform.position = room.transform.position;
		objectsTransform = gameObject.transform;
	}

	protected virtual void Build2()
	{
	}

	public virtual void Finish()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public T PlaceObject<T>(T prefab, Vector3 pos, Quaternion rotation) where T : Component
	{
		T val = UnityEngine.Object.Instantiate(prefab, objectsTransform);
		Vector3 localPosition = pos * 10f + Vector3.right * ((float)room.position.x * 10f) + Vector3.forward * ((float)room.position.z * 10f);
		val.transform.localPosition = localPosition;
		val.transform.rotation = rotation;
		return val;
	}
}
