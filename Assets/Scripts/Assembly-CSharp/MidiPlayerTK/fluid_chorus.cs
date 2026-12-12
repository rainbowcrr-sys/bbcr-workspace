using System;
using UnityEngine;

namespace MidiPlayerTK
{
	public class fluid_chorus
	{
		public enum fluid_chorus_mod
		{
			FLUID_CHORUS_MOD_SINE = 0,
			FLUID_CHORUS_MOD_TRIANGLE = 1
		}

		public enum fluid_chorus_set_t
		{
			FLUID_CHORUS_SET_NR = 1,
			FLUID_CHORUS_SET_LEVEL = 2,
			FLUID_CHORUS_SET_SPEED = 4,
			FLUID_CHORUS_SET_DEPTH = 8,
			FLUID_CHORUS_SET_TYPE = 16,
			FLUID_CHORUS_SET_ALL = 31
		}

		private const int MAX_CHORUS = 99;

		private const int MAX_LEVEL = 10;

		private const float MIN_SPEED_HZ = 0.1f;

		private const int MAX_SPEED_HZ = 5;

		private const float SCALE_WET_WIDTH = 0.2f;

		private const float SCALE_WET = 1f;

		private const int MAX_SAMPLES = 2048;

		private const int LOW_MOD_DEPTH = 176;

		private const float HIGH_MOD_DEPTH = 1024f;

		private const float RANGE_MOD_DEPTH = 848f;

		private const int LOW_MOD_RATE = 5;

		private const int HIGH_MOD_RATE = 4;

		private const int RANGE_MOD_RATE = -1;

		private const int INTERP_SAMPLES_NBR = 1;

		private fluid_chorus_mod type;

		private float depth_ms;

		private float level;

		private float speed_Hz;

		private int number_blocks;

		private float sample_rate;

		private float width;

		private float wet1;

		private float wet2;

		private float[] line;

		private int size;

		private int line_in;

		private float center_pos_mod;

		private int mod_depth;

		private int index_rate;

		private int mod_rate;

		private int FLUID_BUFSIZE;

		private modulator[] mod;

		public fluid_chorus(float psample_rate, int bufsize)
		{
			FLUID_BUFSIZE = bufsize;
			sample_rate = psample_rate;
			mod = new modulator[99];
			for (int i = 0; i < 99; i++)
			{
				mod[i] = new modulator();
			}
			new_mod_delay_line(2048);
		}

		private void set_sinus_frequency(sinus_modulator mod, float freq, float sample_rate, float phase)
		{
			float num = (float)Math.PI * 2f * freq / sample_rate;
			mod.a1 = 2f * Mathf.Cos(num);
			float num2 = (float)Math.PI / 180f * phase;
			mod.buffer2 = Mathf.Sin(num2 - num);
			mod.buffer1 = Mathf.Sin(num2);
			mod.reset_buffer2 = Mathf.Sin((float)Math.PI / 2f - num);
		}

		private float get_mod_sinus(sinus_modulator mod)
		{
			float num = mod.a1 * mod.buffer1 - mod.buffer2;
			mod.buffer2 = mod.buffer1;
			if (num >= 1f)
			{
				num = 1f;
				mod.buffer2 = mod.reset_buffer2;
			}
			if (num <= -1f)
			{
				num = -1f;
				mod.buffer2 = 0f - mod.reset_buffer2;
			}
			mod.buffer1 = num;
			return num;
		}

		private void set_triangle_frequency(triang_modulator mod, float freq, float sample_rate, float frac_phase)
		{
			if (freq <= 0f)
			{
				freq = 0.5f;
			}
			mod.freq = freq;
			float num = sample_rate / freq;
			mod.inc = 4f / num;
			mod.val = num * frac_phase * mod.inc;
			if (1f <= mod.val && mod.val < 3f)
			{
				mod.val = 2f - mod.val;
				mod.inc = 0f - mod.inc;
			}
			else if (3f <= mod.val)
			{
				mod.val -= 4f;
			}
		}

		private float get_mod_triang(triang_modulator mod)
		{
			mod.val += mod.inc;
			if (mod.val >= 1f)
			{
				mod.inc = 0f - mod.inc;
				return 1f;
			}
			if (mod.val <= -1f)
			{
				mod.inc = 0f - mod.inc;
				return -1f;
			}
			return mod.val;
		}

		private float get_mod_delay(modulator mod)
		{
			if (index_rate >= mod_rate)
			{
				float num = ((type != fluid_chorus_mod.FLUID_CHORUS_MOD_SINE) ? (center_pos_mod + get_mod_triang(mod.triang) * (float)mod_depth) : (center_pos_mod + get_mod_sinus(mod.sinus) * (float)mod_depth));
				int num2;
				if (num >= 0f)
				{
					num2 = (int)num;
					if ((mod.line_out = num2) >= size)
					{
						mod.line_out -= size;
					}
				}
				else
				{
					num2 = (int)(num - 1f);
					mod.line_out = num2 + size;
				}
				mod.frac_pos_mod = num - (float)num2;
			}
			float num3 = line[mod.line_out];
			if (++mod.line_out >= size)
			{
				mod.line_out -= size;
			}
			return mod.buffer = num3 + mod.frac_pos_mod * (line[mod.line_out] - mod.buffer);
		}

