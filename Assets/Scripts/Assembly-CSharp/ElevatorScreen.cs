using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ElevatorScreen : Singleton<ElevatorScreen>
{
	public delegate void OnLoadReadyHandler();

	[SerializeField]
	private Canvas canvas;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private Animator buttonAnimator;

	[SerializeField]
	private GameObject playButton;

	[SerializeField]
	private GameObject shopButton;

	[SerializeField]
	private GameObject fakeShopButton;

	[SerializeField]
	private GameObject saveButton;

	[SerializeField]
	private BigScreen bigScreen;

	[SerializeField]
	private Image livesImage;

	[SerializeField]
	private Sprite[] lifeImages = new Sprite[0];

	[SerializeField]
	private TMP_Text floorText;

	[SerializeField]
	private TMP_Text seedText;

	[SerializeField]
	private TMP_Text buttonLabel;

	[SerializeField]
	private CursorInitiator cursorInitiator;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audBuzz;

	private List<IEnumerator> queuedEnumerators = new List<IEnumerator>();

	[SerializeField]
	private float maxScale = 5f;

	[SerializeField]
	private float scaleSpeed = 5f;

	private bool starting;

	private bool busy;

	private bool readyToStart;

	private bool shopping;

	private bool initialized;

	public Canvas Canvas => canvas;

	public event OnLoadReadyHandler OnLoadReady;

	protected override void AwakeFunction()
	{
		base.AwakeFunction();
		base.transform.localScale = Vector3.one * maxScale;
	}

	private void Start()
	{
		canvas.worldCamera = Singleton<GlobalCam>.Instance.Cam;
		seedText.text = Singleton<CoreGameManager>.Instance.Seed().ToString();
		UpdateFloorDisplay();
		UpdateLives();
		audMan.audioDevice.ignoreListenerPause = true;
		if (!initialized)
		{
			Initialize();
		}
	}

	public void Initialize()
	{
		QueueEnumerator(ZoomIntro());
		QueueEnumerator(Shut());
		StartCoroutine(LoadDelay(2f));
		initialized = true;
	}

	private void Update()
	{
		if (queuedEnumerators.Count > 0 && !busy)
		{
			StartCoroutine(queuedEnumerators[0]);
			busy = true;
			queuedEnumerators.RemoveAt(0);
		}
		if (Singleton<CoreGameManager>.Instance.readyToStart && !playButton.activeSelf && !busy && !readyToStart)
		{
			buttonAnimator.gameObject.SetActive(value: true);
			if (Singleton<CoreGameManager>.Instance.SaveEnabled)
			{
				saveButton.SetActive(value: true);
			}
			buttonAnimator.Play("ButtonRise", -1, 0f);
			buttonLabel.text = "Play!";
			readyToStart = true;
			audMan.PlaySingle(audBuzz);
			UpdateFloorDisplay();
		}
	}

	private void QueueEnumerator(IEnumerator enumerator)
	{
		queuedEnumerators.Add(enumerator);
	}

	private void UpdateLives()
	{
		livesImage.sprite = lifeImages[Singleton<CoreGameManager>.Instance.Lives + 1];
	}

	public void UpdateFloorDisplay()
	{
		floorText.text = Singleton<CoreGameManager>.Instance.sceneObject.levelTitle;
	}

	public IEnumerator Shut()
	{
		yield return null;
		while (Singleton<GlobalCam>.Instance.TransitionActive)
		{
			yield return null;
		}
		animator.Play("ElvClose", -1, 0f);
		StartCoroutine(BusyDelay(1f));
		yield return null;
	}

	public void Open()
	{
		animator.Play("ElvOpen", -1, 0f);
	}

	public void ShowResults(float time, int timeBonus)
	{
		QueueEnumerator(Results(time, timeBonus));
	}

	public void QueueShop()
	{
		QueueEnumerator(OpenShop());
	}

	private IEnumerator ZoomIntro()
	{
		float scale = maxScale;
		busy = true;
		while (scale > 1f)
		{
			scale -= scaleSpeed * Time.unscaledDeltaTime;
			base.transform.localScale = Vector3.one * scale;
			yield return null;
		}
		scale = 1f;
		base.transform.localScale = Vector3.one * scale;
		busy = false;
		cursorInitiator.enabled = true;
		Singleton<MusicManager>.Instance.PlayMidi("Elevator", loop: true);
	}

	private IEnumerator ZoomExit()
	{
		float scale = 1f;
		busy = true;
		Object.Destroy(cursorInitiator.currentCursor.gameObject);
		while (scale < maxScale)
		{
			scale += scaleSpeed * Time.unscaledDeltaTime;
			base.transform.localScale = Vector3.one * scale;
			yield return null;
		}
		scale = maxScale;
		base.transform.localScale = Vector3.one * scale;
		busy = false;
	}

	private IEnumerator Results(float gameTime, int timeBonus)
	{
		yield return null;
		busy = true;
		bigScreen.animator.Play("SwingDown", -1, 0f);
		float time = 1.5f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		bigScreen.resultsText.SetActive(value: true);
		TMP_Text toFill = bigScreen.time;
		string value = "";
		for (int i = 0; i < 4; i++)
		{
			switch (i)
			{
			case 0:
			{
				bigScreen.timeText.SetActive(value: true);
				bigScreen.time.gameObject.SetActive(value: true);
				toFill = bigScreen.time;
				string text = Mathf.Floor(gameTime % 60f).ToString();
				if (Mathf.Floor(gameTime % 60f) < 10f)
				{
					text = "0" + Mathf.Floor(gameTime % 60f);
				}
				value = Mathf.Floor(gameTime / 60f) + ":" + text;
				break;
			}
			case 2:
				bigScreen.pointsText.SetActive(value: true);
				bigScreen.points.gameObject.SetActive(value: true);
				toFill = bigScreen.points;
				value = Singleton<CoreGameManager>.Instance.GetPointsThisLevel(0).ToString();
				break;
			case 3:
				bigScreen.totalText.SetActive(value: true);
				bigScreen.total.gameObject.SetActive(value: true);
				toFill = bigScreen.total;
				value = Singleton<CoreGameManager>.Instance.GetPoints(0).ToString();
				break;
			case 1:
				bigScreen.gradeText.SetActive(value: true);
				bigScreen.grade.gameObject.SetActive(value: true);
				toFill = bigScreen.grade;
				value = Singleton<CoreGameManager>.Instance.Grade;
				break;
			}
			time = 0.5f;
			while (time > 0f)
			{
				switch (i)
				{
				case 0:
					toFill.text = Random.Range(0, 9999).ToString();
					break;
				case 2:
					toFill.text = Random.Range(0, 9999).ToString();
					break;
				case 3:
					toFill.text = Random.Range(0, 9999).ToString();
					break;
				case 1:
					toFill.text = bigScreen.grades[Random.Range(0, bigScreen.grades.Length)];
					break;
				}
				time -= Time.unscaledDeltaTime;
				yield return null;
			}
			toFill.text = value;
			switch (i)
			{
			case 0:
				if (timeBonus > 0)
				{
					bigScreen.timeBonusText.SetActive(value: true);
					bigScreen.timeBonus.gameObject.SetActive(value: true);
					bigScreen.timeBonus.text = "+" + timeBonus + " YTPs";
				}
				break;
			case 1:
				if (CoreGameManager.gradeBonusVal[Singleton<CoreGameManager>.Instance.GradeVal] != 0)
				{
					bigScreen.gradeBonusText.SetActive(value: true);
					bigScreen.gradeBonus.gameObject.SetActive(value: true);
					bigScreen.gradeBonus.text = "+" + CoreGameManager.gradeBonusVal[Singleton<CoreGameManager>.Instance.GradeVal] + " YTPs";
				}
				break;
			}
			time = 0.5f;
			while (time > 0f)
			{
				time -= Time.unscaledDeltaTime;
				yield return null;
			}
		}
		time = 2f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		bigScreen.resultsText.SetActive(value: false);
		bigScreen.time.gameObject.SetActive(value: false);
		bigScreen.points.gameObject.SetActive(value: false);
		bigScreen.total.gameObject.SetActive(value: false);
		bigScreen.grade.gameObject.SetActive(value: false);
		bigScreen.timeText.SetActive(value: false);
		bigScreen.pointsText.SetActive(value: false);
		bigScreen.gradeText.SetActive(value: false);
		bigScreen.totalText.SetActive(value: false);
		bigScreen.gradeBonusText.SetActive(value: false);
		bigScreen.timeBonusText.SetActive(value: false);
		bigScreen.timeBonus.gameObject.SetActive(value: false);
		bigScreen.gradeBonus.gameObject.SetActive(value: false);
		bigScreen.animator.Play("SwingUp", -1, 0f);
		time = 1.5f;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		busy = false;
	}

	private IEnumerator OpenShop()
	{
		Open();
		shopButton.SetActive(value: true);
		shopping = true;
		busy = true;
		buttonAnimator.gameObject.SetActive(value: true);
		buttonAnimator.Play("ButtonRise", -1, 0f);
		buttonLabel.text = "Continue";
		while (shopping)
		{
			yield return null;
		}
		busy = false;
	}

	public void ExitShop()
	{
		shopping = false;
		QueueEnumerator(Shut());
		buttonAnimator.gameObject.SetActive(value: false);
	}

	public void StartGame()
	{
		fakeShopButton.SetActive(value: false);
		Open();
		Singleton<MusicManager>.Instance.StopMidi();
		StartCoroutine(StartDelay());
	}

	public void ButtonPressed(int val)
	{
		buttonAnimator.Play("ButtonDrop", -1, 0f);
		if (shopping)
		{
			shopButton.gameObject.SetActive(value: false);
			fakeShopButton.gameObject.SetActive(value: true);
			shopping = false;
			QueueEnumerator(Shut());
		}
		else if (readyToStart)
		{
			StartGame();
		}
	}

	private IEnumerator BusyDelay(float time)
	{
		busy = true;
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		busy = false;
	}

	private IEnumerator LoadDelay(float time)
	{
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		if (OnLoadReady != null)
		{
			OnLoadReady();
		}
	}

	private IEnumerator StartDelay()
	{
		float time = 1f;
		while (time > 0f)
		{
			time -= Time.fixedUnscaledDeltaTime;
			yield return null;
		}
		StartCoroutine(ZoomExit());
		yield return null;
		while (busy)
		{
			yield return null;
		}
		Singleton<BaseGameManager>.Instance.BeginPlay();
		Object.Destroy(base.gameObject);
	}
}
