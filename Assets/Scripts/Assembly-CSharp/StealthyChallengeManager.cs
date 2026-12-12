using UnityEngine;

public class StealthyChallengeManager : BaseGameManager
{
	[SerializeField]
	private ItemObject chalkEraser;

	public ChallengeWin winScreen;

	public override void Initialize()
	{
		base.Initialize();
		Singleton<CoreGameManager>.Instance.GetPlayer(0).RuleBreak("AfterHours", 1000000f);
		ec.map.CompleteMap();
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.AddItem(chalkEraser);
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.AddItem(chalkEraser);
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.AddItem(chalkEraser);
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.AddItem(chalkEraser);
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.AddItem(chalkEraser);
	}

	protected override void ExitedSpawn()
	{
		base.ExitedSpawn();
		foreach (NPC npc in ec.Npcs)
		{
			if (npc.Character == Character.Principal)
			{
				ec.map.AddArrow(npc.transform, Color.gray);
			}
		}
		ec.GetBaldi().GetAngry(10f);
	}

	public override void LoadNextLevel()
	{
		AudioListener.pause = true;
		Time.timeScale = 0f;
		Singleton<CoreGameManager>.Instance.disablePause = true;
		winScreen.gameObject.SetActive(value: true);
	}
}
