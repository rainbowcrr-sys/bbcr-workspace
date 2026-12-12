namespace MidiPlayerTK
{
	public class fluid_env_data
	{
		public uint count;

		public float coeff;

		public float incr;

		public float min;

		public float max;

		public override string ToString()
		{
			return $"count:{count} coeff:{coeff} incr:{incr} min:{min} max:{max}";
		}
	}
}
