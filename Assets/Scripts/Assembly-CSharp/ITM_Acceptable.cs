using UnityEngine;

public class ITM_Acceptable : Item
{
	[SerializeField]
	private Items item;

	private RaycastHit hit;

	[SerializeField]
	private SoundObject audUse;

	public override bool Use(PlayerManager pm)
	{
		if (Physics.Raycast(pm.transform.position, Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.forward, out hit, pm.pc.reach, pm.pc.ClickLayers))
		{
			IItemAcceptor[] components = hit.transform.GetComponents<IItemAcceptor>();
			foreach (IItemAcceptor itemAcceptor in components)
			{
				if (itemAcceptor != null && itemAcceptor.ItemFits(item))
				{
					itemAcceptor.InsertItem(pm, pm.ec);
					Object.Destroy(base.gameObject);
					if (audUse != null)
					{
						Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audUse);
					}
					return true;
				}
			}
		}
		Object.Destroy(base.gameObject);
		return false;
	}
}
