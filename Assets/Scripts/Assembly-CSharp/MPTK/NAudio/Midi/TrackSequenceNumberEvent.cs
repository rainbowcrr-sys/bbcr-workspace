using System.IO;

namespace MPTK.NAudio.Midi
{
	public class TrackSequenceNumberEvent : MetaEvent
	{
		private ushort sequenceNumber;

		public TrackSequenceNumberEvent(ushort sequenceNumber)
		{
			this.sequenceNumber = sequenceNumber;
		}

		public TrackSequenceNumberEvent(BinaryReader br, int length)
		{
			if (length == 2)
			{
				sequenceNumber = (ushort)((br.ReadByte() << 8) + br.ReadByte());
				return;
			}
			br.ReadBytes(2);
			sequenceNumber = 0;
		}

		public override MidiEvent Clone()
		{
			return (TrackSequenceNumberEvent)MemberwiseClone();
		}

		public override string ToString()
		{
			return $"{base.ToString()} {sequenceNumber}";
		}

		public override void Export(ref long absoluteTime, BinaryWriter writer)
		{
			base.Export(ref absoluteTime, writer);
			writer.Write((byte)((sequenceNumber >> 8) & 0xFF));
			writer.Write((byte)(sequenceNumber & 0xFF));
		}
	}
}
