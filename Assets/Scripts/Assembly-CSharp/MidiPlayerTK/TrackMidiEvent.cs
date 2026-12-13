using MPTK.NAudio.Midi;

namespace MidiPlayerTK
{
	public class TrackMidiEvent
	{
		public int IndexTrack;

		public int IndexEvent;

		public long AbsoluteQuantize;

		public float RealTime;

		public MidiEvent Event;
	}
}
