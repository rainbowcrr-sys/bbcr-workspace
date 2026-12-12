using System;
using System.Collections.Generic;
using System.IO;
using MEC;
using UnityEngine;

namespace MidiPlayerTK
{
	[RequireComponent(typeof(AudioSource))]
	[RequireComponent(typeof(AudioReverbFilter))]
	[RequireComponent(typeof(AudioChorusFilter))]
	[HelpURL("https://paxstellar.fr/midi-file-player-detailed-view-2/")]
	public class MidiFilePlayer : MidiSynth
	{
		[SerializeField]
		[HideInInspector]
		protected string midiNameToPlay;

		[SerializeField]
		[HideInInspector]
		private int midiIndexToPlay;

		[HideInInspector]
		public bool MPTK_StartPlayAtFirstNote;

		[SerializeField]
		[HideInInspector]
		private float speed = 1f;

		public string durationEditorModeOnly;

		public string playTimeEditorModeOnly;

		[HideInInspector]
		public LoadingStatusMidiEnum MPTK_StatusLastMidiLoaded;

		[HideInInspector]
		public EventNotesMidiClass OnEventNotesMidi;

		[HideInInspector]
		public EventStartMidiClass OnEventStartPlayMidi;

		[HideInInspector]
		public EventEndMidiClass OnEventEndPlayMidi;

		[SerializeField]
		[HideInInspector]
		private int quantization;

		[SerializeField]
		[HideInInspector]
		private bool playOnStart;

		[SerializeField]
		[HideInInspector]
		private bool replayMidi;

		[SerializeField]
		[HideInInspector]
		private bool stopMidi;

		[SerializeField]
		[HideInInspector]
		private bool midiIsPlaying;

		[SerializeField]
		[HideInInspector]
		private bool loop;

		[SerializeField]
		[HideInInspector]
		private bool logEvents;

		[SerializeField]
		[HideInInspector]
		private bool keepNoteOff;

		[SerializeField]
		[HideInInspector]
		private bool keepEndTrack;

		[SerializeField]
		[HideInInspector]
		private bool needDelayToStart;

		[SerializeField]
		[HideInInspector]
		private bool needDelayToStop;

		private float timeRampUpSecond;

		private float delayRampUpSecond;

		private float timeRampDnSecond;

		private float delayRampDnSecond;

		[SerializeField]
		[HideInInspector]
		public bool nextMidi;

		[SerializeField]
		[HideInInspector]
		public bool prevMidi;

		[Range(0f, 100f)]
		private float delayMilliSeconde = 15f;

		private double lastMidiTimePlayAS;

		protected double timeAtStartMidi;

		private bool pauseWhenFocusLost;

		[HideInInspector]
		public bool MPTK_PauseOnFocusLoss;

		public virtual string MPTK_MidiName
		{
			get
			{
				return midiNameToPlay;
			}
			set
			{
				midiIndexToPlay = MidiPlayerGlobal.MPTK_FindMidi(value);
				midiNameToPlay = value;
			}
		}

