using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;

namespace MidiPlayerTK
{
	[HelpURL("https://paxstellar.fr/midi-list-player-v2/")]
	public class MidiListPlayer : MonoBehaviour
	{
		[Serializable]
		public class MPTK_MidiPlayItem
		{
			public string MidiName;

			public bool UIAction;

			public bool Selected;

			public int Index;

			public float StartFrom;

			public float EndFrom;

			public long LastTick;

			public float RealDurationMs;

			public double TickLengthMs;

			public override string ToString()
			{
				return $"{MidiName} Index:{Index} {Selected} StartFrom:{StartFrom} EndFrom:{EndFrom} LastTick:{LastTick} RealDurationMs:{RealDurationMs:F3} TickLengthMs:{TickLengthMs:F3} ";
			}
		}

		public enum enStatusPlayer
		{
			Starting = 0,
			Playing = 1,
			Ending = 2,
			Stopped = 3
		}

		[Serializable]
		public class MidiListPlayerStatus
		{
			public MidiFilePlayer MPTK_MidiFilePlayer;

			public enStatusPlayer StatusPlayer;

			public float EndAt;

			public float Volume;

			public float PctVolume;

			public MidiListPlayerStatus()
			{
				StatusPlayer = enStatusPlayer.Stopped;
			}

			public void UpdateVolume()
			{
				if (MPTK_MidiFilePlayer != null)
				{
					MPTK_MidiFilePlayer.MPTK_Volume = Volume * PctVolume;
				}
			}
		}

		[HideInInspector]
		public bool showDefault;

		[SerializeField]
		[HideInInspector]
		private float volume = 0.5f;

		[HideInInspector]
		public int indexlabFormatMidiTime;

		public List<MPTK_MidiPlayItem> MPTK_PlayList;

		[HideInInspector]
		public EventStartMidiClass OnEventStartPlayMidi;

		[HideInInspector]
		public EventEndMidiClass OnEventEndPlayMidi;

		public MidiListPlayerStatus MPTK_MidiFilePlayer_1;

		public MidiListPlayerStatus MPTK_MidiFilePlayer_2;

		public float MPTK_OverlayTimeMS;

		[SerializeField]
		[HideInInspector]
		private bool playOnStart;

		[SerializeField]
		[HideInInspector]
		private bool loop;

		[SerializeField]
		[HideInInspector]
		private int playIndex;

		public float MPTK_Volume
		{
			get
			{
				return volume;
			}
			set
			{
				if (volume >= 0f && volume <= 1f)
				{
					SetVolume(value);
				}
				else
				{
					Debug.LogWarning("MidiListPlayer - Set Volume value not valid : " + value);
				}
			}
		}

