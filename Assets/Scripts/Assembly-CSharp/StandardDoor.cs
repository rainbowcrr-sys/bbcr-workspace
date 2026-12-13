using UnityEngine;

public class StandardDoor : Door, IClickable<int>, IItemAcceptor
{
	public delegate void OnPlayerOpenHandler();

	[SerializeField]
	private float defaultTime = 3f;

	public AudioManager audMan;

	public MeshRenderer[] doors;

	public MeshCollider[] colliders;

	private Texture2D[] bg = new Texture2D[2];

	public Material[] mask;

	public Material[] overlayShut;

	public Material[] overlayOpen;

	public SoundObject audDoorOpen;

	public SoundObject audDoorShut;

	public SoundObject audDoorLocked;

	public SoundObject audDoorLock;

	public SoundObject audDoorUnlock;

	private int startingLayer;

	public event OnPlayerOpenHandler OnPlayerOpen;

	private void Start()
	{
		bg[0] = base.aTile.room.wallTex;
		bg[1] = base.bTile.room.wallTex;
		overlayShut[1] = base.aTile.room.doorMats.shut;
		overlayShut[0] = base.bTile.room.doorMats.shut;
		overlayOpen[1] = base.aTile.room.doorMats.open;
		overlayOpen[0] = base.bTile.room.doorMats.open;
		UpdateTextures();
		startingLayer = doors[0].gameObject.layer;
	}

	public void Clicked(int player)
	{
		bool flag = open;
		OpenTimed(defaultTime, makesNoise);
		if (locked)
		{
			audMan.PlaySingle(audDoorLocked);
		}
		else if (!flag)
		{
			OnPlayerOpen?.Invoke();
		}
	}

	public void UpdateTextures()
	{
		for (int i = 0; i < doors.Length; i++)
		{
			MaterialModifier.ChangeHole(doors[i], mask[i], overlayShut[i]);
			MaterialModifier.SetBase(doors[i], bg[i]);
		}
	}

	public override void OpenTimed(float time, bool makeNoise)
	{
		if (!locked)
		{
			for (int i = 0; i < doors.Length; i++)
			{
				colliders[i].enabled = false;
				MaterialModifier.ChangeOverlay(doors[i], overlayOpen[i]);
				MeshRenderer[] array = doors;
				for (int j = 0; j < array.Length; j++)
				{
					array[j].gameObject.layer = 2;
				}
				if (!open && makesNoise)
				{
					audMan.PlaySingle(audDoorOpen);
				}
			}
		}
		base.OpenTimed(time, makeNoise);
	}

	public override void Shut()
	{
		for (int i = 0; i < doors.Length; i++)
		{
			colliders[i].enabled = true;
			MaterialModifier.ChangeOverlay(doors[i], overlayShut[i]);
			MeshRenderer[] array = doors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].gameObject.layer = startingLayer;
			}
			if (open && makesNoise)
			{
				audMan.PlaySingle(audDoorShut);
			}
		}
		base.Shut();
	}

	public override void Lock(bool cancelTimer)
	{
		if (!locked)
		{
			audMan.PlaySingle(audDoorLock);
		}
		base.Lock(cancelTimer);
	}

	public override void Unlock()
	{
		if (locked)
		{
			audMan.PlaySingle(audDoorUnlock);
		}
		base.Unlock();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (((other.CompareTag("NPC") || other.CompareTag("DoorOpener")) && other.isTrigger && !locked) || (other.CompareTag("Player") && other.GetComponent<ActivityModifier>().ForceTrigger))
		{
			OpenTimed(defaultTime, makeNoise: false);
		}
	}

	public void InsertItem(PlayerManager player, EnvironmentController ec)
	{
		Unlock();
	}

	public bool ItemFits(Items item)
	{
		if (item == Items.DetentionKey && locked)
		{
			return true;
		}
		return false;
	}
}
