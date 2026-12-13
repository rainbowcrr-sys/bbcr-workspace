using System;
using UnityEngine;

namespace MidiPlayerTK
{
	public class fluid_revmodel
	{
		public enum fluid_revmodel_set_t
		{
			FLUID_REVMODEL_SET_ROOMSIZE = 1,
			FLUID_REVMODEL_SET_DAMPING = 2,
			FLUID_REVMODEL_SET_WIDTH = 4,
			FLUID_REVMODEL_SET_LEVEL = 8,
			FLUID_REVMODEL_SET_ALL = 15
		}

		public class fdn_delay_lpf
		{
			public float buffer;

			public float b0;

			public float a1;

			public void set_fdn_delay_lpf(float pb0, float pa1)
			{
				b0 = pb0;
				a1 = pa1;
			}
		}

		public class delay_line
		{
			public float[] line;

			public int size;

			public int line_in;

			public int line_out;

			public fdn_delay_lpf damping;

			public delay_line()
			{
				damping = new fdn_delay_lpf();
			}

			public void clear_delay_line()
			{
				for (int i = 0; i < size; i++)
				{
					line[i] = 0f;
				}
			}
		}

		public class sinus_modulator
		{
			public float a1;

			public float buffer1;

			public float buffer2;

			public float reset_buffer2;

			public void set_mod_frequency(float freq, float sample_rate, float phase)
			{
				float num = (float)Math.PI * 2f * freq / sample_rate;
				a1 = 2f * Mathf.Cos(num);
				float num2 = (float)Math.PI / 180f * phase;
				buffer2 = Mathf.Sin(num2 - num);
				buffer1 = Mathf.Sin(num2);
				reset_buffer2 = Mathf.Sin((float)Math.PI / 2f - num);
			}

			public float get_mod_sinus()
			{
				float num = a1 * buffer1 - buffer2;
				buffer2 = buffer1;
				if (num >= 1f)
				{
					num = 1f;
					buffer2 = reset_buffer2;
				}
				if (num <= -1f)
				{
					num = -1f;
					buffer2 = 0f - reset_buffer2;
				}
				buffer1 = num;
				return num;
			}
		}

		public class mod_delay_line
		{
			public delay_line dl;

			public sinus_modulator mod;

			private float center_pos_mod;

			private int mod_depth;

			private int index_rate;

			private int mod_rate;

			private float frac_pos_mod;

			private float buffer;

			public mod_delay_line()
			{
				dl = new delay_line();
				mod = new sinus_modulator();
			}

			public bool set_mod_delay_line(int delay_length, int pmod_depth, int pmod_rate)
			{
				if (delay_length < 1)
				{
					return false;
				}
				if (pmod_depth >= delay_length)
				{
					Debug.Log("fdn reverb: modulation depth has been limited");
					pmod_depth = delay_length - 1;
				}
				mod_depth = pmod_depth;
				dl.size = delay_length + pmod_depth + 1;
				dl.line = new float[dl.size];
				dl.clear_delay_line();
				dl.line_in = 0;
				dl.line_out = dl.line_in + 1;
				dl.damping.buffer = 0f;
				mod_rate = 1;
				if (pmod_rate > dl.size)
				{
					Debug.Log("fdn reverb: modulation rate is out of range");
				}
				else
				{
					mod_rate = pmod_rate;
				}
				center_pos_mod = 1f + (float)mod_depth;
				index_rate = mod_rate;
				buffer = 0f;
				frac_pos_mod = 0f;
				return true;
			}

			public int get_mod_delay_line_length()
			{
				return dl.size - mod_depth - 1;
			}

			public float get_mod_delay()
			{
				if (++index_rate >= mod_rate)
				{
					index_rate = 0;
					float num = center_pos_mod + mod.get_mod_sinus() * (float)mod_depth;
					int num2;
					if (num >= 0f)
					{
						num2 = (int)num;
						if ((dl.line_out = num2) >= dl.size)
						{
							dl.line_out -= dl.size;
						}
					}
					else
					{
						num2 = (int)(num - 1f);
						dl.line_out = num2 + dl.size;
					}
					frac_pos_mod = num - (float)num2;
					if ((center_pos_mod += mod_rate) >= (float)dl.size)
					{
						center_pos_mod -= dl.size;
					}
				}
				float num3 = dl.line[dl.line_out];
				if (++dl.line_out >= dl.size)
				{
					dl.line_out -= dl.size;
				}
				return buffer = num3 + frac_pos_mod * (dl.line[dl.line_out] - buffer);
			}
		}

