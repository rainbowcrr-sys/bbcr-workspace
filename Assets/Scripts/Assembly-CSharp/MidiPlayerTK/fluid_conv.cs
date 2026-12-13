using System;
using UnityEngine;

namespace MidiPlayerTK
{
	public class fluid_conv
	{
		public const float FLUID_PEAK_ATTENUATION = 960f;

		public const int FLUID_CENTS_HZ_SIZE = 1200;

		public const int FLUID_VEL_CB_SIZE = 128;

		public const int FLUID_CB_AMP_SIZE = 961;

		public const int FLUID_ATTEN_AMP_SIZE = 1441;

		public const int FLUID_PAN_SIZE = 1002;

		public const float M_LN10 = 2.3025851f;

		public const float M_LN2 = 0.6931472f;

		public const float FLUID_ATTEN_POWER_FACTOR = -531.509f;

		public static float[] fluid_ct2hz_tab = new float[1200];

		public static float[] fluid_cb2amp_tab = new float[961];

		public static float[] fluid_atten2amp_tab = new float[1441];

		public static float[] fluid_posbp_tab = new float[128];

		public static float[] fluid_concave_tab = new float[128];

		public static float[] fluid_convex_tab = new float[128];

		public static float[] fluid_pan_tab = new float[1002];

		public static void fluid_conversion_config()
		{
			for (int i = 0; i < 1200; i++)
			{
				fluid_ct2hz_tab[i] = Mathf.Pow(2f, (float)i / 1200f);
			}
			for (int i = 0; i < 961; i++)
			{
				fluid_cb2amp_tab[i] = Mathf.Pow(10f, (float)i / -200f);
			}
			for (int i = 0; i < 1441; i++)
			{
				fluid_atten2amp_tab[i] = Mathf.Pow(10f, (float)i / -531.509f);
			}
			fluid_concave_tab[0] = 0f;
			fluid_concave_tab[127] = 1f;
			fluid_convex_tab[0] = 0f;
			fluid_convex_tab[127] = 1f;
			float num = Mathf.Log10(1.007874f);
			for (int i = 1; i < 127; i++)
			{
				num = -5f / 24f * Mathf.Log((float)(i * i) / 16129f) / Mathf.Log(10f);
				fluid_convex_tab[i] = 1f - num;
				fluid_concave_tab[127 - i] = num;
			}
			num = 0.0015692272f;
			for (int i = 0; i < 1002; i++)
			{
				fluid_pan_tab[i] = (float)Math.Sin((float)i * num);
			}
		}

		public static float fluid_ct2hz_real(float cents)
		{
			if (cents < 0f)
			{
				return 1f;
			}
			if (cents < 900f)
			{
				return 6.875f * fluid_ct2hz_tab[(int)(cents + 300f)];
			}
			if (cents < 2100f)
			{
				return 13.75f * fluid_ct2hz_tab[(int)(cents - 900f)];
			}
			if (cents < 3300f)
			{
				return 27.5f * fluid_ct2hz_tab[(int)(cents - 2100f)];
			}
			if (cents < 4500f)
			{
				return 55f * fluid_ct2hz_tab[(int)(cents - 3300f)];
			}
			if (cents < 5700f)
			{
				return 110f * fluid_ct2hz_tab[(int)(cents - 4500f)];
			}
			if (cents < 6900f)
			{
				return 220f * fluid_ct2hz_tab[(int)(cents - 5700f)];
			}
			if (cents < 8100f)
			{
				return 440f * fluid_ct2hz_tab[(int)(cents - 6900f)];
			}
			if (cents < 9300f)
			{
				return 880f * fluid_ct2hz_tab[(int)(cents - 8100f)];
			}
			if (cents < 10500f)
			{
				return 1760f * fluid_ct2hz_tab[(int)(cents - 9300f)];
			}
			if (cents < 11700f)
			{
				return 3520f * fluid_ct2hz_tab[(int)(cents - 10500f)];
			}
			if (cents < 12900f)
			{
				return 7040f * fluid_ct2hz_tab[(int)(cents - 11700f)];
			}
			if (cents < 14100f)
			{
				return 14080f * fluid_ct2hz_tab[(int)(cents - 12900f)];
			}
			return 1f;
		}

		public static float fluid_ct2hz(float cents)
		{
			if (cents >= 13500f)
			{
				cents = 13500f;
			}
			else if (cents < 1500f)
			{
				cents = 1500f;
			}
			return fluid_ct2hz_real(cents);
		}

		public static float fluid_cb2amp(float cb)
		{
			int num = (int)cb;
			if (num < 0)
			{
				return 1f;
			}
			if (num >= 961)
			{
				return 0f;
			}
			return fluid_cb2amp_tab[num];
		}

		public static float fluid_atten2amp(float atten)
		{
			if (atten < 0f)
			{
				return 1f;
			}
			if (atten >= 1441f)
			{
				return 0f;
			}
			return fluid_atten2amp_tab[(int)atten];
		}

		public static float fluid_tc2sec_delay(float tc)
		{
			if (tc <= -32768f)
			{
				return 0f;
			}
			if (tc < -12000f)
			{
				tc = -12000f;
			}
			if (tc > 5000f)
			{
				tc = 5000f;
			}
			return Mathf.Pow(2f, tc / 1200f);
		}

		public static float fluid_tc2sec_attack(float tc)
		{
			if (tc <= -32768f)
			{
				return 0f;
			}
			if (tc < -12000f)
			{
				tc = -12000f;
			}
			if (tc > 8000f)
			{
				tc = 8000f;
			}
			return Mathf.Pow(2f, tc / 1200f);
		}

		public static float fluid_tc2sec_release(float tc)
		{
			if (tc <= -32768f)
			{
				return 0f;
			}
			if (tc < -12000f)
			{
				tc = -12000f;
			}
			if (tc > 8000f)
			{
				tc = 8000f;
			}
			return Mathf.Pow(2f, tc / 1200f);
		}

		public static float fluid_act2hz(float c)
		{
			return 8.176f * Mathf.Pow(2f, c / 1200f);
		}

		public static float fluid_hz2ct(float f)
		{
			return 6900f + 1200f * Mathf.Log10(f / 440f) / 0.6931472f;
		}

		public static float fluid_pan(float c, bool left)
		{
			if (left)
			{
				c = 0f - c;
			}
			if (c <= -500f)
			{
				return 0f;
			}
			if (c >= 500f)
			{
				return 1f;
			}
			return fluid_pan_tab[(int)(c + 500f)];
		}

		public static float fluid_concave(float val)
		{
			if (val < 0f)
			{
				return 0f;
			}
			if (val >= 128f)
			{
				return 1f;
			}
			return fluid_concave_tab[(int)val];
		}

		public static float fluid_convex(float val)
		{
			if (val < 0f)
			{
				return 0f;
			}
			if (val >= 128f)
			{
				return 1f;
			}
			return fluid_convex_tab[(int)val];
		}
	}
}