		public int MPTK_PlayIndex
		{
			get
			{
				return playIndex;
			}
			set
			{
				if (MPTK_MidiFilePlayer_1 == null || MPTK_MidiFilePlayer_2 == null)
				{
					return;
				}
				if (MPTK_PlayList == null || MPTK_PlayList.Count == 0)
				{
					Debug.LogWarning("No Play List defined");
					return;
				}
				if (value < 0 || value >= MPTK_PlayList.Count)
				{
					Debug.LogWarning("Index to play " + value + " not correct");
					return;
				}
				playIndex = value;
				MidiListPlayerStatus mps1 = GetFirstAvailable;
				if (mps1 == null || !(mps1.MPTK_MidiFilePlayer != null))
				{
					return;
				}
				mps1.PctVolume = 0f;
				mps1.UpdateVolume();
				mps1.MPTK_MidiFilePlayer.MPTK_MidiName = MPTK_PlayList[playIndex].MidiName;
				if (MidiPlayerGlobal.MPTK_SoundFontLoaded)
				{
					mps1.MPTK_MidiFilePlayer.MPTK_UnPause();
					mps1.MPTK_MidiFilePlayer.MPTK_Position = 0.0;
					if (!mps1.MPTK_MidiFilePlayer.MPTK_IsPlaying)
					{
						if (MidiPlayerGlobal.ImSFCurrent != null && MidiPlayerGlobal.CurrentMidiSet != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count > 0)
						{
							mps1.MPTK_MidiFilePlayer.MPTK_InitSynth();
							mps1.MPTK_MidiFilePlayer.MPTK_StartSequencerMidi();
							if (string.IsNullOrEmpty(mps1.MPTK_MidiFilePlayer.MPTK_MidiName))
							{
								mps1.MPTK_MidiFilePlayer.MPTK_MidiName = MidiPlayerGlobal.CurrentMidiSet.MidiFiles[0];
							}
							if (MidiPlayerGlobal.CurrentMidiSet.MidiFiles.FindIndex((string s) => s == mps1.MPTK_MidiFilePlayer.MPTK_MidiName) < 0)
							{
								Debug.LogWarning("MidiFilePlayer - MidiFile " + mps1.MPTK_MidiFilePlayer.MPTK_MidiName + " not found. Try with the first in list.");
								mps1.MPTK_MidiFilePlayer.MPTK_MidiName = MidiPlayerGlobal.CurrentMidiSet.MidiFiles[0];
							}
							float num = MPTK_PlayList[MPTK_PlayIndex].EndFrom;
							if (num <= 0f)
							{
								num = MPTK_PlayList[MPTK_PlayIndex].RealDurationMs;
							}
							if (num < MPTK_PlayList[MPTK_PlayIndex].StartFrom + 2f * MPTK_OverlayTimeMS)
							{
								num = MPTK_PlayList[MPTK_PlayIndex].StartFrom + 2f * MPTK_OverlayTimeMS;
							}
							mps1.EndAt = num;
							if (mps1.MPTK_MidiFilePlayer.MPTK_CorePlayer)
							{
								Routine.RunCoroutine(mps1.MPTK_MidiFilePlayer.ThreadCorePlay(null, MPTK_PlayList[playIndex].StartFrom, num).CancelWith(base.gameObject), Segment.RealtimeUpdate);
							}
							else
							{
								Routine.RunCoroutine(mps1.MPTK_MidiFilePlayer.ThreadLegacyPlay(null, MPTK_PlayList[playIndex].StartFrom, num).CancelWith(base.gameObject), Segment.RealtimeUpdate);
							}
						}
						else
						{
							Debug.LogWarning("No Midi defined. Add Midi file from the Unity menu 'MPTK' or Alt-m");
						}
					}
				}
				mps1.StatusPlayer = enStatusPlayer.Starting;
				MidiListPlayerStatus midiListPlayerStatus = ((mps1 == MPTK_MidiFilePlayer_1) ? MPTK_MidiFilePlayer_2 : MPTK_MidiFilePlayer_1);
				if (midiListPlayerStatus.StatusPlayer != enStatusPlayer.Stopped)
				{
					midiListPlayerStatus.EndAt = (float)midiListPlayerStatus.MPTK_MidiFilePlayer.MPTK_Position + MPTK_OverlayTimeMS;
					midiListPlayerStatus.StatusPlayer = enStatusPlayer.Ending;
				}
			}
		}

		private MidiListPlayerStatus GetFirstAvailable
		{
			get
			{
				if (MPTK_MidiFilePlayer_1.StatusPlayer == enStatusPlayer.Stopped)
				{
					return MPTK_MidiFilePlayer_1;
				}
				if (MPTK_MidiFilePlayer_2.StatusPlayer == enStatusPlayer.Stopped)
				{
					return MPTK_MidiFilePlayer_2;
				}
				if (MPTK_MidiFilePlayer_1.StatusPlayer == enStatusPlayer.Ending)
				{
					return MPTK_MidiFilePlayer_1;
				}
				if (MPTK_MidiFilePlayer_2.StatusPlayer == enStatusPlayer.Ending)
				{
					return MPTK_MidiFilePlayer_2;
				}
				return null;
			}
		}

