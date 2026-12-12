using UnityEngine;

namespace MidiPlayerTK
{
	public class fluid_revmodelV1
	{
		public class fluid_allpass
		{
			public float feedback;

			public float[] buffer;

			public int bufsize;

			public int bufidx;

			public void fluid_allpass_setbuffer(float[] buf, int size)
			{
				bufidx = 0;
				buffer = buf;
				bufsize = size;
			}

			public void fluid_allpass_init()
			{
				int num = bufsize;
				float[] array = buffer;
				for (int i = 0; i < num; i++)
				{
					array[i] = 1E-08f;
				}
			}

			public void fluid_allpass_setfeedback(float val)
			{
				feedback = val;
			}

			public float fluid_allpass_getfeedback()
			{
				return feedback;
			}
		}

		public class fluid_comb
		{
			public float feedback;

			public float filterstore;

			public float damp1;

			public float damp2;

			public float[] buffer;

			public int bufsize;

			public int bufidx;

			public void fluid_comb_setbuffer(float[] buf, int size)
			{
				filterstore = 0f;
				bufidx = 0;
				buffer = buf;
				bufsize = size;
			}

			public void fluid_comb_init()
			{
				float[] array = buffer;
				int num = bufsize;
				for (int i = 0; i < num; i++)
				{
					array[i] = 1E-08f;
				}
			}

			public void fluid_comb_setdamp(float val)
			{
				damp1 = val;
				damp2 = 1f - val;
			}

			public float fluid_comb_getdamp()
			{
				return damp1;
			}

			public void fluid_comb_setfeedback(float val)
			{
				feedback = val;
			}

			public float fluid_comb_getfeedback()
			{
				return feedback;
			}
		}

		private const float DC_OFFSET = 1E-08f;

		private const int numcombs = 8;

		private const int numallpasses = 4;

		private const float fixedgain = 0.015f;

		private const float scalewet = 3f;

		private const float scaledamp = 1f;

		private const float scaleroom = 0.28f;

		private const float offsetroom = 0.7f;

		private const float initialroom = 0.5f;

		private const float initialdamp = 0.2f;

		private const int initialwet = 1;

		private const int initialdry = 0;

		private const int initialwidth = 1;

		private const int stereospread = 23;

		private const int combtuningL1 = 1116;

		private const int combtuningR1 = 1139;

		private const int combtuningL2 = 1188;

		private const int combtuningR2 = 1211;

		private const int combtuningL3 = 1277;

		private const int combtuningR3 = 1300;

		private const int combtuningL4 = 1356;

		private const int combtuningR4 = 1379;

		private const int combtuningL5 = 1422;

		private const int combtuningR5 = 1445;

		private const int combtuningL6 = 1491;

		private const int combtuningR6 = 1514;

		private const int combtuningL7 = 1557;

		private const int combtuningR7 = 1580;

		private const int combtuningL8 = 1617;

		private const int combtuningR8 = 1640;

		private const int allpasstuningL1 = 556;

		private const int allpasstuningR1 = 579;

		private const int allpasstuningL2 = 441;

		private const int allpasstuningR2 = 464;

		private const int allpasstuningL3 = 341;

		private const int allpasstuningR3 = 364;

		private const int allpasstuningL4 = 225;

		private const int allpasstuningR4 = 248;

		private float roomsize;

		private float damp;

		private float wet;

		private float wet1;

		private float wet2;

		private float width;

		private float gain;

		private fluid_comb[] combL = new fluid_comb[8];

		private fluid_comb[] combR = new fluid_comb[8];

		private fluid_allpass[] allpassL;

		private fluid_allpass[] allpassR;

		private float[] bufcombL1;

		private float[] bufcombR1;

		private float[] bufcombL2;

		private float[] bufcombR2;

		private float[] bufcombL3;

		private float[] bufcombR3;

		private float[] bufcombL4;

		private float[] bufcombR4;

		private float[] bufcombL5;

		private float[] bufcombR5;

