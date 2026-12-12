using System;
using UnityEngine;

namespace MidiPlayerTK
{
	public class fluid_dsp_float
	{
		private const int SINC_INTERP_ORDER = 7;

		private const int FLUID_INTERP_BITS = 8;

		private const uint FLUID_INTERP_BITS_MASK = 4278190080u;

		private const int FLUID_INTERP_BITS_SHIFT = 24;

		private const int FLUID_INTERP_MAX = 256;

		private const float FLUID_FRACT_MAX = 4.2949673E+09f;

		private static float[][] interp_coeff_linear;

		private static float[][] interp_coeff;

		private static float[][] sinc_table7;

		public static void fluid_dsp_float_config()
		{
			interp_coeff_linear = new float[256][];
			interp_coeff = new float[256][];
			sinc_table7 = new float[256][];
			for (int i = 0; i < 256; i++)
			{
				float num = (float)i / 256f;
				interp_coeff_linear[i] = new float[2];
				interp_coeff_linear[i][0] = 1f - num;
				interp_coeff_linear[i][1] = num;
				interp_coeff[i] = new float[4];
				interp_coeff[i][0] = num * (-0.5f + num * (1f - 0.5f * num));
				interp_coeff[i][1] = 1f + num * num * (1.5f * num - 2.5f);
				interp_coeff[i][2] = num * (0.5f + num * (2f - 1f * num));
				interp_coeff[i][3] = 0.5f * num * num * (num - 1f);
				sinc_table7[i] = new float[7];
			}
			for (int i = 0; i < 7; i++)
			{
				for (int j = 0; j < 256; j++)
				{
					float num2 = (float)i - 3.5f + (float)j / 256f;
					float num3;
					if (Mathf.Abs(num2) > 1E-06f)
					{
						num3 = Mathf.Sin(num2 * (float)Math.PI) / ((float)Math.PI * num2);
						num3 *= 0.5f * (1f + Mathf.Cos((float)Math.PI * 2f * num2 / 7f));
					}
					else
					{
						num3 = 1f;
					}
					sinc_table7[256 - j - 1][i] = num3;
				}
			}
		}

		public static int fluid_dsp_float_interpolate_none(fluid_voice voice)
		{
			ulong num = voice.phase;
			float[] data = voice.sample.Data;
			float[] dsp_buf = voice.dsp_buf;
			float num2 = voice.amp;
			float amp_incr = voice.amp_incr;
			uint num3 = 0u;
			int fLUID_BUFSIZE = voice.synth.FLUID_BUFSIZE;
			ulong num4 = ((ulong)voice.phase_incr << 32) | (uint)(((double)voice.phase_incr - (double)(int)voice.phase_incr) * 4294967296.0);
			bool flag = (double)voice.gens[54].Val == 1.0 || ((double)voice.gens[54].Val == 3.0 && voice.volenv_section < fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE);
			uint num5 = (uint)(flag ? (voice.loopend - 1) : voice.end);
			do
			{
				uint num6 = (uint)(num + 2147483648u >> 32);
				for (; num3 < fLUID_BUFSIZE; num3++)
				{
					if (num6 > num5)
					{
						break;
					}
					dsp_buf[num3] = num2 * data[num6];
					num += num4;
					num6 = (uint)(num + 2147483648u >> 32);
					num2 += amp_incr;
				}
				if (!flag)
				{
					break;
				}
				if (num6 > num5)
				{
					num -= (ulong)((long)(voice.loopend - voice.loopstart) << 32);
					voice.has_looped = true;
				}
			}
			while (num3 < fLUID_BUFSIZE);
			voice.phase = num;
			voice.amp = num2;
			return (int)num3;
		}

