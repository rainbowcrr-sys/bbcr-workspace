namespace MidiPlayerTK
{
	public class HiZone
	{
		public int ItemId;

		public int Index;

		public int KeyLo;

		public int KeyHi;

		public int VelLo;

		public int VelHi;

		public HiGen[] gens;

		public HiMod[] mods;

		public HiZone()
		{
			Index = -1;
			KeyLo = 0;
			KeyHi = 128;
			VelLo = 0;
			VelHi = 128;
		}
	}
}
