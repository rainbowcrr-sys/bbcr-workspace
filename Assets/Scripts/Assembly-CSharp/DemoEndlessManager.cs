using UnityEngine;

public class DemoEndlessManager : ClassicDemoManager
{
	[SerializeField]
	private BaldiSpeedIncreaser bsi;

	public float respawnTime = 60f;

	public override void Initialize()
	{
		base.Initialize();
		endless = true;
	}

	public override void BeginPlay()
	{
		base.BeginPlay();
		endlessActive = true;
	}

	public override void CorruptMath()
	{
		if (base.FoundNotebooks == 2)
		{
			corruptMath = true;
		}
		else
		{
			corruptMath = false;
		}
	}

	public override void CollectNotebook(Notebook notebook)
	{
		base.CollectNotebook(notebook);
		notebook.activity.StartResetTimer(respawnTime);
	}

	public override void CollectNotebooks(int count)
	{
		notebookAngerVal = 0f;
		base.CollectNotebooks(count);
		AngerBaldi((float)(-1 * count) * Mathf.Max(bsi.AngerPerIncrease * 15f, 1f));
		Singleton<CoreGameManager>.Instance.GetHud(0).UpdateText(0, foundNotebooks + " Notebooks");
		if (foundNotebooks >= 20)
		{
			Singleton<AchievementManager>.Instance.Set(Achievement.endless3, status: true);
		}
		else if (foundNotebooks >= 15)
		{
			Singleton<AchievementManager>.Instance.Set(Achievement.endless2, status: true);
		}
		else if (foundNotebooks >= 10)
		{
			Singleton<AchievementManager>.Instance.Set(Achievement.endless1, status: true);
		}
	}

	public override void ActivateSpoopMode()
	{
		base.ActivateSpoopMode();
		bsi.Initialize(ec);
	}

	protected override void AllNotebooks()
	{
	}

	public override void EndGame(Transform player, Baldi baldi, bool fieldTrip)
	{
		Singleton<HighScoreManager>.Instance.revealScore = true;
		Singleton<HighScoreManager>.Instance.currentScore = foundNotebooks;
		Singleton<HighScoreManager>.Instance.currentStyle = ClassicStyle.Demo;
		base.EndGame(player, baldi, fieldTrip);
	}

	protected override void HatchTriggerEntered(GameObject source)
	{
	}
}
