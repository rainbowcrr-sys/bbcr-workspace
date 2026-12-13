using System.Collections.Generic;
using UnityEngine;

public class ClassicSwingDoor : MonoBehaviour
{
	public static List<ClassicSwingDoor> allClassicDoors = new List<ClassicSwingDoor>();

	public SwingDoor door;

	public SoundObject audYouNeed;

	private Material[] oldLockMat;

	private void Start()
	{
		oldLockMat = door.overlayLocked;
		door.overlayLocked = door.overlayShut;
		door.Lock(cancelTimer: true);
		allClassicDoors.Add(this);
	}

	private void OnDisable()
	{
		allClassicDoors.Remove(this);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && Singleton<BaseGameManager>.Instance.FoundNotebooks < 2 && !Singleton<CoreGameManager>.Instance.freeRun)
		{
			door.audMan.FlushQueue(endCurrent: true);
			door.audMan.QueueAudio(audYouNeed);
		}
	}

	public void Unlock()
	{
		door.Unlock();
		door.overlayLocked = oldLockMat;
	}
}
