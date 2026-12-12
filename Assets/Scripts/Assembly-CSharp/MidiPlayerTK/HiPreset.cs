namespace MidiPlayerTK
{
	public class HiPreset
	{
		public int ItemId;

		public string Name;

		public int Bank;

		public int Num;

		public uint Libr;

		public uint Genre;

		public uint Morph;

		public HiZone GlobalZone;

		public HiZone[] Zone;

		public string Description()
		{
			return $" {Num,3:000} {Name}";
		}
	}
}
