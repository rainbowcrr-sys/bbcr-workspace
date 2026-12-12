using System;

[Serializable]
public class ClassicScoreData
{
	public string[] classicNames = new string[5];

	public string[] partyNames = new string[5];

	public string[] demoNames = new string[5];

	public int[] classicScores = new int[5];

	public int[] partyScores = new int[5];

	public int[] demoScores = new int[5];

	public int version = 1;

	public bool[] flags = new bool[2];
}