		private float[] bufcombL6;

		private float[] bufcombR6;

		private float[] bufcombL7;

		private float[] bufcombR7;

		private float[] bufcombL8;

		private float[] bufcombR8;

		private float[] bufallpassL1;

		private float[] bufallpassR1;

		private float[] bufallpassL2;

		private float[] bufallpassR2;

		private float[] bufallpassL3;

		private float[] bufallpassR3;

		private float[] bufallpassL4;

		private float[] bufallpassR4;

		private int FLUID_BUFSIZE;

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
				return fluid_revmodel_getlevel();
			}
			set
			{
				fluid_revmodel_setlevel(value);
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
				width = value;
				fluid_revmodel_update();
			}
		}

		public fluid_revmodelV1(float sample_rate, int bufsize)
		{
			FLUID_BUFSIZE = bufsize;
			combL = new fluid_comb[8];
			combR = new fluid_comb[8];
			for (int i = 0; i < 8; i++)
			{
				combL[i] = new fluid_comb();
				combR[i] = new fluid_comb();
			}
			allpassL = new fluid_allpass[4];
			allpassR = new fluid_allpass[4];
			for (int j = 0; j < 4; j++)
			{
				allpassL[j] = new fluid_allpass();
				allpassR[j] = new fluid_allpass();
			}
			bufcombL1 = new float[1116];
			bufcombR1 = new float[1139];
			bufcombL2 = new float[1188];
			bufcombR2 = new float[1211];
			bufcombL3 = new float[1277];
			bufcombR3 = new float[1300];
			bufcombL4 = new float[1356];
			bufcombR4 = new float[1379];
			bufcombL5 = new float[1422];
			bufcombR5 = new float[1445];
			bufcombL6 = new float[1491];
			bufcombR6 = new float[1514];
			bufcombL7 = new float[1557];
			bufcombR7 = new float[1580];
			bufcombL8 = new float[1617];
			bufcombR8 = new float[1640];
			bufallpassL1 = new float[556];
			bufallpassR1 = new float[579];
			bufallpassL2 = new float[441];
			bufallpassR2 = new float[464];
			bufallpassL3 = new float[341];
			bufallpassR3 = new float[364];
			bufallpassL4 = new float[225];
			bufallpassR4 = new float[248];
			combL[0].fluid_comb_setbuffer(bufcombL1, 1116);
			combR[0].fluid_comb_setbuffer(bufcombR1, 1139);
			combL[1].fluid_comb_setbuffer(bufcombL2, 1188);
			combR[1].fluid_comb_setbuffer(bufcombR2, 1211);
			combL[2].fluid_comb_setbuffer(bufcombL3, 1277);
			combR[2].fluid_comb_setbuffer(bufcombR3, 1300);
			combL[3].fluid_comb_setbuffer(bufcombL4, 1356);
			combR[3].fluid_comb_setbuffer(bufcombR4, 1379);
			combL[4].fluid_comb_setbuffer(bufcombL5, 1422);
			combR[4].fluid_comb_setbuffer(bufcombR5, 1445);
			combL[5].fluid_comb_setbuffer(bufcombL6, 1491);
			combR[5].fluid_comb_setbuffer(bufcombR6, 1514);
			combL[6].fluid_comb_setbuffer(bufcombL7, 1557);
			combR[6].fluid_comb_setbuffer(bufcombR7, 1580);
			combL[7].fluid_comb_setbuffer(bufcombL8, 1617);
			combR[7].fluid_comb_setbuffer(bufcombR8, 1640);
			allpassL[0].fluid_allpass_setbuffer(bufallpassL1, 556);
			allpassR[0].fluid_allpass_setbuffer(bufallpassR1, 579);
			allpassL[1].fluid_allpass_setbuffer(bufallpassL2, 441);
			allpassR[1].fluid_allpass_setbuffer(bufallpassR2, 464);
			allpassL[2].fluid_allpass_setbuffer(bufallpassL3, 341);
			allpassR[2].fluid_allpass_setbuffer(bufallpassR3, 364);
			allpassL[3].fluid_allpass_setbuffer(bufallpassL4, 225);
			allpassR[3].fluid_allpass_setbuffer(bufallpassR4, 248);
			allpassL[0].fluid_allpass_setfeedback(0.5f);
			allpassR[0].fluid_allpass_setfeedback(0.5f);
			allpassL[1].fluid_allpass_setfeedback(0.5f);
			allpassR[1].fluid_allpass_setfeedback(0.5f);
			allpassL[2].fluid_allpass_setfeedback(0.5f);
			allpassR[2].fluid_allpass_setfeedback(0.5f);
			allpassL[3].fluid_allpass_setfeedback(0.5f);
			allpassR[3].fluid_allpass_setfeedback(0.5f);
			roomsize = 0.84f;
			damp = 0.2f;
			wet = 3f;
			width = 1f;
			gain = 0.015f;
			fluid_revmodel_update();
			fluid_revmodel_init();
		}

		public void fluid_revmodel_init()
		{
			for (int i = 0; i < 8; i++)
			{
				combL[i].fluid_comb_init();
				combR[i].fluid_comb_init();
			}
			for (int i = 0; i < 4; i++)
			{
				allpassL[i].fluid_allpass_init();
				allpassR[i].fluid_allpass_init();
			}
		}

		public void fluid_revmodel_reset()
		{
			fluid_revmodel_init();
		}

		public void fluid_revmodel_processreplace(float[] inp, float[] left_out, float[] right_out)
		{
			int num = 0;
			for (num = 0; num < FLUID_BUFSIZE; num++)
			{
				float num3;
				float num2 = (num3 = 0f);
				float num4 = (2f * inp[num] + 1E-08f) * gain;
				for (int i = 0; i < 8; i++)
				{
					float num5 = combL[i].buffer[combL[i].bufidx];
					combL[i].filterstore = num5 * combL[i].damp2 + combL[i].filterstore * combL[i].damp1;
					combL[i].buffer[combL[i].bufidx] = num4 + combL[i].filterstore * combL[i].feedback;
					if (++combL[i].bufidx >= combL[i].bufsize)
					{
						combL[i].bufidx = 0;
					}
					num2 += num5;
					num5 = combR[i].buffer[combR[i].bufidx];
					combR[i].filterstore = num5 * combR[i].damp2 + combR[i].filterstore * combR[i].damp1;
					combR[i].buffer[combR[i].bufidx] = num4 + combR[i].filterstore * combR[i].feedback;
					if (++combR[i].bufidx >= combR[i].bufsize)
					{
						combR[i].bufidx = 0;
					}
					num3 += num5;
				}
				for (int i = 0; i < 4; i++)
				{
					float num6 = allpassL[i].buffer[allpassL[i].bufidx];
					float num7 = num6 - num2;
					allpassL[i].buffer[allpassL[i].bufidx] = num2 + num6 * allpassL[i].feedback;
					if (++allpassL[i].bufidx >= allpassL[i].bufsize)
					{
						allpassL[i].bufidx = 0;
					}
					num2 = num7;
					num6 = allpassR[i].buffer[allpassR[i].bufidx];
					float num8 = num6 - num3;
					allpassR[i].buffer[allpassR[i].bufidx] = num3 + num6 * allpassR[i].feedback;
					if (++allpassR[i].bufidx >= allpassR[i].bufsize)
					{
						allpassR[i].bufidx = 0;
					}
					num3 = num8;
				}
				num2 -= 1E-08f;
				num3 -= 1E-08f;
				left_out[num] = num2 * wet1 + num3 * wet2;
				right_out[num] = num3 * wet1 + num2 * wet2;
			}
		}

		public void fluid_revmodel_processmix(float[] inp, float[] left_out, float[] right_out)
		{
			int num = 0;
			for (num = 0; num < FLUID_BUFSIZE; num++)
			{
				float num3;
				float num2 = (num3 = 0f);
				float num4 = (2f * inp[num] + 1E-08f) * gain;
				for (int i = 0; i < 8; i++)
				{
					float num5 = combL[i].buffer[combL[i].bufidx];
					combL[i].filterstore = num5 * combL[i].damp2 + combL[i].filterstore * combL[i].damp1;
					combL[i].buffer[combL[i].bufidx] = num4 + combL[i].filterstore * combL[i].feedback;
					if (++combL[i].bufidx >= combL[i].bufsize)
					{
						combL[i].bufidx = 0;
					}
					num2 += num5;
					num5 = combR[i].buffer[combR[i].bufidx];
					combR[i].filterstore = num5 * combR[i].damp2 + combR[i].filterstore * combR[i].damp1;
					combR[i].buffer[combR[i].bufidx] = num4 + combR[i].filterstore * combR[i].feedback;
					if (++combR[i].bufidx >= combR[i].bufsize)
					{
						combR[i].bufidx = 0;
					}
					num3 += num5;
				}
				for (int i = 0; i < 4; i++)
				{
					float num6 = allpassL[i].buffer[allpassL[i].bufidx];
					float num7 = num6 - num2;
					allpassL[i].buffer[allpassL[i].bufidx] = num2 + num6 * allpassL[i].feedback;
					if (++allpassL[i].bufidx >= allpassL[i].bufsize)
					{
						allpassL[i].bufidx = 0;
					}
					num2 = num7;
					num6 = allpassR[i].buffer[allpassR[i].bufidx];
					float num8 = num6 - num3;
					allpassR[i].buffer[allpassR[i].bufidx] = num3 + num6 * allpassR[i].feedback;
					if (++allpassR[i].bufidx >= allpassR[i].bufsize)
					{
						allpassR[i].bufidx = 0;
					}
					num3 = num8;
				}
				num2 -= 1E-08f;
				num3 -= 1E-08f;
				left_out[num] += num2 * wet1 + num3 * wet2;
				right_out[num] += num3 * wet1 + num2 * wet2;
			}
		}

		public void fluid_revmodel_update()
		{
			wet1 = wet * (width / 2f + 0.5f);
			wet2 = wet * ((1f - width) / 2f);
			for (int i = 0; i < 8; i++)
			{
				combL[i].feedback = roomsize;
				combR[i].feedback = roomsize;
			}
			for (int i = 0; i < 8; i++)
			{
				combL[i].damp1 = damp;
				combL[i].damp2 = 1f - damp;
				combR[i].damp1 = damp;
				combR[i].damp2 = 1f - damp;
			}
		}

		public void fluid_revmodel_set(int set, float proomsize, float pdamping, float pwidth, float plevel)
		{
			Roomsize = proomsize;
			Damp = pdamping;
			width = pwidth;
			Level = plevel;
			fluid_revmodel_update();
		}

		public void fluid_revmodel_setroomsize(float value)
		{
			roomsize = value * 0.28f + 0.7f;
			fluid_revmodel_update();
		}

		public float fluid_revmodel_getroomsize()
		{
			return (roomsize - 0.7f) / 0.28f;
		}

		public void fluid_revmodel_setdamp(float value)
		{
			damp = value * 1f;
			fluid_revmodel_update();
		}

		public float fluid_revmodel_getdamp()
		{
			return damp / 1f;
		}

		public void fluid_revmodel_setlevel(float value)
		{
			if (value < 0f)
			{
				value = 0f;
			}
			else if (value > 1f)
			{
				value = 1f;
			}
			wet = value * 3f;
			fluid_revmodel_update();
		}

		public float fluid_revmodel_getlevel()
		{
			return wet / 3f;
		}

		public void fluid_revmodel_setwidth(float value)
		{
			width = value;
			fluid_revmodel_update();
		}

		public float fluid_revmodel_getwidth()
		{
			return width;
		}
	}
}