		private void set_center_position()
		{
			mod_rate = 5;
			if (mod_depth > 176)
			{
				int num = mod_depth - 176;
				mod_rate += (int)((float)(num * -1) / 848f);
			}
			int num2 = line_in - (1 + mod_depth);
			if (num2 < 0)
			{
				num2 += size;
			}
			center_pos_mod = num2;
			index_rate = mod_rate;
		}

		private bool new_mod_delay_line(int delay_length)
		{
			if (delay_length < 1)
			{
				return false;
			}
			mod_depth = 0;
			size = delay_length + 1;
			line = new float[size];
			fluid_chorus_reset();
			line_in = 0;
			set_center_position();
			return true;
		}

		private void fluid_chorus_reset()
		{
			for (int i = 0; i < size; i++)
			{
				line[i] = 0f;
			}
			modulator[] array = mod;
			foreach (modulator obj in array)
			{
				obj.buffer = 0f;
				obj.frac_pos_mod = 0f;
			}
		}

		public void fluid_chorus_set(int set, int nr, float plevel, float speed, float pdepth_ms, fluid_chorus_mod ptype, float pwidth)
		{
			if ((set & 1) != 0)
			{
				number_blocks = nr;
			}
			if ((set & 2) != 0)
			{
				level = plevel;
			}
			if ((set & 4) != 0)
			{
				speed_Hz = speed;
			}
			if ((set & 8) != 0)
			{
				depth_ms = pdepth_ms;
			}
			if ((set & 0x10) != 0)
			{
				type = ptype;
			}
			if (number_blocks < 0)
			{
				Debug.Log("chorus: number blocks must be >=0! Setting value to 0.");
				number_blocks = 0;
			}
			else if (number_blocks > 99)
			{
				Debug.LogFormat("chorus: number blocks larger than max. allowed! Setting value to {0}.", 99);
				number_blocks = 99;
			}
			if (speed_Hz < 0.1f)
			{
				Debug.LogFormat("chorus: speed is too low (min {0})! Setting value to min.", 0.1f);
				speed_Hz = 0.1f;
			}
			else if (speed_Hz > 5f)
			{
				Debug.LogFormat("chorus: speed must be below {0} Hz! Setting value to max.", 5.0);
				speed_Hz = 5f;
			}
			if (depth_ms < 0f)
			{
				Debug.Log("chorus: depth must be positive! Setting value to 0.");
				depth_ms = 0f;
			}
			if (level < 0f)
			{
				Debug.Log("chorus: level must be positive! Setting value to 0.");
				level = 0f;
			}
			else if (level > 10f)
			{
				Debug.Log("chorus: level must be < 10. A reasonable level is << 1! Setting it to 0.1.");
				level = 0.1f;
			}
			mod_depth = (int)((double)depth_ms / 1000.0 * (double)sample_rate);
			if (mod_depth > 2048)
			{
				Debug.LogFormat("chorus: Too high depth. Setting it to max ({0}).", 2048);
				mod_depth = 2048;
				depth_ms = (float)(mod_depth * 1000) / sample_rate;
			}
			mod_depth /= 2;
			set_center_position();
			for (int i = 0; i < number_blocks; i++)
			{
				set_sinus_frequency(mod[i].sinus, speed_Hz * (float)mod_rate, sample_rate, 360f / (float)number_blocks * (float)i);
				set_triangle_frequency(mod[i].triang, speed_Hz * (float)mod_rate, sample_rate, (float)i / (float)number_blocks);
			}
			width = pwidth;
			float num = level;
			if (number_blocks > 1)
			{
				num /= 1f + width * 0.2f;
				wet1 = num * (width / 2f + 0.5f);
				wet2 = num * ((1f - width) / 2f);
			}
			else if (width == 0f)
			{
				wet1 = (wet2 = num);
			}
			else
			{
				wet1 = num;
				wet2 = 0f - num;
			}
		}

		public void fluid_chorus_processmix(float[] inp, float[] left_out, float[] right_out)
		{
			for (int i = 0; i < FLUID_BUFSIZE; i++)
			{
				float num = 0f;
				float num3;
				float num2 = (num3 = 0f);
				index_rate++;
				int j;
				for (j = 0; j < number_blocks; j++)
				{
					num = get_mod_delay(mod[j]);
					if ((j & 1) == 1)
					{
						num3 += num;
					}
					else
					{
						num2 += num;
					}
				}
				if (index_rate >= mod_rate)
				{
					index_rate = 0;
					if ((center_pos_mod += mod_rate) >= (float)size)
					{
						center_pos_mod -= size;
					}
				}
				if ((j & 1) == 1 && j > 2)
				{
					num3 += num;
				}
				left_out[i] += num2 * wet1 + num3 * wet2;
				right_out[i] += num3 * wet1 + num2 * wet2;
				line[line_in] = inp[i];
				if (++line_in >= size)
				{
					line_in -= size;
				}
			}
		}
	}
}
