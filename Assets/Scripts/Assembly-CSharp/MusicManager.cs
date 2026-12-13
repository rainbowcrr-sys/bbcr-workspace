using System.Collections;
using System.Collections.Generic;
using MidiPlayerTK;
using UnityEngine;

public class MusicManager : Singleton<MusicManager>
{
	public delegate void MidiEventFunction(MPTKEvent midiEvent);

	public delegate void MidiLoopFunction(string midiName);

	public delegate void MidiTransitionComplete();

	private IEnumerator speedModulator;

	[SerializeField]
	private MidiFilePlayer midiPlayer;

	[SerializeField]
	private MidiFilePlayer reservedPlayer;

	[SerializeField]
	private MidiStreamPlayer midiSynth;

	[SerializeField]
	private AudioSource midiSource;

	[SerializeField]
	private AudioSource synthSource;

	[SerializeField]
	private AudioSource[] fileSoure = new AudioSource[0];

	[SerializeField]
	private AudioSource[] musicChannelSource = new AudioSource[16];

	public MidiCorruptionObject defaultCorruptionObject;

	private MidiCorruptionData currentCorruptionData = new MidiCorruptionData();

	private List<string> midiQueue = new List<string>();

	private List<string> toQueue = new List<string>();

	private int currentSource;

	private bool otherSourceQueued;

	private bool midiCorrupted;

	private List<MusicFileData> fileQueue = new List<MusicFileData>();

	private List<fluid_voice> heldVoices = new List<fluid_voice>();

	public MPTKEvent testEvent;

	private float speed;

	private bool speedModulatorRunning;

	private bool transitionReady;

	private bool transitionWaiting;

	private bool transitionStarting;

	private bool transitionPlaying;

	private bool fileLoop;

	private bool filePlaying;

	private bool midiPlaying;

	private bool midiPaused;

	public bool bossTransitionWaiting;

	public MidiFilePlayer MidiPlayer => midiPlayer;

	public MidiFilePlayer ReservedPlayer => reservedPlayer;

	public bool MidiPlaying => midiPlaying;

	public MidiStreamPlayer MidiSynth => midiSynth;

	public static event MidiEventFunction OnMidiEvent;

	public static event MidiLoopFunction OnMidiLoop;

	public static event MidiTransitionComplete OnMidiTransitionComplete;

