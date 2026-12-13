using UnityEngine;

public class ITM_Scissors : Item
{
	private RaycastHit hit;

	[SerializeField]
	private LayerMask clickMask;

	public override bool Use(PlayerManager pm)
	{
		if (pm.jumpropes.Count > 0)
		{
			while (pm.jumpropes.Count > 0)
			{
				pm.jumpropes[0].End(success: false);
			}
			Object.Destroy(base.gameObject);
			return true;
		}
		if (Gum.playerGum.Count > 0)
		{
			foreach (Gum item in Gum.playerGum)
			{
				item.Cut();
			}
			Object.Destroy(base.gameObject);
			return true;
		}
		if (Physics.Raycast(pm.transform.position, Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.forward, out hit, pm.pc.reach, clickMask))
		{
			IItemAcceptor component = hit.transform.GetComponent<IItemAcceptor>();
			if (component != null && component.ItemFits(Items.Scissors))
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
