using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MathMachine : Activity, IClickable<int>
{
	private static int bonusWins;

	[SerializeField]
	private TMP_Text val1Text;

	[SerializeField]
	private TMP_Text val2Text;

	[SerializeField]
	private TMP_Text signText;

	[SerializeField]
	private TMP_Text answerText;

	[SerializeField]
	private TMP_Text totalTmp;

	[SerializeField]
	private MathMachineNumber[] numberPres = new MathMachineNumber[10];

	[SerializeField]
	private SoundObject audWin;

	[SerializeField]
	private SoundObject audLose;

	[SerializeField]
	private MeshRenderer meshRenderer;

	[SerializeField]
	private SpriteRenderer bonusQSign;

	[SerializeField]
	private Material correctMat;

	[SerializeField]
	private Material incorrectMat;

	[SerializeField]
	private Pickup pickupPre;

	[SerializeField]
	private ItemObject portalPoster;

	public List<MathMachineNumber> currentNumbers = new List<MathMachineNumber>();

	private string[] corruptedNums = new string[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };

	private string[] corruptedOps = new string[4] { "+", "-", "X", "/" };

	private string[] corruptedQs = new string[2] { "?", "!" };

	private bool addition = true;

	[SerializeField]
	private float notebookDistance = 2.25f;

	private List<int> _availableAnswers = new List<int>();

	[SerializeField]
	private int normalPoints = 25;

	[SerializeField]
	private int bonusPoints = 50;

	[SerializeField]
	private int totalProblems = 1;

	[SerializeField]
	[Range(0f, 127f)]
	private int wrongNoiseVal = 126;

	private int[] playerHolding = new int[4];

	private int answer;

	private int num1;

	private int num2;

	private int answeredProblems;

	private bool[] playerIsHolding = new bool[4];

	private bool baldiAngered;

	private bool givePoints = true;

	private void Start()
	{
		if (Singleton<CoreGameManager>.Instance.hardMode)
		{
			totalProblems = 3;
		}
		ReInit();
		room.ec.AddActivity(this);
	}

	private void Update()
	{
		if (corrupted)
		{
			val1Text.text = corruptedNums[Random.Range(0, corruptedNums.Length)];
			val2Text.text = corruptedNums[Random.Range(0, corruptedNums.Length)];
			answerText.text = corruptedQs[Random.Range(0, corruptedQs.Length)];
			signText.text = corruptedOps[Random.Range(0, corruptedOps.Length)];
		}
	}

	public override void ReInit()
	{
		base.ReInit();
		while (currentNumbers.Count > 0)
		{
			Object.Destroy(currentNumbers[0].gameObject);
			currentNumbers.RemoveAt(0);
		}
		for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
		{
			playerIsHolding[i] = false;
		}
		baldiAngered = false;
		for (int j = 0; j < 10; j++)
		{
			MathMachineNumber mathMachineNumber = Object.Instantiate(numberPres[j], room.transform);
			mathMachineNumber.Floater.Initialize(room);
			mathMachineNumber.transform.position = mathMachineNumber.transform.position + Vector3.up * 5f;
			mathMachineNumber.mathMachine = this;
			currentNumbers.Add(mathMachineNumber);
		}
		NewProblem();
		answeredProblems = 0;
		if (totalProblems > 1)
		{
			totalTmp.gameObject.SetActive(value: true);
			totalTmp.text = $"<sprite={answeredProblems}><sprite=10><sprite={totalProblems}>";
		}
		notebook.transform.position = base.transform.position + base.transform.forward * notebookDistance + Vector3.up * 5f;
		notebook.gameObject.SetActive(value: false);
	}

	private void NewProblem()
	{
		_availableAnswers.Clear();
		foreach (MathMachineNumber currentNumber in currentNumbers)
		{
			if (currentNumber.Available)
			{
				_availableAnswers.Add(currentNumber.Value);
			}
		}
		answer = -1;
		while (answer < 0 && _availableAnswers.Count > 0)
		{
			answerText.text = "?";
			if (Random.Range(0, 2) > 0)
			{
				addition = false;
			}
			if (!addition)
			{
				signText.text = "-";
			}
			else
			{
				signText.text = "+";
			}
			int num = Random.Range(0, 10);
			int num2 = ((!addition) ? Random.Range(0, num + 1) : Random.Range(0, 10 - num));
			val1Text.text = num.ToString();
			num1 = num;
			val2Text.text = num2.ToString();
			this.num2 = num2;
			if (addition)
			{
				answer = num + num2;
			}
			else
			{
				answer = num - num2;
			}
			if (!_availableAnswers.Contains(answer))
			{
				answer = -1;
			}
		}
	}

	public override void Completed(int player)
	{
		base.Completed(player);
		StartCoroutine(BalloonPopper());
		answerText.text = answer.ToString();
		if (bonusMode)
		{
			SpawnItem();
			bonusWins++;
		}
		else
		{
			bonusWins = 0;
		}
	}

	public override void Corrupt(bool val)
	{
		base.Corrupt(val);
		if (!val)
		{
			answerText.text = "?";
			if (!addition)
			{
				signText.text = "-";
			}
			else
			{
				signText.text = "+";
			}
			val1Text.text = num1.ToString();
			val2Text.text = num2.ToString();
		}
	}

	private void SpawnItem()
	{
		val1Text.text = (bonusWins + 1).ToString();
		val2Text.text = "6";
		signText.text = "/";
		answerText.text = "!";
		if (bonusWins >= 5)
		{
			Pickup pickup = Object.Instantiate(pickupPre, base.transform);
			pickup.transform.position = notebook.transform.position;
			pickup.item = portalPoster;
		}
	}

	public override void SetBonusMode(bool val)
	{
		base.SetBonusMode(val);
		if (val)
		{
			bonusQSign.gameObject.SetActive(value: true);
			ReInit();
		}
	}

	public void Clicked(int player)
	{
		if (!playerIsHolding[player])
		{
			return;
		}
		currentNumbers[playerHolding[player]].trackPlayer = false;
		currentNumbers[playerHolding[player]].gameObject.SetActive(value: false);
		currentNumbers[playerHolding[player]].Use();
		if (playerHolding[player] == answer && !corrupted)
		{
			answeredProblems++;
			totalTmp.text = $"<sprite={answeredProblems}><sprite=10><sprite={totalProblems}>";
			if (answeredProblems >= totalProblems)
			{
				Singleton<CoreGameManager>.Instance.AddPoints(normalPoints, player, playAnimation: true);
				Completed(player, correct: true, this);
				Singleton<BaseGameManager>.Instance.PleaseBaldi(baldiPause);
				if (meshRenderer != null)
				{
					meshRenderer.sharedMaterial = correctMat;
				}
			}
			else
			{
				NewProblem();
			}
			audMan.PlaySingle(audWin);
		}
		else
		{
			audMan.PlaySingle(audLose);
			room.ec.MakeNoise(base.transform.position, wrongNoiseVal);
			givePoints = false;
			if (meshRenderer != null)
			{
				meshRenderer.sharedMaterial = incorrectMat;
			}
			if (!baldiAngered)
			{
				Singleton<BaseGameManager>.Instance.AngerBaldi(1f);
				baldiAngered = true;
			}
			Completed(player, correct: false, this);
		}
		NumberDropped(player);
	}

	public void NumberClicked(int val, int player)
	{
		if (playerIsHolding[player])
		{
			currentNumbers[playerHolding[player]].trackPlayer = false;
		}
		playerIsHolding[player] = true;
		playerHolding[player] = val;
		currentNumbers[val].TrackPlayer(Singleton<CoreGameManager>.Instance.GetPlayer(player), player);
	}

	public void NumberDropped(int player)
	{
		playerIsHolding[player] = false;
	}

	private IEnumerator BalloonPopper()
	{
		for (int i = 0; i < currentNumbers.Count; i++)
		{
			if (!currentNumbers[i].Floater.isActiveAndEnabled)
			{
				Object.Destroy(currentNumbers[i].gameObject);
				currentNumbers.RemoveAt(i);
				i--;
			}
			else
			{
				currentNumbers[i].Disable();
			}
		}
		float minDelay = 0.1f;
		float maxDelay = 0.3f;
		while (currentNumbers.Count > 0)
		{
			int index = Random.Range(0, currentNumbers.Count);
			currentNumbers[index].Pop();
			currentNumbers.RemoveAt(index);
			float delay = Random.Range(minDelay, maxDelay);
			while (delay > 0f)
			{
				delay -= Time.deltaTime * room.ec.EnvironmentTimeScale;
				yield return null;
			}
		}
	}
}
