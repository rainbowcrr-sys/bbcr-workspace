using System;

[Serializable]
internal class HighScoreData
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

	public float[] tripScores = new float[0];

	public string[] tripNames = new string[0];

	public int highScoresVersion;
}