		public class fluid_late
		{
			public float samplerate;

			public float tone_buffer;

			public float b1;

			public float b2;

			public mod_delay_line[] mod_delay_lines;

			public float[] out_left_gain;

			public float[] out_right_gain;

			public fluid_late()
			{
				mod_delay_lines = new mod_delay_line[8];
				for (int i = 0; i < 8; i++)
				{
					mod_delay_lines[i] = new mod_delay_line();
				}
				out_left_gain = new float[8];
				out_right_gain = new float[8];
			}

			public void update_rev_time_damping(float proomsize, float pdamp)
			{
				float num = 1f / samplerate;
				int mod_delay_line_length = mod_delay_lines[7].get_mod_delay_line_length();
				float num2 = Mathf.Pow(10f, (float)(-3 * mod_delay_line_length) / 12.5f * num);
				float num3 = Mathf.Pow(10f, (float)(-3 * mod_delay_line_length) / 0.7f * num);
				float f = num3 + proomsize * (num2 - num3);
				float num4 = -6.9077554f * (float)mod_delay_line_length * num / Mathf.Log(f);
				float num5 = 1f * pdamp;
				float num6 = 1f / (1f - num5 / (0.25f * Mathf.Log(f)));
				float num7 = Mathf.Sqrt(num6);
				float num8 = (1f - num7) / (1f + num7);
				b1 = 1f / (1f - num8);
				b2 = num8 * b1;
				tone_buffer = 0f;
				for (int i = 0; i < 8; i++)
				{
					mod_delay_line_length = mod_delay_lines[i].get_mod_delay_line_length();
					float num9 = Mathf.Pow(10f, -3f * (float)mod_delay_line_length * num / num4);
					float num10 = 0.25f * Mathf.Log(num9) * (1f - 1f / num6);
					mod_delay_lines[i].dl.damping.set_fdn_delay_lpf(num9 * (1f - num10), 0f - num10);
				}
			}

			public void update_stereo_coefficient(float wet1)
			{
				for (int i = 0; i < 8; i++)
				{
					float num = wet1;
					if ((i & 1) != 0)
					{
						num = 0f - wet1;
					}
					out_left_gain[i] = num;
					num = wet1;
					if ((i & 2) != 0)
					{
						num = 0f - wet1;
					}
					out_right_gain[i] = num;
				}
			}

			public bool create_mod_delay_lines(float sample_rate)
			{
				int[] array = new int[8] { 601, 691, 773, 839, 919, 997, 1061, 1093 };
				float num = 2f;
				float num2 = 4f;
				if (sample_rate > 44100f)
				{
					float num3 = sample_rate / 44100f;
					num *= num3;
					num2 *= num3;
				}
				for (int i = 0; i < 8; i++)
				{
					if (!mod_delay_lines[i].set_mod_delay_line((int)((float)array[i] * num), (int)num2, 50))
					{
						return false;
					}
					mod_delay_lines[i].mod.set_mod_frequency(50f, samplerate, 45f * (float)i);
				}
				return true;
			}

			public bool create_fluid_rev_late(float psample_rate)
			{
				samplerate = psample_rate;
				if (!create_mod_delay_lines(psample_rate))
				{
					return false;
				}
				return true;
			}
		}

		private int FLUID_BUFSIZE;

		private const int NBR_DELAYS = 8;

		private const float DC_OFFSET = 0f;

		private const float SCALE_WET_WIDTH = 0.2f;

		private const float FIXED_GAIN = 0.1f;

		private const float SCALE_WET = 5f;

		private const float MIN_DC_REV_TIME = 0.7f;

		private const float MAX_DC_REV_TIME = 12.5f;

		private const float RANGE_REV_TIME = 11.8f;

		private const int MOD_DEPTH = 4;

		private const int MOD_RATE = 50;

		private const float MOD_FREQ = 1f;

		private const int INTERP_SAMPLES_NBR = 1;

		private const float MOD_PHASE = 45f;

		private const float FLUID_M_LN10 = 2.3025851f;

		private const float FDN_MATRIX_FACTOR = -0.25f;

		private float roomsize;

		private float damp;

		private float level;

