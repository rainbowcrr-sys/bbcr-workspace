using System.Collections;
using UnityEngine;

public class LockdownDoor : Door, IButtonReceiver
{
	[SerializeField]
	private MeshRenderer door;

	[SerializeField]
	private BoxCollider collider;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject doorLoop;

	[SerializeField]
	private SoundObject doorEnd;

	private IEnumerator doorMover;

	[SerializeField]
	private float speed = 1f;

	[SerializeField]
	private float collisionHeight = 6f;

	public float originalHeight;

	[SerializeField]
	private bool openOnStart = true;

	[SerializeField]
	private bool setHeightOnStart = true;

	private bool moving;

	private void Awake()
	{
		if (setHeightOnStart)
		{
			originalHeight = door.transform.localPosition.y;
			setHeightOnStart = false;
		}
	}

	public void Start()
	{
		if (openOnStart)
		{
			Open(cancelTimer: true, makeNoise: false);
		}
		else
		{
			InstantShut();
		}
	}

	public override void Shut()
	{
		base.Shut();
		if (moving)
		{
			StopCoroutine(doorMover);
		}
		doorMover = ShutAnimation();
		StartCoroutine(doorMover);
	}

	public override void Open(bool cancelTimer, bool makeNoise)
	{
		base.Open(cancelTimer, makeNoise);
		if (moving)
		{
			StopCoroutine(doorMover);
		}
		doorMover = OpenAnimation();
		StartCoroutine(doorMover);
	}

	public override void Toggle(bool cancelTimer, bool makeNoise)
	{
		if (!moving)
		{
			base.Toggle(cancelTimer, makeNoise);
		}
	}

	private IEnumerator ShutAnimation()
	{
		moving = true;
		audMan.QueueAudio(doorLoop);
		audMan.SetLoop(val: true);
		while (door.transform.position.y > 0f)
		{
			yield return null;
			door.transform.position -= Vector3.up * (speed * Time.deltaTime * ec.EnvironmentTimeScale);
			if (door.transform.position.y <= collisionHeight && !collider.enabled)
			{
				collider.enabled = true;
			}
		}
		moving = false;
		collider.enabled = true;
		door.transform.position -= Vector3.up * (0f - door.transform.position.y);
		audMan.FlushQueue(endCurrent: true);
		audMan.QueueAudio(doorEnd);
	}

	private IEnumerator OpenAnimation()
	{
		if (door.transform.position.y >= originalHeight)
		{
			door.transform.position -= Vector3.up * (door.transform.position.y - originalHeight);
			collider.enabled = false;
			yield break;
		}
		moving = true;
		audMan.QueueAudio(doorLoop);
		audMan.SetLoop(val: true);
		while (door.transform.position.y < originalHeight)
		{
			yield return null;
			door.transform.position += Vector3.up * (speed * Time.deltaTime * ec.EnvironmentTimeScale);
			if (door.transform.position.y > collisionHeight && collider.enabled)
			{
				collider.enabled = false;
			}
		}
		moving = false;
		collider.enabled = false;
		door.transform.position -= Vector3.up * (door.transform.position.y - originalHeight);
		audMan.FlushQueue(endCurrent: true);
		audMan.QueueAudio(doorEnd);
	}

	public void InstantShut()
	{
		Shut();
		Vector3 vector = door.transform.position;
		vector.y = 0f;
		door.transform.position = vector;
		openOnStart = false;
	}

	public void ButtonPressed(bool val)
	{
		Toggle(cancelTimer: true, makeNoise: false);
	}
}