		public MidiListPlayerStatus MPTK_GetPlaying
		{
			get
			{
				if (MPTK_MidiFilePlayer_1 != null && MPTK_MidiFilePlayer_1.StatusPlayer == enStatusPlayer.Playing)
				{
					return MPTK_MidiFilePlayer_1;
				}
				if (MPTK_MidiFilePlayer_2 != null && MPTK_MidiFilePlayer_2.StatusPlayer == enStatusPlayer.Playing)
				{
					return MPTK_MidiFilePlayer_2;
				}
				return null;
			}
		}

		public MidiListPlayerStatus MPTK_GetStarting
		{
			get
			{
				if (MPTK_MidiFilePlayer_1.StatusPlayer == enStatusPlayer.Starting)
				{
					return MPTK_MidiFilePlayer_1;
				}
				if (MPTK_MidiFilePlayer_2.StatusPlayer == enStatusPlayer.Starting)
				{
					return MPTK_MidiFilePlayer_2;
				}
				return null;
			}
		}

		public MidiListPlayerStatus MPTK_GetEnding
		{
			get
			{
				if (MPTK_MidiFilePlayer_1.StatusPlayer == enStatusPlayer.Ending)
				{
					return MPTK_MidiFilePlayer_1;
				}
				if (MPTK_MidiFilePlayer_2.StatusPlayer == enStatusPlayer.Ending)
				{
					return MPTK_MidiFilePlayer_2;
				}
				return null;
			}
		}

		public MidiListPlayerStatus MPTK_GetPausing
		{
			get
			{
				if (MPTK_MidiFilePlayer_1.MPTK_MidiFilePlayer.MPTK_IsPaused)
				{
					return MPTK_MidiFilePlayer_1;
				}
				if (MPTK_MidiFilePlayer_2.MPTK_MidiFilePlayer.MPTK_IsPaused)
				{
					return MPTK_MidiFilePlayer_2;
				}
				return null;
			}
		}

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

		public double MPTK_Position
		{
			get
			{
				if (MPTK_GetPlaying != null)
				{
					return MPTK_GetPlaying.MPTK_MidiFilePlayer.MPTK_Position;
				}
				return 0.0;
			}
			set
			{
				if (MPTK_GetPlaying != null)
				{
					MPTK_GetPlaying.MPTK_MidiFilePlayer.MPTK_Position = value;
				}
			}
		}

		public long MPTK_TickLast
		{
			get
			{
				if (MPTK_GetPlaying != null)
				{
					return MPTK_GetPlaying.MPTK_MidiFilePlayer.MPTK_TickLast;
				}
				return 0L;
			}
		}

		public long MPTK_TickCurrent
		{
			get
			{
				if (MPTK_GetPlaying != null)
				{
					return MPTK_GetPlaying.MPTK_MidiFilePlayer.MPTK_TickCurrent;
				}
				return 0L;
			}
			set
			{
				if (MPTK_GetPlaying != null)
				{
					MPTK_GetPlaying.MPTK_MidiFilePlayer.MPTK_TickCurrent = value;
				}
			}
		}

		public TimeSpan MPTK_Duration
		{
			get
			{
				if (MPTK_GetPlaying != null)
				{
					return MPTK_GetPlaying.MPTK_MidiFilePlayer.MPTK_Duration;
				}
				return TimeSpan.Zero;
			}
		}

		public bool MPTK_IsPaused
		{
			get
			{
				if (MPTK_GetPlaying != null)
				{
					return MPTK_GetPlaying.MPTK_MidiFilePlayer.MPTK_IsPaused;
				}
				return false;
			}
		}

		public bool MPTK_IsPlaying
		{
			get
			{
				if (MPTK_GetPlaying == null && MPTK_GetStarting == null)
				{
					return MPTK_GetEnding != null;
				}
				return true;
			}
		}

		private void SetVolume(float value)
		{
			volume = value;
			MPTK_MidiFilePlayer_1.Volume = volume;
			MPTK_MidiFilePlayer_1.UpdateVolume();
			MPTK_MidiFilePlayer_2.Volume = volume;
			MPTK_MidiFilePlayer_2.UpdateVolume();
		}

