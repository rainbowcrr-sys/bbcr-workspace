namespace MidiPlayerTK
{
	public class fluid_gen_info
	{
		public int num;

		public int init;

		public int nrpn_scale;

		public float min;

		public float max;

		public float def;

		public bool RealTimeChange;

		public string Description;

		public static fluid_gen_info[] FluidGenInfo = new fluid_gen_info[60]
		{
			new fluid_gen_info(0, 1, 1, 0f, 1E+10f, 0f, preplace: false, ""),
			new fluid_gen_info(1, 1, 1, -1E+10f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(2, 1, 1, -1E+10f, 1E+10f, 0f, preplace: false, ""),
			new fluid_gen_info(3, 1, 1, -1E+10f, 1E+10f, 0f, preplace: false, ""),
			new fluid_gen_info(4, 0, 1, 0f, 1E+10f, 0f, preplace: false, ""),
			new fluid_gen_info(5, 1, 2, -12000f, 12000f, 0f, preplace: true, "Modulation LFO to pitch"),
			new fluid_gen_info(6, 1, 2, -12000f, 12000f, 0f, preplace: true, "Vibrato LFO to pitch"),
			new fluid_gen_info(7, 1, 2, -12000f, 12000f, 0f, preplace: true, "Modulation envelope to pitch"),
			new fluid_gen_info(8, 1, 2, 1500f, 13500f, 13500f, preplace: true, "Filter Cutoff"),
			new fluid_gen_info(9, 1, 1, 0f, 9600f, 0f, preplace: true, "Filter Extrem Q"),
			new fluid_gen_info(10, 1, 2, -12000f, 12000f, 0f, preplace: true, "Modulation LFO to filter cutoff"),
			new fluid_gen_info(11, 1, 2, -12000f, 12000f, 0f, preplace: true, "Modulation envelope to filter cutoff"),
			new fluid_gen_info(12, 0, 1, -1E+10f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(13, 1, 1, -960f, 960f, 0f, preplace: true, "Modulation LFO to volume"),
			new fluid_gen_info(14, 0, 0, 0f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(15, 1, 1, 0f, 1000f, 0f, preplace: true, "Chorus send amount"),
			new fluid_gen_info(16, 1, 1, 0f, 1000f, 0f, preplace: true, "Reverb send amount"),
			new fluid_gen_info(17, 1, 1, -500f, 500f, 0f, preplace: true, "Stereo panning"),
			new fluid_gen_info(18, 0, 0, 0f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(19, 0, 0, 0f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(20, 0, 0, 0f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(21, 1, 2, -12000f, 5000f, -12000f, preplace: true, "Modulation LFO delay"),
			new fluid_gen_info(22, 1, 4, -16000f, 4500f, 0f, preplace: true, "Modulation LFO frequency"),
			new fluid_gen_info(23, 1, 2, -12000f, 5000f, -12000f, preplace: true, "Vibrato LFO delay"),
			new fluid_gen_info(24, 1, 4, -16000f, 4500f, 0f, preplace: true, "Vibrato LFO frequency"),
			new fluid_gen_info(25, 1, 2, -12000f, 5000f, -12000f, preplace: true, "Modulation envelope delay"),
			new fluid_gen_info(26, 1, 2, -12000f, 8000f, -12000f, preplace: true, "Modulation envelope attack"),
			new fluid_gen_info(27, 1, 2, -12000f, 5000f, -12000f, preplace: true, "Modulation envelope hold"),
			new fluid_gen_info(28, 1, 2, -12000f, 8000f, -12000f, preplace: true, "Modulation envelope decay"),
			new fluid_gen_info(29, 0, 1, 0f, 1000f, 0f, preplace: true, "Modulation envelope sustain"),
			new fluid_gen_info(30, 1, 2, -12000f, 8000f, -12000f, preplace: true, "Modulation envelope release"),
			new fluid_gen_info(31, 0, 1, -1200f, 1200f, 0f, preplace: false, ""),
			new fluid_gen_info(32, 0, 1, -1200f, 1200f, 0f, preplace: false, ""),
			new fluid_gen_info(33, 1, 2, -12000f, 5000f, -12000f, preplace: true, "Volume envelope delay"),
			new fluid_gen_info(34, 1, 2, -12000f, 8000f, -12000f, preplace: true, "Volume envelope attack"),
			new fluid_gen_info(35, 1, 2, -12000f, 5000f, -12000f, preplace: true, "Volume envelope hold"),
			new fluid_gen_info(36, 1, 2, -12000f, 8000f, -12000f, preplace: true, "Volume envelope decay"),
			new fluid_gen_info(37, 0, 1, 0f, 1440f, 0f, preplace: true, "Volume envelope sustain"),
			new fluid_gen_info(38, 1, 2, -12000f, 8000f, -12000f, preplace: true, "Volume envelope release"),
			new fluid_gen_info(39, 0, 1, -1200f, 1200f, 0f, preplace: false, ""),
			new fluid_gen_info(40, 0, 1, -1200f, 1200f, 0f, preplace: false, ""),
			new fluid_gen_info(41, 0, 0, 0f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(42, 0, 0, 0f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(43, 0, 0, 0f, 127f, 0f, preplace: false, ""),
			new fluid_gen_info(44, 0, 0, 0f, 127f, 0f, preplace: false, ""),
			new fluid_gen_info(45, 0, 1, -1E+10f, 1E+10f, 0f, preplace: false, ""),
			new fluid_gen_info(46, 1, 0, 0f, 127f, -1f, preplace: false, ""),
			new fluid_gen_info(47, 1, 1, 0f, 127f, -1f, preplace: false, ""),
			new fluid_gen_info(48, 1, 1, 0f, 1440f, 0f, preplace: true, "Volume attenuation"),
			new fluid_gen_info(49, 0, 0, 0f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(50, 0, 1, -1E+10f, 1E+10f, 0f, preplace: false, ""),
			new fluid_gen_info(51, 0, 1, -120f, 120f, 0f, preplace: true, "Coarse tuning"),
			new fluid_gen_info(52, 0, 1, -99f, 99f, 0f, preplace: true, "Fine tuning"),
			new fluid_gen_info(53, 0, 0, 0f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(54, 0, 0, 0f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(55, 0, 0, 0f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(56, 0, 1, 0f, 1200f, 100f, preplace: false, ""),
			new fluid_gen_info(57, 0, 0, 0f, 0f, 0f, preplace: false, ""),
			new fluid_gen_info(58, 1, 0, 0f, 127f, -1f, preplace: false, ""),
			new fluid_gen_info(59, 1, 0, 0f, 127f, 0f, preplace: false, "")
		};

		public fluid_gen_info()
		{
		}

		public fluid_gen_info(int pnum, int pinit, int pscale, float pmin, float pmax, float pdef, bool preplace, string pinfo)
		{
			num = pnum;
			init = pinit;
			nrpn_scale = pscale;
			min = pmin;
			max = pmax;
			def = pdef;
			RealTimeChange = preplace;
			Description = pinfo;
		}

		public static void fluid_gen_set_default_values(HiGen[] gens)
		{
			for (int i = 0; i < gens.Length; i++)
			{
				gens[i].flags = fluid_gen_flags.GEN_UNUSED;
				gens[i].Mod = 0f;
				gens[i].Val = FluidGenInfo[i].def;
			}
		}

		public void fluid_gen_set_default_values()
		{
		}
	}
}
