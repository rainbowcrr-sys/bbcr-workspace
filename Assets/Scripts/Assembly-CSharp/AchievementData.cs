using System;

[Serializable]
public class AchievementData
{
	public bool[] found;

	public AchievementData()
	{
		found = new bool[AchievementManager.totalAchievements];
	}
}
