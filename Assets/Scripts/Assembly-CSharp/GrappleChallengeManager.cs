using UnityEngine;

public class GrappleChallengeManager : BaseGameManager
{
	[SerializeField]
	private ItemObject hook;

	[SerializeField]
	private float bookMultiplier = 2f;

	public ChallengeWin winScreen;

	public override void Initialize()
	{
		base.Initialize();
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed = 0f;
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed = 0f;
		ec.map.CompleteMap();
	}

	private new void Update()
	{
		if (playStarted)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.SetItem(hook, 0);
		}
	}

	public override void AngerBaldi(float val)
	{
		base.AngerBaldi(val * bookMultiplier);
	}

	public override void LoadNextLevel()
	{
		AudioListener.pause = true;
		Time.timeScale = 0f;
		Singleton<CoreGameManager>.Instance.disablePause = true;
		winScreen.gameObject.SetActive(value: true);
	}
}
