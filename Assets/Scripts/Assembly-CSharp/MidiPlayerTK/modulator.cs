namespace MidiPlayerTK
{
	public class modulator
	{
		public int line_out;

		public sinus_modulator sinus;

		public triang_modulator triang;

		public float frac_pos_mod;

		public float buffer;

		public modulator()
		{
			sinus = new sinus_modulator();
			triang = new triang_modulator();
		}
	}
}
