using UnityEngine;

public class SpeedyChallengeManager : BaseGameManager
{
	public ChallengeWin winScreen;

	public override void Initialize()
	{
		base.Initialize();
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed = 70f;
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed = 100f;
		ec.map.CompleteMap();
		notebookAngerVal = 0f;
	}

	protected override void ExitedSpawn()
	{
		base.ExitedSpawn();
		ec.GetBaldi().GetAngry(42f);
	}

	public override void LoadNextLevel()
	{
		AudioListener.pause = true;
		Time.timeScale = 0f;
		Singleton<CoreGameManager>.Instance.disablePause = true;
		winScreen.gameObject.SetActive(value: true);
	}
}
