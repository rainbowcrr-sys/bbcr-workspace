using System.IO;
using UnityCipher;
using UnityEngine;

public class HighScoreManager : Singleton<HighScoreManager>
{
	public int[] randomScores = new int[10];

	public int[] randomSeeds = new int[10];

	public int[] smallScores = new int[10];

	public int[] mediumScores = new int[10];

	public int[] largeScores = new int[10];

	public string[] randomNames = new string[10];

	public string[] smallNames = new string[10];

	public string[] mediumNames = new string[10];

	public string[] largeNames = new string[10];

	private static int highScoresVersion = 2;

	public ClassicScoreData csd = new ClassicScoreData();

	public bool revealScore;

	public int currentScore;

	public ClassicStyle currentStyle;

	private void Start()
	{
	}

	public void Load()
	{
		string path = Application.persistentDataPath + "/HighScores.hgh";
		SetDefaultsEndless();
		if (File.Exists(path))
		{
			bool flag = true;
			ClassicScoreData classicScoreData = new ClassicScoreData();
			try
			{
				classicScoreData = JsonUtility.FromJson<ClassicScoreData>(RijndaelEncryption.Decrypt(File.ReadAllText(path), "99"));
			}
			catch
			{
				flag = false;
			}
			if (flag)
			{
				csd = classicScoreData;
				return;
			}
			Debug.LogWarning("High scores file is corrupted. Setting defaults.");
			Save();
		}
		else
		{
			Debug.Log("High scores do not exist. Setting defaults.");
			Save();
		}
	}

	public void Save()
	{
		string path = Application.persistentDataPath + "/HighScores.hgh";
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		ClassicScoreData classicScoreData = new ClassicScoreData();
		classicScoreData = csd;
		File.WriteAllText(path, RijndaelEncryption.Encrypt(JsonUtility.ToJson(classicScoreData), "99"));
		Debug.Log("High scores saved.");
	}

	public void SetDefaultsEndless()
	{
		for (int i = 0; i < csd.classicScores.Length; i++)
		{
			csd.classicScores[i] = 5 - i;
			csd.partyScores[i] = 5 - i;
			csd.demoScores[i] = 5 - i;
			csd.classicNames[i] = "Baldi";
			csd.partyNames[i] = "Baldi";
			csd.demoNames[i] = "Baldi";
		}
	}

	public void AddScore(int score, string name, ClassicStyle level, out int rank)
	{
		bool flag = false;
		rank = -1;
		for (int i = 0; i < 5; i++)
		{
			if (flag)
			{
				break;
			}
			switch (level)
			{
			case ClassicStyle.Classic:
				if (score > csd.classicScores[i])
				{
					for (int num2 = csd.classicScores.Length - 1; num2 > i; num2--)
					{
						csd.classicScores[num2] = csd.classicScores[num2 - 1];
						csd.classicNames[num2] = csd.classicNames[num2 - 1];
					}
					csd.classicScores[i] = score;
					csd.classicNames[i] = name;
					rank = i;
					flag = true;
				}
				break;
			case ClassicStyle.Party:
				if (score > csd.partyScores[i])
				{
					for (int num3 = csd.partyScores.Length - 1; num3 > i; num3--)
					{
						csd.partyScores[num3] = csd.partyScores[num3 - 1];
						csd.partyNames[num3] = csd.partyNames[num3 - 1];
					}
					csd.partyScores[i] = score;
					csd.partyNames[i] = name;
					rank = i;
					flag = true;
				}
				break;
			case ClassicStyle.Demo:
				if (score > csd.demoScores[i])
				{
					for (int num = csd.demoScores.Length - 1; num > i; num--)
					{
						csd.demoScores[num] = csd.demoScores[num - 1];
						csd.demoNames[num] = csd.demoNames[num - 1];
					}
					csd.demoScores[i] = score;
					csd.demoNames[i] = name;
					rank = i;
					flag = true;
				}
				break;
			}
		}
		if (flag)
		{
			Save();
		}
	}

	public void CheckForAchievements()
	{
		int[] array = new int[3]
		{
			csd.classicScores[0],
			csd.partyScores[0],
			csd.demoScores[0]
		};
		foreach (int num in array)
		{
			if (num >= 20)
			{
				Singleton<AchievementManager>.Instance.Set(Achievement.endless3, status: true);
			}
			if (num >= 15)
			{
				Singleton<AchievementManager>.Instance.Set(Achievement.endless2, status: true);
			}
			if (num >= 10)
			{
				Singleton<AchievementManager>.Instance.Set(Achievement.endless1, status: true);
			}
		}
	}
}
