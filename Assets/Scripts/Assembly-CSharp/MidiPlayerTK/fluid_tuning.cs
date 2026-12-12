namespace MidiPlayerTK
{
	public class fluid_tuning
	{
		public string name;

		public int bank;

		public int prog;

		public float[] pitch;

		public fluid_tuning(string pname, int pbank, int pprog)
		{
			name = pname;
			bank = pbank;
			prog = pprog;
			pitch = new float[128];
			for (int i = 0; i < 128; i++)
			{
				pitch[i] = (float)i * 100f;
			}
		}

		private void fluid_tuning_set_name(string pname)
		{
			name = pname;
		}

		private static string fluid_tuning_get_name(fluid_tuning tuning)
		{
			return tuning.name;
		}

		private void fluid_tuning_set_key(int key, float ppitch)
		{
			pitch[key] = ppitch;
		}

		private void fluid_tuning_set_octave(float[] pitch_deriv)
		{
			for (int i = 0; i < 128; i++)
			{
				pitch[i] = (float)i * 100f + pitch_deriv[i % 12];
			}
		}

		private void fluid_tuning_set_all(float[] ppitch)
		{
			for (int i = 0; i < 128; i++)
			{
				pitch[i] = ppitch[i];
			}
		}

		private void fluid_tuning_set_pitch(int key, float ppitch)
		{
			if (key >= 0 && key < 128)
			{
				pitch[key] = ppitch;
			}
		}
	}
}
