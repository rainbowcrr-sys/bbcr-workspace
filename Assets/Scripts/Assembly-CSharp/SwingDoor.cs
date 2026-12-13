using UnityEngine;

public class SwingDoor : Door, IItemAcceptor
{
	[SerializeField]
	private float defaultTime = 2f;

	public AudioManager audMan;

	public MeshRenderer[] doors;

	public MeshCollider[] colliders;

	public Material[] mask;

	public Material[] overlayShut;

	public Material[] overlayOpen;

	public Material[] overlayLocked;

	private Texture[] bg = new Texture[2];

	public SoundObject audDoorOpen;

	[SerializeField]
	private float lockTime = 30f;

	protected virtual void Start()
	{
		if (bOffset.x == 0 && bOffset.z == 0)
		{
			bOffset = direction.ToIntVector2();
		}
		bg[0] = base.aTile.room.wallTex;
		bg[1] = base.bTile.room.wallTex;
		UpdateTextures();
	}

	public void UpdateTextures()
	{
		for (int i = 0; i < doors.Length; i++)
		{
			if (!locked)
			{
				MaterialModifier.ChangeHole(doors[i], mask[i], overlayShut[i]);
			}
			else
			{
				MaterialModifier.ChangeHole(doors[i], mask[i], overlayLocked[i]);
			}
			MaterialModifier.SetBase(doors[i], bg[i]);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if ((other.tag == "Player" || (other.tag == "NPC" && other.isTrigger)) && !locked)
		{
			if (other.tag == "Player")
			{
				OpenTimed(defaultTime, makeNoise: true);
			}
			else if (other.isTrigger)
			{
				OpenTimed(defaultTime, makeNoise: false);
			}
		}
	}

	public override void OpenTimed(float time, bool makeNoise)
	{
		if (!locked)
		{
			for (int i = 0; i < doors.Length; i++)
			{
				MaterialModifier.ChangeOverlay(doors[i], overlayOpen[i]);
				if (!open)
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
			MaterialModifier.ChangeOverlay(doors[i], overlayShut[i]);
			_ = open;
		}
		base.Shut();
	}

	public override void Lock(bool cancelTimer)
	{
		base.Lock(cancelTimer);
		Shut();
		for (int i = 0; i < doors.Length; i++)
		{
			colliders[i].enabled = true;
			MaterialModifier.ChangeOverlay(doors[i], overlayLocked[i]);
		}
	}

	public override void Unlock()
	{
		base.Unlock();
		for (int i = 0; i < doors.Length; i++)
		{
			colliders[i].enabled = false;
			MaterialModifier.ChangeOverlay(doors[i], overlayShut[i]);
		}
	}

	public void InsertItem(PlayerManager player, EnvironmentController ec)
	{
		LockTimed(lockTime);
	}

	public bool ItemFits(Items item)
	{
		if (item == Items.DoorLock && !locked)
		{
			return true;
		}
		return false;
	}
}
