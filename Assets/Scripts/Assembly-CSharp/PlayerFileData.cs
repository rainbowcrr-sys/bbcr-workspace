using System;

[Serializable]
internal class PlayerFileData
{
	public int saveVersion;

	public AchievementData achievementData;

	public int gamesSinceError;

	public int errorCount;

	public bool classicWon;

	public bool partyWon;

	public bool demoWon;

	public bool glitchWon;

	public bool bossSeen;

	public bool[] flags = new bool[6];

	public bool reduceFlashing;
}
