using System;
using System.Collections.Generic;
using System.IO;
using MPTK.NAudio.Midi;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MidiFileWriter
	{
		private MidiEventCollection MidiEvents;

		public int MPTK_DeltaTicksPerQuarterNote
		{
			get
			{
				if (MidiEvents == null)
				{
					return 0;
				}
				return MidiEvents.DeltaTicksPerQuarterNote;
			}
		}

		public int MPTK_TrackCount
		{
			get
			{
				if (MidiEvents == null)
				{
					return 0;
				}
				return MidiEvents.Tracks;
			}
		}

		public int MPTK_MidiFileType
		{
			get
			{
				if (MidiEvents == null)
				{
					return -1;
				}
				return MidiEvents.MidiFileType;
			}
		}

		public MidiFileWriter()
		{
			try
			{
				MidiEvents = new MidiEventCollection(1, 120);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public MidiFileWriter(int deltaTicksPerQuarterNote, int midiFileType)
		{
			try
			{
				Debug.LogWarning("The class MidiFileWriter is deprecatd and will be removed from the next major version. Use MidiFileWriter2 class.");
				MidiEvents = new MidiEventCollection(midiFileType, deltaTicksPerQuarterNote);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public bool MPTK_LoadFromMPTK(List<TrackMidiEvent> MidiSorted)
		{
			bool result = false;
			try
			{
				foreach (TrackMidiEvent item in MidiSorted)
				{
					MidiEvents.AddEvent(item.Event, item.IndexTrack - 1);
				}
				result = true;
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return result;
		}

		public bool MPTK_LoadFromMidiDB(int indexMidiDb)
		{
			bool result = false;
			try
			{
				if (MidiPlayerGlobal.CurrentMidiSet.MidiFiles != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count > 0)
				{
					if (indexMidiDb >= 0 && indexMidiDb < MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count - 1)
					{
						string path = MidiPlayerGlobal.CurrentMidiSet.MidiFiles[indexMidiDb];
						TextAsset textAsset = Resources.Load<TextAsset>(Path.Combine("MidiDB", path));
						MidiLoad midiLoad = new MidiLoad();
						midiLoad.KeepNoteOff = true;
						midiLoad.MPTK_Load(textAsset.bytes);
						MidiEvents = midiLoad.midifile.Events;
						result = true;
					}
					else
					{
						Debug.LogWarning("Index is out of the MidiDb list");
					}
				}
				else
				{
					Debug.LogWarning("No MidiDb defined");
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return result;
		}

		public void MPTK_CreateTrack(int count)
		{
			try
			{
				for (int i = 0; i < count; i++)
				{
					MidiEvents.AddTrack();
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_EndTrack(int trackNumber)
		{
			try
			{
				long absoluteTime = 0L;
				if (MidiEvents[trackNumber].Count > 0)
				{
					absoluteTime = MidiEvents[trackNumber][MidiEvents[trackNumber].Count - 1].AbsoluteTime;
					for (int num = MidiEvents[trackNumber].Count - 1; num >= 0; num--)
					{
						if (MidiEvents[trackNumber][num] is NoteOnEvent)
						{
							NoteOnEvent noteOnEvent = (NoteOnEvent)MidiEvents[trackNumber][num];
							absoluteTime = noteOnEvent.AbsoluteTime + noteOnEvent.NoteLength;
							break;
						}
					}
				}
				MidiEvents[trackNumber].Add(new MetaEvent(MetaEventType.EndTrack, 0, absoluteTime));
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddEvent(int track, MidiEvent midievent)
		{
			try
			{
				MidiEvents[track].Add(midievent);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddNote(int track, long absoluteTime, int channel, int note, int velocity, int duration)
		{
			try
			{
				MPTK_AddEvent(track, new NoteOnEvent(absoluteTime, channel, note, velocity, duration));
				MPTK_AddEvent(track, new NoteEvent(absoluteTime + duration, channel, MidiCommandCode.NoteOff, note, 0));
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddChangePreset(int track, long absoluteTime, int channel, int preset)
		{
			try
			{
				MPTK_AddEvent(track, new PatchChangeEvent(absoluteTime, channel, preset));
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public static int MPTK_GetMicrosecondsPerQuaterNote(int bpm)
		{
			return 60000000 / bpm;
		}

		public bool MPTK_LoadFromFile(string filename)
		{
			bool result = false;
			try
			{
				MidiLoad midiLoad = new MidiLoad();
				midiLoad.KeepNoteOff = true;
				if (midiLoad.MPTK_Load(filename))
				{
					MidiEvents = midiLoad.midifile.Events;
					result = true;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return result;
		}

		public bool MPTK_WriteToFile(string filename)
		{
			bool result = false;
			try
			{
				if (MidiEvents != null)
				{
					MidiFile.Export(filename, MidiEvents);
					result = true;
				}
				else
				{
					Debug.LogWarning("MidiFileWriter - Write - MidiEvents is null");
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return result;
		}

		public bool MPTK_WriteToMidiDB(string filename)
		{
			bool result = false;
			try
			{
				if (MidiEvents != null)
				{
					if (Application.isEditor)
					{
						string path = Path.GetFileNameWithoutExtension(filename) + ".bytes";
						MidiFile.Export(Path.Combine(Path.Combine(Application.dataPath, MidiPlayerGlobal.PathToMidiFile), path), MidiEvents);
						result = true;
					}
					else
					{
						Debug.LogWarning("WriteToMidiDB can be call only in editor mode not in a standalone application");
					}
				}
				else
				{
					Debug.LogWarning("MidiFileWriter - Write - MidiEvents is null");
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return result;
		}

		private static bool Test(string source, string target)
		{
			bool result = false;
			try
			{
				MidiFile midiFile = new MidiFile(source);
				MidiFile.Export(target, midiFile.Events);
				result = true;
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return result;
		}
	}
}
