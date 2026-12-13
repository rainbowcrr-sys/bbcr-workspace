using UnityEngine;

public class CoinDoor : MonoBehaviour, IItemAcceptor
{
	[SerializeField]
	private SwingDoor swingDoor;

	[SerializeField]
	private Material coinDoorOverlay;

	public Material[] originalOverlays;

	[SerializeField]
	private bool lockOnStart = true;

	private void Start()
	{
		if (originalOverlays.Length == 0)
		{
			originalOverlays = new Material[swingDoor.overlayLocked.Length];
			for (int i = 0; i < swingDoor.overlayLocked.Length; i++)
			{
				originalOverlays[i] = swingDoor.overlayLocked[i];
				swingDoor.overlayLocked[i] = coinDoorOverlay;
			}
		}
		if (lockOnStart)
		{
			swingDoor.Lock(cancelTimer: true);
			lockOnStart = false;
		}
	}

	public void InsertItem(PlayerManager player, EnvironmentController ec)
	{
		for (int i = 0; i < swingDoor.overlayLocked.Length; i++)
		{
			swingDoor.overlayLocked[i] = originalOverlays[i];
		}
		swingDoor.Unlock();
		Object.Destroy(this);
	}

	public bool ItemFits(Items item)
	{
		return item == Items.Quarter;
	}
}
