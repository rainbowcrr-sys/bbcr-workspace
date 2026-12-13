using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MidiPlayerTK
{
	[HelpURL("https://paxstellar.fr/prefab-midifileloader/")]
	public class MidiFileLoader : MonoBehaviour
	{
		[SerializeField]
		[HideInInspector]
		private string midiNameToPlay;

		[SerializeField]
		[HideInInspector]
		private int midiIndexToPlay;

		public bool MPTK_LogEvents;

		public bool MPTK_KeepNoteOff;

		public bool MPTK_KeepEndTrack;

		public double MPTK_InitialTempo;

		public TimeSpan MPTK_Duration;

		public long MPTK_TickLast;

		public int MPTK_NumberBeatsMeasure;

		public int MPTK_NumberQuarterBeat;

		public int MPTK_TimeSigNumerator;

		public int MPTK_TimeSigDenominator;

		public int MPTK_KeySigSharpsFlats;

		public int MPTK_KeySigMajorMinor;

		public int MPTK_TicksInMetronomeClick;

		public int MPTK_No32ndNotesInQuarterNote;

		public int MPTK_MicrosecondsPerQuarterNote;

		public int MPTK_DeltaTicksPerQuarterNote;

		public int MPTK_TrackCount;

		private MidiLoad midiLoaded;

		public string MPTK_MidiName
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
				try
				{
					return midiIndexToPlay;
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
				return -1;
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

		public MidiLoad MPTK_MidiLoaded => midiLoaded;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		public bool MPTK_Load(byte[] midiBytesToLoad = null)
		{
			bool result = false;
			try
			{
				if (string.IsNullOrEmpty(MPTK_MidiName))
				{
					MPTK_MidiName = MidiPlayerGlobal.CurrentMidiSet.MidiFiles[0];
				}
				if (MidiPlayerGlobal.CurrentMidiSet.MidiFiles.FindIndex((string s) => s == MPTK_MidiName) < 0)
				{
					Debug.LogWarning("MidiFilePlayer - MidiFile " + MPTK_MidiName + " not found. Try with the first in list.");
					MPTK_MidiName = MidiPlayerGlobal.CurrentMidiSet.MidiFiles[0];
				}
				try
				{
					midiLoaded = new MidiLoad();
					if (midiBytesToLoad == null || midiBytesToLoad.Length == 0)
					{
						midiBytesToLoad = Resources.Load<TextAsset>(Path.Combine("MidiDB", MPTK_MidiName)).bytes;
					}
					midiLoaded.KeepNoteOff = MPTK_KeepNoteOff;
					midiLoaded.MPTK_KeepEndTrack = MPTK_KeepEndTrack;
					midiLoaded.MPTK_EnableChangeTempo = true;
					midiLoaded.LogEvents = MPTK_LogEvents;
					if (!midiLoaded.MPTK_Load(midiBytesToLoad))
					{
						return false;
					}
					SetAttributes();
					result = true;
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
			}
			catch (Exception ex2)
			{
				MidiPlayerGlobal.ErrorDetail(ex2);
			}
			return result;
		}

		private void SetAttributes()
		{
			if (midiLoaded != null)
			{
				MPTK_InitialTempo = midiLoaded.MPTK_InitialTempo;
				MPTK_Duration = midiLoaded.MPTK_Duration;
				MPTK_TickLast = midiLoaded.MPTK_TickLast;
				MPTK_NumberBeatsMeasure = midiLoaded.MPTK_NumberBeatsMeasure;
				MPTK_NumberQuarterBeat = midiLoaded.MPTK_NumberQuarterBeat;
				MPTK_TimeSigNumerator = midiLoaded.MPTK_TimeSigNumerator;
				MPTK_TimeSigDenominator = midiLoaded.MPTK_TimeSigDenominator;
				MPTK_KeySigSharpsFlats = midiLoaded.MPTK_KeySigSharpsFlats;
				MPTK_KeySigMajorMinor = midiLoaded.MPTK_KeySigMajorMinor;
				MPTK_TicksInMetronomeClick = midiLoaded.MPTK_TicksInMetronomeClick;
				MPTK_No32ndNotesInQuarterNote = midiLoaded.MPTK_No32ndNotesInQuarterNote;
				MPTK_MicrosecondsPerQuarterNote = midiLoaded.MPTK_MicrosecondsPerQuarterNote;
				MPTK_DeltaTicksPerQuarterNote = midiLoaded.MPTK_DeltaTicksPerQuarterNote;
				MPTK_TrackCount = midiLoaded.MPTK_TrackCount;
			}
		}

		public List<MPTKEvent> MPTK_ReadMidiEvents(long fromTicks = 0L, long toTicks = long.MaxValue)
		{
			if (midiLoaded == null)
			{
				NoMidiLoaded("MPTK_ReadMidiEvents");
				return null;
			}
			midiLoaded.LogEvents = MPTK_LogEvents;
			midiLoaded.KeepNoteOff = MPTK_KeepNoteOff;
			midiLoaded.MPTK_KeepEndTrack = MPTK_KeepEndTrack;
			midiLoaded.MPTK_EnableChangeTempo = true;
			return midiLoaded.MPTK_ReadMidiEvents(fromTicks, toTicks);
		}

		private void NoMidiLoaded(string action)
		{
			Debug.LogWarning($"No Midi loaded, {action} canceled");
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
			NoMidiLoaded("MPTK_NoteLength");
			return MPTKEvent.EnumLength.Sixteenth;
		}

		public bool MPTK_Load(string filePath)
		{
			bool result = false;
			try
			{
				if (string.IsNullOrEmpty(filePath))
				{
					Debug.LogWarning("MPTK_Load: file path not defined");
				}
				else if (!File.Exists(filePath))
				{
					Debug.LogWarning("MPTK_Load: " + filePath + " not found");
				}
				else
				{
					using Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
					byte[] array = new byte[stream.Length];
					stream.Read(array, 0, (int)stream.Length);
					midiLoaded = new MidiLoad();
					midiLoaded.KeepNoteOff = MPTK_KeepNoteOff;
					midiLoaded.MPTK_KeepEndTrack = MPTK_KeepEndTrack;
					midiLoaded.MPTK_EnableChangeTempo = true;
					midiLoaded.LogEvents = MPTK_LogEvents;
					if (!midiLoaded.MPTK_Load(array))
					{
						return false;
					}
					SetAttributes();
					midiNameToPlay = Path.GetFileNameWithoutExtension(filePath);
					result = true;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return result;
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
	}
}
