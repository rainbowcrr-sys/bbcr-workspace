using UnityEngine;

public class ClassicDemoManager : ClassicGameManager
{
	protected bool endlessActive;

	[SerializeField]
	private PlusInfoScreen plusScreen;

	protected override void AwakeFunction()
	{
		base.AwakeFunction();
		secretAvailable = false;
		specialManagerFunction = new SpecialManagerFunction[1];
		specialManagerFunction[0] = HatchTriggerEntered;
	}

	public override void ActivityCompleted(bool correct, Activity activity)
	{
		base.ActivityCompleted(correct, activity);
		if (problems == 1)
		{
			foreach (Activity activity2 in ec.activities)
			{
				if (!activity2.IsCompleted)
				{
					activity2.Corrupt(val: true);
				}
			}
			if (correct)
			{
				SpawnQuarter();
			}
		}
		else if (problems == 2)
		{
			foreach (Activity activity3 in ec.activities)
			{
				if (activity3.Corrupted && (!activity3.IsCompleted || endlessActive))
				{
					activity3.Corrupt(val: false);
				}
			}
		}
		if (!correct && !spoopMode)
		{
			ActivateSpoopMode();
			ec.StartEventTimers();
			Singleton<MusicManager>.Instance.StopMidi();
		}
	}

	public override void CollectNotebooks(int count)
	{
		base.CollectNotebooks(count);
		if (ec.GetBaldi() != null && !Singleton<CoreGameManager>.Instance.hardMode && !endless)
		{
			ec.GetBaldi().GetAngry(count);
		}
	}

	protected override void AllNotebooks()
	{
		base.AllNotebooks();
		Singleton<MusicManager>.Instance.PlayMidi("Level_1_End", loop: true);
		foreach (Activity activity in ec.activities)
		{
			if (activity != lastActivity)
			{
				activity.Corrupt(val: false);
				activity.SetBonusMode(val: true);
			}
		}
	}

	protected virtual void HatchTriggerEntered(GameObject source)
	{
		secretAvailable = true;
		Singleton<AchievementManager>.Instance.Set(Achievement.demoSecret, status: true);
		Singleton<MusicManager>.Instance.StopMidi();
		Singleton<MusicManager>.Instance.StopFile();
		LoadNextLevel();
	}

	public override void LoadNextLevel()
	{
		StopAllCoroutines();
		AudioListener.pause = true;
		Time.timeScale = 0f;
		Singleton<CoreGameManager>.Instance.disablePause = true;
		Singleton<MusicManager>.Instance.StopFile();
		Singleton<AchievementManager>.Instance.Set(Achievement.demoWon, status: true);
		if (ec.SurpassedRealTime <= 300f)
		{
			Singleton<AchievementManager>.Instance.Set(Achievement.speedy, status: true);
		}
		if (!Singleton<PlayerFileManager>.Instance.demoWon && !Singleton<PlayerFileManager>.Instance.CheatsActive)
		{
			Singleton<PlayerFileManager>.Instance.demoWon = true;
			Singleton<PlayerFileManager>.Instance.revealUnlock = true;
			Singleton<PlayerFileManager>.Instance.unlockString = Singleton<LocalizationManager>.Instance.GetLocalizedText("Men_UnlockNotif") + Singleton<LocalizationManager>.Instance.GetLocalizedText("But_HardMode");
			Singleton<PlayerFileManager>.Instance.Save();
		}
		if (secretAvailable && !Singleton<PlayerFileManager>.Instance.debugMode)
		{
			LoadSecretEnding();
			Object.Instantiate(plusScreen).InitiateSelfDestruct();
			if (!Singleton<PlayerFileManager>.Instance.flags[3] && !Singleton<PlayerFileManager>.Instance.CheatsActive)
			{
				Singleton<PlayerFileManager>.Instance.flags[3] = true;
				Singleton<PlayerFileManager>.Instance.Save();
			}
		}
		else
		{
			Object.Instantiate(plusScreen).Initialize();
			Singleton<GlobalCam>.Instance.FadeIn(UiTransition.Dither, 0.01666667f);
		}
		CheckForNullUnlock();
	}
}
