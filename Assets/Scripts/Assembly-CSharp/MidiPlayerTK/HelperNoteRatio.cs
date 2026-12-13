using System;
using UnityEngine;

namespace MidiPlayerTK
{
	public class HelperNoteRatio
	{
		public int Delta;

		public float Ratio;

		private static float[] Ratios;

		public static float _ratioHalfTone = 1.0594631f;

		public static float _rationCents = 1.0005778f;

		public static float Get(int delta, int finetune)
		{
			try
			{
				return Mathf.Pow(_ratioHalfTone, (float)delta + (float)finetune / 100f);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return 0f;
		}

		public static void Init()
		{
			try
			{
				Ratios = new float[120];
				for (int i = 0; i < 120; i++)
				{
					Ratios[i] = Mathf.Pow(_ratioHalfTone, i - 60);
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}
	}
}
