using System;
using UnityEngine;

namespace MidiPlayerTK
{
	public class fluid_iir_filter
	{
		private fluid_iir_filter_type type;

		private fluid_iir_filter_flags flags;

		private float b02;

		private float b1;

		private float a1;

		private float a2;

		private float b02_incr;

		private float b1_incr;

		private float a1_incr;

		private float a2_incr;

		private int filter_coeff_incr_count;

		private bool compensate_incr;

		private float hist1;

		private float hist2;

		private bool filter_startup;

		private float fres;

		private float last_fres;

		private float q_lin;

		private float filter_gain;

		private int FLUID_BUFSIZE;

		public fluid_iir_filter(int bufsize)
		{
			FLUID_BUFSIZE = bufsize;
		}

		public void fluid_iir_filter_apply(float[] dsp_buf, int count)
		{
			float num = hist1;
			float num2 = hist2;
			float num3 = a1;
			float num4 = a2;
			float num5 = b02;
			float num6 = b1;
			int num7 = filter_coeff_incr_count;
			if (Mathf.Abs(num) < 1E-20f)
			{
				num = 0f;
			}
			if (num7 > 0)
			{
				float num8 = a1_incr;
				float num9 = a2_incr;
				float num10 = b02_incr;
				float num11 = b1_incr;
				for (int i = 0; i < count; i++)
				{
					float num12 = dsp_buf[i] - num3 * num - num4 * num2;
					dsp_buf[i] = num5 * (num12 + num2) + num6 * num;
					num2 = num;
					num = num12;
					if (num7-- > 0)
					{
						float num13 = num5;
						num3 += num8;
						num4 += num9;
						num5 += num10;
						num6 += num11;
						if (compensate_incr && Mathf.Abs(num5) > 0.001f)
						{
							float num14 = num13 / num5;
							num *= num14;
							num2 *= num14;
						}
					}
				}
			}
			else
			{
				for (int i = 0; i < count; i++)
				{
					float num12 = dsp_buf[i] - num3 * num - num4 * num2;
					dsp_buf[i] = num5 * (num12 + num2) + num6 * num;
					num2 = num;
					num = num12;
				}
			}
			hist1 = num;
			hist2 = num2;
			a1 = num3;
			a2 = num4;
			b02 = num5;
			b1 = num6;
			filter_coeff_incr_count = num7;
		}

		public void fluid_iir_filter_init(fluid_iir_filter_type ptype, fluid_iir_filter_flags pflags)
		{
			type = ptype;
			flags = pflags;
			if (type != fluid_iir_filter_type.FLUID_IIR_DISABLED)
			{
				fluid_iir_filter_reset();
			}
		}

		public void fluid_iir_filter_reset()
		{
			hist1 = 0f;
			hist2 = 0f;
			last_fres = -1f;
			q_lin = 0f;
			filter_startup = true;
		}

		public void fluid_iir_filter_set_fres(float pfres)
		{
			fres = pfres;
			last_fres = -1f;
		}

		private static float fluid_iir_filter_q_from_dB(float q_dB, float offset)
		{
			q_dB /= 10f;
			q_dB = Mathf.Clamp(q_dB + offset, 0f, 96f);
			q_dB -= 3.01f;
			return Mathf.Pow(10f, q_dB / 20f);
		}

		public void fluid_iir_filter_set_q(float pq, float offset)
		{
			float num = pq;
			num = (q_lin = (((flags & fluid_iir_filter_flags.FLUID_IIR_Q_ZERO_OFF) == fluid_iir_filter_flags.FLUID_IIR_Q_LINEAR && num <= 0f) ? 0f : (((flags & fluid_iir_filter_flags.FLUID_IIR_Q_LINEAR) != fluid_iir_filter_flags.FLUID_IIR_Q_LINEAR) ? fluid_iir_filter_q_from_dB(num, offset) : (num + 1f))));
			filter_gain = 1f;
			if ((flags & fluid_iir_filter_flags.FLUID_IIR_NO_GAIN_AMP) == 0)
			{
				filter_gain /= Mathf.Sqrt(num);
			}
			last_fres = -1f;
		}

		private void fluid_iir_filter_calculate_coefficients(int transition_samples, float output_rate)
		{
			if (q_lin == 0f)
			{
				return;
			}
			float f = (float)Math.PI * 2f * (last_fres / output_rate);
			float num = Mathf.Sin(f);
			float num2 = Mathf.Cos(f);
			float num3 = num / (2f * q_lin);
			float num4 = 1f / (1f + num3);
			float num5 = -2f * num2 * num4;
			float num6 = (1f - num3) * num4;
			float num8;
			float num7;
			switch (type)
			{
			case fluid_iir_filter_type.FLUID_IIR_HIGHPASS:
				num7 = (1f + num2) * num4 * filter_gain;
				num8 = num7 * 0.5f;
				num7 *= -1f;
				break;
			case fluid_iir_filter_type.FLUID_IIR_LOWPASS:
				num7 = (1f - num2) * num4 * filter_gain;
				num8 = num7 * 0.5f;
				break;
			default:
				return;
			}
			compensate_incr = false;
			if (filter_startup || transition_samples == 0)
			{
				a1 = num5;
				a2 = num6;
				b02 = num8;
				b1 = num7;
				filter_coeff_incr_count = 0;
				filter_startup = false;
				return;
			}
			a1_incr = (num5 - a1) / (float)transition_samples;
			a2_incr = (num6 - a2) / (float)transition_samples;
			b02_incr = (num8 - b02) / (float)transition_samples;
			b1_incr = (num7 - b1) / (float)transition_samples;
			if (Mathf.Abs(b02) > 0.0001f)
			{
				float num9 = num8 / b02;
				compensate_incr = num9 < 0.5f || num9 > 2f;
			}
			filter_coeff_incr_count = transition_samples;
		}

		public void fluid_iir_filter_calc(float output_rate, float fres_mod, float offset)
		{
			float num = fluid_conv.fluid_ct2hz(fres + fres_mod);
			num += offset;
			if (num > 0.45f * output_rate)
			{
				num = 0.45f * output_rate;
			}
			else if (num < 5f)
			{
				num = 5f;
			}
			if (type != fluid_iir_filter_type.FLUID_IIR_DISABLED && Mathf.Abs(num - last_fres) > 0.01f)
			{
				last_fres = num;
				fluid_iir_filter_calculate_coefficients(FLUID_BUFSIZE, output_rate);
			}
		}
	}
}
