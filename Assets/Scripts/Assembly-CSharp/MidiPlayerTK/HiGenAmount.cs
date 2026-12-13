namespace MidiPlayerTK
{
	public class HiGenAmount
	{
		public ushort Uword;

		public short Sword
		{
			get
			{
				return (short)Uword;
			}
			set
			{
				Uword = (ushort)value;
			}
		}

		public byte Lo
		{
			get
			{
				return (byte)(Uword & 0xFF);
			}
			set
			{
				Uword &= 65280;
				Uword += value;
			}
		}

		public byte Hi
		{
			get
			{
				return (byte)((Uword & 0xFF00) >> 8);
			}
			set
			{
				Uword &= 255;
				Uword += (ushort)(value << 8);
			}
		}
	}
}
