using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomObjectSpawner : MonoBehaviour
{
	[SerializeField]
	private EnvironmentController environmentController;

	[SerializeField]
	public WeightedTransform[] prefab;

	private List<Collider> boundaries = new List<Collider>();

	private List<Transform> objectsSpawned = new List<Transform>();

	[SerializeField]
	private Vector3 minRange = Vector3.zero;

	[SerializeField]
	private Vector3 maxRange = Vector3.zero;

	private Vector3 _position;

	private BufferShape bufferShape;

	private float bufferRadius = 1f;

	private Vector3 bufferDimensions = Vector3.one;

	[SerializeField]
	private int minCount = 10;

	[SerializeField]
	private int maxCount = 100;

	[SerializeField]
	private int buildsPerFrame = 100;

	[SerializeField]
	private int maxAttempts = 1000;

	private int setCount;

	[SerializeField]
	private bool spawnOnStart;

	[SerializeField]
	private bool rotate;

	[SerializeField]
	private bool center;

	private bool finished;

	[SerializeField]
	private float rotationIncrement = 90f;

	private Quaternion _rotation = Quaternion.identity;

	private Transform _buffer;

	private BoxCollider _boxCollider;

	private SphereCollider _sphereCollider;

	private CapsuleCollider _capsuleCollider;

	private System.Random cRNG;

	public bool Finished => finished;

	public List<Transform> ObjectsSpawned => new List<Transform>(objectsSpawned);

	private void Start()
	{
		if (spawnOnStart)
		{
			StartCoroutine(Spawn(environmentController));
		}
	}

	public void SetRange(Vector3 min, Vector3 max)
	{
		minRange = min;
		maxRange = max;
	}

	public void StartSpawner(EnvironmentController ec, System.Random cRNG)
	{
		this.cRNG = cRNG;
		environmentController = ec;
		CreateBoundaries();
		objectsSpawned.Clear();
		StartCoroutine(Spawn(ec));
	}

	private IEnumerator Spawn(EnvironmentController ec)
	{
		int count = 0;
		int attempts = 0;
		int builds = 0;
		setCount = cRNG.Next(minCount, maxCount);
		while (count < setCount)
		{
			for (; builds < buildsPerFrame; builds++)
			{
				if (count >= setCount)
				{
					break;
				}
				WeightedSelection<Transform>[] items = prefab;
				Transform transform = WeightedSelection<Transform>.ControlledRandomSelection(items, cRNG);
				_buffer = transform.Find("Buffer");
				_boxCollider = null;
				_sphereCollider = null;
				_capsuleCollider = null;
				if (_buffer != null)
				{
					_boxCollider = _buffer.GetComponent<BoxCollider>();
					_sphereCollider = _buffer.GetComponent<SphereCollider>();
					_capsuleCollider = _buffer.GetComponent<CapsuleCollider>();
					if (_boxCollider != null)
					{
						bufferShape = BufferShape.Box;
						bufferDimensions = _boxCollider.size / 2f;
					}
					else if (_sphereCollider != null)
					{
						bufferShape = BufferShape.Sphere;
						bufferRadius = _sphereCollider.radius;
					}
					else if (_capsuleCollider != null)
					{
						bufferShape = BufferShape.Sphere;
						bufferRadius = _capsuleCollider.radius;
					}
					else
					{
						bufferShape = BufferShape.Null;
					}
				}
				if (!center)
				{
					_position.x = (float)cRNG.NextDouble() * (maxRange.x - minRange.x) + minRange.x;
					_position.y = (float)cRNG.NextDouble() * (maxRange.y - minRange.y) + minRange.y;
					_position.z = (float)cRNG.NextDouble() * (maxRange.z - minRange.z) + minRange.z;
				}
				else
				{
					_position.x = (maxRange.x - minRange.x) / 2f + minRange.x;
					_position.y = (maxRange.y - minRange.y) / 2f + minRange.y;
					_position.z = (maxRange.z - minRange.z) / 2f + minRange.z;
				}
				if (rotate)
				{
					_rotation.eulerAngles = new Vector3(0f, (float)cRNG.Next(0, Mathf.RoundToInt(360f / rotationIncrement)) * rotationIncrement, 0f);
				}
				if (bufferShape == BufferShape.Sphere)
				{
					while (Physics.CheckSphere(_position + base.transform.position, bufferRadius, 4096) && attempts < maxAttempts)
					{
						if (!center)
						{
							_position.x = (float)cRNG.NextDouble() * (maxRange.x - minRange.x) + minRange.x;
							_position.y = (float)cRNG.NextDouble() * (maxRange.y - minRange.y) + minRange.y;
							_position.z = (float)cRNG.NextDouble() * (maxRange.z - minRange.z) + minRange.z;
						}
						else
						{
							_position.x = (maxRange.x - minRange.x) / 2f + minRange.x;
							_position.y = (maxRange.y - minRange.y) / 2f + minRange.y;
							_position.z = (maxRange.z - minRange.z) / 2f + minRange.z;
						}
						if (rotate)
						{
							_rotation.eulerAngles = new Vector3(0f, (float)cRNG.Next(0, Mathf.RoundToInt(360f / rotationIncrement)) * rotationIncrement, 0f);
						}
						attempts++;
					}
				}
				else if (bufferShape == BufferShape.Box)
				{
					while (Physics.CheckBox(_position + base.transform.position, bufferDimensions, _rotation, 4096) && attempts < maxAttempts)
					{
						if (!center)
						{
							_position.x = (float)cRNG.NextDouble() * (maxRange.x - minRange.x) + minRange.x;
							_position.y = (float)cRNG.NextDouble() * (maxRange.y - minRange.y) + minRange.y;
							_position.z = (float)cRNG.NextDouble() * (maxRange.z - minRange.z) + minRange.z;
						}
						else
						{
							_position.x = (maxRange.x - minRange.x) / 2f + minRange.x;
							_position.y = (maxRange.y - minRange.y) / 2f + minRange.y;
							_position.z = (maxRange.z - minRange.z) / 2f + minRange.z;
						}
						if (rotate)
						{
							_rotation.eulerAngles = new Vector3(0f, (float)cRNG.Next(0, Mathf.RoundToInt(360f / rotationIncrement)) * rotationIncrement, 0f);
						}
						attempts++;
					}
				}
				if (attempts < maxAttempts)
				{
					Transform transform2 = UnityEngine.Object.Instantiate(transform, base.transform);
					transform2.localPosition = _position;
					transform2.localRotation = _rotation;
					EnvironmentObject.GiveController(transform2, ec);
					objectsSpawned.Add(transform2);
				}
				attempts = 0;
				count++;
			}
			builds = 0;
			yield return null;
		}
		foreach (Collider boundary in boundaries)
		{
			UnityEngine.Object.Destroy(boundary.gameObject);
		}
		finished = true;
	}

	private void CreateBoundaries()
	{
		for (int i = 0; i < 4; i++)
		{
			BoxCollider boxCollider = new GameObject().AddComponent<BoxCollider>();
			boxCollider.gameObject.layer = 12;
			boundaries.Add(boxCollider);
			switch ((Direction)i)
			{
			case Direction.North:
				boxCollider.transform.position = new Vector3(maxRange.x - (maxRange.x - minRange.x) / 2f, 5f + environmentController.transform.position.y, maxRange.z);
				boxCollider.size = new Vector3(maxRange.x - minRange.x, 10f, 0f);
				break;
			case Direction.East:
				boxCollider.transform.position = new Vector3(maxRange.x, 5f + environmentController.transform.position.y, maxRange.z - (maxRange.z - minRange.z) / 2f);
				boxCollider.size = new Vector3(0f, 10f, maxRange.z - minRange.z);
				break;
			case Direction.South:
				boxCollider.transform.position = new Vector3(maxRange.x - (maxRange.x - minRange.x) / 2f, 5f + environmentController.transform.position.y, minRange.z);
				boxCollider.size = new Vector3(maxRange.x - minRange.x, 10f, 0f);
				break;
			case Direction.West:
				boxCollider.transform.position = new Vector3(minRange.x, 5f + environmentController.transform.position.y, maxRange.z - (maxRange.z - minRange.z) / 2f);
				boxCollider.size = new Vector3(0f, 10f, maxRange.z - minRange.z);
				break;
			}
		}
	}
}
