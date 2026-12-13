using UnityEngine;

public class ITM_PrincipalWhistle : Item
{
	[SerializeField]
	private SoundObject audWhistle;

	public override bool Use(PlayerManager pm)
	{
		foreach (NPC npc in pm.ec.Npcs)
		{
			if (npc.Character == Character.Principal)
			{
				npc.GetComponent<Principal>().WhistleReact(pm.transform.position);
			}
			else if (npc.Character == Character.Baldi && npc.name.Contains("NULL"))
			{
				pm.ec.MakeNoise(pm.transform.position, 127);
				Singleton<BaseGameManager>.Instance.AngerBaldi(100f);
			}
		}
		Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audWhistle);
		Object.Destroy(base.gameObject);
		return true;
	}
}
