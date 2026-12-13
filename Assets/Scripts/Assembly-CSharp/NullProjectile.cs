using UnityEngine;

public class NullProjectile : MonoBehaviour
{
	private Transform targetTransform;

	private ClassicNullManager cnm;

	[SerializeField]
	private GameObject visibleObject;

	[SerializeField]
	private LayerMask layerMask;

	private Vector3 spawnPoint;

	[SerializeField]
	private float speed = 100f;

	[SerializeField]
	private float rotationOffset;

	private float life = 10f;

	private int initLayer;

	private bool held;

	private bool thrown;

	private bool clickBuffer;

	private bool hit;

	public void Initialize(ClassicNullManager cnm)
	{
		this.cnm = cnm;
		initLayer = visibleObject.layer;
		spawnPoint = base.transform.position;
	}

	private void Update()
	{
		if (held)
		{
			visibleObject.layer = 29;
			base.transform.localEulerAngles = targetTransform.localEulerAngles + rotationOffset * Vector3.up;
			if (!clickBuffer && Singleton<InputManager>.Instance.GetDigitalInput("Interact", onDown: true))
			{
				Throw();
			}
			clickBuffer = false;
		}
		else
		{
			visibleObject.layer = initLayer;
		}
		if (thrown)
		{
			base.transform.position += base.transform.forward * speed * Time.deltaTime;
			life -= Time.deltaTime;
			if (life <= 0f)
			{
				Respawn();
			}
		}
	}

	private void Respawn()
	{
		thrown = false;
		held = false;
		life = 10f;
		base.transform.rotation = Quaternion.identity;
		base.transform.position = spawnPoint;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (thrown && !hit && other.name.Contains("NULL"))
		{
			hit = true;
			other.GetComponent<NullNPC>().Hit();
			Object.Destroy(base.gameObject);
		}
		if (!thrown && other.CompareTag("Player") && cnm.CurrentProjectile == null)
		{
			held = true;
			cnm.PickupProjectile(this);
			targetTransform = Singleton<CoreGameManager>.Instance.GetCamera(0).transform;
			clickBuffer = true;
		}
	}

	private void LateUpdate()
	{
		if (held)
		{
			base.transform.position = targetTransform.position + targetTransform.forward * 4f;
		}
	}

	private void Throw()
	{
		thrown = true;
		base.transform.position = targetTransform.position;
		base.transform.rotation = targetTransform.rotation;
		held = false;
		cnm.DropProjectile();
	}
}
