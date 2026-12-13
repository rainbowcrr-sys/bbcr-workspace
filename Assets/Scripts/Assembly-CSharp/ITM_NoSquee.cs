using UnityEngine;

public class ITM_NoSquee : Item
{
	private RaycastHit hit;

	[SerializeField]
	private SoundObject sound;

	[SerializeField]
	private int quietOpens = 4;

	public override bool Use(PlayerManager pm)
	{
		if (Physics.Raycast(pm.transform.position, Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.forward, out hit, pm.pc.reach, pm.pc.ClickLayers))
		{
			if (hit.transform.tag == "StandardDoor")
			{
				StandardDoor component = hit.transform.GetComponent<StandardDoor>();
				component.makesNoise = false;
				NoSqueeCounter noSqueeCounter = hit.transform.gameObject.AddComponent<NoSqueeCounter>();
				noSqueeCounter.Door = component;
				noSqueeCounter.Limit = quietOpens;
				component.OnPlayerOpen += noSqueeCounter.OnPlayerOpen;
				Object.Destroy(base.gameObject);
				Singleton<CoreGameManager>.Instance.audMan.PlaySingle(sound);
				return true;
			}
			IItemAcceptor component2 = hit.transform.GetComponent<IItemAcceptor>();
			if (component2 != null && component2.ItemFits(Items.Wd40))
			{
				component2.InsertItem(pm, pm.ec);
				Singleton<CoreGameManager>.Instance.audMan.PlaySingle(sound);
				Object.Destroy(base.gameObject);
				return true;
			}
		}
		Object.Destroy(base.gameObject);
		return false;
	}
}
