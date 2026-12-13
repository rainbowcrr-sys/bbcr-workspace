using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class YCTP : MonoBehaviour
{
	protected ClassicBaseManager cbm;

	public TMP_Text problemTxt;

	public TMP_Text answerTxt;

	[SerializeField]
	private Animator baldiAnimator;

	[SerializeField]
	private AudioManager baldiMan;

	[SerializeField]
	private SoundObject[] audCorrect = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audNums = new SoundObject[10];

	[SerializeField]
	private SoundObject[] audOps = new SoundObject[4];

	[SerializeField]
	private SoundObject[] audProbs = new SoundObject[3];

	[SerializeField]
	private SoundObject[] audIntro = new SoundObject[2];

	[SerializeField]
	private SoundObject audGlitch;

	[SerializeField]
	private SoundObject audEquals;

	[SerializeField]
	private SoundObject audTest;

	[SerializeField]
	private VolumeAnimator baldiVolAnim;

	[SerializeField]
	protected Image[] indicator = new Image[3];

	[SerializeField]
	private Image blank;

	[SerializeField]
	protected Sprite wrongSprite;

	[SerializeField]
	private SceneObject musicRoom;

	private Operator op1;

	private Operator op2;

	public List<string> victoryKeys;

	public List<string> failKeys;

	public List<string> recoverKeys;

	private string submission = "";

	private string extraCorruption = "";

	protected float originalTimeScale = 1f;

	protected float extraDelay;

	private int problemNum;

	private int val1;

	private int val2;

	private int correctVal;

	private int correctTotal;

	private int noiseVal = 79;

	private bool negative;

	private bool wronged;

	private bool corrupted;

	private bool finished;

	private bool waiting = true;

	private bool reload;

	private bool returnToMenu;

	private void OnEnable()
	{
		MusicManager.OnMidiLoop += MidiLoop;
	}

	private void OnDisable()
	{
		MusicManager.OnMidiLoop -= MidiLoop;
	}

	private void Start()
	{
		if (!cbm.spoopMode)
		{
			_ = cbm.FoundNotebooks;
			_ = 1;
			Singleton<MusicManager>.Instance.StopMidi();
			if (cbm != null && !cbm.spoopMode)
			{
				Singleton<MusicManager>.Instance.PlayMidi("learnNew", loop: true);
				Singleton<MusicManager>.Instance.MidiPlayer.MPTK_ChannelEnableSet(3, enable: false);
				Singleton<MusicManager>.Instance.MidiPlayer.MPTK_ChannelEnableSet(4, enable: false);
			}
		}
		if (cbm.gameFinished)
		{
			baldiVolAnim.animationName = "BaldiFrown";
			if (Random.Range(0, 2) == 0)
			{
				baldiMan.pitchModifier = Random.Range(0.1f, 0.75f);
			}
			else
			{
				baldiMan.pitchModifier = Random.Range(1.5f, 3f);
			}
		}
		StartCoroutine(StartDelay());
	}

	private IEnumerator StartDelay()
	{
		yield return null;
		while (Singleton<GlobalCam>.Instance.TransitionActive)
		{
			yield return null;
		}
		if (!cbm.spoopMode && cbm.FoundNotebooks <= 1)
		{
			for (int i = 0; i < audIntro.Length; i++)
			{
				baldiMan.QueueAudio(audIntro[i]);
			}
		}
		waiting = false;
		NewProblem(corrupted: false);
	}

	public void Initialize(ClassicBaseManager cbm)
	{
		this.cbm = cbm;
		originalTimeScale = Time.timeScale;
		Singleton<InputManager>.Instance.ActivateActionSet("Interface");
		if (!cbm.gameFinished && cbm.spoopMode)
		{
			blank.gameObject.SetActive(value: true);
		}
		if (cbm.spoopMode && Random.Range(0, 512) == 0)
		{
			blank.gameObject.SetActive(value: false);
			baldiMan.QueueAudio(audTest);
		}
	}

	private void Update()
	{
		if (Input.anyKeyDown && Input.inputString.Length > 0 && char.IsNumber(Input.inputString, 0))
		{
			NumberEntered(int.Parse(Input.inputString[0].ToString()));
		}
		if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus))
		{
			NumberEntered(-1);
		}
		else if (Input.GetKeyDown(KeyCode.Backspace))
		{
			if (submission.Length > 0)
			{
				submission = submission.Substring(0, submission.Length - 1);
			}
			else if (negative)
			{
				negative = false;
			}
			UpdateSubmission();
		}
		else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
		{
			CursorController.Instance.Blink(15);
			SubmitAnswer();
		}
		if (extraDelay > 0f)
		{
			extraDelay -= Time.unscaledDeltaTime;
		}
	}

	public void NumberEntered(int number)
	{
		if (number >= 0)
		{
			if (submission.Length < 9)
			{
				submission += number;
				UpdateSubmission();
			}
		}
		else
		{
			negative = !negative;
			UpdateSubmission();
		}
	}

	private void UpdateSubmission()
	{
		if (!negative)
		{
			answerTxt.text = submission;
		}
		else
		{
			answerTxt.text = "-" + submission;
		}
	}

	public void Clear()
	{
		submission = "";
		negative = false;
		UpdateSubmission();
	}

	private void NewProblem(bool corrupted)
	{
		problemNum++;
		if (!cbm.spoopMode)
		{
			baldiMan.QueueAudio(audProbs[problemNum - 1]);
		}
		this.corrupted = corrupted;
		if (!corrupted)
		{
			val1 = Random.Range(0, 9);
			val2 = Random.Range(0, 9);
			op1 = (Operator)Random.Range(0, 2);
			switch (op1)
			{
			case Operator.Addition:
				correctVal = val1 + val2;
				break;
			case Operator.Subtraction:
				correctVal = val1 - val2;
				break;
			case Operator.Multiplication:
				correctVal = val1 * val2;
				break;
			case Operator.Division:
				correctVal = Mathf.RoundToInt(val1 / val2);
				break;
			}
			if (!cbm.spoopMode)
			{
				baldiMan.QueueAudio(audNums[val1]);
				baldiMan.QueueAudio(audOps[(int)op1]);
				baldiMan.QueueAudio(audNums[val2]);
			}
			problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("YCTP_Solve" + problemNum) + val1 + op1.String() + val2 + "=?";
		}
		else
		{
			val1 = Random.Range(1000000000, int.MaxValue);
			val2 = Random.Range(1000000000, int.MaxValue);
			extraCorruption = Time.frameCount.ToString() + cbm.FoundNotebooks + cbm.NotebookTotal + Random.Range(0, int.MaxValue);
			op1 = (Operator)Random.Range(0, 4);
			op2 = (Operator)Random.Range(0, 4);
			if (!cbm.spoopMode)
			{
				baldiMan.QueueAudio(audGlitch);
				baldiMan.QueueAudio(audOps[(int)op1]);
				baldiMan.QueueAudio(audGlitch);
				baldiMan.QueueAudio(audOps[(int)op2]);
				baldiMan.QueueAudio(audGlitch);
			}
			problemTxt.text = "Solve Math Q" + problemNum + "\n\n" + val1 + op1.String() + val2 + op2.String() + extraCorruption + "=?";
		}
		if (!cbm.spoopMode)
		{
			baldiMan.QueueAudio(audEquals);
		}
	}

	public void SubmitAnswer()
	{
		if (finished || waiting)
		{
			return;
		}
		if (submission == "04281989")
		{
			Singleton<CoreGameManager>.Instance.sceneObject = musicRoom;
			reload = true;
			Close(1f);
			waiting = true;
			problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("YCTP_Music");
			baldiMan.FlushQueue(endCurrent: true);
			return;
		}
		if (submission == "10181996")
		{
			Singleton<PlayerFileManager>.Instance.authenticMode = !Singleton<PlayerFileManager>.Instance.authenticMode;
			returnToMenu = true;
			Close(1f);
			waiting = true;
			problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("YCTP_Authentic");
			baldiMan.FlushQueue(endCurrent: true);
			return;
		}
		if (submission == "11211994")
		{
			Singleton<PlayerFileManager>.Instance.chaosMode = !Singleton<PlayerFileManager>.Instance.chaosMode;
			returnToMenu = true;
			Close(3f);
			waiting = true;
			problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("YCTP_Chaos");
			Singleton<MusicManager>.Instance.SetSpeed(10f);
			baldiMan.FlushQueue(endCurrent: true);
			baldiMan.QueueAudio(audGlitch);
			return;
		}
		if (submission == "09241993")
		{
			if (Singleton<PlayerFileManager>.Instance.flags[0] && Singleton<PlayerFileManager>.Instance.flags[1] && Singleton<PlayerFileManager>.Instance.flags[2] && Singleton<PlayerFileManager>.Instance.flags[3])
			{
				Singleton<PlayerFileManager>.Instance.debugMode = !Singleton<PlayerFileManager>.Instance.debugMode;
				problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("YCTP_Debug");
			}
			else
			{
				problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("YCTP_NotYet");
			}
			returnToMenu = true;
			Close(1f);
			waiting = true;
			baldiMan.FlushQueue(endCurrent: true);
			return;
		}
		int num = 1;
		if (negative)
		{
			num = -1;
		}
		if (submission.Length > 0 && int.Parse(submission) * num == correctVal && !corrupted)
		{
			cbm.secretAvailable = false;
			correctTotal++;
			if (problemNum <= indicator.Length)
			{
				indicator[problemNum - 1].gameObject.SetActive(value: true);
			}
			baldiMan.FlushQueue(endCurrent: true);
			if (!cbm.spoopMode)
			{
				baldiMan.QueueRandomAudio(audCorrect);
			}
		}
		else
		{
			if (problemNum <= indicator.Length)
			{
				indicator[problemNum - 1].gameObject.SetActive(value: true);
				indicator[problemNum - 1].sprite = wrongSprite;
			}
			baldiMan.FlushQueue(endCurrent: true);
			if (!wronged && !cbm.spoopMode && !cbm.gameFinished)
			{
				Singleton<MusicManager>.Instance.StopMidi();
				baldiVolAnim.enabled = false;
				baldiAnimator.Play("BaldiFrown", -1, 0f);
				extraDelay = 5f;
			}
			wronged = true;
			if (cbm != null && !cbm.spoopMode && !cbm.gameFinished)
			{
				cbm.ActivateSpoopMode();
			}
			if (cbm.Ec.GetBaldi() != null)
			{
				if (problemNum < 3 && !cbm.endless && !Singleton<CoreGameManager>.Instance.hardMode)
				{
					cbm.Ec.GetBaldi().GetExtraAnger(1f);
				}
				else
				{
					cbm.Ec.GetBaldi().GetAngry(1f);
					if (correctTotal == 0)
					{
						cbm.Ec.MakeNoise(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position, noiseVal);
					}
				}
			}
		}
		if (problemNum < 3)
		{
			NewProblem(problemNum == 2 && cbm.MathCorrupted);
		}
		else
		{
			if (!wronged && !cbm.spoopMode)
			{
				problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(victoryKeys[Random.Range(0, victoryKeys.Count)]);
			}
			else if (!wronged && cbm.spoopMode && cbm.endless)
			{
				problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(recoverKeys[Random.Range(0, recoverKeys.Count)]);
			}
			else if (correctTotal == 0)
			{
				problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("YCTP_CompleteFail");
			}
			else
			{
				problemTxt.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(failKeys[Random.Range(0, failKeys.Count)]);
			}
			finished = true;
			Close(1f);
		}
		Clear();
	}

	private void Close(float time)
	{
		StartCoroutine(Closer(time));
	}

	private void MidiLoop(string midiName)
	{
		if (problemNum >= 2)
		{
			Singleton<MusicManager>.Instance.MidiPlayer.MPTK_ChannelEnableSet(3, enable: true);
		}
		if (problemNum >= 3)
		{
			Singleton<MusicManager>.Instance.MidiPlayer.MPTK_ChannelEnableSet(4, enable: true);
		}
	}

	private IEnumerator Closer(float time)
	{
		while (baldiMan.IsPlaying)
		{
			yield return null;
		}
		while (extraDelay > 0f)
		{
			yield return null;
		}
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		if (!Singleton<CoreGameManager>.Instance.hardMode)
		{
			Time.timeScale = originalTimeScale;
			AudioListener.pause = false;
		}
		else
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(0).PlayerTimeScale = 1f;
		}
		Singleton<MusicManager>.Instance.StopMidi();
		if (cbm != null && !cbm.spoopMode && !cbm.gameFinished)
		{
			Singleton<MusicManager>.Instance.PlayMidi("school", loop: true);
			if (cbm.FoundNotebooks <= 1)
			{
				cbm.SpawnQuarter();
			}
		}
		if (cbm.FoundNotebooks == 7 && cbm.corruptMath)
		{
			Singleton<MusicManager>.Instance.PlayMidi("Level_1_End", loop: true);
		}
		Singleton<InputManager>.Instance.ActivateActionSet("InGame");
		Singleton<CoreGameManager>.Instance.disablePause = false;
		if (Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			Singleton<CoreGameManager>.Instance.authenticScreen.gameObject.SetActive(value: true);
		}
		if (reload)
		{
			SceneManager.LoadSceneAsync("Game");
		}
		if (returnToMenu)
		{
			Singleton<CoreGameManager>.Instance.Quit();
		}
		Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
		Object.Destroy(base.gameObject);
	}
}
