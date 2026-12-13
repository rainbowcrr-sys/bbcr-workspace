namespace MidiPlayerTK
{
	public class mptk_channel
	{
		public bool enabled;

		public float volume;

		public int forcedPreset;

		public int forcedBank;

		public int lastPreset;

		public int lastBank;

		public int count;

		public mptk_channel(MidiSynth psynth, int pchanum)
		{
			enabled = true;
			volume = 1f;
			count = 0;
			forcedPreset = -1;
			forcedBank = -1;
		}
	}
}
