using TMPro;
using UnityEngine;

public class EndlessMapOverview : MonoBehaviour
{
	public HighScoreListing[] listings = new HighScoreListing[10];

	public GameLoader gameLoader;

	public TMP_Text levelName;

	private SceneObject currentLevel;

	[SerializeField]
	private GameObject plusInfoButton;

	private string levelKey = "";

	public void AssignLevelKey(string key)
	{
		levelKey = key;
	}

	public void AssignLevel(SceneObject level)
	{
		currentLevel = level;
	}

	public void LoadScores(string scoreKey)
	{
		levelName.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(levelKey);
		plusInfoButton.SetActive(value: false);
		for (int i = 0; i < listings.Length; i++)
		{
			switch (scoreKey)
			{
			case "Classic":
				listings[i].name.text = Singleton<HighScoreManager>.Instance.csd.classicNames[i];
				listings[i].score.text = Singleton<HighScoreManager>.Instance.csd.classicScores[i].ToString();
				break;
			case "Party":
				listings[i].name.text = Singleton<HighScoreManager>.Instance.csd.partyNames[i];
				listings[i].score.text = Singleton<HighScoreManager>.Instance.csd.partyScores[i].ToString();
				break;
			case "Demo":
				listings[i].name.text = Singleton<HighScoreManager>.Instance.csd.demoNames[i];
				listings[i].score.text = Singleton<HighScoreManager>.Instance.csd.demoScores[i].ToString();
				plusInfoButton.SetActive(value: true);
				break;
			case "Glitch":
				if (!Singleton<PlayerFileManager>.Instance.flags[4])
				{
					listings[i].name.text = "NULL";
					listings[i].score.text = "NULL";
				}
				else
				{
					listings[i].name.text = "ERROR";
					listings[i].score.text = "0";
				}
				break;
			}
		}
	}

	public void LoadLevel()
	{
		gameLoader.Initialize(1, 0);
		gameLoader.SetMode(0);
		gameLoader.LoadLevel(currentLevel);
	}
}