		private float wet1;

		private float wet2;

		private float width;

		public fluid_late late;

		private float[] delay_out = new float[8];

		public float Roomsize
		{
			get
			{
				return roomsize;
			}
			set
			{
				roomsize = Mathf.Clamp(value, 0f, 1f);
				fluid_revmodel_update();
			}
		}

		public float Damp
		{
			get
			{
				return damp;
			}
			set
			{
				damp = Mathf.Clamp(value, 0f, 1f);
				fluid_revmodel_update();
			}
		}

		public float Level
		{
			get
			{
				return level;
			}
			set
			{
				level = Mathf.Clamp(value, 0f, 1f);
				fluid_revmodel_update();
			}
		}

		public float Width
		{
			get
			{
				return width;
			}
			set
			{
				width = Mathf.Clamp(value, 0f, 100f);
				fluid_revmodel_update();
			}
		}

		private void fluid_revmodel_init()
		{
			for (int i = 0; i < 8; i++)
			{
				late.mod_delay_lines[i].dl.clear_delay_line();
			}
		}

		private void fluid_revmodel_update()
		{
			float num = level * 5f / (1f + width * 0.2f);
			wet1 = num * (width / 2f + 0.5f);
			wet2 = num * ((1f - width) / 2f);
			late.update_stereo_coefficient(wet1);
			if (wet1 > 0f)
			{
				wet2 /= wet1;
			}
			late.update_rev_time_damping(roomsize, damp);
		}

		public fluid_revmodel(float sample_rate, int bufsize)
		{
			FLUID_BUFSIZE = bufsize;
			late = new fluid_late();
			late.create_fluid_rev_late(sample_rate);
		}

		public void fluid_revmodel_set(int set, float proomsize, float pdamping, float pwidth, float plevel)
		{
			if ((set & 1) != 0)
			{
				Roomsize = proomsize;
			}
			if ((set & 2) != 0)
			{
				Damp = pdamping;
			}
			if ((set & 4) != 0)
			{
				width = pwidth;
			}
			if ((set & 8) != 0)
			{
				Level = plevel;
			}
			fluid_revmodel_update();
		}

		private bool fluid_revmodel_samplerate_change(float psample_rate)
		{
			late.samplerate = psample_rate;
			if (!late.create_mod_delay_lines(psample_rate))
			{
				return false;
			}
			late.update_rev_time_damping(roomsize, damp);
			return true;
		}

		private void fluid_revmodel_reset()
		{
			fluid_revmodel_init();
		}

		public void fluid_revmodel_processmix(float[] inp, float[] left_out, float[] right_out)
		{
			Array.Clear(delay_out, 0, 8);
			for (int i = 0; i < FLUID_BUFSIZE; i++)
			{
				float num2;
				float num = (num2 = 0f);
				float num3 = inp[i] * 0.1f;
				float num4 = num3 * late.b1 - late.b2 * late.tone_buffer;
				late.tone_buffer = num3;
				num3 = num4;
				float num5 = 0f;
				for (int j = 0; j < 8; j++)
				{
					mod_delay_line mod_delay_line2 = late.mod_delay_lines[j];
					float mod_delay = mod_delay_line2.get_mod_delay();
					mod_delay = mod_delay * mod_delay_line2.dl.damping.b0 - mod_delay_line2.dl.damping.buffer * mod_delay_line2.dl.damping.a1;
					mod_delay_line2.dl.damping.buffer = mod_delay;
					delay_out[j] = mod_delay;
					num5 += mod_delay;
					num += late.out_left_gain[j] * mod_delay;
					num2 += late.out_right_gain[j] * mod_delay;
				}
				num5 *= -0.25f;
				num5 += num3;
				for (int j = 1; j < 8; j++)
				{
					delay_line dl = late.mod_delay_lines[j - 1].dl;
					dl.line[dl.line_in] = delay_out[j] + num5;
					if (++dl.line_in >= dl.size)
					{
						dl.line_in -= dl.size;
					}
				}
				delay_line dl2 = late.mod_delay_lines[7].dl;
				dl2.line[dl2.line_in] = delay_out[0] + num5;
				if (++dl2.line_in >= dl2.size)
				{
					dl2.line_in -= dl2.size;
				}
				left_out[i] += num + num2 * wet2;
				right_out[i] += num2 + num * wet2;
			}
		}
	}
}
