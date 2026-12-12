using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NullNPC : Baldi
{
	public static bool active;

	private List<TileController> lightsToChange = new List<TileController>();

	private TileController currentTile;

	private TileController previousTile;

	[SerializeField]
	private Material noGllitchMat;

	private MaterialPropertyBlock spriteProperties;

	[SerializeField]
	private SoundObject audBored;

	[SerializeField]
	private SoundObject audEnough;

	[SerializeField]
	private SoundObject audHaha;

	[SerializeField]
	private SoundObject audHide;

	[SerializeField]
	private SoundObject audNothing;

	[SerializeField]
	private SoundObject audScary;

	[SerializeField]
	private SoundObject audStop;

	[SerializeField]
	private SoundObject audWhere;

	[SerializeField]
	private SoundObject audHit;

	[SerializeField]
	private SoundObject audBossIntro;

	[SerializeField]
	private SoundObject audBossLoop;

	[SerializeField]
	private SoundObject audBossStart;

	private List<NullPhrase> genericPhrases = new List<NullPhrase>();

	private bool boredPlayed;

	private bool enoughPlayed;

	private bool hahaPlayed;

	private bool hidePlayed;

	private bool nothingPlayed;

	private bool scaryPlayed;

	private bool stopPlayed;

	private bool wherePlayed;

	private bool slideMode;

	public static float timeSinceExcitingThing;

	public float flickerSpeed = 0.1f;

	public float stunTime = 1f;

	private float flickerDelay;

	private float speechCheckTime = 10f;

	private float doorCommentCool;

	private float gameTime;

	private float hadTargetTime;

	private float corneredCommentCool;

	private float _distance;

	private int angerCount;

	private int health = 10;

	private static int attempts;

	private bool hidden;

	public override void Initialize()
	{
		base.Initialize();
		foreach (TileController light in ec.lights)
		{
			if (light.lightStrength > 1)
			{
				lightsToChange.Add(light);
			}
		}
		base.AudMan.audioDevice.ignoreListenerPause = true;
		genericPhrases.Add(NullPhrase.Bored);
		genericPhrases.Add(NullPhrase.Scary);
		genericPhrases.Add(NullPhrase.Stop);
		genericPhrases.Add(NullPhrase.Where);
		attempts++;
	}

	protected override void Update()
	{
		base.Update();
		gameTime += Time.deltaTime;
		timeSinceExcitingThing += Time.deltaTime;
		flickerDelay -= Time.deltaTime * ec.EnvironmentTimeScale;
		if (!hidden)
		{
			foreach (TileController item in lightsToChange)
			{
				_distance = Vector3.Distance(base.transform.position, item.transform.position);
				float num = (_distance - 30f) / 70f;
				if (playerCaught)
				{
					continue;
				}
				if (!Singleton<PlayerFileManager>.Instance.reduceFlashing)
				{
					if (_distance <= 30f)
					{
						if (item.lightOn)
						{
							ec.SetLight(on: false, item);
						}
					}
					else if (_distance <= 100f)
					{
						if (!(flickerDelay <= 0f) || !(Random.Range(0f, 1f) <= 0.1f))
						{
							continue;
						}
						if (!item.lightOn)
						{
							if (Random.Range(0f, 1f) <= num)
							{
								ec.SetLight(on: true, item);
							}
						}
						else if (Random.Range(0f, 1f) >= num)
						{
							ec.SetLight(on: false, item);
						}
					}
					else if (!item.lightOn)
					{
						ec.SetLight(on: true, item);
					}
				}
				else if (_distance <= 50f)
				{
					ec.SetLight(on: false, item);
				}
				else
				{
					ec.SetLight(on: true, item);
				}
			}
		}
		if (ec.TileFromPos(IntVector2.GetGridPosition(base.transform.position)) != currentTile)
		{
			previousTile = currentTile;
			currentTile = ec.TileFromPos(IntVector2.GetGridPosition(base.transform.position));
		}
		if (currentTile.doorHere)
		{
			foreach (Door door in currentTile.doors)
			{
				door.OpenTimed(0.5f, makeNoise: false);
			}
			if (doorCommentCool <= 0f)
			{
				SpeechCheck(NullPhrase.Hide, 0.01f);
			}
			doorCommentCool = 1f;
		}
		if (flickerDelay <= 0f)
		{
			flickerDelay = flickerSpeed;
		}
		speechCheckTime -= Time.deltaTime;
		if (speechCheckTime <= 0f)
		{
			speechCheckTime = 10f;
			SpeechCheck(NullPhrase.Generic, 0.1f);
			if (!Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.HasItem() && Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.stamina == 0f && Vector3.Distance(base.transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position) <= 25f && anger >= 4f)
			{
				SpeechCheck(NullPhrase.Nothing, 0.2f);
			}
		}
		if (corneredCommentCool <= 0f && currentTile != null && previousTile != null && Singleton<BaseGameManager>.Instance.FoundNotebooks > 2)
		{
			int navBin = currentTile.NavBin;
			for (int i = 0; i < 4; i++)
			{
				if ((navBin & (1 << i)) == 0)
				{
					currentTile.SilentBlock((Direction)i, block: true);
				}
			}
			if (!ec.CheckPath(previousTile, ec.TileFromPos(IntVector2.GetGridPosition(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position)), PathType.Nav))
			{
				SpeechCheck(NullPhrase.Enough, 0.04f);
			}
			for (int j = 0; j < 4; j++)
			{
				if ((navBin & (1 << j)) == 0)
				{
					currentTile.SilentBlock((Direction)j, block: false);
				}
			}
			corneredCommentCool = 1f;
		}
		if (looker.PlayerInSight && Vector3.Distance(base.transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position) <= 50f)
		{
			timeSinceExcitingThing = 0f;
		}
		if (targetingSound)
		{
			hadTargetTime = 0f;
		}
		else
		{
			hadTargetTime += Time.deltaTime;
		}
		doorCommentCool -= Time.deltaTime;
		corneredCommentCool -= Time.deltaTime;
	}

	public override void GetAngry(float value)
	{
		base.GetAngry(value);
		angerCount++;
		if (angerCount >= 2)
		{
			active = true;
		}
		if (slideMode)
		{
			movementPortion = 1f;
		}
	}

	public void SetSlideMode(bool val)
	{
		slideMode = val;
	}

	public void CancelTimer()
	{
		pauseTime = 0f;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !hidden)
		{
			if (!other.GetComponent<PlayerManager>().invincible && !paused)
			{
				SpeechCheck(NullPhrase.Haha, 0.04f);
				playerCaught = true;
				ec.SetAllLights(on: true);
				Shader.SetGlobalColor("_SkyboxColor", Color.black);
				spriteRenderer[0].sharedMaterial = noGllitchMat;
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
		else if (navigator.passableObstacles.Contains(PassableObstacle.Window) && other.CompareTag("Window"))
		{
			other.GetComponent<Window>().Break(makeNoise: false);
			SpeechCheck(NullPhrase.Hide, 0.04f);
		}
	}

	public override void PlayerSighted(PlayerManager player)
	{
		base.PlayerSighted(player);
		if (!navigator.passableObstacles.Contains(PassableObstacle.Window))
		{
			navigator.passableObstacles.Add(PassableObstacle.Window);
			navigator.CheckPath();
		}
	}

	public override void DestinationEmpty()
	{
		if (navigator.passableObstacles.Contains(PassableObstacle.Window))
		{
			navigator.passableObstacles.Clear();
		}
		if (hidden)
		{
			spriteBase.SetActive(value: false);
		}
		base.DestinationEmpty();
	}

	private void SpeechCheck(NullPhrase phrase, float chance)
	{
		if (!(anger < 20f) || controlOverride || health != 10)
		{
			return;
		}
		switch (phrase)
		{
		case NullPhrase.Generic:
		{
			if (!(Random.Range(0f, 1f) <= chance))
			{
				break;
			}
			List<NullPhrase> list = new List<NullPhrase>(genericPhrases);
			for (int i = 0; i < list.Count; i++)
			{
				NullPhrase value = list[i];
				int index = Random.Range(i, list.Count);
				list[i] = list[index];
				list[index] = value;
			}
			while (list.Count > 0)
			{
				NullPhrase nullPhrase = list[Random.Range(0, list.Count)];
				switch (nullPhrase)
				{
				case NullPhrase.Bored:
					if (!boredPlayed && gameTime >= 300f && timeSinceExcitingThing >= 60f)
					{
						base.AudMan.QueueAudio(audBored);
						boredPlayed = true;
						genericPhrases.Remove(NullPhrase.Bored);
						return;
					}
					break;
				case NullPhrase.Scary:
					if (!scaryPlayed && gameTime >= 240f && !looker.PlayerInSight)
					{
						base.AudMan.QueueAudio(audScary);
						scaryPlayed = true;
						genericPhrases.Remove(NullPhrase.Scary);
						return;
					}
					break;
				case NullPhrase.Stop:
					if (!stopPlayed && attempts >= 5 && gameTime >= 60f)
					{
						base.AudMan.QueueAudio(audStop);
						stopPlayed = true;
						genericPhrases.Remove(NullPhrase.Stop);
						return;
					}
					break;
				case NullPhrase.Where:
					if (!wherePlayed && hadTargetTime >= 30f && gameTime >= 60f)
					{
						base.AudMan.QueueAudio(audWhere);
						wherePlayed = true;
						genericPhrases.Remove(NullPhrase.Where);
						return;
					}
					break;
				}
				list.Remove(nullPhrase);
			}
			break;
		}
		case NullPhrase.Hide:
			if (!hidePlayed && !base.AudMan.IsPlaying && Random.Range(0f, 1f) <= chance)
			{
				base.AudMan.QueueAudio(audHide);
				hidePlayed = true;
			}
			break;
		case NullPhrase.Haha:
			if (!hahaPlayed && !base.AudMan.IsPlaying && Random.Range(0f, 1f) <= chance)
			{
				base.AudMan.QueueAudio(audHaha);
				hahaPlayed = true;
			}
			break;
		case NullPhrase.Nothing:
			if (!nothingPlayed && !base.AudMan.IsPlaying && Random.Range(0f, 1f) <= chance)
			{
				base.AudMan.QueueAudio(audNothing);
				nothingPlayed = true;
			}
			break;
		case NullPhrase.Enough:
			if (!enoughPlayed && !base.AudMan.IsPlaying && Random.Range(0f, 1f) <= chance)
			{
				base.AudMan.QueueAudio(audEnough);
				enoughPlayed = true;
			}
			break;
		case NullPhrase.Scary:
		case NullPhrase.Stop:
		case NullPhrase.Where:
			break;
		}
	}

	public void StartBossIntro()
	{
		base.AudMan.FlushQueue(endCurrent: true);
		base.AudMan.QueueAudio(audBossIntro);
		base.AudMan.QueueAudio(audBossLoop);
		base.AudMan.SetLoop(val: true);
	}

	public void Hit()
	{
		health--;
		GetAngry(3f);
		Pause(stunTime);
		spriteProperties = new MaterialPropertyBlock();
		spriteRenderer[0].GetPropertyBlock(spriteProperties);
		spriteProperties.SetInt("_SpriteColorGlitching", 1);
		spriteProperties.SetFloat("_SpriteColorGlitchPercent", 0.9f);
		spriteProperties.SetFloat("_SpriteColorGlitchVal", Random.Range(0f, 4096f));
		spriteRenderer[0].SetPropertyBlock(spriteProperties);
		StartCoroutine(Flash(stunTime + 0.5f));
		base.AudMan.FlushQueue(endCurrent: true);
		base.AudMan.QueueAudio(audHit);
		if (health == 9)
		{
			base.AudMan.QueueAudio(audBossStart);
		}
		Singleton<BaseGameManager>.Instance.CallSpecialManagerFunction(0, base.gameObject);
		if (health > 1 && health < 9)
		{
			Singleton<MusicManager>.Instance.HangMidi(stop: true, keepDrums: true);
		}
	}

	private IEnumerator Flash(float time)
	{
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			spriteRenderer[0].GetPropertyBlock(spriteProperties);
			spriteProperties.SetFloat("_SpriteColorGlitchVal", Random.Range(0f, 4096f));
			spriteRenderer[0].SetPropertyBlock(spriteProperties);
			yield return null;
		}
		spriteRenderer[0].GetPropertyBlock(spriteProperties);
		spriteProperties.SetInt("_SpriteColorGlitching", 0);
		spriteRenderer[0].SetPropertyBlock(spriteProperties);
		if (health > 1 && health < 9)
		{
			Singleton<MusicManager>.Instance.HangMidi(stop: false);
		}
	}

	public void HideSprite(bool val)
	{
		if (!val)
		{
			spriteBase.SetActive(value: true);
		}
		hidden = val;
	}
}