	private void Start()
	{
		midiPlayer.MPTK_KeepNoteOff = true;
		midiSource.ignoreListenerPause = true;
		synthSource.ignoreListenerPause = true;
		AudioSource[] array = musicChannelSource;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ignoreListenerPause = true;
		}
		LoadCorruptionData(defaultCorruptionObject);
	}

	private void Update()
	{
		if (midiPlayer.MPTK_IsPlaying)
		{
			for (int i = 0; i < midiPlayer.Channels.Length; i++)
			{
				midiSynth.MPTK_ChannelForcedPresetSet(i, midiPlayer.MPTK_ChannelPresetGetIndex(i));
			}
		}
		if (fileQueue.Count > 0)
		{
			if (!otherSourceQueued)
			{
				fileSoure[currentSource].loop = false;
				currentSource = 1 - currentSource;
				fileSoure[currentSource].clip = fileQueue[0].clip;
				fileSoure[currentSource].outputAudioMixerGroup = fileQueue[0].mixer;
				fileQueue.RemoveAt(0);
				fileSoure[currentSource].PlayScheduled((double)fileSoure[1 - currentSource].clip.samples / (double)fileSoure[1 - currentSource].clip.frequency - (double)fileSoure[1 - currentSource].timeSamples / (double)fileSoure[1 - currentSource].clip.frequency + AudioSettings.dspTime);
				otherSourceQueued = true;
			}
			else if (!fileSoure[1 - currentSource].isPlaying)
			{
				otherSourceQueued = false;
			}
		}
		else
		{
			if (fileLoop)
			{
				fileSoure[currentSource].loop = true;
				fileLoop = false;
			}
			if (!fileSoure[currentSource].isPlaying)
			{
				filePlaying = false;
			}
		}
	}

	public void PlayMidi(string song, bool loop)
	{
		reservedPlayer.MPTK_Stop();
		HangMidi(stop: false);
		SetSpeed(1f);
		SetTranspose(0);
		midiPlayer.transpose = 0;
		midiPlayer.MPTK_MidiName = song;
		midiPlayer.MPTK_RePlay();
		midiPlaying = true;
		midiPaused = false;
		for (int i = 0; i < midiPlayer.Channels.Length; i++)
		{
			midiPlayer.MPTK_ChannelEnableSet(i, enable: true);
		}
		SetLoop(loop);
	}

	public void QueueMidi(string song, bool emptyQueue)
	{
		if (emptyQueue)
		{
			midiQueue.Clear();
		}
		toQueue.Add(song);
	}

	public void QueueFile(LoopingSoundObject file, bool loop)
	{
		AudioClip[] clips = file.clips;
		foreach (AudioClip clip in clips)
		{
			fileQueue.Add(new MusicFileData(clip, file.mixer));
		}
		fileLoop = loop;
		if (!filePlaying)
		{
			StartFileQueue();
		}
	}

	public void StartFileQueue()
	{
		if (fileQueue.Count > 0)
		{
			currentSource = 1 - currentSource;
			fileSoure[currentSource].clip = fileQueue[0].clip;
			fileSoure[currentSource].outputAudioMixerGroup = fileQueue[0].mixer;
			fileQueue.RemoveAt(0);
			fileSoure[currentSource].Play();
			filePlaying = true;
		}
	}

	public void StopFile()
	{
		fileSoure[0].Stop();
		fileSoure[1].Stop();
		fileQueue.Clear();
		filePlaying = false;
		fileLoop = false;
	}

	public void PauseMidi(bool pause)
	{
		if (midiPlaying)
		{
			if (pause && !midiPaused)
			{
				midiPlayer.MPTK_Pause();
				midiPaused = true;
			}
			else if (!pause && midiPaused)
			{
				midiPlayer.MPTK_UnPause();
				midiPaused = false;
			}
		}
	}

	public void StopMidi()
	{
		midiPlayer.MPTK_Stop();
		midiPlayer.MPTK_Loop = false;
		StopModulation();
		reservedPlayer.MPTK_Stop();
		midiPlaying = false;
	}

	public void KillMidi()
	{
		StopMidi();
		midiPlayer.MPTK_StopSynth();
		reservedPlayer.MPTK_StopSynth();
	}

	public void HangMidi(bool stop)
	{
		HangMidi(stop, keepDrums: false);
	}

	public void HangMidi(bool stop, bool keepDrums)
	{
		foreach (fluid_voice heldVoice in heldVoices)
		{
			if (heldVoice != null)
			{
				heldVoice.DurationTick = 0L;
			}
		}
		heldVoices.Clear();
		for (int i = 0; i < 16; i++)
		{
			if (i != 9)
			{
				midiPlayer.MPTK_ChannelEnableSet(i, !stop);
				reservedPlayer.MPTK_ChannelEnableSet(i, !stop);
			}
			else
			{
				midiPlayer.MPTK_ChannelEnableSet(i, !stop | keepDrums);
				reservedPlayer.MPTK_ChannelEnableSet(i, !stop | keepDrums);
			}
		}
		if (!stop)
		{
			return;
		}
		if (midiPlayer.ActiveVoices != null)
		{
			foreach (fluid_voice activeVoice in midiPlayer.ActiveVoices)
			{
				activeVoice.DurationTick = -1L;
				heldVoices.Add(activeVoice);
			}
		}
		if (reservedPlayer.ActiveVoices == null)
		{
			return;
		}
		foreach (fluid_voice activeVoice2 in reservedPlayer.ActiveVoices)
		{
			activeVoice2.DurationTick = -1L;
			heldVoices.Add(activeVoice2);
		}
	}

	public void SetLoop(bool val)
	{
		midiPlayer.MPTK_Loop = val;
	}

	public void SetSpeed(float speed)
	{
		midiPlayer.MPTK_Speed = speed;
		reservedPlayer.MPTK_Speed = speed;
		this.speed = speed;
	}

	public void ModulateSpeed(float rate, float increase, float increaseIncrease, float limit, bool waitForLoop)
	{
		if (speedModulatorRunning)
		{
			StopCoroutine(speedModulator);
		}
		speedModulator = SpeedModulator(rate, increase, increaseIncrease, limit, waitForLoop);
		StartCoroutine(speedModulator);
		speedModulatorRunning = true;
	}

	public void StopModulation()
	{
		if (speedModulatorRunning)
		{
			StopCoroutine(speedModulator);
		}
	}

	public void SetTranspose(int key)
	{
		if (key >= -24 && key <= 24)
		{
			midiPlayer.MPTK_Transpose = key;
			reservedPlayer.MPTK_Transpose = key;
		}
	}

	public void StartTransition()
	{
		bossTransitionWaiting = true;
	}

	private IEnumerator SpeedModulator(float rate, float increase, float increaseIncrease, float limit, bool waitForLoop)
	{
		speed = midiPlayer.MPTK_Speed;
		while (speed < limit)
		{
			float time = rate;
			while (time > 0f)
			{
				if (!midiPlayer.MPTK_IsPaused)
				{
					time -= Time.deltaTime;
				}
				yield return null;
			}
			speed += increase;
			SetSpeed(speed);
			increase += increaseIncrease;
		}
		speed = limit;
		SetSpeed(limit);
	}

	public void StartExponentialModulator()
	{
		if (speedModulatorRunning)
		{
			StopCoroutine(speedModulator);
		}
		speedModulator = ExponentialModulator();
		StartCoroutine(speedModulator);
		speedModulatorRunning = true;
	}

	private IEnumerator ExponentialModulator()
	{
		float time = 0f;
		while (speed < 10f)
		{
			SetSpeed(speed);
			speed = 0.01f * Mathf.Pow(1.109f, 2f * time) + 0.4f;
			time += Time.deltaTime;
			yield return null;
		}
		speed = 10f;
		SetSpeed(speed);
	}

	public void MidiEvent(List<MPTKEvent> midiEvents)
	{
		for (int i = 0; i < midiEvents.Count; i++)
		{
			if (OnMidiEvent != null)
			{
				OnMidiEvent(midiEvents[i]);
			}
			if (midiEvents[i].Command == MPTKCommand.MetaEvent && midiEvents[i].Meta == MPTKMeta.TextEvent)
			{
				if (!bossTransitionWaiting)
				{
					if (midiEvents[i].Info == "Loop")
					{
						MidiPlayer.MPTK_TickCurrent = 0L;
					}
				}
				else
				{
					midiPlayer.MPTK_TickCurrent = 4992L;
					bossTransitionWaiting = false;
				}
			}
			if (!midiCorrupted)
			{
				continue;
			}
			MPTKEvent mPTKEvent = midiEvents[i];
			MidiChannelCorruptionData midiChannelCorruptionData = currentCorruptionData.corruptions[mPTKEvent.Channel];
			if (midiChannelCorruptionData.useSoundSwap)
			{
				if (AudioManager.audioMemory[midiChannelCorruptionData.soundSwapVal] != null)
				{
					musicChannelSource[mPTKEvent.Channel].clip = AudioManager.audioMemory[midiChannelCorruptionData.soundSwapVal].soundClip;
					musicChannelSource[mPTKEvent.Channel].pitch = (float)mPTKEvent.Value / 60f;
					musicChannelSource[mPTKEvent.Channel].Play();
				}
				continue;
			}
			foreach (MidiModData mod in midiChannelCorruptionData.mods)
			{
				mPTKEvent.MTPK_ModifySynthParameter(mod.modulationType, mod.val, mod.change);
			}
			midiSynth.MPTK_PlayEvent(mPTKEvent);
		}
		if (toQueue.Count > 0)
		{
			midiQueue.AddRange(toQueue);
			toQueue.Clear();
			reservedPlayer.MPTK_Volume = 0f;
			reservedPlayer.transpose = 0;
			reservedPlayer.MPTK_MidiName = midiQueue[0];
			reservedPlayer.MPTK_Play();
			reservedPlayer.MPTK_Pause();
			reservedPlayer.MPTK_TickCurrent = 0L;
		}
	}

	public void MidiLoop()
	{
		if (OnMidiLoop != null)
		{
			OnMidiLoop(midiPlayer.MPTK_MidiName);
		}
		if (!midiPlayer.MPTK_Loop)
		{
			midiPlaying = false;
		}
		if (midiQueue.Count > 0)
		{
			reservedPlayer.MPTK_Volume = 1f;
			reservedPlayer.MPTK_UnPause();
			reservedPlayer.MPTK_Loop = true;
			midiPlayer.MPTK_Stop();
			midiQueue.RemoveAt(0);
			OnMidiTransitionComplete?.Invoke();
		}
	}

	public void TransitionFinished()
	{
		midiPlayer.MPTK_RePlay();
		reservedPlayer.MPTK_RePlay();
		reservedPlayer.MPTK_Pause();
		reservedPlayer.MPTK_Loop = true;
		transitionPlaying = false;
	}

	public void SetCorruption(bool val)
	{
		midiCorrupted = val;
		if (val)
		{
			midiPlayer.MPTK_DirectSendToPlayer = false;
		}
		else
		{
			midiPlayer.MPTK_DirectSendToPlayer = true;
		}
	}

	public void LoadCorruptionData(MidiCorruptionObject corruptionObject)
	{
		currentCorruptionData.corruptions = corruptionObject.corruptions;
	}
}
