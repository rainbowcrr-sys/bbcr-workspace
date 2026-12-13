using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;

namespace MidiPlayerTK
{
	[RequireComponent(typeof(AudioSource))]
	[HelpURL("https://paxstellar.fr/midi-file-player-detailed-view-2-2/")]
	public class MidiStreamPlayer : MidiSynth
	{
		private float localMaxDistance;

		public bool MPTK_LogChord;

		private int currentGammeIndex = -1;

		private MPTKRangeLib range;

		public string MPTK_RangeName
		{
			get
			{
				if (range == null)
				{
					return "Not set";
				}
				return range.Name;
			}
		}

		public int MPTK_RangeSelected
		{
			get
			{
				return currentGammeIndex;
			}
			set
			{
				if (currentGammeIndex != value)
				{
					currentGammeIndex = value;
					range = MPTKRangeLib.Range(currentGammeIndex, MPTK_LogChord);
				}
			}
		}

		private new void Awake()
		{
			base.Awake();
		}

		private new void Start()
		{
			MPTK_StartMidiStream();
		}

		public void MPTK_StartMidiStream()
		{
			try
			{
				MPTK_InitSynth();
				MPTK_EnablePresetDrum = true;
				base.Start();
				ThreadDestroyAllVoice();
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_PlayEvent(MPTKEvent evnt)
		{
			try
			{
				if (MidiPlayerGlobal.MPTK_SoundFontLoaded)
				{
					if (MPTK_CorePlayer)
					{
						lock (this)
						{
							QueueSynthCommand.Enqueue(new SynthCommand
							{
								Command = SynthCommand.enCmd.StartEvent,
								MidiEvent = evnt
							});
							return;
						}
					}
					Routine.RunCoroutine(TheadPlay(evnt), Segment.RealtimeUpdate);
				}
				else
				{
					Debug.LogWarningFormat("SoundFont not yet loaded, Midi Event cannot be processed Code:{0} Channel:{1}", evnt.Command, evnt.Channel);
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_PlayEvent(List<MPTKEvent> events)
		{
			try
			{
				if (MidiPlayerGlobal.MPTK_SoundFontLoaded)
				{
					if (MPTK_CorePlayer)
					{
						lock (this)
						{
							foreach (MPTKEvent @event in events)
							{
								QueueSynthCommand.Enqueue(new SynthCommand
								{
									Command = SynthCommand.enCmd.StartEvent,
									MidiEvent = @event
								});
							}
							return;
						}
					}
					Routine.RunCoroutine(TheadPlay(events), Segment.RealtimeUpdate);
				}
				else
				{
					Debug.LogWarningFormat("SoundFont not yet loaded, Midi Events cannot be processed");
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		private IEnumerator<float> TheadPlay(MPTKEvent evnt)
		{
			if (evnt != null)
			{
				try
				{
					MPTK_PlayDirectEvent(evnt);
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
			}
			yield return 0f;
		}

		private IEnumerator<float> TheadPlay(List<MPTKEvent> events)
		{
			if (events != null && events.Count > 0)
			{
				try
				{
					try
					{
						PlayEvents(events);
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
			}
			yield return 0f;
		}

		public void MPTK_StopEvent(MPTKEvent pnote)
		{
			if (!MPTK_CorePlayer)
			{
				StopEvent(pnote);
				return;
			}
			lock (this)
			{
				QueueSynthCommand.Enqueue(new SynthCommand
				{
					Command = SynthCommand.enCmd.StopEvent,
					MidiEvent = pnote
				});
			}
		}

		public void Update()
		{
			if (base.MPTK_Spatialize && localMaxDistance != base.MPTK_MaxDistance)
			{
				localMaxDistance = base.MPTK_MaxDistance;
				SetSpatialization();
				distanceToListener = MidiPlayerGlobal.MPTK_DistanceToListener(base.transform);
				_ = distanceToListener;
				_ = base.MPTK_MaxDistance;
			}
		}

		public void MPTK_PlayPitchWheelChange(int channel, float pitchWheel)
		{
			int value = (int)Mathf.Lerp(0f, 16383f, pitchWheel);
			MPTK_PlayEvent(new MPTKEvent
			{
				Command = MPTKCommand.PitchWheelChange,
				Value = value,
				Channel = channel
			});
		}

		public void MPTK_PlayPitchWheelSensitivity(int channel, int sensitivity)
		{
			sensitivity = Mathf.Clamp(sensitivity, 0, 24);
			MPTK_PlayEvent(new MPTKEvent
			{
				Command = MPTKCommand.ControlChange,
				Controller = MPTKController.RPN_MSB,
				Value = 0,
				Channel = channel
			});
			MPTK_PlayEvent(new MPTKEvent
			{
				Command = MPTKCommand.ControlChange,
				Controller = MPTKController.RPN_LSB,
				Value = 0,
				Channel = channel
			});
			MPTK_PlayEvent(new MPTKEvent
			{
				Command = MPTKCommand.ControlChange,
				Controller = MPTKController.DATA_ENTRY_MSB,
				Value = sensitivity,
				Channel = channel
			});
			MPTK_PlayEvent(new MPTKEvent
			{
				Command = MPTKCommand.ControlChange,
				Controller = MPTKController.DATA_ENTRY_LSB,
				Value = 0,
				Channel = channel
			});
		}

		public MPTKChordBuilder MPTK_PlayChordFromRange(MPTKChordBuilder chord)
		{
			try
			{
				if (MidiPlayerGlobal.MPTK_SoundFontLoaded)
				{
					chord.Channel = Mathf.Clamp(chord.Channel, 0, Channels.Length - 1);
					if (MPTK_RangeSelected < 0)
					{
						MPTK_RangeSelected = 0;
					}
					chord.MPTK_BuildFromRange(range);
					if (!MPTK_CorePlayer)
					{
						Routine.RunCoroutine(TheadPlay(chord.Events), Segment.RealtimeUpdate);
					}
					else
					{
						lock (this)
						{
							foreach (MPTKEvent @event in chord.Events)
							{
								QueueSynthCommand.Enqueue(new SynthCommand
								{
									Command = SynthCommand.enCmd.StartEvent,
									MidiEvent = @event
								});
							}
						}
					}
				}
				else
				{
					Debug.LogWarningFormat("SoundFont not yet loaded, Chord cannot be processed Tonic:{0} Degree:{1}", chord.Tonic, chord.Degree);
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return chord;
		}

		public MPTKChordBuilder MPTK_PlayChordFromLib(MPTKChordBuilder chord)
		{
			try
			{
				if (MidiPlayerGlobal.MPTK_SoundFontLoaded)
				{
					chord.Channel = Mathf.Clamp(chord.Channel, 0, Channels.Length - 1);
					chord.MPTK_BuildFromLib(chord.FromLib);
					if (!MPTK_CorePlayer)
					{
						Routine.RunCoroutine(TheadPlay(chord.Events), Segment.RealtimeUpdate);
					}
					else
					{
						lock (this)
						{
							foreach (MPTKEvent @event in chord.Events)
							{
								QueueSynthCommand.Enqueue(new SynthCommand
								{
									Command = SynthCommand.enCmd.StartEvent,
									MidiEvent = @event
								});
							}
						}
					}
				}
				else
				{
					Debug.LogWarningFormat("SoundFont not yet loaded, Chord cannot be processed Tonic:{0} Degree:{1}", chord.Tonic, chord.Degree);
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return chord;
		}

		public void MPTK_StopChord(MPTKChordBuilder chord)
		{
			if (chord.Events == null)
			{
				return;
			}
			foreach (MPTKEvent @event in chord.Events)
			{
				if (!MPTK_CorePlayer)
				{
					StopEvent(@event);
					continue;
				}
				lock (this)
				{
					QueueSynthCommand.Enqueue(new SynthCommand
					{
						Command = SynthCommand.enCmd.StopEvent,
						MidiEvent = @event
					});
				}
			}
		}
	}
}
