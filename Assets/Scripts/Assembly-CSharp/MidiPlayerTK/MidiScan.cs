using System;
using System.Collections.Generic;
using System.Linq;
using MPTK.NAudio.Midi;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MidiScan
	{
		public static List<string> GeneralInfo(string pathfilename, bool withNoteOn, bool withNoteOff, bool withControlChange, bool withPatchChange, bool withAfterTouch, bool withMeta, bool withOthers)
		{
			List<string> list = new List<string>();
			try
			{
				MidiLoad midiLoad = new MidiLoad();
				midiLoad.KeepNoteOff = withNoteOff;
				midiLoad.MPTK_EnableChangeTempo = true;
				midiLoad.MPTK_Load(pathfilename);
				if (midiLoad != null)
				{
					list.Add($"Format: {midiLoad.midifile.FileFormat}");
					list.Add($"Tracks: {midiLoad.midifile.Tracks}");
					list.Add($"Events count: {midiLoad.MPTK_MidiEvents.Count()}");
					list.Add($"Duration: {midiLoad.MPTK_Duration} ({midiLoad.MPTK_Duration.TotalSeconds} seconds) {midiLoad.MPTK_TickLast} Ticks");
					list.Add($"Track Count: {midiLoad.MPTK_TrackCount}");
					list.Add($"Initial Tempo: {midiLoad.MPTK_InitialTempo:F2} BPM");
					list.Add($"Beats in a measure: {midiLoad.MPTK_NumberBeatsMeasure}");
					list.Add($"Quarters count in a beat:{midiLoad.MPTK_NumberQuarterBeat}");
					list.Add($"Ticks per Quarter Note: {midiLoad.midifile.DeltaTicksPerQuarterNote}");
					list.Add("");
					foreach (TrackMidiEvent mPTK_MidiEvent in midiLoad.MPTK_MidiEvents)
					{
						switch (mPTK_MidiEvent.Event.CommandCode)
						{
						case MidiCommandCode.NoteOn:
							if (withNoteOn)
							{
								NoteOnEvent noteOnEvent = (NoteOnEvent)mPTK_MidiEvent.Event;
								if (noteOnEvent.OffEvent != null)
								{
									list.Add(BuildInfoTrack(mPTK_MidiEvent) + $"NoteOn {noteOnEvent.NoteName,3} ({noteOnEvent.NoteNumber,3}) Len:{noteOnEvent.NoteLength,3} Vel:{noteOnEvent.Velocity,3}");
								}
								else if (withNoteOff)
								{
									list.Add(BuildInfoTrack(mPTK_MidiEvent) + $"NoteOff {noteOnEvent.NoteName,3} ({noteOnEvent.NoteNumber,3}) Len:{noteOnEvent.NoteLength,3} Vel:{noteOnEvent.Velocity,3} (from noteon)");
								}
							}
							break;
						case MidiCommandCode.NoteOff:
							if (withNoteOff)
							{
								NoteEvent noteEvent2 = (NoteEvent)mPTK_MidiEvent.Event;
								list.Add(BuildInfoTrack(mPTK_MidiEvent) + $"NoteOff {noteEvent2.NoteName,3} ({noteEvent2.NoteNumber,3}) Vel:{noteEvent2.Velocity,3}");
							}
							break;
						case MidiCommandCode.PitchWheelChange:
							if (withOthers)
							{
								PitchWheelChangeEvent pitchWheelChangeEvent = (PitchWheelChangeEvent)mPTK_MidiEvent.Event;
								list.Add(BuildInfoTrack(mPTK_MidiEvent) + $"PitchWheelChange {pitchWheelChangeEvent.Pitch,3}");
							}
							break;
						case MidiCommandCode.KeyAfterTouch:
							if (withAfterTouch)
							{
								NoteEvent noteEvent = (NoteEvent)mPTK_MidiEvent.Event;
								list.Add(BuildInfoTrack(mPTK_MidiEvent) + $"KeyAfterTouch {noteEvent.NoteName} ({noteEvent.NoteNumber}) Pressure:{noteEvent.Velocity}");
							}
							break;
						case MidiCommandCode.ChannelAfterTouch:
							if (withAfterTouch)
							{
								ChannelAfterTouchEvent channelAfterTouchEvent = (ChannelAfterTouchEvent)mPTK_MidiEvent.Event;
								list.Add(BuildInfoTrack(mPTK_MidiEvent) + $"ChannelAfterTouch Pressure:{channelAfterTouchEvent.AfterTouchPressure}");
							}
							break;
						case MidiCommandCode.ControlChange:
							if (withControlChange)
							{
								ControlChangeEvent controlChangeEvent = (ControlChangeEvent)mPTK_MidiEvent.Event;
								list.Add(BuildInfoTrack(mPTK_MidiEvent) + $"ControlChange  0x{(MPTKController)controlChangeEvent.Controller:X}/{(MPTKController)controlChangeEvent.Controller} {controlChangeEvent.ControllerValue}");
							}
							break;
						case MidiCommandCode.PatchChange:
							if (withPatchChange)
							{
								PatchChangeEvent patchChangeEvent = (PatchChangeEvent)mPTK_MidiEvent.Event;
								list.Add(BuildInfoTrack(mPTK_MidiEvent) + $"PatchChange {patchChangeEvent.Patch} {PatchChangeEvent.GetPatchName(patchChangeEvent.Patch)}");
							}
							break;
						case MidiCommandCode.MetaEvent:
							if (withMeta)
							{
								MetaEvent metaEvent = (MetaEvent)mPTK_MidiEvent.Event;
								switch (metaEvent.MetaEventType)
								{
								case MetaEventType.SetTempo:
								{
									TempoEvent tempoEvent = (TempoEvent)metaEvent;
									list.Add(BuildInfoTrack(mPTK_MidiEvent) + $"SetTempo Tempo:{Math.Round(tempoEvent.Tempo, 0)} MicrosecondsPerQuarterNote:{tempoEvent.MicrosecondsPerQuarterNote}");
									break;
								}
								case MetaEventType.TimeSignature:
								{
									TimeSignatureEvent timeSignatureEvent = (TimeSignatureEvent)metaEvent;
									list.Add(BuildInfoTrack(mPTK_MidiEvent) + "TimeSignature " + $"Numerator (beats per measure):{timeSignatureEvent.Numerator} " + $"Denominator:{timeSignatureEvent.Denominator} - " + $"Beat per quarter:{Convert.ToInt32(Mathf.Pow(2f, timeSignatureEvent.Denominator))}");
									break;
								}
								case MetaEventType.KeySignature:
								{
									KeySignatureEvent keySignatureEvent = (KeySignatureEvent)metaEvent;
									list.Add(BuildInfoTrack(mPTK_MidiEvent) + "KeySignature " + $"SharpsFlats:{keySignatureEvent.SharpsFlats} " + $"MajorMinor:{keySignatureEvent.MajorMinor}");
									break;
								}
								default:
								{
									string text = ((metaEvent is TextEvent) ? (" '" + ((TextEvent)metaEvent).Text + "'") : "");
									list.Add(BuildInfoTrack(mPTK_MidiEvent) + metaEvent.MetaEventType.ToString() + text);
									break;
								}
								}
							}
							break;
						default:
							if (withOthers)
							{
								list.Add(BuildInfoTrack(mPTK_MidiEvent) + $" {mPTK_MidiEvent.Event.CommandCode} ({(int)mPTK_MidiEvent.Event.CommandCode})");
							}
							break;
						}
					}
				}
				else
				{
					list.Add("Error reading midi file");
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return list;
		}

		public static void DebugMidiSorted(List<TrackMidiEvent> MidiSorted)
		{
			foreach (TrackMidiEvent item in MidiSorted)
			{
				Debug.Log($"[{item.Event.AbsoluteTime,5:00000}] [T:{item.IndexTrack,2:00} C:{item.Event.Channel - 1,2:00}] " + item.Event.ToString());
			}
		}

		private static string BuildInfoTrack(TrackMidiEvent e)
		{
			return $"[I:{e.IndexEvent:00000} A:{e.Event.AbsoluteTime:00000} D:{e.Event.DeltaTime:0000} R:{e.RealTime / 1000f:F2}] [T:{e.IndexTrack:00} C:{e.Event.Channel - 1:00}] ";
		}
	}
}
