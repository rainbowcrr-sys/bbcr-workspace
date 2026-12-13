using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClassicBasementManager : BaseGameManager
{
	[SerializeField]
	private ClassicMathBook[] bookPre = new ClassicMathBook[0];

	[SerializeField]
	private GameObject nullPre;

	[SerializeField]
	private GameObject baldi;

	[SerializeField]
	private GameObject normalBaldi;

	[SerializeField]
	private GameObject explodedBaldi;

	public GameObject water;

	[SerializeField]
	private ParticleSystem particles;

	[SerializeField]
	private AudioManager baldiMan;

	[SerializeField]
	private SoundObject audBaldiIntro;

	[SerializeField]
	private SoundObject audBaldiLoop;

	[SerializeField]
	private SoundObject audBaldiScream;

	[SerializeField]
	private SoundObject audBaldiEnd;

	[SerializeField]
	private Animator shrinkMachine;

	private List<TileController> lightsToToggle = new List<TileController>();

	private List<Door> doorsToToggle = new List<Door>();

	[SerializeField]
	private Vector3 speed = new Vector3(0f, 0f, -5f);

	[SerializeField]
	private Vector2 limit = new Vector2(25f, 25f);

	private bool nullSpawned;

	private bool lightsOn;

	private bool activated;

	protected override void AwakeFunction()
	{
		base.AwakeFunction();
		specialManagerFunction = new SpecialManagerFunction[5];
		specialManagerFunction[0] = LightsToggled;
		specialManagerFunction[1] = OpenMathBook;
		specialManagerFunction[2] = CloseMathBook;
		specialManagerFunction[3] = SpawnNull;
		specialManagerFunction[4] = ActivateMachine;
	}

	public override void Initialize()
	{
		base.Initialize();
		for (int i = 8; i < 15; i++)
		{
			for (int j = 14; j < 24; j++)
			{
				if (!(ec.tiles[i, j] != null))
				{
					continue;
				}
				if (ec.tiles[i, j].hasLight)
				{
					ec.SetLight(on: false, ec.tiles[i, j]);
					lightsToToggle.Add(ec.tiles[i, j]);
				}
				if (!ec.tiles[i, j].doorHere)
				{
					continue;
				}
				foreach (Door door in ec.tiles[i, j].doors)
				{
					door.Lock(cancelTimer: true);
					doorsToToggle.Add(door);
				}
			}
		}
		BeginPlay();
	}

	public override void BeginPlay()
	{
		base.BeginPlay();
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.runSpeed = 16f;
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed = 10f;
		if (Singleton<PlayerFileManager>.Instance.flags[4])
		{
			baldi.SetActive(value: true);
		}
	}

	protected override void Update()
	{
		base.Update();
		MoveWater();
		Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.stamina = Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.staminaMax * 2f;
	}

	private void MoveWater()
	{
		water.transform.position += speed * Time.deltaTime * ec.EnvironmentTimeScale;
		if (water.transform.position.x < limit.x)
		{
			water.transform.position -= Vector3.right * limit.x;
		}
		if (water.transform.position.z < limit.y)
		{
			water.transform.position -= Vector3.forward * limit.y;
		}
	}

	private void LightsToggled(GameObject source)
	{
		Debug.Log("Lever activated.");
		lightsOn = !lightsOn;
		foreach (TileController item in lightsToToggle)
		{
			ec.SetLight(!item.lightOn, item);
		}
		foreach (Door item2 in doorsToToggle)
		{
			if (lightsOn)
			{
				item2.Unlock();
			}
			else
			{
				item2.Lock(cancelTimer: true);
			}
		}
	}

	private void OpenMathBook(GameObject source)
	{
		Object.Instantiate(bookPre[int.Parse(source.name.Substring(0, 2))]);
		AudioListener.pause = true;
		Time.timeScale = 0f;
		Singleton<CoreGameManager>.Instance.disablePause = true;
		Singleton<InputManager>.Instance.ActivateActionSet("Interface");
		Singleton<CoreGameManager>.Instance.GetPlayer(0).Hide(val: true);
		if (Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			Singleton<CoreGameManager>.Instance.authenticScreen.gameObject.SetActive(value: false);
		}
		Singleton<GlobalCam>.Instance.FadeIn(UiTransition.Dither, 0.01666667f);
	}

	private void CloseMathBook(GameObject source)
	{
		Singleton<InputManager>.Instance.ActivateActionSet("InGame");
		Singleton<CoreGameManager>.Instance.disablePause = false;
		Time.timeScale = 1f;
		AudioListener.pause = false;
		Singleton<CoreGameManager>.Instance.GetPlayer(0).Hide(val: false);
		if (Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			Singleton<CoreGameManager>.Instance.authenticScreen.gameObject.SetActive(value: true);
		}
	}

	private void SpawnNull(GameObject source)
	{
		if (nullSpawned || activated)
		{
			return;
		}
		nullSpawned = true;
		if (!Singleton<PlayerFileManager>.Instance.flags[4])
		{
			Object.Instantiate(nullPre);
			{
				foreach (Door item in doorsToToggle)
				{
					item.Lock(cancelTimer: true);
				}
				return;
			}
		}
		baldiMan.QueueAudio(audBaldiIntro);
		baldiMan.QueueAudio(audBaldiLoop);
		baldiMan.SetLoop(val: true);
		shrinkMachine.SetBool("Open", value: true);
		StartCoroutine(ShrinkAction(open: false, 20f));
	}

	private IEnumerator ShrinkAction(bool open, float time)
	{
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		shrinkMachine.SetBool("Open", open);
		if (open)
		{
			particles.Play();
		}
	}

	private void ActivateMachine(GameObject source)
	{
		if (Singleton<PlayerFileManager>.Instance.flags[4])
		{
			StopAllCoroutines();
			shrinkMachine.SetBool("Open", value: false);
			baldiMan.FlushQueue(endCurrent: true);
			baldiMan.QueueAudio(audBaldiScream);
			baldiMan.QueueAudio(audBaldiEnd);
			normalBaldi.SetActive(value: false);
			explodedBaldi.SetActive(value: true);
			StartCoroutine(EndOnBaldi());
			StartCoroutine(ShrinkAction(open: true, 12f));
			activated = true;
		}
	}

	private IEnumerator EndOnBaldi()
	{
		yield return null;
		while (baldiMan.IsPlaying || Time.timeScale == 0f)
		{
			yield return null;
		}
		Singleton<CoreGameManager>.Instance.Quit();
	}
}
