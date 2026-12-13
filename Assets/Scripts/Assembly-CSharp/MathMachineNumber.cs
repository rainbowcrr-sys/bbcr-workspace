using System.Collections;
using UnityEngine;

public class MathMachineNumber : MonoBehaviour, IClickable<int>
{
	public MathMachine mathMachine;

	[SerializeField]
	private Balloon floater;

	[SerializeField]
	private int value;

	private int initialSpriteLayer;

	[SerializeField]
	private Transform sprite;

	[SerializeField]
	private Vector3 spriteHeldPosition;

	private Vector3 spriteInitPosition;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audPop;

	[SerializeField]
	private Collider collider;

	public bool trackPlayer;

	private bool available = true;

	public Balloon Floater => floater;

	public bool Available => available;

	public int Value => value;

	private void Start()
	{
		spriteInitPosition = sprite.localPosition;
		initialSpriteLayer = sprite.gameObject.layer;
	}

	public void Clicked(int playerNumber)
	{
		mathMachine.NumberClicked(value, playerNumber);
	}

	public void TrackPlayer(PlayerManager player, int playerNumber)
	{
		trackPlayer = true;
		StartCoroutine(Tracker(player, playerNumber));
	}

	public void Disable()
	{
		collider.enabled = false;
	}

	public void Pop()
	{
		sprite.gameObject.SetActive(value: false);
		floater.Stop();
		collider.enabled = false;
		audMan.PlaySingle(audPop);
		StartCoroutine(PopWait());
	}

	private IEnumerator Tracker(PlayerManager player, int playerNumber)
	{
		floater.enabled = false;
		sprite.localPosition = spriteHeldPosition;
		sprite.gameObject.layer = 29;
		while (trackPlayer && !player.hidden)
		{
			base.transform.position = player.transform.position;
			base.transform.rotation = player.transform.rotation;
			if (!mathMachine.room.containsPosition(base.transform.position))
			{
				trackPlayer = false;
				mathMachine.NumberDropped(playerNumber);
			}
			yield return null;
		}
		floater.enabled = true;
		base.transform.eulerAngles = Vector3.zero;
		sprite.localPosition = spriteInitPosition;
		sprite.gameObject.layer = initialSpriteLayer;
	}

	private IEnumerator PopWait()
	{
		yield return null;
		while (audMan.IsPlaying)
		{
			yield return null;
		}
		Object.Destroy(base.gameObject);
	}

	public void Use()
	{
		available = false;
	}
}
