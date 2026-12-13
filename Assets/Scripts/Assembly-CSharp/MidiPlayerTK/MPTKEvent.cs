using System;
using System.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MPTKEvent : ICloneable
	{
		public enum EnumLength
		{
			Whole = 0,
			Half = 1,
			Quarter = 2,
			Eighth = 3,
			Sixteenth = 4
		}

		public long Track;

		public long Tick;

		public int Index;

		public long TickTime;

		public float RealTime;

		public MPTKCommand Command;

		public MPTKController Controller;

		public MPTKMeta Meta;

		public string Info;

		public int Value;

		public int Channel;

		public int Velocity;

		public long Duration;

		public long Delay;

		public int Length;

		public uint Source;

		public int IdSession;

		public object Tag;

		public List<fluid_voice> Voices;

		public GenModifier[] GensModifier;

		public bool IsOver
		{
			get
			{
				if (Voices != null)
				{
					foreach (fluid_voice voice in Voices)
					{
						if (voice.status != fluid_voice_status.FLUID_VOICE_OFF)
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		public long MPTK_DeltaTimeTick => DateTime.UtcNow.Ticks - TickTime;

		public long MPTK_DeltaTimeMillis => MPTK_DeltaTimeTick / 10000;

		public virtual object Clone()
		{
			return MemberwiseClone();
		}

		public MPTKEvent()
		{
			Command = MPTKCommand.NoteOn;
			Duration = -1L;
			Channel = 0;
			Delay = 0L;
			Velocity = 127;
			IdSession = -1;
			TickTime = DateTime.UtcNow.Ticks;
		}

		public MPTKEvent(ulong data)
		{
			Source = (uint)(data & 0xFFFFFFFFu);
			Command = (MPTKCommand)((data >> 32) & 0xFF);
			if ((int)Command < 240)
			{
				Channel = (int)(Command & (MPTKCommand)0xF);
				Command &= MPTKCommand.Sysex;
			}
			byte b = (byte)((data >> 40) & 0xFF);
			byte b2 = (byte)((data >> 48) & 0xFF);
			if (Command == MPTKCommand.NoteOn && b2 == 0)
			{
				Command = MPTKCommand.NoteOff;
			}
			switch (Command)
			{
			case MPTKCommand.NoteOn:
				Value = b;
				Velocity = b2;
				Duration = -1L;
				break;
			case MPTKCommand.NoteOff:
				Value = b;
				Velocity = b2;
				break;
			case MPTKCommand.KeyAfterTouch:
				Value = b;
				Velocity = b2;
				break;
			case MPTKCommand.ControlChange:
				Controller = (MPTKController)b;
				Value = b2;
				break;
			case MPTKCommand.PatchChange:
				Value = b;
				break;
			case MPTKCommand.ChannelAfterTouch:
				Value = b;
				break;
			case MPTKCommand.PitchWheelChange:
				Value = (b2 << 7) | b;
				break;
			}
		}

		public ulong ToData()
		{
			ulong num = (ulong)Command | ((ulong)Channel & 0xFuL);
			switch (Command)
			{
			case MPTKCommand.NoteOn:
				num |= (ulong)(((long)Value << 8) | ((long)Velocity << 16));
				break;
			case MPTKCommand.NoteOff:
				num |= (ulong)(((long)Value << 8) | ((long)Velocity << 16));
				break;
			case MPTKCommand.KeyAfterTouch:
				num |= (ulong)(((long)Value << 8) | ((long)Velocity << 16));
				break;
			case MPTKCommand.ControlChange:
				num |= ((ulong)Controller << 8) | (ulong)((long)Value << 16);
				break;
			case MPTKCommand.PatchChange:
				num |= (ulong)((long)Value << 8);
				break;
			case MPTKCommand.ChannelAfterTouch:
				num |= (ulong)((long)Value << 8);
				break;
			case MPTKCommand.PitchWheelChange:
				num |= (((ulong)Value & 0x7FuL) << 8) | (((ulong)Value & 0x7F00uL) << 16);
				break;
			}
			return num;
		}

		public override string ToString()
		{
			switch (Command)
			{
			case MPTKCommand.NoteOn:
			{
				string text2 = ((Duration == long.MaxValue) ? "Inf." : Duration.ToString());
				return $"NoteOn\tTrk:{Track:00} Ch:{Channel:00}\tTick:{Tick}\tNote:{Value}\tDuration:{text2,-8}\tVelocity:{Velocity}";
			}
			case MPTKCommand.NoteOff:
			{
				string text2 = ((Duration == long.MaxValue) ? "Inf." : Duration.ToString());
				return $"NoteOff\tTrk:{Track:00} Ch:{Channel:00}\tTick:{Tick}\tNote:{Value}\tDuration:{text2,-8}\tVelocity:{Velocity}";
			}
			case MPTKCommand.PatchChange:
				return $"Patch\tTrk:{Track:00} Ch:{Channel:00}\tTick:{Tick}\tPatch:{Value}";
			case MPTKCommand.ControlChange:
				return $"Control\tTrk:{Track:00} Ch:{Channel:00}\tTick:{Tick}\tControler:{Controller}\tValue:{Value}";
			case MPTKCommand.KeyAfterTouch:
				return $"KeyAfterTouch\tTrk:{Track:00} Ch:{Channel:00}\tTick:{Tick}\tKey:{Value}\tValue:{Controller}";
			case MPTKCommand.ChannelAfterTouch:
				return $"ChannelAfterTouch\tTrk:{Track:00} Ch:{Channel:00}\tTick:{Tick}\tValue:{Value}";
			case MPTKCommand.PitchWheelChange:
				return $"Pitch Wheel\tTrk:{Track:00} Ch:{Channel:00}\tTick:{Tick}\tValue:{Value}";
			case MPTKCommand.MetaEvent:
			{
				string text = $"Meta\tTrk:{Track:00} Ch:{Channel:00}\tTick:{Tick}\t{Meta} ";
				return Meta switch
				{
					MPTKMeta.KeySignature => text + $"SharpsFlats:{Value} MajorMinor:{Duration}", 
					MPTKMeta.TimeSignmature => text + $"Numerator:{Value} Denominator:{Duration}", 
					MPTKMeta.SetTempo => text + $"Microseconds:{Value} Tempo:{Duration}", 
					_ => text + Info, 
				};
			}
			case MPTKCommand.AutoSensing:
				return $"Auto Sensing";
			default:
				return $"Unknown Command\t:{(int)Command:X2} Ch:{Channel:00}\tTick:{Tick}\tNote:{Value}\tDuration:{Duration,2}\tVelocity:{Velocity} source:{Source}";
			}
		}

		public bool MTPK_ModifySynthParameter(fluid_gen_type genType, float value, MPTKModeGeneratorChange mode)
		{
			bool result = false;
			int num = ConvertIdToIndex(genType);
			if (num >= 0)
			{
				try
				{
					if (GensModifier == null)
					{
						GenModifier.InitListGenerator();
						GensModifier = new GenModifier[Enum.GetNames(typeof(fluid_gen_type)).Length];
					}
					if (GensModifier[num] == null)
					{
						GensModifier[num] = new GenModifier();
					}
					GensModifier[num].Mode = mode;
					GensModifier[num].NormalizedVal = value;
					GensModifier[num].SoundFontVal = Mathf.Lerp(fluid_gen_info.FluidGenInfo[num].min, fluid_gen_info.FluidGenInfo[num].max, value);
					if (Voices != null)
					{
						foreach (fluid_voice voice in Voices)
						{
							voice.fluid_voice_update_param(num);
						}
					}
					result = true;
				}
				catch (Exception ex)
				{
					Debug.LogWarning("MTPK_ModifySynthParameter - " + ex.Message);
				}
			}
			return result;
		}

		private static int ConvertIdToIndex(fluid_gen_type genType)
		{
			if (genType < fluid_gen_type.GEN_STARTADDROFS || (int)genType >= Enum.GetNames(typeof(fluid_gen_type)).Length || !fluid_gen_info.FluidGenInfo[(int)genType].RealTimeChange)
			{
				Debug.LogWarning($"ConvertIdToIndex - fluid_gen_type {genType} {(int)genType} - cannot be modified or outside range");
				return -1;
			}
			return (int)genType;
		}

		public float MTPK_GetSynthParameterDefaultValue(fluid_gen_type genType)
		{
			float result = 0f;
			int num = ConvertIdToIndex(genType);
			if (num >= 0)
			{
				try
				{
					result = Mathf.InverseLerp(fluid_gen_info.FluidGenInfo[num].min, fluid_gen_info.FluidGenInfo[num].max, fluid_gen_info.FluidGenInfo[num].def);
				}
				catch (Exception ex)
				{
					Debug.LogWarning("MTPK_GetSynthParameterDefaultValue - " + ex.Message);
				}
			}
			return result;
		}

		public static string MTPK_GetSynthParameterLabel(fluid_gen_type genType)
		{
			int num = ConvertIdToIndex(genType);
			if (num >= 0)
			{
				try
				{
					GenModifier.InitListGenerator();
					foreach (MPTKListItem item in GenModifier.RealTimeGenerator)
					{
						if (item.Index == num)
						{
							return item.Label;
						}
					}
				}
				catch (Exception ex)
				{
					Debug.LogWarning("MTPK_GetSynthParameterLabel - " + ex.Message);
				}
			}
			return "not found";
		}

		public static List<MPTKListItem> MTPK_GetSynthParameterListGenerator()
		{
			GenModifier.InitListGenerator();
			return GenModifier.RealTimeGenerator;
		}

		public void MTPK_ClearSynthParameter()
		{
			GensModifier = null;
		}
	}
}
