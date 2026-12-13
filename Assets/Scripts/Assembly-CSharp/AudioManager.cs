using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
	public AudioSource audioDevice;

	public static SoundObject[] audioMemory = new SoundObject[32];

	public SoundObject[] soundQueue = new SoundObject[64];

	public float volumeModifier = 1f;

	public float pitchModifier = 1f;

	public int filesQueued;

	public int sourceId;

	public static int totalIds;

	public static int memoryPos;

	public bool useUnscaledPitch;

	public bool loop;

	public bool maintainLoop;

	public bool ignoreListenerPause;

	public bool positional = true;

	public bool ignoreSettings;

	private bool ienumeratorRunning;

	private IEnumerator fadeControl;

	[SerializeField]
	private SoundObject[] soundOnStart = new SoundObject[0];

	[SerializeField]
	private bool loopOnStart;

	[SerializeField]
	private bool randomizeStartPosition;

	[SerializeField]
	private bool disableSubtitles;

	[SerializeField]
	private bool overrideSubtitleColor;

	[SerializeField]
	private Color subtitleColor = Color.white;

	public bool IsPlaying
	{
		get
		{
			if (!ienumeratorRunning)
			{
				return audioDevice.isPlaying;
			}
			return true;
		}
	}

	public bool QueuedUp => filesQueued != 0;

	private void Awake()
	{
		sourceId = totalIds;
		totalIds++;
		if (totalIds >= SubtitleManager.totalIds)
		{
			totalIds = 0;
		}
	}

	private void Start()
	{
		if (ignoreListenerPause)
		{
			audioDevice.ignoreListenerPause = true;
		}
		if (soundOnStart.Length != 0)
		{
			if (loopOnStart)
			{
				SetLoop(val: true);
				maintainLoop = true;
			}
			for (int i = 0; i < soundOnStart.Length; i++)
			{
				QueueAudio(soundOnStart[i]);
			}
			if (randomizeStartPosition)
			{
				audioDevice.timeSamples = Random.Range(0, audioDevice.clip.samples);
			}
		}
	}

	private IEnumerator PlayAudio()
	{
		ienumeratorRunning = true;
		while (AudioListener.pause && !audioDevice.ignoreListenerPause)
		{
			yield return null;
		}
		while (filesQueued > 0)
		{
			if (!useUnscaledPitch)
			{
				audioDevice.pitch = Time.timeScale * pitchModifier;
			}
			else
			{
				audioDevice.pitch = pitchModifier;
			}
			if ((!AudioListener.pause || audioDevice.ignoreListenerPause) && !audioDevice.isPlaying)
			{
				PlayQueue();
			}
			yield return null;
		}
		ienumeratorRunning = false;
	}

	public virtual void PlaySingle(SoundObject file)
	{
		if (file.mixerOverride != null)
		{
			audioDevice.outputAudioMixerGroup = file.mixerOverride;
		}
		else
		{
			audioDevice.outputAudioMixerGroup = Singleton<PlayerFileManager>.Instance.mixer[(int)file.soundType];
		}
		audioDevice.volume = file.volumeMultiplier;
		if (file.soundType == SoundType.Voice)
		{
			audioDevice.PlayOneShot(Singleton<LocalizationManager>.Instance.GetLocalizedAudioClip(file), Singleton<PlayerFileManager>.Instance.volume[(int)file.soundType]);
		}
		else
		{
			audioDevice.PlayOneShot(file.soundClip);
		}
		if (!disableSubtitles)
		{
			if (overrideSubtitleColor)
			{
				CreateSubtitle(file, loopSub: false, subtitleColor);
			}
			else
			{
				CreateSubtitle(file, loopSub: false, file.color);
			}
		}
		QueueMemory(file);
	}

	public void QueueAudio(SoundObject file)
	{
		if (filesQueued < soundQueue.Length)
		{
			soundQueue[filesQueued] = file;
			filesQueued++;
		}
		else
		{
			Debug.LogWarning("Sound queue on Audio Manager " + sourceId + " full.");
		}
		if (!maintainLoop)
		{
			loop = false;
		}
		if (!ienumeratorRunning)
		{
			StartCoroutine(PlayAudio());
			ienumeratorRunning = true;
		}
	}

	public void QueueRandomAudio(SoundObject[] sounds)
	{
		QueueAudio(sounds[Random.Range(0, sounds.Length)]);
	}

	public void PlayRandomAudio(SoundObject[] sounds)
	{
		PlaySingle(sounds[Random.Range(0, sounds.Length)]);
	}

	public void FlushQueue(bool endCurrent)
	{
		for (int i = 0; i < soundQueue.Length; i++)
		{
			soundQueue[i] = null;
		}
		filesQueued = 0;
		if (endCurrent)
		{
			audioDevice.Stop();
			StopCoroutine(PlayAudio());
			ienumeratorRunning = false;
			Singleton<SubtitleManager>.Instance.DestroySub(sourceId);
		}
		loop = false;
		audioDevice.loop = false;
		audioDevice.clip = null;
	}

	public virtual void PlayQueue()
	{
		if (soundQueue[0].soundType == SoundType.Voice)
		{
			audioDevice.clip = Singleton<LocalizationManager>.Instance.GetLocalizedAudioClip(soundQueue[0]);
		}
		else
		{
			audioDevice.clip = soundQueue[0].soundClip;
		}
		if (soundQueue[0].mixerOverride != null)
		{
			audioDevice.outputAudioMixerGroup = soundQueue[0].mixerOverride;
		}
		else
		{
			audioDevice.outputAudioMixerGroup = Singleton<PlayerFileManager>.Instance.mixer[(int)soundQueue[0].soundType];
		}
		audioDevice.volume = soundQueue[0].volumeMultiplier;
		audioDevice.Play();
		if (!disableSubtitles)
		{
			if (overrideSubtitleColor)
			{
				CreateSubtitle(soundQueue[0], loop, subtitleColor);
			}
			else
			{
				CreateSubtitle(soundQueue[0], loop, soundQueue[0].color);
			}
		}
		QueueMemory(soundQueue[0]);
		for (int i = 0; i < filesQueued - 1; i++)
		{
			soundQueue[i] = soundQueue[i + 1];
		}
		soundQueue[filesQueued - 1] = null;
		filesQueued--;
		SetLoop(loop);
	}

	private void CreateSubtitle(SoundObject soundObject, bool loopSub, Color color)
	{
		if (!soundObject.subtitle)
		{
			return;
		}
		if (Singleton<CoreGameManager>.Instance != null && positional)
		{
			for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
			{
				Singleton<SubtitleManager>.Instance.CreateSub(soundObject, this, sourceId, audioDevice.maxDistance, loopSub, color);
			}
		}
		else
		{
			Singleton<SubtitleManager>.Instance.CreateSub(soundObject, this, sourceId, audioDevice.maxDistance, loopSub, color);
		}
	}

	public void FadeOut(float fadeTime)
	{
		if (fadeControl != null)
		{
			StopCoroutine(fadeControl);
		}
		fadeControl = FadeOutCoroutine(fadeTime);
		StartCoroutine(fadeControl);
	}

	private IEnumerator FadeOutCoroutine(float time)
	{
		float initialVal = time;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			audioDevice.volume = time / initialVal;
			yield return null;
		}
		FlushQueue(endCurrent: true);
		audioDevice.volume = 0f;
	}

	public void SetLoop(bool val)
	{
		loop = val;
		if ((filesQueued == 0) & val)
		{
			audioDevice.loop = true;
		}
		else
		{
			audioDevice.loop = false;
		}
	}

	public void Pause(bool pause)
	{
		if (pause)
		{
			audioDevice.Pause();
		}
		else
		{
			audioDevice.Play();
		}
	}

	private void QueueMemory(SoundObject sound)
	{
		if (!sound.addToMemory)
		{
			return;
		}
		for (int i = 0; i < audioMemory.Length; i++)
		{
			if (sound == audioMemory[i])
			{
				return;
			}
		}
		audioMemory[memoryPos] = sound;
		memoryPos++;
		if (memoryPos >= audioMemory.Length)
		{
			memoryPos = 0;
		}
	}
}
