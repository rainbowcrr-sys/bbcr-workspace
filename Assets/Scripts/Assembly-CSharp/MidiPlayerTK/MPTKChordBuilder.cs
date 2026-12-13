using System.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MPTKChordBuilder
	{
		public enum Modifier3
		{
			Maj = 0,
			Min = 1,
			Dim = 2,
			DimHalf = 3,
			Aug = 4,
			Sus2 = 5,
			Sus4 = 6
		}

		public enum Modifier4
		{
			Maj6 = 0,
			Min6 = 1,
			Maj7 = 2,
			Min7 = 3
		}

		public int Tonic;

		public int Count;

		public int Degree;

		public int FromLib;

		public int Channel;

		public int Velocity;

		public long Duration;

		public long Delay;

		public long Arpeggio;

		public List<MPTKEvent> Events;

		private bool logChord;

		public MPTKChordBuilder(bool log = false)
		{
			logChord = log;
			Tonic = 48;
			Degree = 1;
			Count = 3;
			Duration = -1L;
			Channel = 0;
			Delay = 0L;
			Arpeggio = 0L;
			Velocity = 127;
		}

		private long Clamp(long val, long min, long max)
		{
			if (val <= max)
			{
				if (val >= min)
				{
					return val;
				}
				return min;
			}
			return max;
		}

		public void MPTK_BuildFromRange(MPTKRangeLib range = null)
		{
			if (range == null)
			{
				range = MPTKRangeLib.Range(0, logChord);
			}
			Tonic = Mathf.Clamp(Tonic, 0, 127);
			Count = Mathf.Clamp(Count, 2, 20);
			Degree = Mathf.Clamp(Degree, 1, 7);
			Velocity = Mathf.Clamp(Velocity, 0, 127);
			Duration = Clamp(Duration, -1L, 999999L);
			Delay = Clamp(Delay, 0L, 999999L);
			Arpeggio = Clamp(Arpeggio, 0L, 1000L);
			Events = new List<MPTKEvent>();
			for (int i = 0; i < Count; i++)
			{
				int num = Tonic + range[Degree - 1 + i * 2];
				if (num > 127)
				{
					break;
				}
				Events.Add(new MPTKEvent
				{
					Command = MPTKCommand.NoteOn,
					Value = num,
					Delay = Delay + Arpeggio * i,
					Channel = Channel,
					Duration = Duration,
					Velocity = Velocity
				});
			}
			if (!logChord)
			{
				return;
			}
			string text = $"Tonic:{HelperNoteLabel.LabelFromMidi(Tonic)} Degree:{Degree}";
			foreach (MPTKEvent @event in Events)
			{
				text = text + " " + HelperNoteLabel.LabelFromMidi(@event.Value);
			}
			Debug.Log(text);
		}

		public void MPTK_BuildFromLib(MPTKChordName chordName)
		{
			MPTK_BuildFromLib((int)chordName);
		}

		public void MPTK_BuildFromLib(int pindex)
		{
			int index = Mathf.Clamp(pindex, 0, MPTKChordLib.ChordCount - 1);
			MPTKChordLib mPTKChordLib = MPTKChordLib.Chords[index];
			Tonic = Mathf.Clamp(Tonic, 0, 127);
			Velocity = Mathf.Clamp(Velocity, 0, 127);
			Duration = Clamp(Duration, -1L, 999999L);
			Delay = Clamp(Delay, 0L, 999999L);
			Arpeggio = Clamp(Arpeggio, 0L, 1000L);
			Events = new List<MPTKEvent>();
			for (int i = 0; i < mPTKChordLib.Count; i++)
			{
				int value = Tonic + mPTKChordLib[i];
				Events.Add(new MPTKEvent
				{
					Command = MPTKCommand.NoteOn,
					Value = value,
					Delay = Delay + Arpeggio * i,
					Channel = Channel,
					Duration = Duration,
					Velocity = Velocity
				});
			}
			if (!logChord)
			{
				return;
			}
			string text = $"Tonic:{HelperNoteLabel.LabelFromMidi(Tonic)} Degree:{Degree}";
			foreach (MPTKEvent @event in Events)
			{
				text = text + " " + HelperNoteLabel.LabelFromMidi(@event.Value);
			}
			Debug.Log(text);
		}
	}
}
