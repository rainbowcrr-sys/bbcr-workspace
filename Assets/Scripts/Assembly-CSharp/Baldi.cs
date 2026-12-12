using System.Collections;
using MidiPlayerTK;
using UnityEngine;

public class Baldi : NPC
{
	public delegate void BaldiSlapDelegate(Baldi baldi);

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject slap;

	[SerializeField]
	private SoundObject rulerBreak;

	[SerializeField]
	private SoundObject audAppleThanks;

	[SerializeField]
	private WeightedSoundObject[] eatSounds;

	[SerializeField]
	private WeightedSoundObject[] correctSounds;

	public WeightedSoundObject[] loseSounds;

	[SerializeField]
	private AnimationCurve speedCurve = new AnimationCurve();

	[SerializeField]
	private AnimationCurve slapCurve = new AnimationCurve();

	private Vector3[] soundLocations = new Vector3[128];

	public float baseAnger;

	public float baseSpeed;

	public float speedMultiplier = 1.652f;

	public float slapSpeedScale = 1f;

	public float extraAngerDrain;

	public float totalDistance;

	public float appleTime;

	protected float delay;

	protected float delayTimer;

	protected float slapTotal;

	protected float anger;

	protected float extraAnger;

	protected float slapDistance;

	protected float nextSlapDistance;

	protected float slapSpeed;

	protected float speed;

	protected float movementPortion;

	protected float pauseTime;

	private int currentSoundVal;

	[SerializeField]
	protected bool fieldTrip;

	protected bool targetingSound;

	protected bool rulerBroken;

	protected bool breakRuler;

	protected bool eatingApple;

	protected bool noIndicator;

	protected bool manualSlapNow;

	protected bool paused;

	protected bool playerCaught;

	public AudioManager AudMan => audMan;

	public static event BaldiSlapDelegate OnBaldiSlap;

	private void Start()
	{
		GetAngry(baseAnger);
		StartCoroutine(SlapTimer());
	}

	private void OnEnable()
	{
		MusicManager.OnMidiEvent += MidiEvent;
	}

	private void OnDisable()
	{
		MusicManager.OnMidiEvent -= MidiEvent;
	}

	protected virtual void Update()
	{
		if (!controlOverride && !navigator.HasDestination)
		{
			if (HasSoundLocation())
			{
				UpdateSoundTarget();
			}
			else
			{
				WanderRandom();
			}
		}
		if (!eatingApple && !paused)
		{
			nextSlapDistance += speed * Time.deltaTime * ec.NpcTimeScale;
		}
		if (extraAnger > 0f)
		{
			GetAngry(0f);
			extraAnger -= Time.deltaTime * extraAngerDrain;
			if (extraAnger < 0f)
			{
				extraAnger = 0f;
			}
		}
	}

	public override void DestinationEmpty()
	{
		base.DestinationEmpty();
		if (!controlOverride && !returningFromDetour)
		{
			if (HasSoundLocation())
			{
				UpdateSoundTarget();
			}
			else
			{
				WanderRandom();
			}
		}
	}

	public override void Hear(Vector3 position, int value)
	{
		soundLocations[value] = position;
		targetingSound = true;
		if (value >= currentSoundVal)
		{
			if (!noIndicator)
			{
				for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
				{
					Singleton<CoreGameManager>.Instance.GetHud(i).ActivateBaldicator(coming: true);
				}
			}
			UpdateSoundTarget();
		}
		else if (!noIndicator)
		{
			for (int j = 0; j < Singleton<CoreGameManager>.Instance.setPlayers; j++)
			{
				Singleton<CoreGameManager>.Instance.GetHud(j).ActivateBaldicator(coming: false);
			}
		}
	}

	public void Pause(float time)
	{
		if (correctSounds.Length != 0)
		{
			AudioManager audioManager = audMan;
			WeightedSelection<SoundObject>[] items = correctSounds;
			audioManager.PlaySingle(WeightedSelection<SoundObject>.RandomSelection(items));
			animator.Play("BAL_Smile", -1, 0f);
		}
		if (!paused)
		{
			paused = true;
			pauseTime += time;
			StartCoroutine(PauseTimer());
		}
		else
		{
			pauseTime += time;
		}
	}

	private IEnumerator PauseTimer()
	{
		while (pauseTime > 0f)
		{
			pauseTime -= Time.deltaTime * ec.NpcTimeScale;
			yield return null;
		}
		pauseTime = 0f;
		paused = false;
		if (eatingApple)
		{
			animator.Play("BAL_AppleLoop", -1, 0f);
		}
	}

	public virtual void GetAngry(float value)
	{
		anger += value;
		if ((double)anger <= 0.1)
		{
			anger = 0.1f;
		}
		delay = slapCurve.Evaluate(anger + extraAnger);
		speed = speedCurve.Evaluate(anger) + baseSpeed + extraAnger;
		movementPortion = Mathf.Max(0.1f, anger / (anger + 50f));
	}

	public virtual void SetAnger(float value)
	{
		anger = value;
		GetAngry(0f);
	}

	public void GetExtraAnger(float value)
	{
		extraAnger += value;
	}

	public override void PlayerInSight(PlayerManager player)
	{
		ClearSoundLocations();
		noIndicator = true;
		Hear(player.transform.position, 127);
		noIndicator = false;
		aggroed = true;
	}

	public override void PlayerLost(PlayerManager player)
	{
		aggroed = false;
	}

