using UnityEngine;

public class Balloon : MonoBehaviour
{
	private EnvironmentController ec;

	[SerializeField]
	private Rigidbody rb;

	public float minX;

	public float minZ;

	public float maxX;

	public float maxZ;

	[SerializeField]
	private float radius = 1f;

	[SerializeField]
	private float minDirectionTime = 2.5f;

	[SerializeField]
	private float maxDirectionTime = 10f;

	private float directionTime;

	private Vector3 direction;

	private Vector3 _position;

	public float speed = 10f;

	public float minSpeed = 1f;

	[SerializeField]
	private bool limits = true;

	[SerializeField]
	private bool changeWhenSlow;

	private void Start()
	{
		ChangeDirection();
		directionTime = Random.Range(minDirectionTime, maxDirectionTime);
		if (rb == null)
		{
			rb = GetComponent<Rigidbody>();
		}
	}

	private void Update()
	{
		directionTime -= Time.deltaTime;
		if (directionTime <= 0f || (changeWhenSlow && rb.velocity.magnitude < minSpeed))
		{
			ChangeDirection();
			directionTime = Random.Range(minDirectionTime, maxDirectionTime);
		}
		rb.velocity = direction * speed;
		if (limits)
		{
			if (base.transform.position.x - radius < minX)
			{
				_position = base.transform.position;
				_position.x = minX + radius;
				base.transform.position = _position;
				ChangeDirection();
			}
			else if (base.transform.position.x + radius > maxX)
			{
				_position = base.transform.position;
				_position.x = maxX - radius;
				base.transform.position = _position;
				ChangeDirection();
			}
			if (base.transform.position.z - radius < minZ)
			{
				_position = base.transform.position;
				_position.z = minZ + radius;
				base.transform.position = _position;
				ChangeDirection();
			}
			else if (base.transform.position.z + radius > maxZ)
			{
				_position = base.transform.position;
				_position.z = maxZ - radius;
				base.transform.position = _position;
				ChangeDirection();
			}
		}
	}

	public void Initialize(RoomController rc)
	{
		ec = rc.ec;
		base.transform.position = rc.RandomTileNoGarbage(includeOffLimits: true, includeWithObjects: true).transform.position;
		minX = ec.RealRoomMin(rc).x;
		maxX = ec.RealRoomMax(rc).x;
		minZ = ec.RealRoomMin(rc).z;
		maxZ = ec.RealRoomMax(rc).z;
	}

	private void OnCollisionEnter(Collision collision)
	{
		direction = Vector3.Reflect(direction, collision.contacts[0].normal);
	}

	private void ChangeDirection()
	{
		direction = Random.insideUnitCircle;
		direction.z = direction.y;
		direction.y = 0f;
		direction = direction.normalized;
	}

	public void Stop()
	{
		rb.velocity = Vector3.zero;
		base.enabled = false;
	}
}
