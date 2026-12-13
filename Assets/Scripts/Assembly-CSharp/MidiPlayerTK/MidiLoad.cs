using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MPTK.NAudio.Midi;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MidiLoad
	{
		private class TempoMap
		{
			public int track;

			public long fromTick;

			public double cumul;

			public double ratio;

			public int MicrosecondsPerQuarterNote;
		}

		public MidiFile midifile;

		public bool EndMidiEvent;

		public string SequenceTrackName = "";

		public string ProgramName = "";

		public string TrackInstrumentName = "";

		public string TextEvent = "";

		public string Copyright = "";

		public double MPTK_PulseLenght;

		public List<TrackMidiEvent> MPTK_MidiEvents;

		public double MPTK_InitialTempo;

		public TimeSpan MPTK_Duration;

		public float MPTK_DurationMS;

		public long MPTK_TickLast;

		public long MPTK_TickCurrent;

		public MPTKEvent MPTK_LastEventPlayed;

		public long MPTK_TickFirstNote;

		public long MPTK_TickLastNote;

		public double MPTK_PositionFirstNote;

		public double MPTK_PositionLastNote;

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

		public float MPTK_LoadTime;

		public bool LogEvents;

		public bool KeepNoteOff;

		public bool MPTK_KeepEndTrack;

		public bool MPTK_EnableChangeTempo;

		public bool ReadyToStarted;

		public bool ReadyToPlay;

		private long Quantization;

		private double Speed = 1.0;

		private int seek_ticks;

		private int next_event;

		private int start_ticks;

		private int cur_ticks;

		private int start_msec;

		private int cur_msec;

		private int miditempo;

		private List<TempoMap> tempoMap = new List<TempoMap>();

		public double MPTK_CurrentTempo => fluid_player_get_bpm();

		public MidiLoad()
		{
			ReadyToPlay = false;
		}

		private void Init()
		{
			MPTK_PulseLenght = 0.0;
			MPTK_MidiEvents = null;
			MPTK_Duration = TimeSpan.Zero;
			MPTK_DurationMS = 0f;
			MPTK_TickLast = 0L;
			MPTK_TickCurrent = 0L;
			MPTK_LastEventPlayed = null;
			MPTK_TickFirstNote = -1L;
			MPTK_TickLastNote = -1L;
			MPTK_PositionFirstNote = 0.0;
			MPTK_PositionLastNote = 0.0;
			MPTK_NumberBeatsMeasure = 0;
			MPTK_NumberQuarterBeat = 0;
			MPTK_TimeSigNumerator = 0;
			MPTK_TimeSigDenominator = 0;
			MPTK_KeySigSharpsFlats = 0;
			MPTK_KeySigMajorMinor = 0;
			MPTK_TicksInMetronomeClick = 0;
			MPTK_No32ndNotesInQuarterNote = 0;
			MPTK_MicrosecondsPerQuarterNote = 0;
			MPTK_DeltaTicksPerQuarterNote = 0;
			MPTK_TrackCount = 0;
		}

		public bool MPTK_Load(int index, bool strict = false)
		{
			Init();
			bool result = true;
			try
			{
				if (MidiPlayerGlobal.CurrentMidiSet.MidiFiles != null && MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count > 0)
				{
					if (index >= 0 && index < MidiPlayerGlobal.CurrentMidiSet.MidiFiles.Count)
					{
						DateTime now = DateTime.Now;
						string path = MidiPlayerGlobal.CurrentMidiSet.MidiFiles[index];
						TextAsset textAsset = Resources.Load<TextAsset>(Path.Combine("MidiDB", path));
						midifile = new MidiFile(textAsset.bytes, strict);
						if (midifile != null)
						{
							List<TrackMidiEvent> list = ConvertFromMidiFileToTrackMidiEvent();
							if (list != null)
							{
								AnalyseTrackMidiEvent(list);
								MPTK_MidiEvents = list;
							}
						}
						MPTK_LoadTime = (float)(DateTime.Now - now).TotalMilliseconds;
						if (LogEvents)
						{
							Debug.Log($"MPTK_LoadTime:\t\t{MPTK_LoadTime} millisecond");
						}
					}
					else
					{
						Debug.LogWarningFormat("MidiLoad - index {0} out of range ", index);
						result = false;
					}
				}
				else
				{
					Debug.LogWarningFormat("MidiLoad - index:{0} - {1}", index, "No Midi defined. Add Midi file from the Unity menu 'MPTK' or Alt-m");
					result = false;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
				result = false;
			}
			return result;
		}

		public bool MPTK_LoadFile(string filename, bool strict = false)
		{
			bool result = true;
			try
			{
				using Stream stream = new FileStream(filename, FileMode.Open, FileAccess.Read);
				byte[] array = new byte[stream.Length];
				stream.Read(array, 0, (int)stream.Length);
				result = MPTK_Load(array);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
				result = false;
			}
			return result;
		}

		public bool MPTK_Load(byte[] datamidi, bool strict = false)
		{
			Init();
			bool result = true;
			try
			{
				DateTime now = DateTime.Now;
				midifile = new MidiFile(datamidi, strict);
				if (midifile != null)
				{
					List<TrackMidiEvent> list = ConvertFromMidiFileToTrackMidiEvent();
					if (list != null)
					{
						AnalyseTrackMidiEvent(list);
						MPTK_MidiEvents = list;
					}
				}
				else
				{
					result = false;
				}
				MPTK_LoadTime = (float)(DateTime.Now - now).TotalMilliseconds;
				if (LogEvents)
				{
					Debug.Log($"MPTK_LoadTime:\t\t{MPTK_LoadTime} millisecond");
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
				result = false;
			}
			return result;
		}

		public bool MPTK_Load(string midiname, bool strict = false)
		{
			try
			{
				TextAsset textAsset = Resources.Load<TextAsset>(Path.Combine("MidiDB", midiname));
				if (textAsset != null && textAsset.bytes != null && textAsset.bytes.Length != 0)
				{
					return MPTK_Load(textAsset.bytes, strict);
				}
				Debug.LogWarningFormat("Midi {0} not loaded from folder {1}", midiname, "MidiDB");
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return false;
		}

		public List<MPTKEvent> MPTK_ReadMidiEvents(long fromTicks = 0L, long toTicks = long.MaxValue)
		{
			List<MPTKEvent> list = new List<MPTKEvent>();
			try
			{
				if (midifile != null)
				{
					foreach (TrackMidiEvent mPTK_MidiEvent in MPTK_MidiEvents)
					{
						if (Quantization != 0L)
						{
							mPTK_MidiEvent.AbsoluteQuantize = (mPTK_MidiEvent.Event.AbsoluteTime + Quantization / 2) / Quantization * Quantization;
						}
						else
						{
							mPTK_MidiEvent.AbsoluteQuantize = mPTK_MidiEvent.Event.AbsoluteTime;
						}
						if (mPTK_MidiEvent.AbsoluteQuantize >= fromTicks && mPTK_MidiEvent.AbsoluteQuantize <= toTicks)
						{
							MPTKEvent mPTKEvent = ConvertTrackEventToMPTKEvent(mPTK_MidiEvent);
							if (mPTKEvent != null)
							{
								list.Add(mPTKEvent);
							}
						}
						MPTK_TickCurrent = mPTK_MidiEvent.AbsoluteQuantize;
						MPTK_TickLast = mPTK_MidiEvent.AbsoluteQuantize;
						if (mPTK_MidiEvent.AbsoluteQuantize > toTicks)
						{
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return list;
		}

		public double MPTK_ConvertTickToTime(long tick)
		{
			return (double)tick * MPTK_PulseLenght;
		}

		public long MPTK_ConvertTimeToTick(double time)
		{
			if (MPTK_PulseLenght != 0.0)
			{
				return Convert.ToInt64(time / MPTK_PulseLenght + 0.5);
			}
			return 0L;
		}

		public MPTKEvent MPTK_SearchEventFromTime(double time)
		{
			if (time < 0.0 || time >= (double)MPTK_DurationMS)
			{
				return null;
			}
			int num = 0;
			int num2 = MPTK_MidiEvents.Count - 1;
			int num3 = -1;
			long num4 = (long)time;
			while (num3 < 0)
			{
				int num5 = num + num2 / 2;
				long num6 = (long)MPTK_MidiEvents[num5].RealTime;
				if (num4 < num6)
				{
					num2 = num5;
				}
				else if (num4 > num6)
				{
					num = num5;
				}
				else
				{
					num3 = num5;
				}
				if (num == num2)
				{
					num3 = num;
				}
			}
			if (num3 >= 0)
			{
				MPTKEvent mPTKEvent = ConvertTrackEventToMPTKEvent(MPTK_MidiEvents[num3]);
				if (mPTKEvent != null)
				{
					return mPTKEvent;
				}
			}
			return null;
		}

		public long MPTK_SearchTickFromTime(double time)
		{
			if (time <= 0.0)
			{
				return 0L;
			}
			if (time >= (double)MPTK_DurationMS)
			{
				return MPTK_TickLast;
			}
			foreach (TrackMidiEvent mPTK_MidiEvent in MPTK_MidiEvents)
			{
				if ((double)mPTK_MidiEvent.RealTime >= time)
				{
					return mPTK_MidiEvent.Event.AbsoluteTime;
				}
			}
			return 0L;
		}

		public static string BuildOSPath(string filename)
		{
			try
			{
				return Path.Combine(Path.Combine(Application.dataPath, MidiPlayerGlobal.PathToMidiFile), filename + ".bytes");
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return null;
		}

		private List<TrackMidiEvent> ConvertFromMidiFileToTrackMidiEvent()
		{
			try
			{
				MPTK_TickCurrent = 0L;
				ClearMetaText();
				try
				{
					tempoMap = new List<TempoMap>();
					int num = 0;
					foreach (IList<MidiEvent> @event in midifile.Events)
					{
						foreach (MidiEvent item in @event)
						{
							if (item.CommandCode != MidiCommandCode.MetaEvent)
							{
								continue;
							}
							MetaEvent metaEvent = (MetaEvent)item;
							if (metaEvent.MetaEventType == MetaEventType.SetTempo)
							{
								if (MPTK_EnableChangeTempo || tempoMap.Count < 1)
								{
									double ratio = (double)((TempoEvent)metaEvent).MicrosecondsPerQuarterNote / (double)midifile.DeltaTicksPerQuarterNote / 1000.0;
									double cumul = 0.0;
									if (tempoMap.Count > 0)
									{
										cumul = tempoMap[tempoMap.Count - 1].cumul + (double)metaEvent.DeltaTime * tempoMap[tempoMap.Count - 1].ratio;
									}
									tempoMap.Add(new TempoMap
									{
										track = num,
										fromTick = item.AbsoluteTime,
										ratio = ratio,
										cumul = cumul,
										MicrosecondsPerQuarterNote = ((TempoEvent)metaEvent).MicrosecondsPerQuarterNote
									});
								}
							}
							else if (metaEvent.MetaEventType == MetaEventType.TimeSignature)
							{
								AnalyzeTimeSignature(metaEvent);
							}
							else if (metaEvent.MetaEventType == MetaEventType.KeySignature)
							{
								AnalyzeKeySignature(metaEvent);
							}
						}
						num++;
					}
					if (tempoMap.Count == 0)
					{
						tempoMap.Add(new TempoMap
						{
							track = 0,
							fromTick = 0L,
							MicrosecondsPerQuarterNote = MPTK_BPM2MPQN(120),
							ratio = (double)MPTK_BPM2MPQN(120) / (double)midifile.DeltaTicksPerQuarterNote / 1000.0
						});
					}
					else if (tempoMap.Count > 1)
					{
						tempoMap = tempoMap.OrderBy((TempoMap o) => o.fromTick).ToList();
					}
					int index = 0;
					MPTK_MicrosecondsPerQuarterNote = tempoMap[index].MicrosecondsPerQuarterNote;
					MPTK_InitialTempo = MPTK_MPQN2BPM(MPTK_MicrosecondsPerQuarterNote);
					fluid_player_set_midi_tempo(MPTK_MicrosecondsPerQuarterNote);
					num = 0;
					List<TrackMidiEvent> list = new List<TrackMidiEvent>();
					foreach (IList<MidiEvent> event2 in midifile.Events)
					{
						index = 0;
						foreach (MidiEvent item2 in event2)
						{
							for (; index < tempoMap.Count - 1 && tempoMap[index + 1].fromTick < item2.AbsoluteTime; index++)
							{
							}
							double num2 = tempoMap[index].cumul + (double)(item2.AbsoluteTime - tempoMap[index].fromTick) * tempoMap[index].ratio;
							if (item2.CommandCode != MidiCommandCode.MetaEvent || ((MetaEvent)item2).MetaEventType != MetaEventType.EndTrack || MPTK_KeepEndTrack)
							{
								list.Add(new TrackMidiEvent
								{
									IndexTrack = num,
									RealTime = (float)num2,
									Event = item2
								});
							}
						}
						num++;
					}
					if (list.Count == 0)
					{
						throw new Exception("No midi event found");
					}
					return list.OrderBy((TrackMidiEvent o) => o.Event.AbsoluteTime).ToList();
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
			return null;
		}

		private void AnalyseTrackMidiEvent(List<TrackMidiEvent> tmEvents)
		{
			MPTK_TickFirstNote = -1L;
			MPTK_TickLastNote = -1L;
			MPTK_TrackCount = 0;
			for (int i = 0; i < tmEvents.Count; i++)
			{
				TrackMidiEvent trackMidiEvent = tmEvents[i];
				trackMidiEvent.IndexEvent = i;
				if (MPTK_TrackCount <= trackMidiEvent.IndexTrack)
				{
					MPTK_TrackCount = trackMidiEvent.IndexTrack + 1;
				}
				if (trackMidiEvent.Event.CommandCode == MidiCommandCode.NoteOn)
				{
					if (MPTK_TickFirstNote == -1)
					{
						MPTK_TickFirstNote = trackMidiEvent.Event.AbsoluteTime;
						MPTK_PositionFirstNote = trackMidiEvent.RealTime;
					}
					MPTK_TickLastNote = trackMidiEvent.Event.AbsoluteTime;
					MPTK_PositionLastNote = trackMidiEvent.RealTime;
				}
			}
			TrackMidiEvent trackMidiEvent2 = tmEvents[tmEvents.Count - 1];
			MPTK_TickLast = trackMidiEvent2.Event.AbsoluteTime;
			MPTK_DurationMS = trackMidiEvent2.RealTime;
			MPTK_Duration = TimeSpan.FromMilliseconds(MPTK_DurationMS);
			MPTK_DeltaTicksPerQuarterNote = midifile.DeltaTicksPerQuarterNote;
			if (LogEvents)
			{
				Debug.Log($"MPTK_DeltaTicksPerQuarterNote:\t{MPTK_DeltaTicksPerQuarterNote} ticks");
				Debug.Log($"MPTK_TrackCount:\t\t{MPTK_TrackCount}");
				Debug.Log($"MPTK_InitialTempo:\t\t{MPTK_InitialTempo} bpm\t\tTempo change:\t\t{tempoMap.Count}");
				Debug.Log($"MPTK_DurationMS:\t\t{MPTK_DurationMS / 1000f} seconds \tMPTK_Duration:\t\t{MPTK_Duration}");
				Debug.Log($"MPTK_TickFirstNote:\t\t{MPTK_TickFirstNote} ticks \t\tMPTK_PositionFirstNote:\t{MPTK_PositionFirstNote / 1000.0:F2} second {TimeSpan.FromMilliseconds(MPTK_PositionFirstNote)} ");
				Debug.Log($"MPTK_TickLastNote:\t\t{MPTK_TickLastNote} ticks \t\tMPTK_PositionLastNote:\t{MPTK_PositionLastNote / 1000.0:F2} second {TimeSpan.FromMilliseconds(MPTK_PositionLastNote)}");
				Debug.Log($"MPTK_TickLast:\t\t{MPTK_TickLast} ticks");
				Debug.Log($"MPTK_MidiEvents:\t\t{tmEvents.Count} events");
			}
		}

		public void ClearMetaText()
		{
			SequenceTrackName = "";
			ProgramName = "";
			TrackInstrumentName = "";
			TextEvent = "";
			Copyright = "";
		}

		public static int MPTK_BPM2MPQN(int bpm)
		{
			return 60000000 / bpm;
		}

		public static int MPTK_MPQN2BPM(int microsecondsPerQuaterNote)
		{
			return 60000000 / microsecondsPerQuaterNote;
		}

		public void ChangeSpeed(float speed)
		{
			try
			{
				if (speed > 0f)
				{
					Speed = speed;
					fluid_player_set_midi_tempo(miditempo);
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void ChangeQuantization(int level = 4)
		{
			try
			{
				if (level <= 0)
				{
					Quantization = 0L;
				}
				else
				{
					Quantization = midifile.DeltaTicksPerQuarterNote / level;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void StartMidi()
		{
			start_msec = 0;
			start_ticks = 0;
			cur_ticks = 0;
			seek_ticks = -1;
			cur_msec = 0;
			next_event = 0;
			EndMidiEvent = false;
		}

		private void fluid_player_set_midi_tempo(int tempo)
		{
			if (midifile == null || midifile.DeltaTicksPerQuarterNote <= 0)
			{
				Debug.LogWarning("Can't set tempo while midi is not loaded");
				return;
			}
			miditempo = tempo;
			MPTK_PulseLenght = (double)tempo / (double)midifile.DeltaTicksPerQuarterNote / 1000.0 / Speed;
			start_msec = cur_msec;
			start_ticks = cur_ticks;
		}

		public void fluid_player_seek(int ticks)
		{
			if (ticks > 0)
			{
				seek_ticks = ticks - 1;
			}
			else
			{
				seek_ticks = 0;
			}
		}

		private void fluid_player_set_bpm(int bpm)
		{
			fluid_player_set_midi_tempo(60000000 / bpm);
		}

		private int fluid_player_get_bpm()
		{
			return 60000000 / miditempo;
		}

		public List<MPTKEvent> fluid_player_callback(int msec, int idSession)
		{
			List<MPTKEvent> list = null;
			try
			{
				if (midifile != null && next_event >= 0)
				{
					cur_msec = msec;
					cur_ticks = start_ticks + (int)((double)(cur_msec - start_msec) / MPTK_PulseLenght + 0.5);
					int num = cur_ticks;
					if (seek_ticks >= 0)
					{
						num = seek_ticks;
					}
					if (MPTK_TickCurrent > num)
					{
						next_event = 0;
					}
					while (true)
					{
						if (next_event >= MPTK_MidiEvents.Count)
						{
							next_event = -1;
							break;
						}
						TrackMidiEvent trackMidiEvent = MPTK_MidiEvents[next_event];
						trackMidiEvent.AbsoluteQuantize = ((Quantization != 0L) ? ((trackMidiEvent.Event.AbsoluteTime + Quantization / 2) / Quantization * Quantization) : trackMidiEvent.Event.AbsoluteTime);
						if (trackMidiEvent.AbsoluteQuantize >= num)
						{
							break;
						}
						if (seek_ticks < 0 || (trackMidiEvent.Event.CommandCode != MidiCommandCode.NoteOn && trackMidiEvent.Event.CommandCode != MidiCommandCode.NoteOff && (trackMidiEvent.Event.CommandCode != MidiCommandCode.MetaEvent || ((MetaEvent)trackMidiEvent.Event).MetaEventType == MetaEventType.SetTempo)))
						{
							if (list == null)
							{
								list = new List<MPTKEvent>();
							}
							MPTKEvent mPTKEvent = ConvertTrackEventToMPTKEvent(trackMidiEvent);
							if (mPTKEvent != null)
							{
								mPTKEvent.IdSession = idSession;
								list.Add(mPTKEvent);
							}
						}
						next_event++;
					}
					if (seek_ticks >= 0)
					{
						start_ticks = seek_ticks;
						cur_ticks = seek_ticks;
						start_msec = msec;
						seek_ticks = -1;
					}
					if (next_event < 0)
					{
						EndMidiEvent = true;
					}
				}
				if (list != null && list.Count > 0)
				{
					MPTK_LastEventPlayed = list[list.Count - 1];
					MPTK_TickCurrent = MPTK_LastEventPlayed.Tick;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return list;
		}

		private MPTKEvent ConvertTrackEventToMPTKEvent(TrackMidiEvent trackEvent)
		{
			MPTKEvent mPTKEvent = null;
			switch (trackEvent.Event.CommandCode)
			{
			case MidiCommandCode.NoteOn:
			{
				NoteOnEvent noteOnEvent = (NoteOnEvent)trackEvent.Event;
				if (noteOnEvent.OffEvent != null)
				{
					mPTKEvent = new MPTKEvent
					{
						Track = trackEvent.IndexTrack,
						Index = trackEvent.IndexEvent,
						Tick = trackEvent.AbsoluteQuantize,
						RealTime = trackEvent.RealTime,
						Command = MPTKCommand.NoteOn,
						Value = noteOnEvent.NoteNumber,
						Channel = trackEvent.Event.Channel - 1,
						Velocity = noteOnEvent.Velocity,
						Duration = ((noteOnEvent.OffEvent != null) ? Convert.ToInt64((double)noteOnEvent.NoteLength * MPTK_PulseLenght) : (-1)),
						Length = noteOnEvent.NoteLength
					};
					if (LogEvents && seek_ticks < 0)
					{
						Debug.Log(BuildInfoTrack(trackEvent) + $"NoteOn {mPTKEvent.Value:000} {noteOnEvent.NoteName,-4}\tDuration:{noteOnEvent.NoteLength,5} ticks {mPTKEvent.Duration:000} ms {NoteLength(mPTKEvent)}\tVelocity:{noteOnEvent.Velocity,3}");
					}
				}
				else if (KeepNoteOff)
				{
					mPTKEvent = new MPTKEvent
					{
						Track = trackEvent.IndexTrack,
						Index = trackEvent.IndexEvent,
						Tick = trackEvent.AbsoluteQuantize,
						RealTime = trackEvent.RealTime,
						Command = MPTKCommand.NoteOff,
						Value = noteOnEvent.NoteNumber,
						Channel = trackEvent.Event.Channel - 1,
						Velocity = noteOnEvent.Velocity,
						Duration = Convert.ToInt64((double)noteOnEvent.NoteLength * MPTK_PulseLenght),
						Length = noteOnEvent.NoteLength
					};
					if (LogEvents && seek_ticks < 0)
					{
						Debug.Log(BuildInfoTrack(trackEvent) + $"NoteOff {mPTKEvent.Value:000}\t{noteOnEvent.NoteName,-4}\tFrom NoteOn");
					}
				}
				break;
			}
			case MidiCommandCode.NoteOff:
				if (KeepNoteOff)
				{
					NoteEvent noteEvent = (NoteEvent)trackEvent.Event;
					mPTKEvent = new MPTKEvent
					{
						Track = trackEvent.IndexTrack,
						Index = trackEvent.IndexEvent,
						Tick = trackEvent.AbsoluteQuantize,
						RealTime = trackEvent.RealTime,
						Command = MPTKCommand.NoteOff,
						Value = noteEvent.NoteNumber,
						Channel = trackEvent.Event.Channel - 1,
						Velocity = noteEvent.Velocity,
						Duration = 0L,
						Length = 0
					};
					if (LogEvents && seek_ticks < 0)
					{
						Debug.Log(BuildInfoTrack(trackEvent) + $"NoteOff {mPTKEvent.Value:000}\t{noteEvent.NoteName,-4}\tFrom file");
					}
				}
				break;
			case MidiCommandCode.PitchWheelChange:
			{
				PitchWheelChangeEvent pitchWheelChangeEvent = (PitchWheelChangeEvent)trackEvent.Event;
				mPTKEvent = new MPTKEvent
				{
					Track = trackEvent.IndexTrack,
					Index = trackEvent.IndexEvent,
					Tick = trackEvent.AbsoluteQuantize,
					RealTime = trackEvent.RealTime,
					Command = MPTKCommand.PitchWheelChange,
					Channel = trackEvent.Event.Channel - 1,
					Value = pitchWheelChangeEvent.Pitch
				};
				if (LogEvents && seek_ticks < 0)
				{
					Debug.Log(BuildInfoTrack(trackEvent) + $"PitchWheelChange {pitchWheelChangeEvent.Pitch}");
				}
				break;
			}
			case MidiCommandCode.ControlChange:
			{
				ControlChangeEvent controlChangeEvent = (ControlChangeEvent)trackEvent.Event;
				mPTKEvent = new MPTKEvent
				{
					Track = trackEvent.IndexTrack,
					Index = trackEvent.IndexEvent,
					Tick = trackEvent.AbsoluteQuantize,
					RealTime = trackEvent.RealTime,
					Command = MPTKCommand.ControlChange,
					Channel = trackEvent.Event.Channel - 1,
					Controller = (MPTKController)controlChangeEvent.Controller,
					Value = controlChangeEvent.ControllerValue
				};
				if (LogEvents && seek_ticks < 0)
				{
					Debug.Log(BuildInfoTrack(trackEvent) + $"Control 0x{mPTKEvent.Controller:X}/{mPTKEvent.Controller} {mPTKEvent.Value}");
				}
				break;
			}
			case MidiCommandCode.PatchChange:
			{
				PatchChangeEvent patchChangeEvent = (PatchChangeEvent)trackEvent.Event;
				mPTKEvent = new MPTKEvent
				{
					Track = trackEvent.IndexTrack,
					Index = trackEvent.IndexEvent,
					Tick = trackEvent.AbsoluteQuantize,
					RealTime = trackEvent.RealTime,
					Command = MPTKCommand.PatchChange,
					Channel = trackEvent.Event.Channel - 1,
					Value = patchChangeEvent.Patch
				};
				if (LogEvents && seek_ticks < 0)
				{
					Debug.Log(BuildInfoTrack(trackEvent) + $"Patch   {patchChangeEvent.Patch,3:000} {PatchChangeEvent.GetPatchName(patchChangeEvent.Patch)}");
				}
				break;
			}
			case MidiCommandCode.MetaEvent:
			{
				MetaEvent metaEvent = (MetaEvent)trackEvent.Event;
				mPTKEvent = new MPTKEvent
				{
					Track = trackEvent.IndexTrack,
					Index = trackEvent.IndexEvent,
					Tick = trackEvent.AbsoluteQuantize,
					RealTime = trackEvent.RealTime,
					Command = MPTKCommand.MetaEvent,
					Channel = trackEvent.Event.Channel - 1,
					Meta = (MPTKMeta)metaEvent.MetaEventType
				};
				switch (metaEvent.MetaEventType)
				{
				case MetaEventType.EndTrack:
					mPTKEvent.Info = "End Track";
					break;
				case MetaEventType.KeySignature:
					AnalyzeKeySignature(metaEvent, trackEvent, mPTKEvent);
					break;
				case MetaEventType.TimeSignature:
					AnalyzeTimeSignature(metaEvent, trackEvent, mPTKEvent);
					break;
				case MetaEventType.SetTempo:
					if (MPTK_EnableChangeTempo)
					{
						TempoEvent tempoEvent = (TempoEvent)metaEvent;
						mPTKEvent.Duration = (long)tempoEvent.Tempo;
						mPTKEvent.Value = tempoEvent.MicrosecondsPerQuarterNote;
						MPTK_MicrosecondsPerQuarterNote = tempoEvent.MicrosecondsPerQuarterNote;
						fluid_player_set_midi_tempo(tempoEvent.MicrosecondsPerQuarterNote);
						if (LogEvents && seek_ticks < 0)
						{
							Debug.Log(BuildInfoTrack(trackEvent) + $"Meta     {metaEvent.MetaEventType,-15} 'Tempo:{tempoEvent.Tempo:F2} MicrosecondsPerQuarterNote:{tempoEvent.MicrosecondsPerQuarterNote}'");
						}
					}
					break;
				case MetaEventType.SequenceTrackName:
					mPTKEvent.Info = ((TextEvent)metaEvent).Text;
					if (!string.IsNullOrEmpty(SequenceTrackName))
					{
						SequenceTrackName += "\n";
					}
					SequenceTrackName += $"T{trackEvent.IndexTrack,2:00} {mPTKEvent.Info}";
					break;
				case MetaEventType.ProgramName:
					mPTKEvent.Info = ((TextEvent)metaEvent).Text;
					ProgramName = ProgramName + mPTKEvent.Info + " ";
					break;
				case MetaEventType.TrackInstrumentName:
					mPTKEvent.Info = ((TextEvent)metaEvent).Text;
					if (!string.IsNullOrEmpty(TrackInstrumentName))
					{
						TrackInstrumentName += "\n";
					}
					TrackInstrumentName += $"T{trackEvent.IndexTrack,2:00} {mPTKEvent.Info}";
					break;
				case MetaEventType.TextEvent:
					mPTKEvent.Info = ((TextEvent)metaEvent).Text;
					TextEvent = TextEvent + mPTKEvent.Info + " ";
					break;
				case MetaEventType.Copyright:
					mPTKEvent.Info = ((TextEvent)metaEvent).Text;
					Copyright = Copyright + mPTKEvent.Info + " ";
					break;
				case MetaEventType.Lyric:
					mPTKEvent.Info = ((TextEvent)metaEvent).Text;
					TextEvent = TextEvent + mPTKEvent.Info + " ";
					break;
				case MetaEventType.Marker:
					mPTKEvent.Info = ((TextEvent)metaEvent).Text;
					TextEvent = TextEvent + mPTKEvent.Info + " ";
					break;
				}
				if (LogEvents && !string.IsNullOrEmpty(mPTKEvent.Info) && seek_ticks < 0)
				{
					Debug.Log(BuildInfoTrack(trackEvent) + $"Meta     {mPTKEvent.Meta,-15} '{mPTKEvent.Info}'");
				}
				break;
			}
			default:
				if (LogEvents && seek_ticks < 0)
				{
					Debug.Log(BuildInfoTrack(trackEvent) + $"Other    {trackEvent.Event.CommandCode,-15} Not handle by MPTK");
				}
				break;
			}
			return mPTKEvent;
		}

		public MPTKEvent.EnumLength NoteLength(MPTKEvent note)
		{
			if (midifile != null)
			{
				if (note.Length >= midifile.DeltaTicksPerQuarterNote * 4)
				{
					return MPTKEvent.EnumLength.Whole;
				}
				if (note.Length >= midifile.DeltaTicksPerQuarterNote * 2)
				{
					return MPTKEvent.EnumLength.Half;
				}
				if (note.Length >= midifile.DeltaTicksPerQuarterNote)
				{
					return MPTKEvent.EnumLength.Quarter;
				}
				if (note.Length >= midifile.DeltaTicksPerQuarterNote / 2)
				{
					return MPTKEvent.EnumLength.Eighth;
				}
			}
			return MPTKEvent.EnumLength.Sixteenth;
		}

		private void AnalyzeKeySignature(MetaEvent meta, TrackMidiEvent trackEvent = null, MPTKEvent mptkEvent = null)
		{
			KeySignatureEvent keySignatureEvent = (KeySignatureEvent)meta;
			MPTK_KeySigSharpsFlats = keySignatureEvent.SharpsFlats;
			MPTK_KeySigMajorMinor = keySignatureEvent.MajorMinor;
			if (mptkEvent != null)
			{
				mptkEvent.Value = MPTK_KeySigSharpsFlats;
				mptkEvent.Duration = MPTK_KeySigMajorMinor;
				mptkEvent.Info = $"SharpsFlats:{MPTK_KeySigSharpsFlats} MajorMinor:{MPTK_KeySigMajorMinor}";
			}
		}

		private void AnalyzeTimeSignature(MetaEvent meta, TrackMidiEvent trackEvent = null, MPTKEvent mptkEvent = null)
		{
			TimeSignatureEvent timeSignatureEvent = (TimeSignatureEvent)meta;
			MPTK_TimeSigNumerator = timeSignatureEvent.Numerator;
			MPTK_TimeSigDenominator = timeSignatureEvent.Denominator;
			MPTK_NumberBeatsMeasure = timeSignatureEvent.Numerator;
			MPTK_NumberQuarterBeat = Convert.ToInt32(Mathf.Pow(2f, timeSignatureEvent.Denominator));
			MPTK_TicksInMetronomeClick = timeSignatureEvent.TicksInMetronomeClick;
			MPTK_No32ndNotesInQuarterNote = timeSignatureEvent.No32ndNotesInQuarterNote;
			if (mptkEvent != null)
			{
				mptkEvent.Value = timeSignatureEvent.Numerator;
				mptkEvent.Duration = timeSignatureEvent.Denominator;
				mptkEvent.Info = $"Numerator:{timeSignatureEvent.Numerator} Denominator:{timeSignatureEvent.Denominator}";
			}
		}

		private string BuildInfoTrack(TrackMidiEvent e)
		{
			return $"[I:{e.IndexEvent:00000} A:{e.Event.AbsoluteTime:00000} D:{e.Event.DeltaTime:0000} R:{e.RealTime / 1000f:F2}] [Track:{e.IndexTrack:00} Channel:{e.Event.Channel - 1}] ";
		}

		public void DebugTrack()
		{
			int num = 0;
			foreach (IList<MidiEvent> @event in midifile.Events)
			{
				num++;
				foreach (MidiEvent item in @event)
				{
					string text = $"Track:{num} Channel:{item.Channel - 1,2:00} Command:{item.CommandCode} AbsoluteTime:{item.AbsoluteTime:0000000} ";
					if (item.CommandCode == MidiCommandCode.NoteOn)
					{
						NoteOnEvent noteOnEvent = (NoteOnEvent)item;
						text = ((noteOnEvent.OffEvent != null) ? (text + $" OffEvent.DeltaTimeChannel:{noteOnEvent.OffEvent.DeltaTime:0000.00} ") : (text + $" OffEvent null"));
					}
					Debug.Log(text);
				}
			}
		}

		public void DebugMidiSorted(List<TrackMidiEvent> midiSorted)
		{
			foreach (TrackMidiEvent item in midiSorted)
			{
				string text = $"Track:{item.IndexTrack} Channel:{item.Event.Channel - 1,2:00} Command:{item.Event.CommandCode} AbsoluteTime:{item.Event.AbsoluteTime:0000000} DeltaTime:{item.Event.DeltaTime:0000000} ";
				if (item.Event.CommandCode == MidiCommandCode.NoteOn)
				{
					NoteOnEvent noteOnEvent = (NoteOnEvent)item.Event;
					if (noteOnEvent.Velocity == 0)
					{
						text += $" Velocity 0";
					}
					text = ((noteOnEvent.OffEvent != null) ? (text + $" OffEvent.DeltaTimeChannel:{noteOnEvent.OffEvent.DeltaTime:0000.00} ") : (text + $" OffEvent null"));
				}
				Debug.Log(text);
			}
		}

		public bool MPTK_Load(MidiFileWriter2 mfw2)
		{
			Init();
			bool result = true;
			try
			{
				midifile = mfw2.MPTK_BuildNAudioMidi();
				List<TrackMidiEvent> list = ConvertFromMidiFileToTrackMidiEvent();
				if (list != null)
				{
					AnalyseTrackMidiEvent(list);
					MPTK_MidiEvents = list;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
				result = false;
			}
			return result;
		}
	}
}
