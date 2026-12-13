using UnityEngine;

public class ITM_ZestyBar : Item
{
	public override bool Use(PlayerManager pm)
	{
		pm.plm.stamina = pm.plm.staminaMax * 2f;
		Object.Destroy(base.gameObject);
		return true;
	}
}
