using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MPTK.NAudio.Midi;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MidiFileWriter2
	{
		public int MPTK_DeltaTicksPerQuarterNote;

		private int _bpm;

		private int _microsecondsPerQuaterNote;

		private int trackCount;

		public int MPTK_MidiFileType;

		public string MPTK_MidiName;

		public List<TrackMidiEvent> TmidiEvents;

		public int Bpm => _bpm;

		public int MPTK_MicrosecondsPerQuaterNote => _microsecondsPerQuaterNote;

		public float MPTK_PulseLenght => 60000 / _bpm / MPTK_DeltaTicksPerQuarterNote;

		public int MPTK_TrackCount => trackCount;

		public int MPTK_CountEvent
		{
			get
			{
				if (TmidiEvents != null)
				{
					return TmidiEvents.Count;
				}
				return 0;
			}
		}

		public static int MPTK_GetMicrosecondsPerQuaterNote(int bpm)
		{
			Debug.LogWarning("MPTK_GetMicrosecondsPerQuaterNote is deprecated, use MPTK_BPM2MPQN in place");
			return 60000000 / bpm;
		}

		public static int MPTK_BPM2MPQN(int bpm)
		{
			return 60000000 / bpm;
		}

		public static int MPTK_MPQN2BPM(int microsecondsPerQuaterNote)
		{
			return 60000000 / microsecondsPerQuaterNote;
		}

		public float MPTK_ConvertTickToMilli(long tick)
		{
			return (float)tick * MPTK_PulseLenght;
		}

		public long MPTK_ConvertMilliToTick(float time)
		{
			if ((double)MPTK_PulseLenght != 0.0)
			{
				return Convert.ToInt64(time / MPTK_PulseLenght + 0.5f);
			}
			return 0L;
		}

		public MidiFileWriter2()
		{
			try
			{
				TmidiEvents = new List<TrackMidiEvent>();
				MPTK_DeltaTicksPerQuarterNote = 240;
				MPTK_MidiFileType = 1;
				_bpm = 120;
				_microsecondsPerQuaterNote = MPTK_BPM2MPQN(_bpm);
				trackCount = 0;
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public MidiFileWriter2(int deltaTicksPerQuarterNote, int midiFileType)
		{
			try
			{
				TmidiEvents = new List<TrackMidiEvent>();
				MPTK_DeltaTicksPerQuarterNote = deltaTicksPerQuarterNote;
				MPTK_MidiFileType = midiFileType;
				_bpm = 120;
				_microsecondsPerQuaterNote = MPTK_BPM2MPQN(_bpm);
				trackCount = 0;
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_Clear()
		{
			trackCount = 0;
			TmidiEvents.Clear();
		}

		public bool MPTK_LoadFromMPTK(List<TrackMidiEvent> midiEvents, int track = 1)
		{
			bool result = false;
			try
			{
				TmidiEvents = midiEvents;
				trackCount = track;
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
						TmidiEvents = midiLoad.MPTK_MidiEvents;
						trackCount = midiLoad.MPTK_TrackCount;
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
			Debug.LogWarning("The method MPTK_CreateTrack is deprecated. Tracks are automatically created");
		}

		public void MPTK_EndTrack(int trackNumber)
		{
			Debug.LogWarning("The method MPTK_EndTrack is deprecated. Tracks will be automatically ended when the midi is writed");
		}

		private void AddEvent(int track, MidiEvent midievent)
		{
			track = CheckParam(track);
			try
			{
				TmidiEvents.Add(new TrackMidiEvent
				{
					Event = midievent,
					IndexTrack = track
				});
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		private int CheckParam(int track)
		{
			if (TmidiEvents == null)
			{
				throw new Exception("MidiEvents reference not set to an instance of object");
			}
			if (track < 0)
			{
				Debug.LogWarning($"The number of track ({track}) cannnot be negative, track forced to 0");
				track = 0;
			}
			else if (track >= 64)
			{
				Debug.LogWarning($"The number of track ({track}) cannnot be more than 64, track forced to 63");
				track = 63;
			}
			if (track >= trackCount)
			{
				trackCount = track + 1;
			}
			return track;
		}

		public void MPTK_AddNoteMilli(int track, float timeToPlay, int channel, int note, int velocity, float duration)
		{
			try
			{
				long absoluteTime = MPTK_ConvertMilliToTick(timeToPlay);
				int duration2 = (int)((duration <= 0f) ? (-1) : MPTK_ConvertMilliToTick(duration));
				MPTK_AddNote(track, absoluteTime, channel, note, velocity, duration2);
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
				if (duration <= 0)
				{
					AddEvent(track, new NoteOnEvent(absoluteTime, channel + 1, note, velocity, MPTK_DeltaTicksPerQuarterNote));
					return;
				}
				AddEvent(track, new NoteOnEvent(absoluteTime, channel + 1, note, velocity, duration));
				AddEvent(track, new NoteEvent(absoluteTime + duration, channel + 1, MidiCommandCode.NoteOff, note, 0));
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddOffMilli(int track, float timeToPlay, int channel, int note)
		{
			try
			{
				long absoluteTime = MPTK_ConvertMilliToTick(timeToPlay);
				MPTK_AddOff(track, absoluteTime, channel, note);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddOff(int track, long absoluteTime, int channel, int note)
		{
			try
			{
				track = CheckParam(track);
				int num;
				for (num = TmidiEvents.Count - 1; num >= 0; num--)
				{
					if (TmidiEvents[num].IndexTrack == track && TmidiEvents[num].Event.CommandCode == MidiCommandCode.NoteOn && TmidiEvents[num].Event.Channel == channel + 1 && ((NoteOnEvent)TmidiEvents[num].Event).NoteNumber == note)
					{
						((NoteOnEvent)TmidiEvents[num].Event).OffEvent.AbsoluteTime = absoluteTime;
						AddEvent(track, new NoteEvent(absoluteTime, channel + 1, MidiCommandCode.NoteOff, note, 0));
						break;
					}
				}
				if (num < 0)
				{
					Debug.LogWarning($"NoteOn {note} not found for NoteOff at {absoluteTime}");
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddChordFromRange(int track, long absoluteTime, int channel, MPTKRangeLib range, MPTKChordBuilder chord)
		{
			try
			{
				chord.MPTK_BuildFromRange(range);
				foreach (MPTKEvent @event in chord.Events)
				{
					MPTK_AddNote(track, absoluteTime, channel, @event.Value, @event.Velocity, (int)MPTK_ConvertMilliToTick(@event.Duration));
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddChordFromLib(int track, long absoluteTime, int channel, MPTKChordName chordName, MPTKChordBuilder chord)
		{
			try
			{
				chord.MPTK_BuildFromLib(chordName);
				foreach (MPTKEvent @event in chord.Events)
				{
					MPTK_AddNote(track, absoluteTime, channel, @event.Value, @event.Velocity, (int)MPTK_ConvertMilliToTick(@event.Duration));
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddChangePresetMilli(int track, float timeToPlay, int channel, int preset)
		{
			try
			{
				long absoluteTime = MPTK_ConvertMilliToTick(timeToPlay);
				MPTK_AddChangePreset(track, absoluteTime, channel, preset);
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
				AddEvent(track, new PatchChangeEvent(absoluteTime, channel + 1, preset));
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddChannelAfterTouchMilli(int track, float timeToPlay, int channel, int afterTouchPressure)
		{
			try
			{
				long absoluteTime = MPTK_ConvertMilliToTick(timeToPlay);
				MPTK_AddChannelAfterTouch(track, absoluteTime, channel, afterTouchPressure);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddChannelAfterTouch(int track, long absoluteTime, int channel, int afterTouchPressure)
		{
			try
			{
				AddEvent(track, new ChannelAfterTouchEvent(absoluteTime, channel + 1, afterTouchPressure));
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddControlChangeMilli(int track, float timeToPlay, int channel, MPTKController controller, int controllerValue)
		{
			try
			{
				long absoluteTime = MPTK_ConvertMilliToTick(timeToPlay);
				MPTK_AddControlChange(track, absoluteTime, channel, controller, controllerValue);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddControlChange(int track, long absoluteTime, int channel, MPTKController controller, int controllerValue)
		{
			try
			{
				AddEvent(track, new ControlChangeEvent(absoluteTime, channel + 1, (MidiController)controller, controllerValue));
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddPitchWheelChangeMilli(int track, float timeToPlay, int channel, float pitchWheel)
		{
			try
			{
				long absoluteTime = MPTK_ConvertMilliToTick(timeToPlay);
				MPTK_AddPitchWheelChange(track, absoluteTime, channel, pitchWheel);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddPitchWheelChange(int track, long absoluteTime, int channel, float pitchWheel)
		{
			try
			{
				int pitchWheel2 = (int)Mathf.Lerp(0f, 16383f, pitchWheel);
				AddEvent(track, new PitchWheelChangeEvent(absoluteTime, channel + 1, pitchWheel2));
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddBPMChange(int track, long absoluteTime, int bpm)
		{
			try
			{
				_bpm = bpm;
				_microsecondsPerQuaterNote = MPTK_BPM2MPQN(bpm);
				AddEvent(track, new TempoEvent(_microsecondsPerQuaterNote, absoluteTime));
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddTempoChange(int track, long absoluteTime, int microsecondsPerQuarterNote)
		{
			try
			{
				_microsecondsPerQuaterNote = microsecondsPerQuarterNote;
				_bpm = MPTK_MPQN2BPM(microsecondsPerQuarterNote);
				AddEvent(track, new TempoEvent(microsecondsPerQuarterNote, absoluteTime));
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddTimeSignature(int track, long absoluteTime, int numerator = 4, int denominator = 4, int ticksInMetronomeClick = 24, int no32ndNotesInQuarterNote = 32)
		{
			try
			{
				AddEvent(track, new TimeSignatureEvent(absoluteTime, numerator, denominator, ticksInMetronomeClick, no32ndNotesInQuarterNote));
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddTextMilli(int track, float timeToPlay, MPTKMeta typeMeta, string text)
		{
			try
			{
				long absoluteTime = MPTK_ConvertMilliToTick(timeToPlay);
				MPTK_AddText(track, absoluteTime, typeMeta, text);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_AddText(int track, long absoluteTime, MPTKMeta typeMeta, string text)
		{
			try
			{
				if (typeMeta - 1 <= MPTKMeta.Lyric || typeMeta - 8 <= MPTKMeta.TextEvent)
				{
					AddEvent(track, new TextEvent(text, (MetaEventType)typeMeta, absoluteTime));
					return;
				}
				throw new Exception($"MPTK_AddText need a meta event type for text. {typeMeta} is not correct.");
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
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
					TmidiEvents = midiLoad.MPTK_MidiEvents;
					result = true;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return result;
		}

		public void MPTK_SortEvents()
		{
			if (TmidiEvents != null && TmidiEvents.Count > 0)
			{
				TmidiEvents = TmidiEvents.OrderBy((TrackMidiEvent o) => o.Event.AbsoluteTime).ToList();
			}
			else
			{
				Debug.LogWarning("MidiFileWriter2 - Write - MidiEvents is null or empty");
			}
		}

		public bool MPTK_WriteToFile(string filename)
		{
			bool result = false;
			try
			{
				if (TmidiEvents != null && TmidiEvents.Count > 0)
				{
					MidiFile midiFile = MPTK_BuildNAudioMidi();
					MidiFile.Export(filename, midiFile.Events);
					result = true;
				}
				else
				{
					Debug.LogWarning("MidiFileWriter2 - Write - MidiEvents is null or empty");
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return result;
		}

		public MidiFile MPTK_BuildNAudioMidi()
		{
			MidiFile midiFile = new MidiFile(MPTK_MidiFileType, MPTK_DeltaTicksPerQuarterNote);
			for (int i = 0; i < trackCount; i++)
			{
				midiFile.Events.AddTrack();
				long num = 0L;
				long num2 = 0L;
				foreach (TrackMidiEvent tmidiEvent in TmidiEvents)
				{
					if (tmidiEvent.IndexTrack != i)
					{
						continue;
					}
					tmidiEvent.Event.DeltaTime = (int)(tmidiEvent.Event.AbsoluteTime - num2);
					num2 = tmidiEvent.Event.AbsoluteTime;
					midiFile.Events.AddEvent(tmidiEvent.Event, i);
					if (num < tmidiEvent.Event.AbsoluteTime)
					{
						num = tmidiEvent.Event.AbsoluteTime;
						if (tmidiEvent.Event.CommandCode == MidiCommandCode.NoteOn)
						{
							num += tmidiEvent.Event.DeltaTime;
						}
					}
				}
				MetaEvent midiEvent = new MetaEvent(MetaEventType.EndTrack, 0, num);
				midiFile.Events.AddEvent(midiEvent, i);
			}
			return midiFile;
		}

		public bool MPTK_Debug(string filename = null)
		{
			bool result = false;
			try
			{
				if (TmidiEvents != null && TmidiEvents.Count > 0)
				{
					Debug.Log("---------------------------------------");
					Debug.Log($"MPTK_TrackCount:{MPTK_TrackCount}");
					Debug.Log($"MPTK_DeltaTicksPerQuarterNote:{MPTK_DeltaTicksPerQuarterNote}");
					foreach (TrackMidiEvent tmidiEvent in TmidiEvents)
					{
						string text = $"T:{tmidiEvent.IndexTrack:00} {tmidiEvent.Event.AbsoluteTime:000000} {tmidiEvent.Event.CommandCode,-17} Ch:{tmidiEvent.Event.Channel - 1:00} ";
						switch (tmidiEvent.Event.CommandCode)
						{
						case MidiCommandCode.NoteOn:
							text += $"{((NoteOnEvent)tmidiEvent.Event).NoteName} ({((NoteOnEvent)tmidiEvent.Event).NoteNumber:00}) L:{((NoteOnEvent)tmidiEvent.Event).NoteLength} V:{((NoteOnEvent)tmidiEvent.Event).Velocity}";
							break;
						case MidiCommandCode.NoteOff:
							text += $"{((NoteEvent)tmidiEvent.Event).NoteName} ({((NoteEvent)tmidiEvent.Event).NoteNumber:00}) V:{((NoteEvent)tmidiEvent.Event).Velocity}";
							break;
						case MidiCommandCode.PatchChange:
							text += $"Patch:{((PatchChangeEvent)tmidiEvent.Event).Patch} ";
							break;
						case MidiCommandCode.PitchWheelChange:
							text += $"Pitch:{((PitchWheelChangeEvent)tmidiEvent.Event).Pitch} ";
							break;
						case MidiCommandCode.KeyAfterTouch:
							text += $"Pressure:{((NoteEvent)tmidiEvent.Event).Velocity} ";
							break;
						case MidiCommandCode.MetaEvent:
						{
							MetaEvent metaEvent = (MetaEvent)tmidiEvent.Event;
							text = text + metaEvent.MetaEventType.ToString() + " ";
							switch (metaEvent.MetaEventType)
							{
							case MetaEventType.SetTempo:
							{
								TempoEvent tempoEvent = (TempoEvent)metaEvent;
								text += $"MicrosecondsPerQuarterNote:{tempoEvent.MicrosecondsPerQuarterNote}";
								break;
							}
							case MetaEventType.TimeSignature:
							{
								TimeSignatureEvent timeSignatureEvent = (TimeSignatureEvent)metaEvent;
								text += $"TimeSignature Beats Measure:{timeSignatureEvent.Numerator} Denominator:{timeSignatureEvent.Denominator} Beat Quarter:{Convert.ToInt32(Mathf.Pow(2f, timeSignatureEvent.Denominator))}";
								break;
							}
							default:
							{
								string text2 = metaEvent.MetaEventType.ToString() + " " + ((metaEvent is TextEvent) ? (" '" + ((TextEvent)metaEvent).Text + "'") : "");
								text += text2;
								break;
							}
							}
							break;
						}
						}
						Debug.Log(text);
					}
				}
				else
				{
					Debug.LogWarning("MidiFileWriter2 - Write - MidiEvents is null or empty");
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
				if (Application.isEditor)
				{
					string path = Path.GetFileNameWithoutExtension(filename) + ".bytes";
					string filename2 = Path.Combine(Path.Combine(Application.dataPath, MidiPlayerGlobal.PathToMidiFile), path);
					MPTK_WriteToFile(filename2);
					result = true;
				}
				else
				{
					Debug.LogWarning("WriteToMidiDB can be call only in editor mode not in a standalone application");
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
