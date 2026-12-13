namespace MidiPlayerTK
{
	public class HiGen
	{
		public fluid_gen_type type;

		public fluid_gen_flags flags;

		public float Val;

		public float Mod;

		public HiGenAmount Amount;

		public static void fluid_gen_init(HiGen[] gens, fluid_channel channel)
		{
			fluid_gen_info.fluid_gen_set_default_values(gens);
		}

		public override string ToString()
		{
			return $"Gen {type} flags:{flags} val:{Val} mod:{Mod}";
		}
	}
}