		public static int fluid_dsp_float_interpolate_linear(fluid_voice voice)
		{
			ulong num = voice.phase;
			float[] data = voice.sample.Data;
			float[] dsp_buf = voice.dsp_buf;
			float num2 = voice.amp;
			float amp_incr = voice.amp_incr;
			uint num3 = 0u;
			int fLUID_BUFSIZE = voice.synth.FLUID_BUFSIZE;
			ulong num4 = ((ulong)voice.phase_incr << 32) | (uint)(((double)voice.phase_incr - (double)(int)voice.phase_incr) * 4294967296.0);
			bool flag = (double)voice.gens[54].Val == 1.0 || ((double)voice.gens[54].Val == 3.0 && voice.volenv_section < fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE);
			uint num5 = (uint)((flag ? (voice.loopend - 1) : voice.end) - 1);
			float num6 = (flag ? data[voice.loopstart] : data[voice.end]);
			while (true)
			{
				uint num7 = (uint)(num >> 32);
				for (; num3 < fLUID_BUFSIZE; num3++)
				{
					if (num7 > num5)
					{
						break;
					}
					uint num8 = (uint)((int)(num & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = interp_coeff_linear[num8];
					dsp_buf[num3] = num2 * (array[0] * data[num7] + array[1] * data[num7 + 1]);
					num += num4;
					num7 = (uint)(num >> 32);
					num2 += amp_incr;
				}
				if (num3 >= fLUID_BUFSIZE)
				{
					break;
				}
				num5++;
				while (num7 <= num5 && num3 < fLUID_BUFSIZE)
				{
					uint num9 = (uint)((int)(num & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = interp_coeff_linear[num9];
					dsp_buf[num3] = num2 * (array[0] * data[num7] + array[1] * num6);
					num += num4;
					num7 = (uint)(num >> 32);
					num2 += amp_incr;
					num3++;
				}
				if (!flag)
				{
					break;
				}
				if (num7 > num5)
				{
					num -= (ulong)((long)(voice.loopend - voice.loopstart) << 32);
					voice.has_looped = true;
				}
				if (num3 >= fLUID_BUFSIZE)
				{
					break;
				}
				num5--;
			}
			voice.phase = num;
			voice.amp = num2;
			return (int)num3;
		}

		public static int fluid_dsp_float_interpolate_4th_order(fluid_voice voice)
		{
			ulong num = voice.phase;
			float[] data = voice.sample.Data;
			float[] dsp_buf = voice.dsp_buf;
			float num2 = voice.amp;
			float amp_incr = voice.amp_incr;
			uint num3 = 0u;
			int fLUID_BUFSIZE = voice.synth.FLUID_BUFSIZE;
			ulong num4 = ((ulong)voice.phase_incr << 32) | (uint)(((double)voice.phase_incr - (double)(int)voice.phase_incr) * 4294967296.0);
			bool flag = (double)voice.gens[54].Val == 1.0 || ((double)voice.gens[54].Val == 3.0 && voice.volenv_section < fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE);
			uint num5 = (uint)((flag ? (voice.loopend - 1) : voice.end) - 2);
			uint num6;
			float num7;
			if (voice.has_looped)
			{
				num6 = (uint)voice.loopstart;
				num7 = data[voice.loopend - 1];
			}
			else
			{
				num6 = (uint)voice.start;
				num7 = data[voice.start];
			}
			float num8;
			float num9;
			if (flag)
			{
				num8 = data[voice.loopstart];
				num9 = data[voice.loopstart + 1];
			}
			else
			{
				num8 = data[voice.end];
				num9 = num8;
			}
			while (true)
			{
				uint num10 = (uint)(num >> 32);
				while (num10 == num6 && num3 < fLUID_BUFSIZE)
				{
					uint num11 = (uint)((int)(num & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = interp_coeff[num11];
					dsp_buf[num3] = num2 * (array[0] * num7 + array[1] * data[num10] + array[2] * data[num10 + 1] + array[3] * data[num10 + 2]);
					num += num4;
					num10 = (uint)(num >> 32);
					num2 += amp_incr;
					num3++;
				}
				for (; num3 < fLUID_BUFSIZE; num3++)
				{
					if (num10 > num5)
					{
						break;
					}
					uint num12 = (uint)((int)(num & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = interp_coeff[num12];
					dsp_buf[num3] = num2 * (array[0] * data[num10 - 1] + array[1] * data[num10] + array[2] * data[num10 + 1] + array[3] * data[num10 + 2]);
					num += num4;
					num10 = (uint)(num >> 32);
					num2 += amp_incr;
				}
				if (num3 >= fLUID_BUFSIZE)
				{
					break;
				}
				num5++;
				while (num10 <= num5 && num3 < fLUID_BUFSIZE)
				{
					uint num13 = (uint)((int)(num & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = interp_coeff[num13];
					dsp_buf[num3] = num2 * (array[0] * data[num10 - 1] + array[1] * data[num10] + array[2] * data[num10 + 1] + array[3] * num8);
					num += num4;
					num10 = (uint)(num >> 32);
					num2 += amp_incr;
					num3++;
				}
				num5++;
				while (num10 <= num5 && num3 < fLUID_BUFSIZE)
				{
					uint num14 = (uint)((int)(num & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = interp_coeff[num14];
					dsp_buf[num3] = num2 * (array[0] * data[num10 - 1] + array[1] * data[num10] + array[2] * num8 + array[3] * num9);
					num += num4;
					num10 = (uint)(num >> 32);
					num2 += amp_incr;
					num3++;
				}
				if (!flag)
				{
					break;
				}
				if (num10 > num5)
				{
					num -= (ulong)((long)(voice.loopend - voice.loopstart) << 32);
					if (!voice.has_looped)
					{
						voice.has_looped = true;
						num6 = (uint)voice.loopstart;
						num7 = data[voice.loopend - 1];
					}
				}
				if (num3 >= fLUID_BUFSIZE)
				{
					break;
				}
				num5 -= 2;
			}
			voice.phase = num;
			voice.amp = num2;
			return (int)num3;
		}

		public static int fluid_dsp_float_interpolate_7th_order(fluid_voice voice)
		{
			ulong phase = voice.phase;
			float[] data = voice.sample.Data;
			float[] dsp_buf = voice.dsp_buf;
			float num = voice.amp;
			float amp_incr = voice.amp_incr;
			uint num2 = 0u;
			int fLUID_BUFSIZE = voice.synth.FLUID_BUFSIZE;
			ulong num3 = ((ulong)voice.phase_incr << 32) | (uint)(((double)voice.phase_incr - (double)(int)voice.phase_incr) * 4294967296.0);
			phase += 2147483648u;
			bool flag = (double)voice.gens[54].Val == 1.0 || ((double)voice.gens[54].Val == 3.0 && voice.volenv_section < fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE);
			uint num4 = (uint)((flag ? (voice.loopend - 1) : voice.end) - 3);
			float num6;
			float num7;
			float num8;
			uint num5;
			if (voice.has_looped)
			{
				num5 = (uint)voice.loopstart;
				num6 = data[voice.loopend - 1];
				num7 = data[voice.loopend - 2];
				num8 = data[voice.loopend - 3];
			}
			else
			{
				num5 = (uint)voice.start;
				num6 = data[voice.start];
				num7 = num6;
				num8 = num6;
			}
			float num9;
			float num10;
			float num11;
			if (flag)
			{
				num9 = data[voice.loopstart];
				num10 = data[voice.loopstart + 1];
				num11 = data[voice.loopstart + 2];
			}
			else
			{
				num9 = data[voice.end];
				num10 = num9;
				num11 = num9;
			}
			while (true)
			{
				uint num12 = (uint)(phase >> 32);
				while (num12 == num5 && num2 < fLUID_BUFSIZE)
				{
					uint num13 = (uint)((int)(phase & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = sinc_table7[num13];
					dsp_buf[num2] = num * (array[0] * num8 + array[1] * num7 + array[2] * num6 + array[3] * data[num12] + array[4] * data[num12 + 1] + array[5] * data[num12 + 2] + array[6] * data[num12 + 3]);
					phase += num3;
					num12 = (uint)(phase >> 32);
					num += amp_incr;
					num2++;
				}
				num5++;
				while (num12 == num5 && num2 < fLUID_BUFSIZE)
				{
					uint num14 = (uint)((int)(phase & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = sinc_table7[num14];
					dsp_buf[num2] = num * (array[0] * num7 + array[1] * num6 + array[2] * data[num12 - 1] + array[3] * data[num12] + array[4] * data[num12 + 1] + array[5] * data[num12 + 2] + array[6] * data[num12 + 3]);
					phase += num3;
					num12 = (uint)(phase >> 32);
					num += amp_incr;
					num2++;
				}
				num5++;
				while (num12 == num5 && num2 < fLUID_BUFSIZE)
				{
					uint num15 = (uint)((int)(phase & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = sinc_table7[num15];
					dsp_buf[num2] = num * (array[0] * num6 + array[1] * data[num12 - 2] + array[2] * data[num12 - 1] + array[3] * data[num12] + array[4] * data[num12 + 1] + array[5] * data[num12 + 2] + array[6] * data[num12 + 3]);
					phase += num3;
					num12 = (uint)(phase >> 32);
					num += amp_incr;
					num2++;
				}
				num5 -= 2;
				for (; num2 < fLUID_BUFSIZE; num2++)
				{
					if (num12 > num4)
					{
						break;
					}
					uint num16 = (uint)((int)(phase & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = sinc_table7[num16];
					dsp_buf[num2] = num * (array[0] * data[num12 - 3] + array[1] * data[num12 - 2] + array[2] * data[num12 - 1] + array[3] * data[num12] + array[4] * data[num12 + 1] + array[5] * data[num12 + 2] + array[6] * data[num12 + 3]);
					phase += num3;
					num12 = (uint)(phase >> 32);
					num += amp_incr;
				}
				if (num2 >= fLUID_BUFSIZE)
				{
					break;
				}
				num4++;
				while (num12 <= num4 && num2 < fLUID_BUFSIZE)
				{
					uint num17 = (uint)((int)(phase & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = sinc_table7[num17];
					dsp_buf[num2] = num * (array[0] * data[num12 - 3] + array[1] * data[num12 - 2] + array[2] * data[num12 - 1] + array[3] * data[num12] + array[4] * data[num12 + 1] + array[5] * data[num12 + 2] + array[6] * num9);
					phase += num3;
					num12 = (uint)(phase >> 32);
					num += amp_incr;
					num2++;
				}
				num4++;
				while (num12 <= num4 && num2 < fLUID_BUFSIZE)
				{
					uint num18 = (uint)((int)(phase & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = sinc_table7[num18];
					dsp_buf[num2] = num * (array[0] * data[num12 - 3] + array[1] * data[num12 - 2] + array[2] * data[num12 - 1] + array[3] * data[num12] + array[4] * data[num12 + 1] + array[5] * num9 + array[6] * num10);
					phase += num3;
					num12 = (uint)(phase >> 32);
					num += amp_incr;
					num2++;
				}
				num4++;
				while (num12 <= num4 && num2 < fLUID_BUFSIZE)
				{
					uint num19 = (uint)((int)(phase & 0xFFFFFFFFu) & -16777216) >> 24;
					float[] array = sinc_table7[num19];
					dsp_buf[num2] = num * (array[0] * data[num12 - 3] + array[1] * data[num12 - 2] + array[2] * data[num12 - 1] + array[3] * data[num12] + array[4] * num9 + array[5] * num10 + array[6] * num11);
					phase += num3;
					num12 = (uint)(phase >> 32);
					num += amp_incr;
					num2++;
				}
				if (!flag)
				{
					break;
				}
				if (num12 > num4)
				{
					phase -= (ulong)((long)(voice.loopend - voice.loopstart) << 32);
					if (!voice.has_looped)
					{
						voice.has_looped = true;
						num5 = (uint)voice.loopstart;
						num6 = data[voice.loopend - 1];
						num7 = data[voice.loopend - 2];
						num8 = data[voice.loopend - 3];
					}
				}
				if (num2 >= fLUID_BUFSIZE)
				{
					break;
				}
				num4 -= 3;
			}
			phase -= 2147483648u;
			voice.phase = phase;
			voice.amp = num;
			return (int)num2;
		}
	}
}
