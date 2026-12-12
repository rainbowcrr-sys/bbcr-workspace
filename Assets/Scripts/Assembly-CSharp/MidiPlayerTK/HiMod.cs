using System.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	public class HiMod
	{
		public const int FLUID_NUM_MOD = 64;

		public byte Dest;

		public byte Src1;

		public byte Flags1;

		public byte Src2;

		public byte Flags2;

		public float Amount;

		public ushort SfSrc;

		public ushort SfAmtSrc;

		public ushort SfTrans;

		public float fluid_mod_get_value(fluid_channel chan, int key, int vel)
		{
			float num = 0f;
			float num2 = 1f;
			float num3 = 127f;
			float num4 = 127f;
			if (chan == null)
			{
				return 0f;
			}
			if (Dest == 8 && Src2 == 2 && Src1 == 2 && Flags1 == 1 && Flags2 == 12)
			{
				if (vel < 64)
				{
					return Amount / 2f;
				}
				return Amount * (127f - (float)vel) / 127f;
			}
			if (Src1 > 0)
			{
				if ((Flags1 & 0x10) > 0)
				{
					num = ((Src1 >= 0 && Src1 < 128) ? chan.cc[Src1] : 0);
				}
				else
				{
					switch (Src1)
					{
					case 0:
						num = num3;
						break;
					case 2:
						num = vel;
						break;
					case 3:
						num = key;
						break;
					case 10:
						num = chan.key_pressure;
						break;
					case 13:
						num = chan.channel_pressure;
						break;
					case 14:
						num = chan.pitch_bend;
						num3 = 16384f;
						break;
					case 16:
						num = chan.pitch_wheel_sensitivity;
						break;
					default:
						num = 0f;
						break;
					}
				}
				switch (Flags1 & 0xF)
				{
				case 0:
					num /= num3;
					break;
				case 1:
					num = 1f - num / num3;
					break;
				case 2:
					num = -1f + 2f * num / num3;
					break;
				case 3:
					num = -1f + 2f * num / num3;
					break;
				case 4:
					num = fluid_conv.fluid_concave(num);
					break;
				case 5:
					num = fluid_conv.fluid_concave(127f - num);
					break;
				case 6:
					num = ((num > 64f) ? fluid_conv.fluid_concave(2f * (num - 64f)) : (0f - fluid_conv.fluid_concave(2f * (64f - num))));
					break;
				case 7:
					num = ((num > 64f) ? (0f - fluid_conv.fluid_concave(2f * (num - 64f))) : fluid_conv.fluid_concave(2f * (64f - num)));
					break;
				case 8:
					num = fluid_conv.fluid_convex(num);
					break;
				case 9:
					num = fluid_conv.fluid_convex(127f - num);
					break;
				case 10:
					num = ((num > 64f) ? (0f - fluid_conv.fluid_convex(2f * (num - 64f))) : fluid_conv.fluid_convex(2f * (64f - num)));
					break;
				case 11:
					num = ((num > 64f) ? (0f - fluid_conv.fluid_convex(2f * (num - 64f))) : fluid_conv.fluid_convex(2f * (64f - num)));
					break;
				case 12:
					num = ((num >= 64f) ? 1f : 0f);
					break;
				case 13:
					num = ((num >= 64f) ? 0f : 1f);
					break;
				case 14:
					num = ((num >= 64f) ? 1f : (-1f));
					break;
				case 15:
					num = ((num >= 64f) ? (-1f) : 1f);
					break;
				}
				if (num == 0f)
				{
					return 0f;
				}
				if (Src2 > 0)
				{
					if ((Flags2 & 0x10) > 0)
					{
						num2 = ((Src2 >= 0 && Src2 < 128) ? chan.cc[Src2] : 0);
					}
					else
					{
						switch (Src2)
						{
						case 0:
							num2 = num4;
							break;
						case 2:
							num2 = vel;
							break;
						case 3:
							num2 = key;
							break;
						case 10:
							num2 = chan.key_pressure;
							break;
						case 13:
							num2 = chan.channel_pressure;
							break;
						case 14:
							num2 = chan.pitch_bend;
							break;
						case 16:
							num2 = chan.pitch_wheel_sensitivity;
							break;
						default:
							num = 0f;
							break;
						}
					}
					switch (Flags2 & 0xF)
					{
					case 0:
						num2 /= num4;
						break;
					case 1:
						num2 = 1f - num2 / num4;
						break;
					case 2:
						num2 = -1f + 2f * num2 / num4;
						break;
					case 3:
						num2 = -1f + 2f * num2 / num4;
						break;
					case 4:
						num2 = fluid_conv.fluid_concave(num2);
						break;
					case 5:
						num2 = fluid_conv.fluid_concave(127f - num2);
						break;
					case 6:
						num2 = ((num2 > 64f) ? fluid_conv.fluid_concave(2f * (num2 - 64f)) : (0f - fluid_conv.fluid_concave(2f * (64f - num2))));
						break;
					case 7:
						num2 = ((num2 > 64f) ? (0f - fluid_conv.fluid_concave(2f * (num2 - 64f))) : fluid_conv.fluid_concave(2f * (64f - num2)));
						break;
					case 8:
						num2 = fluid_conv.fluid_convex(num2);
						break;
					case 9:
						num2 = 1f - fluid_conv.fluid_convex(num2);
						break;
					case 10:
						num2 = ((num2 > 64f) ? (0f - fluid_conv.fluid_convex(2f * (num2 - 64f))) : fluid_conv.fluid_convex(2f * (64f - num2)));
						break;
					case 11:
						num2 = ((num2 > 64f) ? (0f - fluid_conv.fluid_convex(2f * (num2 - 64f))) : fluid_conv.fluid_convex(2f * (64f - num2)));
						break;
					case 12:
						num2 = ((num2 >= 64f) ? 1f : 0f);
						break;
					case 13:
						num2 = ((num2 >= 64f) ? 0f : 1f);
						break;
					case 14:
						num2 = ((num2 >= 64f) ? 1f : (-1f));
						break;
					case 15:
						num2 = ((num2 >= 64f) ? (-1f) : 1f);
						break;
					}
				}
				else
				{
					num2 = 1f;
				}
				return Amount * num * num2;
			}
			return 0f;
		}

		public override string ToString()
		{
			return $"Mod amount:{Amount} src1:{Src1} flags1:{Flags1} src2:{Src2} flags2:{Flags2} dest:{(fluid_gen_type)Dest}";
		}

		public static void DebugLog(string info, List<HiMod> mods)
		{
			foreach (HiMod mod in mods)
			{
				Debug.Log(info + mod.ToString());
			}
		}
	}
}
