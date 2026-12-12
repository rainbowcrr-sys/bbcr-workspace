using UnityEngine;

public class ITM_SwingDoorLock : Item
{
	private RaycastHit hit;

	public override bool Use(PlayerManager pm)
	{
		if (Physics.Raycast(pm.transform.position, Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.forward, out hit, pm.pc.reach, pm.pc.ClickLayers))
		{
			IItemAcceptor component = hit.transform.GetComponent<IItemAcceptor>();
			if (component != null && component.ItemFits(Items.DoorLock))
			{
				component.InsertItem(pm, pm.ec);
				Object.Destroy(base.gameObject);
				return true;
			}
		}
		Object.Destroy(base.gameObject);
		return false;
	}
}
