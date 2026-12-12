using UnityEngine;

public class MainGameManager : BaseGameManager
{
	[SerializeField]
	private HappyBaldi happyBaldiPre;

	[SerializeField]
	private Ambience ambience;

	public override void Initialize()
	{
		base.Initialize();
		CreateHappyBaldi();
	}

	public override void BeginPlay()
	{
		base.BeginPlay();
		Singleton<MusicManager>.Instance.PlayMidi("school", loop: true);
		Singleton<MusicManager>.Instance.SetLoop(val: true);
	}

	public override void BeginSpoopMode()
	{
		base.BeginSpoopMode();
		ambience.Initialize(ec);
	}

	private void CreateHappyBaldi()
	{
		HappyBaldi happyBaldi = Object.Instantiate(happyBaldiPre, ec.transform);
		happyBaldi.Ec = ec;
		happyBaldi.transform.position = ec.spawnPoint + Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.forward * 20f;
	}

	public override void LoadNextLevel()
	{
		PrepareToLoad();
		int points = 0;
		if (time <= levelObject.timeBonusLimit)
		{
			points = levelObject.timeBonusVal;
		}
		Singleton<CoreGameManager>.Instance.AddPoints(points, 0, playAnimation: false);
		Singleton<CoreGameManager>.Instance.AwardGradeBonus();
	}

	public override void RestartLevel()
	{
		PrepareToLoad();
	}

	public override void CollectNotebooks(int count)
	{
		base.CollectNotebooks(count);
	}

	public override void CollectNotebook(Notebook notebook)
	{
		base.CollectNotebook(notebook);
		if (notebook.activity.GetType().Name == "NoActivity")
		{
			Singleton<CoreGameManager>.Instance.AddPoints(10, 0, playAnimation: true);
		}
	}

	protected override void AllNotebooks()
	{
		base.AllNotebooks();
		foreach (Activity activity in ec.activities)
		{
			if (activity != lastActivity)
			{
				activity.Corrupt(val: false);
				activity.SetBonusMode(val: true);
			}
		}
	}
}
