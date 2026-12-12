using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Whirlpool : MonoBehaviour
{
	public EnvironmentController ec;

	private List<MovementModifier> moveMods = new List<MovementModifier>();

	private List<Transform> transforms = new List<Transform>();

	public Whirlpool whirlpoolPre;

	public FloodEvent flood;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SphereCollider sphereCollider;

	[SerializeField]
	private LayerMask layerMask;

	[SerializeField]
	private float rotationSpeed = 90f;

	[SerializeField]
	private float centerForceOffset = 1f;

	[SerializeField]
	private float maxForce = 20f;

	[SerializeField]
	private float formTime = 5f;

	[SerializeField]
	private float timeUntilItemRemoved = 5f;

	[SerializeField]
	private float sinkSpeed = 2f;

	private float _force;

	private Ray ray;

	private RaycastHit[] hits;

	private List<Transform> hitTransforms = new List<Transform>();

	private Transform subject;

	private Vector3 _direction;

	public float _distance;

	public float timeLeft;

	private bool _obstacleHit;

	private bool teleporting;

	public float FormTime
	{
		set
		{
			formTime = value;
		}
	}

	private void Start()
	{
		StartCoroutine(Form());
		timeLeft = timeUntilItemRemoved;
	}

	private void Update()
	{
		base.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime * ec.EnvironmentTimeScale);
		for (int i = 0; i < transforms.Count; i++)
		{
			if (transforms[i] == null)
			{
				transforms.RemoveAt(i);
				moveMods.RemoveAt(i);
				i--;
				continue;
			}
			_distance = Vector3.Distance(base.transform.position, transforms[i].position);
			ray = new Ray(base.transform.position, transforms[i].position - base.transform.position);
			hits = Physics.RaycastAll(ray, _distance, layerMask, QueryTriggerInteraction.Ignore);
			hitTransforms.Clear();
			_obstacleHit = false;
			RaycastHit[] array = hits;
			for (int j = 0; j < array.Length; j++)
			{
				RaycastHit raycastHit = array[j];
				hitTransforms.Add(raycastHit.transform);
				if (raycastHit.transform.tag != "Player" && raycastHit.transform.tag != "NPC")
				{
					_obstacleHit = true;
				}
			}
			if (!_obstacleHit && hitTransforms.Contains(transforms[i]))
			{
				_direction = base.transform.position + base.transform.forward * centerForceOffset - transforms[i].position;
				_direction.y = 0f;
				_distance = Vector3.Distance(base.transform.position + base.transform.forward * centerForceOffset + Vector3.up * 5f, transforms[i].position);
				_force = (sphereCollider.radius - Mathf.Min(_distance, sphereCollider.radius)) / sphereCollider.radius * maxForce * ec.EnvironmentTimeScale;
				if (_force * Time.deltaTime > _distance)
				{
					moveMods[i].movementAddend = _direction.normalized * _distance / Time.deltaTime;
				}
				else
				{
					moveMods[i].movementAddend = _direction.normalized * _force;
				}
				if (_distance <= 5f)
				{
					base.gameObject.layer = 19;
					StartCoroutine(Teleport(transforms[i], transforms[i].CompareTag("Player")));
					StartCoroutine(Close());
				}
			}
			else
			{
				moveMods[i].movementAddend = Vector3.zero;
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" || (other.tag == "NPC" && other.isTrigger))
		{
			transforms.Add(other.transform);
			MovementModifier item = new MovementModifier(Vector3.zero, 1f);
			moveMods.Add(item);
			other.GetComponent<ActivityModifier>().moveMods.Add(item);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (!(other.tag == "Player") && (!(other.tag == "NPC") || !other.isTrigger))
		{
			return;
		}
		for (int i = 0; i < transforms.Count; i++)
		{
			if (other.transform == transforms[i])
			{
				transforms.RemoveAt(i);
				other.GetComponent<ActivityModifier>().moveMods.Remove(moveMods[i]);
				moveMods.RemoveAt(i);
				break;
			}
		}
	}

	public void ClearMoveMods()
	{
		foreach (Transform transform in transforms)
		{
			ActivityModifier component = transform.GetComponent<ActivityModifier>();
			foreach (MovementModifier moveMod in moveMods)
			{
				component.moveMods.Remove(moveMod);
			}
		}
	}

	private IEnumerator Form()
	{
		Vector3 scale = base.transform.localScale;
		scale.x = 0f;
		scale.z = 0f;
		float time = 0f;
		while (time < formTime)
		{
			time += Time.deltaTime * ec.EnvironmentTimeScale;
			scale.x = time / formTime;
			scale.z = time / formTime;
			base.transform.localScale = scale;
			audMan.audioDevice.volume = time / formTime;
			yield return null;
		}
		base.transform.localScale = Vector3.one;
		sphereCollider.enabled = true;
		audMan.audioDevice.volume = 1f;
	}

	public void StartClose()
	{
		StopAllCoroutines();
		StartCoroutine(Close());
	}

	private IEnumerator Close()
	{
		base.gameObject.layer = 19;
		Vector3 scale = base.transform.localScale;
		float time = formTime;
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.EnvironmentTimeScale;
			scale.x = time / formTime;
			scale.z = time / formTime;
			base.transform.localScale = scale;
			audMan.audioDevice.volume = time / formTime;
			yield return null;
		}
		base.transform.localScale = Vector3.zero;
		audMan.audioDevice.volume = 0f;
		ClearMoveMods();
		Object.Destroy(base.gameObject);
	}

	private IEnumerator Teleport(Transform subject, bool player)
	{
		Vector3 newPos = Vector3.zero;
		bool spawnGood = false;
		this.subject = subject;
		if (player)
		{
			subject.GetComponent<PlayerManager>().Hide(val: true);
		}
		else
		{
			subject.GetComponent<NPC>().DisableCollision(disable: true);
		}
		while (!spawnGood)
		{
			List<TileController> list = ec.AllTilesNoGarbage(includeOffLimits: false, includeWithObjects: true);
			int index = Random.Range(0, list.Count);
			newPos = list[index].transform.position;
			if (!ec.TileObstructed(list[index]))
			{
				spawnGood = true;
			}
			yield return null;
		}
		Whirlpool newPool = Object.Instantiate(whirlpoolPre);
		newPool.ec = ec;
		newPool.FormTime = 3f;
		newPool.transform.position = newPos;
		newPool.whirlpoolPre = whirlpoolPre;
		newPool.flood = flood;
		newPool.gameObject.layer = 19;
		flood.whirlpools.Add(newPool);
		float height = 5f;
		while (height > 1f)
		{
			height -= Time.deltaTime * ec.EnvironmentTimeScale * sinkSpeed;
			subject.position = base.transform.position + Vector3.up * height;
			yield return null;
		}
		height = 1f;
		subject.position = base.transform.position + Vector3.up * height;
		while (height < 5f)
		{
			height += Time.deltaTime * ec.EnvironmentTimeScale * sinkSpeed;
			subject.position = newPos + Vector3.up * height;
			yield return null;
		}
		subject.position = newPos + Vector3.up * 5f;
		if (player)
		{
			subject.GetComponent<PlayerManager>().Hide(val: false);
		}
		else
		{
			subject.GetComponent<NPC>().DisableCollision(disable: false);
		}
		this.subject = null;
		newPool.StartClose();
	}

	private void OnDestroy()
	{
		if (subject != null)
		{
			if (subject.CompareTag("Player"))
			{
				subject.GetComponent<PlayerManager>().Hide(val: false);
			}
			else
			{
				subject.GetComponent<NPC>().DisableCollision(disable: false);
			}
		}
	}
}
