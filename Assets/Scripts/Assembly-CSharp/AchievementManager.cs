using System.Collections;
using Steamworks;
using UnityEngine;

public class AchievementManager : Singleton<AchievementManager>
{
	private Callback<UserStatsReceived_t> m_UserStatsReceived;

	public static int totalAchievements = 16;

	private bool[] achievementStatus = new bool[totalAchievements];

	private string[] achievementId = new string[16]
	{
		"ACH_ClassicWon", "ACH_PartyWon", "ACH_DemoWon", "ACH_Speedy", "ACH_ClassicSecret", "ACH_PartySecret", "ACH_DemoSecret", "ACH_AllFun", "ACH_Endless1", "ACH_Endless2",
		"ACH_Endless3", "ACH_BullyDetention", "ACH_BsodaPro", "ACH_GottaSweep", "ACH_NULL", "ACH_GlitchWon"
	};

	private bool _unlocked;

	private bool steamStatsFound;

	public void Load(AchievementData loadData)
	{
		for (int i = 0; i < achievementStatus.Length; i++)
		{
			if (i < loadData.found.Length)
			{
				achievementStatus[i] = loadData.found[i];
			}
		}
		if (SteamManager.Initialized)
		{
			m_UserStatsReceived = Callback<UserStatsReceived_t>.Create(OnUserStatsReceived);
			if (SteamUserStats.RequestCurrentStats())
			{
				StartCoroutine(SteamRequestDelay());
			}
		}
	}

	public AchievementData Save()
	{
		return new AchievementData
		{
			found = achievementStatus
		};
	}

	public void Reset()
	{
		for (int i = 0; i < achievementStatus.Length; i++)
		{
			achievementStatus[i] = false;
		}
	}

	public void Set(Achievement achievement, bool status)
	{
		if (!Singleton<PlayerFileManager>.Instance.CheatsActive)
		{
			if (achievementStatus[(int)achievement] != status)
			{
				achievementStatus[(int)achievement] = status;
				Singleton<PlayerFileManager>.Instance.Save();
			}
			if (SteamManager.Initialized && SteamUserStats.GetAchievement(achievementId[(int)achievement], out _unlocked) && status && !_unlocked)
			{
				SteamUserStats.SetAchievement(achievementId[(int)achievement]);
				SteamUserStats.StoreStats();
			}
		}
	}

	private void OnUserStatsReceived(UserStatsReceived_t pCallback)
	{
		if (pCallback.m_eResult == EResult.k_EResultOK)
		{
			steamStatsFound = true;
		}
		else
		{
			Debug.LogWarning("Steamworks user stats request failed with error " + pCallback.m_eResult);
		}
	}

	private IEnumerator SteamRequestDelay()
	{
		if (!SteamManager.Initialized)
		{
			yield break;
		}
		while (!steamStatsFound)
		{
			yield return null;
		}
		for (int i = 0; i < totalAchievements; i++)
		{
			if (achievementStatus[i])
			{
				Set((Achievement)i, status: true);
			}
		}
		bool pbAchieved = false;
		SteamUserStats.GetAchievement(achievementId[14], out pbAchieved);
		if (pbAchieved)
		{
			Singleton<PlayerFileManager>.Instance.flags[4] = true;
			Singleton<PlayerFileManager>.Instance.Save();
		}
	}
}
