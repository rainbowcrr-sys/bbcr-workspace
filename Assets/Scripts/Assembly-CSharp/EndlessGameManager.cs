using TMPro;
using UnityEngine;

public class EndlessGameManager : BaseGameManager
{
	[SerializeField]
	private Canvas resultsScreen;

	[SerializeField]
	private TMP_Text rankText;

	[SerializeField]
	private TMP_Text congratsText;

	[SerializeField]
	private TMP_Text scoreText;

	[SerializeField]
	private HappyBaldi happyBaldiPre;

	[SerializeField]
	private ClassicStyle endlessLevel;

	[SerializeField]
	private BaldiSpeedIncreaser bsi;

	[SerializeField]
	private float respawnTime = 99f;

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
		notebookAngerVal = 0f;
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
		bsi.Initialize(ec);
	}

	public override void LoadNextLevel()
	{
		base.LoadNextLevel();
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
		AngerBaldi(-1 * count);
		Singleton<CoreGameManager>.Instance.GetHud(0).UpdateText(0, foundNotebooks + " Notebooks");
	}

	public override void EndGame(Transform player, Baldi baldi, bool fieldTrip)
	{
		base.EndGame(player, baldi, fieldTrip);
	}

	public override void RestartLevel()
	{
		int rank = -1;
		resultsScreen.gameObject.SetActive(value: true);
		Singleton<HighScoreManager>.Instance.AddScore(base.FoundNotebooks, Singleton<PlayerFileManager>.Instance.fileName, endlessLevel, out rank);
		scoreText.text = base.FoundNotebooks.ToString();
		if (rank != -1)
		{
			congratsText.gameObject.SetActive(value: true);
			rankText.text = (rank + 1).ToString();
		}
	}

	public void ReturnToMenu()
	{
		Singleton<CoreGameManager>.Instance.ReturnToMenu();
	}

	protected override void AllNotebooks()
	{
	}
}