		private void Awake()
		{
			MidiFilePlayer[] componentsInChildren = GetComponentsInChildren<MidiFilePlayer>();
			if (componentsInChildren == null || componentsInChildren.Length != 2)
			{
				Debug.LogWarning("Two MidiFilePlayer components are needed for MidiListPlayer.");
				return;
			}
			MPTK_MidiFilePlayer_1 = new MidiListPlayerStatus
			{
				MPTK_MidiFilePlayer = componentsInChildren[0]
			};
			MPTK_MidiFilePlayer_2 = new MidiListPlayerStatus
			{
				MPTK_MidiFilePlayer = componentsInChildren[1]
			};
			MPTK_MidiFilePlayer_1.MPTK_MidiFilePlayer.OnEventStartPlayMidi.AddListener(EventStartPlayMidi);
			MPTK_MidiFilePlayer_2.MPTK_MidiFilePlayer.OnEventStartPlayMidi.AddListener(EventStartPlayMidi);
			MPTK_MidiFilePlayer_1.MPTK_MidiFilePlayer.OnEventEndPlayMidi.AddListener(EventEndPlayMidi);
			MPTK_MidiFilePlayer_2.MPTK_MidiFilePlayer.OnEventEndPlayMidi.AddListener(EventEndPlayMidi);
		}

		public void EventStartPlayMidi(string midiname)
		{
			try
			{
				OnEventStartPlayMidi.Invoke(midiname);
			}
			catch (Exception exception)
			{
				Debug.LogError("OnEventStartPlayMidi: exception detected. Check the callback code");
				Debug.LogException(exception);
			}
		}

		public void EventEndPlayMidi(string midiname, EventEndMidiEnum reason)
		{
			try
			{
				OnEventEndPlayMidi.Invoke(midiname, reason);
			}
			catch (Exception exception)
			{
				Debug.LogError("EventEndPlayMidi: exception detected. Check the callback code");
				Debug.LogException(exception);
			}
		}