	private void UpdateSoundTarget()
	{
		for (int num = soundLocations.Length - 1; num >= 0; num--)
		{
			if (soundLocations[num] != Vector3.zero && !controlOverride)
			{
				TargetPlayer(soundLocations[num]);
				currentSoundVal = num;
				soundLocations[num] = Vector3.zero;
				return;
			}
		}
		targetingSound = false;
		currentSoundVal = 0;
	}

	public void ClearSoundLocations()
	{
		for (int i = 0; i < soundLocations.Length; i++)
		{
			soundLocations[i] = Vector3.zero;
		}
		currentSoundVal = 0;
	}

	public void Distract()
	{
		ClearSoundLocations();
		base.Navigator.ClearDestination();
	}

	public override float DistanceCheck(float val)
	{
		float num = val * (1f / navigator.Am.Multiplier);
		if (slapTotal + num > slapDistance)
		{
			if (slapTotal < slapDistance)
			{
				float num2 = slapDistance - slapTotal;
				slapTotal += num;
				totalDistance += num2;
				return num2;
			}
			slapTotal += num;
			return 0f;
		}
		slapTotal += num;
		totalDistance += val;
		return val;
	}

	private bool HasSoundLocation()
	{
		for (int i = 0; i < soundLocations.Length; i++)
		{
			if (soundLocations[i] != Vector3.zero)
			{
				return true;
			}
		}
		targetingSound = false;
		currentSoundVal = 0;
		return false;
	}

	private void MidiEvent(MPTKEvent midiEvent)
	{
	}

	protected virtual void Slapped()
	{
		OnBaldiSlap(this);
	}

	public void ManualSlap()
	{
		manualSlapNow = true;
	}

	private IEnumerator SlapTimer()
	{
		delayTimer = delay;
		while (true)
		{
			if (delayTimer > 0f && !manualSlapNow)
			{
				if (!paused)
				{
					delayTimer -= Time.deltaTime * ec.NpcTimeScale;
				}
				yield return null;
				continue;
			}
			slapTotal = 0f;
			slapDistance = nextSlapDistance;
			nextSlapDistance = 0f;
			if (!manualSlapNow)
			{
				navigator.SetSpeed(slapDistance / (delay * movementPortion));
			}
			else
			{
				navigator.SetSpeed(slapDistance / 0.1f);
			}
			manualSlapNow = false;
			if (!rulerBroken)
			{
				if (slap != null)
				{
					animator.Play("BAL_Slap", -1, 0f);
					audMan.PlaySingle(slap);
				}
				Slapped();
				float num = Vector3.Distance(base.transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position);
				if (num < 100f && slap != null)
				{
					float signedAngle = Vector3.SignedAngle(base.transform.position - Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.forward, Vector3.up);
					Singleton<InputManager>.Instance.Rumble(1f - num / 100f, 0.2f, signedAngle);
				}
			}
			else if (breakRuler)
			{
				animator.Play("BAL_Slap_Broken", -1, 0f);
				audMan.PlaySingle(rulerBreak);
				breakRuler = false;
			}
			else
			{
				animator.Play("BAL_Slap_Broken", -1, 0f);
			}
			eatingApple = false;
			delayTimer = delay;
			while (slapTotal < slapDistance && delayTimer > 0f && !manualSlapNow)
			{
				if (!paused)
				{
					delayTimer -= Time.deltaTime * ec.NpcTimeScale;
				}
				yield return null;
			}
			slapDistance = 0f;
			navigator.SetSpeed(0f);
			navigator.maxSpeed = 0f;
		}
	}

	public void BreakRuler(bool broken)
	{
		if (broken)
		{
			rulerBroken = true;
			breakRuler = true;
		}
		else
		{
			rulerBroken = false;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(other.tag == "Player"))
		{
			return;
		}
		PlayerManager component = other.GetComponent<PlayerManager>();
		ItemManager itm = component.itm;
		if (component.invincible || paused)
		{
			return;
		}
		if (itm.Has(Items.Apple) && !eatingApple)
		{
			eatingApple = true;
			itm.Remove(Items.Apple);
			StopAllCoroutines();
			StartCoroutine(EatApple());
			navigator.SetSpeed(0f);
			audMan.FlushQueue(endCurrent: true);
			audMan.PlaySingle(audAppleThanks);
			animator.Play("BAL_AppleIntro", -1, 0f);
		}
		else if (!eatingApple && !rulerBroken)
		{
			CaughtPlayer();
			if (Singleton<BaseGameManager>.Instance != null)
			{
				Singleton<BaseGameManager>.Instance.EndGame(other.transform, this, fieldTrip);
			}
			else
			{
				Singleton<CoreGameManager>.Instance.EndGame(other.transform, this, fieldTrip);
			}
		}
	}

	protected virtual void CaughtPlayer()
	{
		if (!playerCaught)
		{
			playerCaught = true;
		}
	}

	private IEnumerator EatApple()
	{
		float time = appleTime;
		while (time > 0f)
		{
			if (!paused)
			{
				time -= Time.deltaTime * ec.NpcTimeScale;
			}
			yield return null;
		}
		eatingApple = false;
		StartCoroutine(SlapTimer());
	}

	public void EatSound()
	{
		AudioManager audioManager = audMan;
		WeightedSelection<SoundObject>[] items = eatSounds;
		audioManager.PlaySingle(WeightedSelection<SoundObject>.RandomSelection(items));
	}
}