		public int MPTK_MidiIndex
		{
			get
			{
				return midiIndexToPlay;
			}
			set
			{
				try
				{
					if (value >= 0 && value < MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count)
					{
						MPTK_MidiName = MidiPlayerGlobal.CurrentMidiSet.MidiFiles[value];
						midiIndexToPlay = value;
					}
					else
					{
						Debug.LogWarning("MidiFilePlayer - Set MidiIndex value not valid : " + value);
					}
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
			}
		}

		[HideInInspector]
		public bool MPTK_PlayOnStart
		{
			get
			{
				return playOnStart;
			}
			set
			{
				playOnStart = value;
			}
		}

		[HideInInspector]
		public bool MPTK_Loop
		{
			get
			{
				return loop;
			}
			set
			{
				loop = value;
			}
		}

		public double MPTK_Tempo
		{
			get
			{
				if (midiLoaded != null)
				{
					return midiLoaded.MPTK_CurrentTempo;
				}
				return 0.0;
			}
		}

		public string MPTK_SequenceTrackName
		{
			get
			{
				if (midiLoaded == null)
				{
					return "";
				}
				return midiLoaded.SequenceTrackName;
			}
		}

		public string MPTK_ProgramName
		{
			get
			{
				if (midiLoaded == null)
				{
					return "";
				}
				return midiLoaded.ProgramName;
			}
		}

		public string MPTK_TrackInstrumentName
		{
			get
			{
				if (midiLoaded == null)
				{
					return "";
				}
				return midiLoaded.TrackInstrumentName;
			}
		}

		public string MPTK_TextEvent
		{
			get
			{
				if (midiLoaded == null)
				{
					return "";
				}
				return midiLoaded.TextEvent;
			}
		}

		public string MPTK_Copyright
		{
			get
			{
				if (midiLoaded == null)
				{
					return "";
				}
				return midiLoaded.Copyright;
			}
		}

		public float MPTK_Speed
		{
			get
			{
				return speed;
			}
			set
			{
				try
				{
					if (value == speed)
					{
						return;
					}
					if (value >= 0.1f && value <= 10f)
					{
						speed = value;
						if (midiLoaded != null)
						{
							midiLoaded.ChangeSpeed(speed);
						}
					}
					else
					{
						Debug.LogWarning("MidiFilePlayer - Set Speed value not valid : " + value);
					}
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
			}
		}

		public double MPTK_Position
		{
			get
			{
				return (MPTK_LastEventPlayed != null) ? MPTK_LastEventPlayed.RealTime : 0f;
			}
			set
			{
				try
				{
					if (midiLoaded != null)
					{
						midiLoaded.fluid_player_seek((int)midiLoaded.MPTK_SearchTickFromTime(value));
					}
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
			}
		}

		public double MPTK_RealTime => EllapseMidi;

		public bool MPTK_IsPaused => playPause;

		public bool MPTK_IsPlaying => midiIsPlaying;

		public MidiLoad MPTK_MidiLoaded => midiLoaded;

		public TimeSpan MPTK_Duration
		{
			get
			{
				try
				{
					if (midiLoaded != null)
					{
						return midiLoaded.MPTK_Duration;
					}
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
				return TimeSpan.Zero;
			}
		}

		public float MPTK_DurationMS
		{
			get
			{
				try
				{
					if (midiLoaded != null)
					{
						return midiLoaded.MPTK_DurationMS;
					}
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
				return 0f;
			}
		}

		public long MPTK_TickLast
		{
			get
			{
				if (midiLoaded == null)
				{
					return 0L;
				}
				return midiLoaded.MPTK_TickLast;
			}
		}

		public long MPTK_TickFirstNote
		{
			get
			{
				if (midiLoaded == null)
				{
					return 0L;
				}
				return midiLoaded.MPTK_TickFirstNote;
			}
		}

		public long MPTK_TickLastNote
		{
			get
			{
				if (midiLoaded == null)
				{
					return 0L;
				}
				return midiLoaded.MPTK_TickLastNote;
			}
		}

		public double MPTK_PositionFirstNote
		{
			get
			{
				if (midiLoaded == null)
				{
					return 0.0;
				}
				return midiLoaded.MPTK_PositionFirstNote;
			}
		}

		public double MPTK_PositionLastNote
		{
			get
			{
				if (midiLoaded == null)
				{
					return 0.0;
				}
				return midiLoaded.MPTK_PositionLastNote;
			}
		}

		public int MPTK_TrackCount
		{
			get
			{
				if (midiLoaded == null)
				{
					return 0;
				}
				return midiLoaded.MPTK_TrackCount;
			}
		}

		public long MPTK_TickCurrent
		{
			get
			{
				if (midiLoaded == null)
				{
					return 0L;
				}
				return midiLoaded.MPTK_TickCurrent;
			}
			set
			{
				try
				{
					if (midiLoaded != null)
					{
						long num = value;
						if (num < 0)
						{
							num = 0L;
						}
						if (num > MPTK_TickLast)
						{
							num = MPTK_TickLast;
						}
						midiLoaded.fluid_player_seek((int)num);
					}
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
			}
		}

		public MPTKEvent MPTK_LastEventPlayed => midiLoaded?.MPTK_LastEventPlayed;

		public double MPTK_PulseLenght
		{
			get
			{
				try
				{
					if (midiLoaded != null)
					{
						return midiLoaded.MPTK_PulseLenght;
					}
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
				return 0.0;
			}
		}

		public TimeSpan MPTK_PlayTime
		{
			get
			{
				try
				{
					return TimeSpan.FromMilliseconds(timeMidiFromStartPlay);
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
				return TimeSpan.Zero;
			}
		}

		public bool MPTK_LogEvents
		{
			get
			{
				return logEvents;
			}
			set
			{
				logEvents = value;
			}
		}

		public bool MPTK_KeepNoteOff
		{
			get
			{
				return keepNoteOff;
			}
			set
			{
				keepNoteOff = value;
			}
		}

		public bool MPTK_KeepEndTrack
		{
			get
			{
				return keepEndTrack;
			}
			set
			{
				keepEndTrack = value;
			}
		}

		public int MPTK_Quantization
		{
			get
			{
				return quantization;
			}
			set
			{
				try
				{
					if (value >= 0 && value <= 6)
					{
						quantization = value;
						midiLoaded.ChangeQuantization(quantization);
					}
					else
					{
						Debug.LogWarning("MidiFilePlayer - Set Quantization value not valid : " + value);
					}
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
			}
		}

		public List<TrackMidiEvent> MPTK_MidiEvents
		{
			get
			{
				if (midiLoaded == null)
				{
					return null;
				}
				return midiLoaded.MPTK_MidiEvents;
			}
		}

		public int MPTK_DeltaTicksPerQuarterNote
		{
			get
			{
				int result = 0;
				try
				{
					result = midiLoaded.MPTK_DeltaTicksPerQuarterNote;
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
				return result;
			}
		}

		private new void Awake()
		{
			AwakeMidiFilePlayer();
		}

		protected void AwakeMidiFilePlayer()
		{
			midiIsPlaying = false;
			base.Awake();
		}

		private new void Start()
		{
			StartMidiFilePlayer();
		}

		protected void StartMidiFilePlayer()
		{
			if (OnEventStartPlayMidi == null)
			{
				OnEventStartPlayMidi = new EventStartMidiClass();
			}
			if (OnEventNotesMidi == null)
			{
				OnEventNotesMidi = new EventNotesMidiClass();
			}
			if (OnEventEndPlayMidi == null)
			{
				OnEventEndPlayMidi = new EventEndMidiClass();
			}
			base.Start();
			try
			{
				if (MPTK_PlayOnStart)
				{
					Routine.RunCoroutine(TheadPlayIfReady(), Segment.RealtimeUpdate);
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		private void OnDestroy()
		{
			if (midiLoaded != null)
			{
				midiLoaded.ReadyToPlay = false;
				midiIsPlaying = false;
				playPause = false;
				stopMidi = true;
			}
			MPTK_StopSynth();
		}

		private void OnApplicationQuit()
		{
			MPTK_Stop();
			MPTK_StopSynth();
		}

		private void OnApplicationPause(bool pause)
		{
			if (pause && MPTK_PauseOnFocusLoss)
			{
				if (watchMidi.IsRunning)
				{
					watchMidi.Stop();
				}
			}
			else if (!watchMidi.IsRunning)
			{
				watchMidi.Start();
			}
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			if (!MPTK_PauseOnFocusLoss)
			{
				return;
			}
			if (!hasFocus)
			{
				if (!MPTK_IsPaused)
				{
					pauseWhenFocusLost = true;
					MPTK_Pause();
				}
			}
			else if (pauseWhenFocusLost)
			{
				MPTK_UnPause();
			}
		}

		protected IEnumerator<float> TheadPlayIfReady()
		{
			while (!MidiPlayerGlobal.MPTK_SoundFontLoaded)
			{
				yield return Routine.WaitForSeconds(0.2f);
			}
			yield return Routine.WaitForSeconds(0.2f);
			MPTK_Play();
		}

		public virtual void MPTK_Play()
		{
			try
			{
				if (!MidiPlayerGlobal.MPTK_SoundFontLoaded)
				{
					return;
				}
				if (MPTK_IsPaused)
				{
					MPTK_UnPause();
				}
				else
				{
					if (MPTK_IsPlaying)
					{
						return;
					}
					MPTK_InitSynth();
					MPTK_StartSequencerMidi();
					if (MidiPlayerGlobal.ImSFCurrent != null && MidiPlayerGlobal.CurrentMidiSet != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count > 0)
					{
						if (VerboseSynth)
						{
							Debug.Log(MPTK_MidiName);
						}
						if (string.IsNullOrEmpty(MPTK_MidiName))
						{
							MPTK_MidiName = MidiPlayerGlobal.CurrentMidiSet.MidiFiles[0];
						}
						if (MidiPlayerGlobal.CurrentMidiSet.MidiFiles.FindIndex((string s) => s == MPTK_MidiName) < 0)
						{
							Debug.LogWarning("MidiFilePlayer - MidiFile " + MPTK_MidiName + " not found. Trying with the first in list.");
							MPTK_MidiName = MidiPlayerGlobal.CurrentMidiSet.MidiFiles[0];
						}
						if (MPTK_CorePlayer)
						{
							Routine.RunCoroutine(ThreadCorePlay().CancelWith(base.gameObject), Segment.RealtimeUpdate);
						}
						else
						{
							Routine.RunCoroutine(ThreadLegacyPlay().CancelWith(base.gameObject), Segment.RealtimeUpdate);
						}
					}
					else
					{
						Debug.LogWarning("No Midi defined. Add Midi file from the Unity menu 'MPTK' or Alt-m");
					}
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_Stop()
		{
			if (midiLoaded != null)
			{
				midiLoaded.ReadyToPlay = false;
				midiIsPlaying = false;
				playPause = false;
				stopMidi = true;
			}
			Routine.RunCoroutine(ThreadClearAllSound(destroyAudioSource: true, IdSession), Segment.RealtimeUpdate);
		}

		public void MPTK_RePlay()
		{
			try
			{
				playPause = false;
				if (midiIsPlaying)
				{
					ThreadClearAllSound(destroyAudioSource: true, IdSession);
					replayMidi = true;
				}
				else
				{
					MPTK_Play();
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_Pause(float timeToPauseMS = -1f)
		{
			try
			{
				if (MPTK_CorePlayer && timeToPauseMS > 0f)
				{
					pauseMidi.Reset();
					pauseMidi.Start();
				}
				timeToPauseMilliSeconde = timeToPauseMS;
				watchMidi.Stop();
				playPause = true;
				Routine.RunCoroutine(ThreadClearAllSound(), Segment.RealtimeUpdate);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_UnPause()
		{
			try
			{
				pauseWhenFocusLost = false;
				if (MPTK_CorePlayer)
				{
					if (timeMidiFromStartPlay <= 0.0)
					{
						watchMidi.Reset();
					}
					watchMidi.Start();
					playPause = false;
				}
				else
				{
					playPause = false;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_Next()
		{
			try
			{
				if (MidiPlayerGlobal.CurrentMidiSet.MidiFiles != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count > 0)
				{
					int num = 0;
					if (!string.IsNullOrEmpty(MPTK_MidiName))
					{
						num = MidiPlayerGlobal.CurrentMidiSet.MidiFiles.FindIndex((string s) => s == MPTK_MidiName);
					}
					if (num >= 0)
					{
						num++;
						if (num >= MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count)
						{
							num = 0;
						}
						MPTK_MidiName = MidiPlayerGlobal.CurrentMidiSet.MidiFiles[num];
						nextMidi = true;
						MPTK_RePlay();
					}
				}
				else
				{
					Debug.LogWarning("No Midi defined. Add Midi file from the Unity menu 'MPTK' or Alt-m");
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_Previous()
		{
			try
			{
				if (MidiPlayerGlobal.CurrentMidiSet.MidiFiles != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count > 0)
				{
					int num = 0;
					if (!string.IsNullOrEmpty(MPTK_MidiName))
					{
						num = MidiPlayerGlobal.CurrentMidiSet.MidiFiles.FindIndex((string s) => s == MPTK_MidiName);
					}
					if (num >= 0)
					{
						num--;
						if (num < 0)
						{
							num = MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count - 1;
						}
						MPTK_MidiName = MidiPlayerGlobal.CurrentMidiSet.MidiFiles[num];
						prevMidi = true;
						MPTK_RePlay();
					}
				}
				else
				{
					Debug.LogWarning("No Midi defined. Add Midi file from the Unity menu 'MPTK' or Alt-m");
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public MPTKEvent.EnumLength MPTK_NoteLength(MPTKEvent note)
		{
			if (midiLoaded != null)
			{
				return midiLoaded.NoteLength(note);
			}
			return MPTKEvent.EnumLength.Sixteenth;
		}

		public MidiLoad MPTK_Load()
		{
			MidiLoad midiLoad = new MidiLoad();
			if (string.IsNullOrEmpty(MPTK_MidiName))
			{
				Debug.LogWarning("MPTK_Load: midi name not defined");
				return null;
			}
			TextAsset textAsset = Resources.Load<TextAsset>(Path.Combine("MidiDB", MPTK_MidiName));
			if (textAsset == null || textAsset.bytes == null || textAsset.bytes.Length == 0)
			{
				Debug.LogWarning("MPTK_Load: error when loading midi " + MPTK_MidiName);
				return null;
			}
			midiLoad.KeepNoteOff = false;
			midiLoad.LogEvents = MPTK_LogEvents;
			midiLoad.MPTK_Load(textAsset.bytes);
			return midiLoad;
		}

		public List<MPTKEvent> MPTK_ReadMidiEvents(long fromTicks = 0L, long toTicks = long.MaxValue)
		{
			if (midiLoaded == null)
			{
				Debug.LogWarning("MidiFilePlayer - No MIDI loaded - MPTK_ReadMidiEvents canceled ");
				return null;
			}
			midiLoaded.LogEvents = MPTK_LogEvents;
			midiLoaded.KeepNoteOff = MPTK_KeepNoteOff;
			midiLoaded.MPTK_KeepEndTrack = MPTK_KeepEndTrack;
			midiLoaded.MPTK_EnableChangeTempo = true;
			return midiLoaded.MPTK_ReadMidiEvents(fromTicks, toTicks);
		}

		public IEnumerator<float> ThreadLegacyPlay(byte[] midiBytesToPlay = null, float fromPosition = 0f, float toPosition = 0f)
		{
			midiIsPlaying = true;
			stopMidi = false;
			replayMidi = false;
			bool first = true;
			string currentMidiName = "";
			try
			{
				midiLoaded = new MidiLoad();
				if (midiBytesToPlay == null || midiBytesToPlay.Length == 0)
				{
					currentMidiName = MPTK_MidiName;
					TextAsset textAsset = Resources.Load<TextAsset>(Path.Combine("MidiDB", currentMidiName));
					midiBytesToPlay = textAsset.bytes;
				}
				midiLoaded.KeepNoteOff = MPTK_KeepNoteOff;
				midiLoaded.MPTK_KeepEndTrack = MPTK_KeepEndTrack;
				midiLoaded.MPTK_EnableChangeTempo = MPTK_EnableChangeTempo;
				midiLoaded.MPTK_Load(midiBytesToPlay);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			if (midiLoaded != null)
			{
				yield return Routine.WaitUntilDone(Routine.RunCoroutine(ThreadClearAllSound(destroyAudioSource: true), Segment.RealtimeUpdate), warnOnIssue: false);
				try
				{
					midiLoaded.ChangeSpeed(MPTK_Speed);
					midiLoaded.ChangeQuantization(MPTK_Quantization);
				}
				catch (Exception ex2)
				{
					MidiPlayerGlobal.ErrorDetail(ex2);
				}
				lastMidiTimePlayAS = Time.realtimeSinceStartup;
				timeMidiFromStartPlay = fromPosition;
				SetSpatialization();
				MPTK_ResetStat();
				timeAtStartMidi = (double)DateTime.UtcNow.Ticks / 10000.0;
				ResetMidi();
				try
				{
					OnEventStartPlayMidi.Invoke(currentMidiName);
				}
				catch (Exception exception)
				{
					Debug.LogError("OnEventStartPlayMidi: exception detected. Check the callback code");
					Debug.LogException(exception);
				}
				while (true)
				{
					midiLoaded.LogEvents = MPTK_LogEvents;
					midiLoaded.KeepNoteOff = MPTK_KeepNoteOff;
					midiLoaded.MPTK_KeepEndTrack = MPTK_KeepEndTrack;
					midiLoaded.MPTK_EnableChangeTempo = MPTK_EnableChangeTempo;
					if (base.MPTK_Spatialize)
					{
						distanceToListener = MidiPlayerGlobal.MPTK_DistanceToListener(base.transform);
						if (distanceToListener > base.MPTK_MaxDistance)
						{
							playPause = true;
							timeToPauseMilliSeconde = -1f;
						}
						else
						{
							playPause = false;
						}
					}
					if (playPause)
					{
						double deltaTime = ((double)Time.realtimeSinceStartup - lastMidiTimePlayAS) * 1000.0;
						lastMidiTimePlayAS = Time.realtimeSinceStartup;
						yield return Routine.WaitForSeconds(0.2f);
						if (midiLoaded.EndMidiEvent || replayMidi || stopMidi)
						{
							break;
						}
						if (timeToPauseMilliSeconde > -1f)
						{
							timeToPauseMilliSeconde -= (float)deltaTime;
							if (timeToPauseMilliSeconde <= 0f)
							{
								playPause = false;
							}
						}
						continue;
					}
					if (!first)
					{
						double deltaTime = ((double)Time.realtimeSinceStartup - lastMidiTimePlayAS) * 1000.0;
						if (deltaTime < (double)delayMilliSeconde)
						{
							yield return -1f;
							continue;
						}
						timeMidiFromStartPlay += deltaTime;
					}
					else
					{
						timeMidiFromStartPlay = fromPosition;
						first = false;
					}
					lastMidiTimePlayAS = Time.realtimeSinceStartup;
					List<MPTKEvent> list = midiLoaded.fluid_player_callback((int)timeMidiFromStartPlay, IdSession);
					if (midiLoaded.EndMidiEvent || replayMidi || stopMidi || (toPosition > 0f && toPosition > fromPosition && MPTK_Position > (double)toPosition))
					{
						break;
					}
					if (list != null && list.Count > 0)
					{
						try
						{
							if (OnEventNotesMidi != null)
							{
								OnEventNotesMidi.Invoke(list);
							}
						}
						catch (Exception exception2)
						{
							Debug.LogError("OnEventNotesMidi: exception detected. Check the callback code");
							Debug.LogException(exception2);
						}
						_ = Time.realtimeSinceStartup;
						if (MPTK_DirectSendToPlayer)
						{
							foreach (MPTKEvent item in list)
							{
								MPTK_PlayDirectEvent(item, playNoteOff: false);
							}
						}
					}
					if (Application.isEditor)
					{
						TimeSpan timeSpan = TimeSpan.FromMilliseconds(MPTK_Position);
						playTimeEditorModeOnly = $"{timeSpan.Hours:00}:{timeSpan.Minutes:00}:{timeSpan.Seconds:00}:{timeSpan.Milliseconds:000}";
						durationEditorModeOnly = $"{MPTK_Duration.Hours:00}:{MPTK_Duration.Minutes:00}:{MPTK_Duration.Seconds:00}:{MPTK_Duration.Milliseconds:000}";
					}
					if (delayMilliSeconde > 0f)
					{
						yield return Routine.WaitForSeconds(delayMilliSeconde / 1000f);
					}
					else
					{
						yield return -1f;
					}
				}
			}
			else
			{
				Debug.LogWarning("MidiFilePlayer/ThreadPlay - MIDI Load error");
			}
			midiIsPlaying = false;
			try
			{
				EventEndMidiEnum arg = EventEndMidiEnum.MidiEnd;
				if (nextMidi)
				{
					arg = EventEndMidiEnum.Next;
					nextMidi = false;
				}
				else if (prevMidi)
				{
					arg = EventEndMidiEnum.Previous;
					prevMidi = false;
				}
				else if (stopMidi)
				{
					arg = EventEndMidiEnum.ApiStop;
				}
				else if (replayMidi)
				{
					arg = EventEndMidiEnum.Replay;
				}
				try
				{
					OnEventEndPlayMidi.Invoke(currentMidiName, arg);
				}
				catch (Exception exception3)
				{
					Debug.LogError("OnEventEndPlayMidi: exception detected. Check the callback code");
					Debug.LogException(exception3);
				}
				if ((MPTK_Loop || replayMidi) && !stopMidi)
				{
					MPTK_Play();
				}
			}
			catch (Exception ex3)
			{
				MidiPlayerGlobal.ErrorDetail(ex3);
			}
		}

		public IEnumerator<float> ThreadCorePlay(byte[] midiBytesToPlay = null, float fromPosition = 0f, float toPosition = 0f)
		{
			StartPlaying();
			string mPTK_MidiName = MPTK_MidiName;
			try
			{
				midiLoaded = new MidiLoad();
				if (midiBytesToPlay == null || midiBytesToPlay.Length == 0)
				{
					TextAsset textAsset = Resources.Load<TextAsset>(Path.Combine("MidiDB", mPTK_MidiName));
					midiBytesToPlay = textAsset.bytes;
				}
				midiLoaded.KeepNoteOff = MPTK_KeepNoteOff;
				midiLoaded.MPTK_KeepEndTrack = MPTK_KeepEndTrack;
				midiLoaded.MPTK_EnableChangeTempo = MPTK_EnableChangeTempo;
				midiLoaded.LogEvents = MPTK_LogEvents;
				if (!midiLoaded.MPTK_Load(midiBytesToPlay))
				{
					midiLoaded = null;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			Routine.RunCoroutine(ThreadInternalMidiPlaying(mPTK_MidiName, fromPosition, toPosition).CancelWith(base.gameObject), Segment.RealtimeUpdate);
			yield return 0f;
		}

		protected void StartPlaying()
		{
			midiIsPlaying = true;
			stopMidi = false;
			replayMidi = false;
			needDelayToStop = false;
		}

		protected IEnumerator<float> ThreadInternalMidiPlaying(string currentMidiName, float fromPosition = 0f, float toPosition = 0f)
		{
			if (midiLoaded != null)
			{
				Routine.RunCoroutine(ThreadClearAllSound(destroyAudioSource: true, IdSession), Segment.RealtimeUpdate);
				try
				{
					midiLoaded.ChangeSpeed(MPTK_Speed);
					midiLoaded.ChangeQuantization(MPTK_Quantization);
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
				SetSpatialization();
				MPTK_ResetStat();
				timeAtStartMidi = (double)DateTime.UtcNow.Ticks / 10000.0;
				ResetMidi();
				ResetMPTKChannels();
				do
				{
					if (fromPosition > 0f)
					{
						MPTK_Position = fromPosition;
					}
					else if (MPTK_StartPlayAtFirstNote && midiLoaded.MPTK_TickFirstNote > 0)
					{
						MPTK_TickCurrent = midiLoaded.MPTK_TickFirstNote;
					}
					try
					{
						if (MidiSynth.SpatialSynths != null)
						{
							foreach (MidiFilePlayer spatialSynth in MidiSynth.SpatialSynths)
							{
								if (spatialSynth.OnEventStartPlayMidi != null)
								{
									spatialSynth.OnEventStartPlayMidi.Invoke(currentMidiName);
								}
							}
						}
						if (OnEventStartPlayMidi != null)
						{
							OnEventStartPlayMidi.Invoke(currentMidiName);
						}
					}
					catch (Exception exception)
					{
						Debug.LogError("OnEventStartPlayMidi: exception detected. Check the callback code");
						Debug.LogException(exception);
					}
					volumeStartStop = 1f;
					IdSession++;
					midiLoaded.ReadyToPlay = true;
					while (true)
					{
						midiLoaded.KeepNoteOff = MPTK_KeepNoteOff;
						midiLoaded.MPTK_KeepEndTrack = MPTK_KeepEndTrack;
						midiLoaded.MPTK_EnableChangeTempo = MPTK_EnableChangeTempo;
						midiLoaded.LogEvents = MPTK_LogEvents;
						if (base.MPTK_Spatialize)
						{
							distanceToListener = MidiPlayerGlobal.MPTK_DistanceToListener(base.transform);
							if (distanceToListener > base.MPTK_MaxDistance)
							{
								MPTK_Pause();
							}
							else if (playPause)
							{
								MPTK_UnPause();
							}
						}
						if (needDelayToStart && delayRampUpSecond > 0f)
						{
							float num = (timeRampUpSecond - Time.realtimeSinceStartup) / delayRampUpSecond;
							if (num > 0f)
							{
								volumeStartStop = 1f - num;
							}
							else
							{
								needDelayToStart = false;
							}
						}
						if (needDelayToStop)
						{
							float num2 = (timeRampDnSecond - Time.realtimeSinceStartup) / delayRampDnSecond;
							if (num2 > 0f)
							{
								volumeStartStop = num2;
							}
							else
							{
								MPTK_Stop();
							}
						}
						if (playPause)
						{
							midiLoaded.ReadyToPlay = false;
							sequencerPause = true;
						}
						else
						{
							midiLoaded.ReadyToPlay = true;
							sequencerPause = false;
						}
						if (midiLoaded.EndMidiEvent || replayMidi || stopMidi || (toPosition > 0f && toPosition > fromPosition && MPTK_Position > (double)toPosition))
						{
							break;
						}
						try
						{
							while (QueueMidiEvents != null && QueueMidiEvents.Count > 0)
							{
								List<MPTKEvent> list = QueueMidiEvents.Dequeue();
								if (list == null || list.Count <= 0)
								{
									continue;
								}
								if (this is MidiSpatializer)
								{
									SpatialSendEvents(list);
								}
								else if (OnEventNotesMidi != null)
								{
									try
									{
										OnEventNotesMidi.Invoke(list);
									}
									catch (Exception exception2)
									{
										Debug.LogError("OnEventNotesMidi: exception detected. Check the callback code");
										Debug.LogException(exception2);
									}
								}
							}
						}
						catch (Exception ex2)
						{
							MidiPlayerGlobal.ErrorDetail(ex2);
						}
						if (Application.isEditor)
						{
							TimeSpan timeSpan = TimeSpan.FromMilliseconds(MPTK_Position);
							playTimeEditorModeOnly = $"{timeSpan.Hours:00}:{timeSpan.Minutes:00}:{timeSpan.Seconds:00}:{timeSpan.Milliseconds:000}";
							durationEditorModeOnly = $"{MPTK_Duration.Hours:00}:{MPTK_Duration.Minutes:00}:{MPTK_Duration.Seconds:00}:{MPTK_Duration.Milliseconds:000}";
						}
						yield return Routine.WaitForSeconds(delayMilliSeconde / 1000f);
					}
					midiLoaded.ReadyToPlay = false;
					yield return Routine.WaitForSeconds(delayMilliSeconde / 1000f);
					if (MPTK_Loop)
					{
						midiLoaded.EndMidiEvent = false;
						midiLoaded.ClearMetaText();
						ResetMidi();
						try
						{
							OnEventEndPlayMidi.Invoke(currentMidiName, EventEndMidiEnum.Loop);
						}
						catch (Exception exception3)
						{
							Debug.LogError("OnEventEndPlayMidi: exception detected. Check the callback code");
							Debug.LogException(exception3);
						}
					}
				}
				while (MPTK_Loop && !stopMidi && !replayMidi);
			}
			else
			{
				Debug.LogWarning("MidiFilePlayer/ThreadPlay - MIDI Load error");
			}
			midiIsPlaying = false;
			try
			{
				EventEndMidiEnum arg = EventEndMidiEnum.MidiEnd;
				if (midiLoaded == null)
				{
					arg = EventEndMidiEnum.MidiErr;
					MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.MidiFileInvalid;
				}
				else if (nextMidi)
				{
					arg = EventEndMidiEnum.Next;
					nextMidi = false;
				}
				else if (prevMidi)
				{
					arg = EventEndMidiEnum.Previous;
					prevMidi = false;
				}
				else if (stopMidi)
				{
					arg = EventEndMidiEnum.ApiStop;
				}
				else if (replayMidi)
				{
					arg = EventEndMidiEnum.Replay;
				}
				if (MidiSynth.SpatialSynths != null)
				{
					foreach (MidiFilePlayer spatialSynth2 in MidiSynth.SpatialSynths)
					{
						try
						{
							spatialSynth2.OnEventEndPlayMidi.Invoke(currentMidiName, arg);
						}
						catch (Exception exception4)
						{
							Debug.LogError("OnEventEndPlayMidi: exception detected. Check the callback code");
							Debug.LogException(exception4);
						}
					}
				}
				try
				{
					OnEventEndPlayMidi.Invoke(currentMidiName, arg);
				}
				catch (Exception exception5)
				{
					Debug.LogError("OnEventEndPlayMidi: exception detected. Check the callback code");
					Debug.LogException(exception5);
				}
				if (replayMidi && !stopMidi)
				{
					MPTK_Play();
				}
			}
			catch (Exception ex3)
			{
				MidiPlayerGlobal.ErrorDetail(ex3);
			}
		}

		public bool MPTK_SearchMidiToPlay(string name)
		{
			int num = -1;
			try
			{
				if (!string.IsNullOrEmpty(name))
				{
					if (MidiPlayerGlobal.CurrentMidiSet != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles != null)
					{
						num = MidiPlayerGlobal.CurrentMidiSet.MidiFiles.FindIndex((string s) => s.Contains(name));
						if (num >= 0)
						{
							MPTK_MidiIndex = num;
							return true;
						}
						Debug.LogWarningFormat("No Midi file found with '{0}' in name", name);
					}
					else
					{
						Debug.LogWarning("No Midi defined. Add Midi file from the Unity menu 'MPTK' or Alt-m");
					}
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return false;
		}

		public void MPTK_PlayNextOrPrevious(int offset)
		{
			try
			{
				if (MidiPlayerGlobal.CurrentMidiSet.MidiFiles != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count > 0)
				{
					int num = MPTK_MidiIndex + offset;
					if (num < 0)
					{
						num = MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count - 1;
					}
					else if (num >= MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count)
					{
						num = 0;
					}
					MPTK_MidiIndex = num;
					if (offset < 0)
					{
						prevMidi = true;
					}
					else
					{
						nextMidi = true;
					}
					MPTK_RePlay();
				}
				else
				{
					Debug.LogWarning("No Midi defined. Add Midi file from the Unity menu 'MPTK' or Alt-m");
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_SwitchMidiWithDelay(int index, string name, float volume, float delayToStopMillisecond, float delayToStartMillisecond)
		{
			if (volume >= 0f)
			{
				base.MPTK_Volume = volume;
			}
			if (delayToStopMillisecond < 0f)
			{
				delayToStopMillisecond = 0f;
			}
			if (delayToStartMillisecond < 0f)
			{
				delayToStartMillisecond = 0f;
			}
			MPTK_Stop(delayToStopMillisecond);
			if (!string.IsNullOrWhiteSpace(name))
			{
				MPTK_SearchMidiToPlay(name);
			}
			else
			{
				MPTK_MidiIndex = index;
			}
			Routine.RunCoroutine(TheadPlayWithDelay(delayToStopMillisecond, delayToStartMillisecond), Segment.RealtimeUpdate);
		}

		public virtual void MPTK_Play(float delayRampUp, float startDelay = 0f)
		{
			Routine.CallDelayed(startDelay / 1000f, () =>
			{
				needDelayToStop = false;
				delayRampUpSecond = delayRampUp / 1000f;
				timeRampUpSecond = Time.realtimeSinceStartup + delayRampUpSecond;
				needDelayToStart = true;
				MPTK_Play();
			});
		}

		public void MPTK_Play(MidiFileWriter2 mfw2, float delayRampUp = 0f)
		{
			try
			{
				MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.NotYetDefined;
				if (delayRampUp > 0f)
				{
					delayRampUpSecond = delayRampUp / 1000f;
					timeRampUpSecond = Time.realtimeSinceStartup + delayRampUpSecond;
					needDelayToStart = true;
				}
				else
				{
					needDelayToStart = false;
				}
				if (MidiPlayerGlobal.MPTK_SoundFontLoaded)
				{
					playPause = false;
					if (!MPTK_IsPlaying)
					{
						if (mfw2 == null)
						{
							MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.MidiNameNotDefined;
						}
					}
					else
					{
						MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.AlreadyPlaying;
					}
				}
				else
				{
					MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.SoundFontNotLoaded;
				}
				if (MPTK_StatusLastMidiLoaded == LoadingStatusMidiEnum.NotYetDefined)
				{
					MPTK_InitSynth();
					MPTK_StartSequencerMidi();
					midiNameToPlay = (string.IsNullOrEmpty(mfw2.MPTK_MidiName) ? "" : mfw2.MPTK_MidiName);
					Routine.RunCoroutine(ThreadMFWPlay(mfw2).CancelWith(base.gameObject), Segment.RealtimeUpdate);
					return;
				}
				try
				{
					OnEventEndPlayMidi.Invoke(mfw2.MPTK_MidiName, EventEndMidiEnum.MidiErr);
				}
				catch (Exception exception)
				{
					Debug.LogError("OnEventEndPlayMidi: exception detected. Check the callback code");
					Debug.LogException(exception);
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public virtual void MPTK_Stop(float delayRampDown, float stopDelay = 0f)
		{
			Routine.CallDelayed(stopDelay / 1000f, () =>
			{
				if (midiLoaded != null && midiIsPlaying)
				{
					needDelayToStart = false;
					delayRampDnSecond = delayRampDown / 1000f;
					timeRampDnSecond = Time.realtimeSinceStartup + delayRampDnSecond;
					needDelayToStop = true;
				}
			});
		}

		public void StopAndPlayMidi(int index, string name)
		{
			MPTK_Stop();
			if (!string.IsNullOrWhiteSpace(name))
			{
				MPTK_SearchMidiToPlay(name);
			}
			else
			{
				MPTK_MidiIndex = index;
			}
			MPTK_Play();
		}

		protected IEnumerator<float> TheadPlayWithDelay(float delayToStopMillisecond, float delayToStartMillisecond)
		{
			yield return Routine.WaitForSeconds((delayToStopMillisecond + 100f) / 1000f);
			MPTK_Play(delayToStartMillisecond);
		}

		public void PlayAndPauseMidi(int index, string name, int pauseMillisecond = -1)
		{
			MPTK_Stop();
			if (!string.IsNullOrWhiteSpace(name))
			{
				MPTK_SearchMidiToPlay(name);
			}
			else
			{
				MPTK_MidiIndex = index;
			}
			MPTK_Play();
			MPTK_Pause(pauseMillisecond);
		}

		protected IEnumerator<float> ThreadMFWPlay(MidiFileWriter2 mfw2, float fromPosition = 0f, float toPosition = 0f)
		{
			StartPlaying();
			string currentMidiName = midiNameToPlay;
			try
			{
				midiLoaded = new MidiLoad();
				midiLoaded.KeepNoteOff = MPTK_KeepNoteOff;
				midiLoaded.MPTK_KeepEndTrack = MPTK_KeepEndTrack;
				midiLoaded.MPTK_EnableChangeTempo = MPTK_EnableChangeTempo;
				midiLoaded.LogEvents = MPTK_LogEvents;
				if (!midiLoaded.MPTK_Load(mfw2))
				{
					midiLoaded = null;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			Routine.RunCoroutine(ThreadInternalMidiPlaying(currentMidiName, fromPosition, toPosition).CancelWith(base.gameObject), Segment.RealtimeUpdate);
			yield return 0f;
		}
	}
}