		private void Start()
		{
			try
			{
				if (OnEventStartPlayMidi == null)
				{
					OnEventStartPlayMidi = new EventStartMidiClass();
				}
				if (OnEventEndPlayMidi == null)
				{
					OnEventEndPlayMidi = new EventEndMidiClass();
				}
				SetVolume(volume);
				if (!MPTK_PlayOnStart)
				{
					return;
				}
				foreach (MPTK_MidiPlayItem mPTK_Play in MPTK_PlayList)
				{
					if (mPTK_Play.Selected)
					{
						MPTK_PlayIndex = mPTK_Play.Index;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void Update()
		{
			MidiListPlayerStatus mPTK_GetPlaying = MPTK_GetPlaying;
			if (mPTK_GetPlaying != null && mPTK_GetPlaying.MPTK_MidiFilePlayer.MPTK_Position > (double)(mPTK_GetPlaying.EndAt - MPTK_OverlayTimeMS) && (MPTK_PlayIndex < MPTK_PlayList.Count - 1 || MPTK_Loop))
			{
				MPTK_Next();
			}
			MidiListPlayerStatus mPTK_GetStarting = MPTK_GetStarting;
			if (mPTK_GetStarting != null && mPTK_GetStarting.MPTK_MidiFilePlayer.MPTK_Position != 0.0)
			{
				float num = (float)mPTK_GetStarting.MPTK_MidiFilePlayer.MPTK_Position - MPTK_PlayList[MPTK_PlayIndex].StartFrom;
				if (MPTK_OverlayTimeMS > 0f && num < MPTK_OverlayTimeMS)
				{
					mPTK_GetStarting.PctVolume = num / MPTK_OverlayTimeMS;
					mPTK_GetStarting.PctVolume = Mathf.Clamp(mPTK_GetStarting.PctVolume, 0f, 1f);
				}
				else
				{
					mPTK_GetStarting.PctVolume = 1f;
					mPTK_GetStarting.StatusPlayer = enStatusPlayer.Playing;
				}
			}
			MidiListPlayerStatus mPTK_GetEnding = MPTK_GetEnding;
			if (mPTK_GetEnding != null)
			{
				float num2 = mPTK_GetEnding.EndAt - (float)mPTK_GetEnding.MPTK_MidiFilePlayer.MPTK_Position;
				if (num2 > 0f && MPTK_OverlayTimeMS > 0f && mPTK_GetEnding.MPTK_MidiFilePlayer.MPTK_IsPlaying)
				{
					mPTK_GetEnding.PctVolume = num2 / MPTK_OverlayTimeMS;
					mPTK_GetEnding.PctVolume = Mathf.Clamp(mPTK_GetEnding.PctVolume, 0f, 1f);
				}
				else
				{
					mPTK_GetEnding.PctVolume = 0f;
					mPTK_GetEnding.StatusPlayer = enStatusPlayer.Stopped;
					mPTK_GetEnding.MPTK_MidiFilePlayer.MPTK_Stop();
				}
			}
			MPTK_MidiFilePlayer_1.UpdateVolume();
			MPTK_MidiFilePlayer_2.UpdateVolume();
		}

		public void MPTK_NewList()
		{
			MPTK_PlayList = new List<MPTK_MidiPlayItem>();
		}

		public void MPTK_AddMidi(string name, float start = 0f, float end = 0f)
		{
			try
			{
				MidiLoad midiLoad = new MidiLoad();
				if (midiLoad.MPTK_Load(name))
				{
					MPTK_PlayList.Add(new MPTK_MidiPlayItem
					{
						MidiName = name,
						Selected = true,
						Index = MPTK_PlayList.Count,
						LastTick = midiLoad.MPTK_TickLast,
						RealDurationMs = midiLoad.MPTK_DurationMS,
						TickLengthMs = midiLoad.MPTK_PulseLenght,
						StartFrom = start,
						EndFrom = ((end <= 0f) ? midiLoad.MPTK_DurationMS : end)
					});
				}
				else
				{
					Debug.LogWarning("MPTK_AddMidi - midi name not correct " + name);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("MPTK_AddMidi: " + ex.Message);
			}
		}

		public void MPTK_ChangeMidi(string name, int indexList)
		{
			try
			{
				if (indexList < 0 || indexList >= MPTK_PlayList.Count)
				{
					Debug.LogWarning($"MPTK_ChangeMidi - index not correct {indexList}");
					return;
				}
				MidiLoad midiLoad = new MidiLoad();
				if (midiLoad.MPTK_Load(name))
				{
					MPTK_PlayList[indexList].MidiName = name;
					MPTK_PlayList[indexList].Selected = true;
					MPTK_PlayList[indexList].LastTick = midiLoad.MPTK_TickLast;
					MPTK_PlayList[indexList].RealDurationMs = midiLoad.MPTK_DurationMS;
					MPTK_PlayList[indexList].TickLengthMs = midiLoad.MPTK_PulseLenght;
					MPTK_PlayList[indexList].StartFrom = 0f;
					MPTK_PlayList[indexList].EndFrom = midiLoad.MPTK_DurationMS;
				}
				else
				{
					Debug.LogWarning("MPTK_ChangeMidi - midi name not correct " + name);
				}
			}
			catch (Exception ex)
			{
				Debug.LogWarning("MPTK_ChangeMidi: " + ex.Message);
			}
		}

		public void MPTK_RemoveMidi(string name)
		{
			int num = MPTK_PlayList.FindIndex((MPTK_MidiPlayItem s) => s.MidiName == name);
			if (num >= 0)
			{
				MPTK_PlayList.RemoveAt(num);
			}
			MPTK_ReIndexMidi();
		}

		public void MPTK_RemoveMidiAt(int index)
		{
			if (index >= 0 && index < MPTK_PlayList.Count)
			{
				MPTK_PlayList.RemoveAt(index);
			}
			MPTK_ReIndexMidi();
		}

		public MPTK_MidiPlayItem MPTK_GetAt(int index)
		{
			if (index >= 0 && index < MPTK_PlayList.Count)
			{
				return MPTK_PlayList[index];
			}
			return null;
		}

		public void MPTK_ReIndexMidi()
		{
			int num = 0;
			foreach (MPTK_MidiPlayItem mPTK_Play in MPTK_PlayList)
			{
				mPTK_Play.Index = num++;
			}
		}

		public void MPTK_Play()
		{
			try
			{
				if (MidiPlayerGlobal.MPTK_SoundFontLoaded)
				{
					if (MidiPlayerGlobal.ImSFCurrent != null && MidiPlayerGlobal.CurrentMidiSet != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count > 0)
					{
						MPTK_PlayIndex = MPTK_PlayIndex;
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
			try
			{
				if (MPTK_MidiFilePlayer_1 != null)
				{
					MPTK_MidiFilePlayer_1.MPTK_MidiFilePlayer.MPTK_Stop();
					MPTK_MidiFilePlayer_1.StatusPlayer = enStatusPlayer.Stopped;
				}
				if (MPTK_MidiFilePlayer_2 != null)
				{
					MPTK_MidiFilePlayer_2.MPTK_MidiFilePlayer.MPTK_Stop();
					MPTK_MidiFilePlayer_2.StatusPlayer = enStatusPlayer.Stopped;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_RePlay()
		{
			try
			{
				MPTK_PlayIndex = MPTK_PlayIndex;
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_Pause()
		{
			try
			{
				if (MPTK_MidiFilePlayer_1 != null && MPTK_MidiFilePlayer_2 != null)
				{
					if (MPTK_MidiFilePlayer_1.StatusPlayer == enStatusPlayer.Playing)
					{
						MPTK_MidiFilePlayer_1.MPTK_MidiFilePlayer.MPTK_Pause();
					}
					else if (MPTK_MidiFilePlayer_2.StatusPlayer == enStatusPlayer.Playing)
					{
						MPTK_MidiFilePlayer_2.MPTK_MidiFilePlayer.MPTK_Pause();
					}
				}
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
				if (MPTK_MidiFilePlayer_1 != null && MPTK_MidiFilePlayer_2 != null)
				{
					if (MPTK_MidiFilePlayer_1.StatusPlayer == enStatusPlayer.Playing && MPTK_MidiFilePlayer_1.MPTK_MidiFilePlayer.MPTK_IsPaused)
					{
						MPTK_MidiFilePlayer_1.MPTK_MidiFilePlayer.MPTK_UnPause();
					}
					else if (MPTK_MidiFilePlayer_2.StatusPlayer == enStatusPlayer.Playing && MPTK_MidiFilePlayer_2.MPTK_MidiFilePlayer.MPTK_IsPaused)
					{
						MPTK_MidiFilePlayer_2.MPTK_MidiFilePlayer.MPTK_UnPause();
					}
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
				if (MPTK_MidiFilePlayer_1 == null || MPTK_MidiFilePlayer_2 == null || MPTK_IsPaused)
				{
					return;
				}
				int num = 0;
				int num2 = MPTK_PlayIndex;
				bool flag = false;
				while (!flag && num < MPTK_PlayList.Count)
				{
					num2 = ((num2 < MPTK_PlayList.Count - 1) ? (num2 + 1) : 0);
					if (MPTK_PlayList[num2].Selected)
					{
						flag = true;
					}
					num++;
				}
				if (flag)
				{
					MPTK_PlayIndex = num2;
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
				if (MPTK_MidiFilePlayer_1 == null || MPTK_MidiFilePlayer_2 == null || MPTK_IsPaused)
				{
					return;
				}
				int num = 0;
				int num2 = MPTK_PlayIndex;
				bool flag = false;
				while (!flag && num < MPTK_PlayList.Count)
				{
					num2 = ((num2 <= 0) ? (MPTK_PlayList.Count - 1) : (num2 - 1));
					if (MPTK_PlayList[num2].Selected)
					{
						flag = true;
					}
					num++;
				}
				if (flag)
				{
					MPTK_PlayIndex = num2;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}
	}
}
