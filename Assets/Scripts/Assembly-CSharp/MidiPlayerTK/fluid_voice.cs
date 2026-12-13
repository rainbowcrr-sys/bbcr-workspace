using System;
using System.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	public class fluid_voice
	{
		public long TimeAtStart;

		public long TimeFromStart;

		public long TimeAtEnd;

		public long NewTimeWrite;

		public long LastTimeWrite;

		public long DeltaTimeWrite;

		private long ticks;

		public MidiSynth synth;

		public MPTKEvent MptkEvent;

		public int IndexActive;

		public long LatenceTick;

		public VoiceAudioSource VoiceAudio;

		public float StartVolume;

		public bool IsLoop;

		public static int LastId;

		public int IdVoice;

		public int IdSession;

		public long DurationTick;

		public long Duration;

		public const uint Nano100ToMilli = 10000u;

		public const int NO_CHANNEL = 255;

		public const float FLUID_MAX_AUDIBLE_FILTER_FC = 19000f;

		public const float FLUID_MIN_AUDIBLE_FILTER_Q = 1.2f;

		public const float FLUID_NOISE_FLOOR = 3E-05f;

		public const int FLUID_MIN_LOOP_SIZE = 2;

		public const int FLUID_MIN_LOOP_PAD = 0;

		public const float FLUID_MIN_VOLENVRELEASE = -7200f;

		public const float M_PI = (float)Math.PI;

		public fluid_voice_status status;

		public int chan;

		public int key;

		public int vel;

		public fluid_channel midiChannel;

		public mptk_channel mptkChannel;

		public HiGen[] gens;

		public List<HiMod> mods;

		public int mod_count;

		public bool has_looped;

		public HiSample sample;

		public int check_sample_sanity_flag;

		public float output_rate;

		public uint FluidTicks;

		public float amp;

		public ulong phase;

		public float phase_incr;

		public float amp_incr;

		public float[] dsp_buf;

		public float pitch_update;

		public float attenuation;

		public float min_attenuation_cB;

		public float root_pitch;

		public int start;

		public int end;

		public int loopstart;

		public int loopend;

		public fluid_env_data[] volenv_data;

		public long volenv_count;

		public fluid_voice_envelope_index volenv_section;

		public float volenv_val;

		public fluid_env_data[] modenv_data;

		public long modenv_count;

		public fluid_voice_envelope_index modenv_section;

		public float modenv_val;

		public float modenv_to_fc;

		public float modenv_to_pitch;

		public float modlfo_val;

		public uint modlfo_delay;

		public float modlfo_incr;

		public float modlfo_to_fc;

		public float modlfo_to_pitch;

		public float modlfo_to_vol;

		public float viblfo_val;

		public long viblfo_delay;

		public float viblfo_incr;

		public float viblfo_to_pitch;

		public float pan;

		private float amp_left;

		private float amp_right;

		private static int[] list_of_generators_to_initialize = new int[34]
		{
			0, 1, 2, 3, 5, 6, 7, 8, 9, 10,
			11, 13, 15, 16, 17, 21, 22, 23, 24, 25,
			26, 27, 28, 30, 33, 34, 35, 36, 38, 46,
			47, 48, 58, 59
		};

		private static int[] list_of_weakgenerators_to_initialize = new int[10] { 0, 1, 2, 3, 17, 46, 47, 48, 58, 59 };

		public const float _ratioHalfTone = 1.0594631f;

		public bool weakDevice;

		public float q_dB;

		public float fres;

		public float reverb_send;

		private float amp_reverb;

		public float chorus_send;

		private float amp_chorus;

		public fluid_iir_filter resonant_filter;

		public static long TicksToMilli(long ticks)
		{
			return ticks / 10000;
		}

		public static float TicksToMilliF(long ticks)
		{
			return (float)ticks / 10000f;
		}

		public fluid_voice(MidiSynth psynth)
		{
			synth = psynth;
			IdSession = -1;
			IdVoice = LastId++;
			weakDevice = !synth.MPTK_CorePlayer && synth.MPTK_WeakDevice;
			gens = new HiGen[Enum.GetNames(typeof(fluid_gen_type)).Length];
			for (int i = 0; i < gens.Length; i++)
			{
				gens[i] = new HiGen();
				gens[i].type = (fluid_gen_type)i;
				gens[i].flags = fluid_gen_flags.GEN_UNUSED;
			}
			status = fluid_voice_status.FLUID_VOICE_CLEAN;
			chan = 255;
			key = 0;
			vel = 0;
			midiChannel = null;
			sample = null;
			output_rate = synth.OutputRate;
			dsp_buf = new float[synth.FLUID_BUFSIZE];
			modenv_data = new fluid_env_data[Enum.GetNames(typeof(fluid_voice_envelope_index)).Length];
			for (int j = 0; j < modenv_data.Length; j++)
			{
				modenv_data[j] = new fluid_env_data();
			}
			volenv_data = new fluid_env_data[Enum.GetNames(typeof(fluid_voice_envelope_index)).Length];
			for (int k = 0; k < volenv_data.Length; k++)
			{
				volenv_data[k] = new fluid_env_data();
			}
			volenv_data[4].count = uint.MaxValue;
			volenv_data[4].coeff = 1f;
			volenv_data[4].incr = 0f;
			volenv_data[4].min = -1f;
			volenv_data[4].max = 2f;
			volenv_data[6].count = uint.MaxValue;
			volenv_data[6].coeff = 0f;
			volenv_data[6].incr = 0f;
			volenv_data[6].min = -1f;
			volenv_data[6].max = 1f;
			modenv_data[4].count = uint.MaxValue;
			modenv_data[4].coeff = 1f;
			modenv_data[4].incr = 0f;
			modenv_data[4].min = -1f;
			modenv_data[4].max = 2f;
			modenv_data[6].count = uint.MaxValue;
			modenv_data[6].coeff = 0f;
			modenv_data[6].incr = 0f;
			modenv_data[6].min = -1f;
			modenv_data[6].max = 1f;
			InitFilter();
		}

		public void fluid_voice_init(mptk_channel mchannel, fluid_channel pchannel, int pkey, int pvel)
		{
			key = pkey;
			vel = pvel;
			midiChannel = pchannel;
			mptkChannel = mchannel;
			chan = midiChannel.channum;
			mod_count = 0;
			FluidTicks = 0u;
			has_looped = false;
			volenv_count = 0L;
			volenv_section = fluid_voice_envelope_index.FLUID_VOICE_ENVDELAY;
			volenv_val = 0f;
			amp = 0f;
			modenv_count = 0L;
			modenv_section = fluid_voice_envelope_index.FLUID_VOICE_ENVDELAY;
			modenv_val = 0f;
			modlfo_val = 0f;
			viblfo_val = 0f;
			HiGen.fluid_gen_init(gens, midiChannel);
		}

		public void fluid_voice_add_mod(HiMod pmod, fluid_voice_addorover_mod mode)
		{
			if ((pmod.Flags1 & 0x10) == 0 && pmod.Src1 != 0 && pmod.Src1 != 2 && pmod.Src1 != 3 && pmod.Src1 != 10 && pmod.Src1 != 13 && pmod.Src1 != 14 && pmod.Src1 != 16)
			{
				Debug.LogFormat($"Ignoring invalid controller, using non-CC source {pmod.Src1}.");
				return;
			}
			if (mode == fluid_voice_addorover_mod.FLUID_VOICE_ADD || mode == fluid_voice_addorover_mod.FLUID_VOICE_OVERWRITE)
			{
				foreach (HiMod mod in mods)
				{
					if (mod.Dest == pmod.Dest && mod.Src1 == pmod.Src1 && mod.Src2 == pmod.Src2 && mod.Flags1 == pmod.Flags1 && mod.Flags2 == pmod.Flags2)
					{
						if (mode == fluid_voice_addorover_mod.FLUID_VOICE_ADD)
						{
							mod.Amount += pmod.Amount;
						}
						else
						{
							mod.Amount = pmod.Amount;
						}
						return;
					}
				}
			}
			if (mods.Count < 64)
			{
				HiMod hiMod = new HiMod();
				hiMod.Amount = pmod.Amount;
				hiMod.Dest = pmod.Dest;
				hiMod.Flags1 = pmod.Flags1;
				hiMod.Flags2 = pmod.Flags2;
				hiMod.Src1 = pmod.Src1;
				hiMod.Src2 = pmod.Src2;
				mods.Add(hiMod);
			}
		}

		public void fluid_voice_start(MPTKEvent note)
		{
			fluid_voice_calculate_runtime_synthesis_parameters();
			if (!weakDevice)
			{
				if (synth.VerboseEnvVolume)
				{
					for (int i = 0; i < 7; i++)
					{
						Debug.LogFormat("Volume Env. {0} {1,24} {2}", i, (fluid_voice_envelope_index)i, volenv_data[i].ToString());
					}
				}
				if (synth.VerboseEnvModulation)
				{
					for (int j = 0; j < 7; j++)
					{
						Debug.LogFormat("Modulation Env. {0} {1,24} {2}", j, (fluid_voice_envelope_index)j, modenv_data[j].ToString());
					}
				}
				if (synth.AdsrSimplified)
				{
					volenv_section = fluid_voice_envelope_index.FLUID_VOICE_ENVDECAY;
					volenv_val = 1f;
					volenv_count = volenv_data[(int)volenv_section].count;
					modenv_section = fluid_voice_envelope_index.FLUID_VOICE_ENVDECAY;
					modenv_val = 1f;
					modenv_count = modenv_data[(int)modenv_section].count;
				}
			}
			else
			{
				volenv_val = 1f;
			}
			StartVolume = synth.MPTK_Volume * (fluid_conv.fluid_atten2amp(attenuation) * fluid_conv.fluid_cb2amp(960f * (1f - volenv_val)));
			IsLoop = (double)gens[54].Val == 3.0 || (double)gens[54].Val == 1.0;
			check_sample_sanity_flag = 2;
			status = fluid_voice_status.FLUID_VOICE_ON;
			LatenceTick = -1L;
			TimeAtStart = note.Delay * 10000 + DateTime.UtcNow.Ticks;
			TimeAtEnd = ((DurationTick > -1) ? (TimeAtStart + DurationTick) : long.MaxValue);
			LastTimeWrite = TimeAtStart;
			if (VoiceAudio != null)
			{
				VoiceAudio.RunUnityThread();
			}
		}

		private void fluid_voice_calculate_runtime_synthesis_parameters()
		{
			foreach (HiMod mod in mods)
			{
				gens[mod.Dest].Mod += mod.fluid_mod_get_value(midiChannel, key, vel);
			}
			if (midiChannel.tuning != null)
			{
				gens[59].Val = midiChannel.tuning.pitch[60] + (gens[56].Val / 100f * midiChannel.tuning.pitch[key] - midiChannel.tuning.pitch[60]);
			}
			else
			{
				gens[59].Val = gens[56].Val * ((float)key - 60f) + 6000f;
			}
			if (!weakDevice)
			{
				int[] array = list_of_generators_to_initialize;
				foreach (int igen in array)
				{
					fluid_voice_update_param(igen);
				}
			}
			else
			{
				int[] array = list_of_weakgenerators_to_initialize;
				foreach (int igen2 in array)
				{
					fluid_voice_update_param(igen2);
				}
			}
			min_attenuation_cB = fluid_voice_get_lower_boundary_for_attenuation();
			if (synth.VerboseEnvVolume)
			{
				Debug.Log($"min_attenuation_cB:{min_attenuation_cB}");
			}
		}

		private float fluid_voice_get_lower_boundary_for_attenuation()
		{
			float num = 0f;
			foreach (HiMod mod in mods)
			{
				if (mod.Dest == 48 && ((mod.Flags1 & 0x10) > 0 || (mod.Flags2 & 0x10) > 0))
				{
					float num2 = mod.fluid_mod_get_value(midiChannel, key, vel);
					float num3 = Mathf.Abs(mod.Amount);
					num3 = ((mod.Src1 != 14 && (mod.Flags1 & 2) <= 0 && (mod.Flags2 & 2) <= 0 && !(mod.Amount < 0f)) ? 0f : (num3 * -1f));
					if (num2 > num3)
					{
						num += num2 - num3;
					}
				}
			}
			float num4 = attenuation - num;
			if (num4 < 0f)
			{
				num4 = 0f;
			}
			return num4;
		}

		public void fluid_voice_update_param(int igen)
		{
			float num = CalculateGeneratorValue(igen);
			switch (igen)
			{
			case 17:
				pan = num;
				if (synth.MPTK_CorePlayer)
				{
					amp_left = mptkChannel.volume;
					amp_right = mptkChannel.volume;
					if (synth.MPTK_EnablePanChange)
					{
						amp_left *= fluid_conv.fluid_pan(pan, left: true);
						amp_right *= fluid_conv.fluid_pan(pan, left: false);
					}
					if (synth.VerboseCalcGen)
					{
						Debug.LogFormat($"Calc {(fluid_gen_type)igen} EnablePanChange={synth.MPTK_EnablePanChange} synth.gain={synth.gain:0.00} pan={pan:0.00} amp_left={amp_left:0.00} amp_right={amp_right:0.00} mptkChannel.volume={mptkChannel.volume} preset={midiChannel.preset.Num}");
					}
				}
				break;
			case 48:
				attenuation = ((num < 0f) ? 0f : ((num > 14440f) ? 1440f : num));
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat($"Channel:{chan} Calc {(fluid_gen_type)igen} genVal:{num} attenuation ={attenuation:0.00}");
				}
				break;
			case 51:
			case 52:
			case 59:
				pitch_update = CalculateGeneratorValue(59) + CalculateGeneratorValue(51) * 100f + CalculateGeneratorValue(52);
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} pitch={1:0.00} root_pitch={2:0.00} ", (fluid_gen_type)igen, pitch_update, root_pitch);
				}
				break;
			case 16:
				reverb_send = num / 1000f;
				reverb_send = ((reverb_send < 0f) ? 0f : ((reverb_send > 1f) ? 1f : reverb_send));
				amp_reverb = reverb_send;
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} reverb_send={1:0.00} amp_reverb={2:0.00}", (fluid_gen_type)igen, reverb_send, amp_reverb);
				}
				break;
			case 15:
				chorus_send = num / 1000f;
				chorus_send = ((chorus_send < 0f) ? 0f : ((chorus_send > 1f) ? 1f : chorus_send));
				amp_chorus = chorus_send;
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} chorus_send={1:0.00} amp_chorus={2:0.00}", (fluid_gen_type)igen, chorus_send, amp_chorus);
				}
				break;
			case 58:
				if (num > -1f)
				{
					root_pitch = num * 100f - (float)sample.PitchAdj;
				}
				else
				{
					root_pitch = (float)sample.OrigPitch * 100f - (float)sample.PitchAdj;
				}
				if (synth.MPTK_CorePlayer)
				{
					root_pitch = fluid_conv.fluid_ct2hz(root_pitch);
					root_pitch *= output_rate / (float)sample.SampleRate;
				}
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} root_pitch={1:0.00} sample_PitchAdj={2:0.00}", (fluid_gen_type)igen, root_pitch, sample.PitchAdj);
				}
				break;
			case 8:
				fres = num;
				resonant_filter.fluid_iir_filter_set_fres(fres);
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} Fres={1:0.00} val={2:0.00}", (fluid_gen_type)igen, fres, num);
				}
				break;
			case 9:
				q_dB = num / 10f;
				resonant_filter.fluid_iir_filter_set_q(q_dB, synth.MPTK_SFFilterQModOffset);
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} q_dB={1:0.00} MPTK_SFFilterQModOffset={2:0.00}", (fluid_gen_type)igen, q_dB, synth.MPTK_SFFilterQModOffset);
				}
				break;
			case 5:
				modlfo_to_pitch = ((num < -12000f) ? (-12000f) : ((num > 12000f) ? 12000f : num));
				break;
			case 13:
				modlfo_to_vol = ((num < -960f) ? (-960f) : ((num > 960f) ? 960f : num));
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} modlfo_to_vol={1:0.00}", (fluid_gen_type)igen, modlfo_to_vol);
				}
				break;
			case 10:
				modlfo_to_fc = ((num < -12000f) ? (-12000f) : ((num > 12000f) ? 12000f : num));
				break;
			case 21:
			{
				float tc3 = ((num < -12000f) ? (-12000f) : ((num > 5000f) ? 5000f : num));
				modlfo_delay = (uint)(output_rate * fluid_conv.fluid_tc2sec_delay(tc3));
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} modlfo_delay={1:0.00} ms", (fluid_gen_type)igen, modlfo_delay / 10000);
				}
				break;
			}
			case 22:
			{
				float num16 = ((num < -16000f) ? (-16000f) : ((num > 4500f) ? 4500f : num));
				modlfo_incr = 4f * (float)synth.FLUID_BUFSIZE * fluid_conv.fluid_act2hz(num16) / output_rate;
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} modlfo_incr={1:0.00} x={2:0.00}", (fluid_gen_type)igen, modlfo_incr, num16);
				}
				break;
			}
			case 24:
			{
				float num20 = ((num < -16000f) ? (-16000f) : ((num > 4500f) ? 4500f : num));
				viblfo_incr = 4f * (float)synth.FLUID_BUFSIZE * fluid_conv.fluid_act2hz(num20) / output_rate;
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} viblfo_incr={1:0.00} x={2:0.00}", (fluid_gen_type)igen, viblfo_incr, num20);
				}
				break;
			}
			case 23:
			{
				float num15 = ((num < -12000f) ? (-12000f) : ((num > 5000f) ? 5000f : num));
				viblfo_delay = (uint)(output_rate * fluid_conv.fluid_tc2sec_delay(num15));
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} viblfo_delay={1:0.00} x={2:0.00}", (fluid_gen_type)igen, viblfo_delay, num15);
				}
				break;
			}
			case 6:
				viblfo_to_pitch = ((num < -12000f) ? (-12000f) : ((num > 12000f) ? 12000f : num));
				if (synth.VerboseCalcGen)
				{
					Debug.LogFormat("Calc {0} viblfo_to_pitch={1:0.00} val={2:0.00}", (fluid_gen_type)igen, viblfo_to_pitch, num);
				}
				break;
			case 46:
			{
				int num10 = Convert.ToInt32(num);
				if (num10 >= 0)
				{
					key = num10;
				}
				break;
			}
			case 47:
			{
				int num5 = Convert.ToInt32(num);
				if (num5 >= 0)
				{
					vel = num5;
				}
				break;
			}
			case 7:
				modenv_to_pitch = ((num < -12000f) ? (-12000f) : ((num > 12000f) ? 12000f : num));
				break;
			case 11:
				modenv_to_fc = ((num < -12000f) ? (-12000f) : ((num > 12000f) ? 12000f : num));
				break;
			case 0:
			case 4:
				if (sample != null)
				{
					start = (int)((float)(sample.Start + (int)gens[0].Val) + gens[0].Mod + (float)(32768 * (int)gens[4].Val) + gens[4].Mod);
					if (start >= sample.Data.Length)
					{
						start = sample.Data.Length - 1;
					}
					check_sample_sanity_flag = 1;
				}
				break;
			case 1:
			case 12:
				if (sample != null)
				{
					end = (int)((float)(sample.End - 1 + (int)gens[1].Val) + gens[1].Mod + (float)(32768 * (int)gens[12].Val) + gens[12].Mod);
					if (end >= sample.Data.Length)
					{
						end = sample.Data.Length - 1;
					}
					check_sample_sanity_flag = 1;
				}
				break;
			case 2:
			case 45:
				if (sample != null)
				{
					loopstart = (int)((float)(sample.LoopStart + (int)gens[2].Val) + gens[2].Mod + (float)(32768 * (int)gens[45].Val) + gens[45].Mod);
					if (loopstart >= sample.Data.Length)
					{
						loopstart = sample.Data.Length - 1;
					}
					check_sample_sanity_flag = 1;
				}
				break;
			case 3:
			case 50:
				if (sample != null)
				{
					loopend = (int)((float)(sample.LoopEnd + (int)gens[3].Val) + gens[3].Mod + (float)(32768 * (int)gens[50].Val) + gens[50].Mod);
					if (loopend >= sample.Data.Length)
					{
						loopend = sample.Data.Length - 1;
					}
					check_sample_sanity_flag = 1;
				}
				break;
			case 33:
			{
				float tc = ((num < -12000f) ? (-12000f) : ((num > 5000f) ? 5000f : num));
				uint count = (synth.MPTK_CorePlayer ? Convert.ToUInt32(output_rate * fluid_conv.fluid_tc2sec_delay(tc) / (float)synth.FLUID_BUFSIZE) : Convert.ToUInt32(10000f * fluid_conv.fluid_tc2sec_delay(tc) * 1000f));
				volenv_data[0].count = count;
				volenv_data[0].coeff = 0f;
				volenv_data[0].incr = 0f;
				volenv_data[0].min = -1f;
				volenv_data[0].max = 1f;
				if (synth.VerboseCalcGen)
				{
					Debug.Log($"Calc {(fluid_gen_type)igen} count={volenv_data[0].count} ms. ");
				}
				break;
			}
			case 34:
			{
				float num6 = ((num < -12000f) ? (-12000f) : ((num > 8000f) ? 8000f : num));
				uint num7 = (synth.MPTK_CorePlayer ? (1 + Convert.ToUInt32(output_rate * fluid_conv.fluid_tc2sec_attack(num6) / (float)synth.FLUID_BUFSIZE)) : Convert.ToUInt32(10000f * fluid_conv.fluid_tc2sec_attack(num6) * 1000f));
				volenv_data[1].count = num7;
				volenv_data[1].coeff = 1f;
				volenv_data[1].incr = ((num7 != 0) ? (1f / (float)num7) : 0f);
				volenv_data[1].min = -1f;
				volenv_data[1].max = 1f;
				if (synth.VerboseCalcGen)
				{
					Debug.Log($"Calc {(fluid_gen_type)igen} genVal={num6:F7} count={volenv_data[1].count} ms. incr={volenv_data[1].incr:F7} fluid_tc2sec_attack(x)={fluid_conv.fluid_tc2sec_attack(num6):F7}");
				}
				break;
			}
			case 35:
			case 39:
			{
				uint count4 = (synth.MPTK_CorePlayer ? calculate_hold_decay_buffers(35, 39, is_decay: false) : ((uint)(10000f * calculate_hold_decay_ms(35, 39, is_decay: false))));
				volenv_data[2].count = count4;
				volenv_data[2].coeff = 1f;
				volenv_data[2].incr = 0f;
				volenv_data[2].min = -1f;
				volenv_data[2].max = 2f;
				if (synth.VerboseCalcGen)
				{
					Debug.Log($"Calc {(fluid_gen_type)igen} count={volenv_data[2].count} calculate_hold_decay_ms={calculate_hold_decay_ms(35, 39, is_decay: false):F7} ");
				}
				break;
			}
			case 36:
			case 37:
			case 40:
			{
				float num11 = 1f - 0.001f * CalculateGeneratorValue(37);
				num11 = ((num11 < 0f) ? 0f : ((num11 > 1f) ? 1f : num11));
				uint num12 = (synth.MPTK_CorePlayer ? calculate_hold_decay_buffers(36, 40, is_decay: true) : ((uint)(10000f * calculate_hold_decay_ms(36, 40, is_decay: true))));
				volenv_data[3].count = num12;
				volenv_data[3].coeff = 1f;
				volenv_data[3].incr = (((float)num12 != 0f) ? (-1f / (float)num12) : 0f);
				volenv_data[3].min = num11;
				volenv_data[3].max = 2f;
				if (synth.VerboseCalcGen)
				{
					Debug.Log($"Calc {(fluid_gen_type)igen} y={num11:F7} count={volenv_data[3].count} incr={volenv_data[3].incr:F7}");
				}
				break;
			}
			case 38:
			{
				float num17 = ((num < -7200f) ? (-7200f) : ((num > 8000f) ? 8000f : num));
				uint num18;
				if (synth.MPTK_CorePlayer)
				{
					num18 = 1 + (uint)(output_rate * fluid_conv.fluid_tc2sec_release(num17) * synth.MPTK_ReleaseTimeMod / (float)synth.FLUID_BUFSIZE);
				}
				else
				{
					uint num19 = (uint)(10000f * fluid_conv.fluid_tc2sec_release(num17) * 1000f);
					num18 = ((num19 < synth.MPTK_ReleaseTimeMin) ? synth.MPTK_ReleaseTimeMin : num19);
				}
				volenv_data[5].count = num18;
				volenv_data[5].coeff = 1f;
				volenv_data[5].incr = ((num18 != 0) ? (-1f / (float)num18) : 0f);
				volenv_data[5].min = 0f;
				volenv_data[5].max = 1f;
				if (synth.VerboseCalcGen)
				{
					Debug.Log($"Calc {(fluid_gen_type)igen} genVal={num17:F7} count={volenv_data[5].count} ms. incr={volenv_data[5].incr:F7} fluid_tc2sec_release(x)={fluid_conv.fluid_tc2sec_release(num17):F7}");
				}
				break;
			}
			case 25:
			{
				float tc2 = ((num < -12000f) ? (-12000f) : ((num > 5000f) ? 5000f : num));
				uint count2 = (synth.MPTK_CorePlayer ? Convert.ToUInt32(output_rate * fluid_conv.fluid_tc2sec_delay(tc2) / (float)synth.FLUID_BUFSIZE) : Convert.ToUInt32(10000f * fluid_conv.fluid_tc2sec_delay(tc2) * 1000f));
				modenv_data[0].count = count2;
				modenv_data[0].coeff = 0f;
				modenv_data[0].incr = 0f;
				modenv_data[0].min = -1f;
				modenv_data[0].max = 1f;
				if (synth.VerboseCalcGen)
				{
					Debug.Log($"Calc {(fluid_gen_type)igen} count={modenv_data[0].count} ms. ");
				}
				break;
			}
			case 26:
			{
				float num8 = ((num < -12000f) ? (-12000f) : ((num > 8000f) ? 8000f : num));
				uint num9 = (synth.MPTK_CorePlayer ? (1 + Convert.ToUInt32(output_rate * fluid_conv.fluid_tc2sec_attack(num8) / (float)synth.FLUID_BUFSIZE)) : Convert.ToUInt32(10000f * fluid_conv.fluid_tc2sec_attack(num8) * 1000f));
				modenv_data[1].count = num9;
				modenv_data[1].coeff = 1f;
				modenv_data[1].incr = ((num9 != 0) ? (1f / (float)num9) : 0f);
				modenv_data[1].min = -1f;
				modenv_data[1].max = 1f;
				if (synth.VerboseCalcGen)
				{
					Debug.Log($"Calc {(fluid_gen_type)igen} x={num8:F7} count={modenv_data[1].count} ms. incr={modenv_data[1].incr:F7}");
				}
				break;
			}
			case 27:
			case 31:
			{
				uint count3 = (synth.MPTK_CorePlayer ? calculate_hold_decay_buffers(27, 31, is_decay: false) : ((uint)(10000f * calculate_hold_decay_ms(27, 31, is_decay: false))));
				modenv_data[2].count = count3;
				modenv_data[2].coeff = 1f;
				modenv_data[2].incr = 0f;
				modenv_data[2].min = -1f;
				modenv_data[2].max = 2f;
				if (synth.VerboseCalcGen)
				{
					Debug.Log($"Calc {(fluid_gen_type)igen} count={modenv_data[2].count} ms={calculate_hold_decay_ms(27, 31, is_decay: false)} ");
				}
				break;
			}
			case 28:
			case 29:
			case 32:
			{
				uint num13 = (synth.MPTK_CorePlayer ? calculate_hold_decay_buffers(28, 32, is_decay: true) : ((uint)(10000f * calculate_hold_decay_ms(28, 32, is_decay: true))));
				float num14 = 1f - 0.001f * CalculateGeneratorValue(29);
				num14 = ((num14 < 0f) ? 0f : ((num14 > 1f) ? 1f : num14));
				modenv_data[3].count = num13;
				modenv_data[3].coeff = 1f;
				modenv_data[3].incr = (((float)num13 != 0f) ? (-1f / (float)num13) : 0f);
				modenv_data[3].min = num14;
				modenv_data[3].max = 2f;
				if (synth.VerboseCalcGen)
				{
					Debug.Log($"Calc {(fluid_gen_type)igen} y={num14:0.:F7} count={modenv_data[3].count} incr={modenv_data[3].incr:F7}");
				}
				break;
			}
			case 30:
			{
				float num2 = ((num < -12000f) ? (-12000f) : ((num > 8000f) ? 8000f : num));
				uint num3;
				if (synth.MPTK_CorePlayer)
				{
					num3 = 1 + (uint)(output_rate * fluid_conv.fluid_tc2sec_release(num2) / (float)synth.FLUID_BUFSIZE);
				}
				else
				{
					uint num4 = (uint)(10000f * fluid_conv.fluid_tc2sec_release(num2) * 1000f);
					num3 = ((num4 < synth.MPTK_ReleaseTimeMin) ? synth.MPTK_ReleaseTimeMin : num4);
				}
				modenv_data[5].count = num3;
				modenv_data[5].coeff = 1f;
				modenv_data[5].incr = ((num3 != 0) ? (-1f / (float)num3) : 0f);
				modenv_data[5].min = 0f;
				modenv_data[5].max = 2f;
				if (synth.VerboseCalcGen)
				{
					Debug.Log($"Calc {(fluid_gen_type)igen} x={num2:F7} count={modenv_data[5].count} ms. incr={modenv_data[5].incr:F7} tc2msec_release(x)={fluid_conv.fluid_tc2sec_release(num2):F7}");
				}
				break;
			}
			case 14:
			case 18:
			case 19:
			case 20:
			case 41:
			case 42:
			case 43:
			case 44:
			case 49:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
				break;
			}
		}

		private float CalculateGeneratorValue(int igen)
		{
			float num = gens[igen].Val;
			if (MptkEvent != null && MptkEvent.GensModifier != null && MptkEvent.GensModifier[igen] != null)
			{
				switch (MptkEvent.GensModifier[igen].Mode)
				{
				case MPTKModeGeneratorChange.Override:
					num = MptkEvent.GensModifier[igen].SoundFontVal;
					break;
				case MPTKModeGeneratorChange.Reinforce:
					num += MptkEvent.GensModifier[igen].SoundFontVal;
					break;
				}
			}
			return num + gens[igen].Mod;
		}

		private uint calculate_hold_decay_buffers(int gen_base, int gen_key2base, bool is_decay)
		{
			float num = CalculateGeneratorValue(gen_base) + CalculateGeneratorValue(gen_key2base) * (60f - (float)key);
			if (is_decay)
			{
				if (num > 8000f)
				{
					num = 8000f;
				}
			}
			else
			{
				if (num > 5000f)
				{
					num = 5000f;
				}
				if (num <= -32768f)
				{
					return 0u;
				}
			}
			if (num < -12000f)
			{
				num = -12000f;
			}
			float num2 = Mathf.Pow(2f, num / 1200f);
			return (uint)(output_rate * num2 / (float)synth.FLUID_BUFSIZE + 0.5f);
		}

		private float calculate_hold_decay_ms(int gen_base, int gen_key2base, bool is_decay)
		{
			float num = CalculateGeneratorValue(gen_base) + CalculateGeneratorValue(gen_key2base) * (60f - (float)key);
			if (is_decay)
			{
				if (num > 8000f)
				{
					num = 8000f;
				}
			}
			else
			{
				if (num > 5000f)
				{
					num = 5000f;
				}
				if (num <= -32768f)
				{
					return 0f;
				}
			}
			if (num < -12000f)
			{
				num = -12000f;
			}
			return Mathf.Pow(2f, num / 1200f) * 1000f;
		}

		public void fluid_voice_modulate(int cc, int ctrl)
		{
			for (int i = 0; i < mods.Count; i++)
			{
				HiMod hiMod = mods[i];
				if ((hiMod.Src1 != ctrl || (hiMod.Flags1 & 0x10) == 0 || cc == 0) && (hiMod.Src1 != ctrl || (hiMod.Flags1 & 0x10) != 0 || cc != 0) && (hiMod.Src2 != ctrl || (hiMod.Flags2 & 0x10) == 0 || cc == 0) && (hiMod.Src2 != ctrl || (hiMod.Flags2 & 0x10) != 0 || cc != 0))
				{
					continue;
				}
				int dest = hiMod.Dest;
				float num = 0f;
				for (int j = 0; j < mods.Count; j++)
				{
					HiMod hiMod2 = mods[j];
					if (hiMod2.Dest == dest)
					{
						num += hiMod2.fluid_mod_get_value(midiChannel, key, vel);
					}
				}
				gens[dest].Mod = num;
				if (synth.VerboseController)
				{
					Debug.Log($"Modulate Chan={midiChannel.channum} CC={cc} Controller={(fluid_mod_src)ctrl} Gen:{(fluid_gen_type)dest} Value:{num:F2}");
				}
				fluid_voice_update_param(dest);
			}
		}

		public void fluid_voice_modulate_all()
		{
			foreach (HiMod mod in mods)
			{
				gens[mod.Dest].Mod += mod.fluid_mod_get_value(midiChannel, key, vel);
				int dest = mod.Dest;
				float num = 0f;
				foreach (HiMod mod2 in mods)
				{
					if (mod2.Dest == dest)
					{
						num += mod2.fluid_mod_get_value(midiChannel, key, vel);
					}
				}
				gens[dest].Mod = num;
				fluid_voice_update_param(dest);
			}
		}

		private void fluid_voice_check_sample_sanity()
		{
			int num = (int)sample.Start;
			int num2 = (int)sample.End;
			int num3 = (int)sample.Start;
			int num4 = (int)(sample.End + 1);
			if (check_sample_sanity_flag == 0)
			{
				return;
			}
			if (start < num)
			{
				start = num;
			}
			else if (start > num2)
			{
				start = num2;
			}
			if (end < num)
			{
				end = num;
			}
			else if (end > num2)
			{
				end = num2;
			}
			if (start > end)
			{
				int num5 = start;
				start = end;
				end = num5;
			}
			if (start == end)
			{
				fluid_voice_off();
				return;
			}
			if (IsLoop)
			{
				if (loopstart < num3)
				{
					loopstart = num3;
				}
				else if (loopstart > num4)
				{
					loopstart = num4;
				}
				if (loopend < num3)
				{
					loopend = num3;
				}
				else if (loopend > num4)
				{
					loopend = num4;
				}
				if (loopstart > loopend)
				{
					int num6 = loopstart;
					loopstart = loopend;
					loopend = num6;
				}
				if (loopend < loopstart + 2)
				{
					gens[54].Val = 0f;
					IsLoop = false;
				}
				if (loopstart >= (int)sample.LoopStart)
				{
					_ = loopend;
					_ = sample.LoopEnd;
				}
			}
			if ((check_sample_sanity_flag & 2) != 0)
			{
				if (num4 - num3 < 2 && (gens[54].Val == 3f || gens[54].Val == 1f))
				{
					gens[54].Val = 0f;
				}
				phase = (ulong)((long)start << 32);
			}
			if (((gens[54].Val == 3f && volenv_section < fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE) || gens[54].Val == 1f) && (int)phase >= loopend)
			{
				phase = (ulong)((long)loopstart << 32);
			}
			check_sample_sanity_flag = 0;
		}

		public int fluid_voice_write(long onAudioFilterTicks, float[] dsp_left_buf, float[] dsp_right_buf, float[] dsp_reverb_buf, float[] dsp_chorus_buf)
		{
			ticks = onAudioFilterTicks;
			if (synth.VerboseSynth)
			{
				NewTimeWrite = ticks;
				DeltaTimeWrite = NewTimeWrite - LastTimeWrite;
				LastTimeWrite = NewTimeWrite;
				TimeFromStart = NewTimeWrite - TimeAtStart;
			}
			Array.Clear(dsp_buf, 0, synth.FLUID_BUFSIZE);
			if (DurationTick >= 0 && volenv_section != fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE && ticks > TimeAtEnd && (IsLoop || !synth.keepPlayingNonLooped))
			{
				if (synth.VerboseEnvVolume)
				{
					DebugVolEnv("Over");
				}
				fluid_voice_noteoff();
			}
			fluid_voice_check_sample_sanity();
			fluid_env_data fluid_env_data2 = volenv_data[(int)volenv_section];
			while (volenv_count >= fluid_env_data2.count)
			{
				volenv_section++;
				fluid_env_data2 = volenv_data[(int)volenv_section];
				volenv_count = 0L;
				if (synth.VerboseEnvVolume)
				{
					DebugVolEnv("Next");
				}
			}
			float num = fluid_env_data2.coeff * volenv_val + fluid_env_data2.incr;
			if (num < fluid_env_data2.min)
			{
				num = fluid_env_data2.min;
				volenv_section++;
				volenv_count = 0L;
				if (synth.VerboseEnvVolume)
				{
					DebugVolEnv("Min");
				}
			}
			else if (num > fluid_env_data2.max)
			{
				num = fluid_env_data2.max;
				volenv_section++;
				volenv_count = 0L;
				if (synth.VerboseEnvVolume)
				{
					DebugVolEnv("Max");
				}
			}
			volenv_val = num;
			volenv_count++;
			if (volenv_section == fluid_voice_envelope_index.FLUID_VOICE_ENVFINISHED)
			{
				fluid_voice_off();
				return 0;
			}
			if (synth.MPTK_ApplyRealTimeModulator)
			{
				fluid_env_data2 = modenv_data[(int)modenv_section];
				while (modenv_count >= fluid_env_data2.count)
				{
					modenv_section++;
					fluid_env_data2 = modenv_data[(int)modenv_section];
					modenv_count = 0L;
					if (synth.VerboseEnvModulation)
					{
						DebugModEnv("Next");
					}
				}
				num = fluid_env_data2.coeff * modenv_val + fluid_env_data2.incr;
				if (num < fluid_env_data2.min)
				{
					num = fluid_env_data2.min;
					modenv_section++;
					modenv_count = 0L;
					if (synth.VerboseEnvModulation)
					{
						DebugModEnv("Min");
					}
				}
				else if (num > fluid_env_data2.max)
				{
					num = fluid_env_data2.max;
					modenv_section++;
					modenv_count = 0L;
					if (synth.VerboseEnvModulation)
					{
						DebugModEnv("Max");
					}
				}
				modenv_val = num;
				modenv_count++;
			}
			if (synth.MPTK_ApplyModLfo && FluidTicks >= modlfo_delay)
			{
				modlfo_val += modlfo_incr;
				if (modlfo_val > 1f)
				{
					modlfo_incr = 0f - modlfo_incr;
					modlfo_val = 2f - modlfo_val;
				}
				else if (modlfo_val < -1f)
				{
					modlfo_incr = 0f - modlfo_incr;
					modlfo_val = -2f - modlfo_val;
				}
			}
			if (synth.MPTK_ApplyVibLfo && FluidTicks >= viblfo_delay)
			{
				viblfo_val += viblfo_incr;
				if (viblfo_val > 1f)
				{
					viblfo_incr = 0f - viblfo_incr;
					viblfo_val = 2f - viblfo_val;
				}
				else if (viblfo_val < -1f)
				{
					viblfo_incr = 0f - viblfo_incr;
					viblfo_val = -2f - viblfo_val;
				}
			}
			if (volenv_section != fluid_voice_envelope_index.FLUID_VOICE_ENVDELAY)
			{
				float num2 = 0f;
				float num3;
				if (volenv_section == fluid_voice_envelope_index.FLUID_VOICE_ENVATTACK)
				{
					num3 = fluid_conv.fluid_atten2amp(attenuation) * fluid_conv.fluid_cb2amp(modlfo_val * (0f - modlfo_to_vol)) * volenv_val;
				}
				else
				{
					num3 = fluid_conv.fluid_atten2amp(attenuation) * fluid_conv.fluid_cb2amp(960f * (1f - volenv_val) + modlfo_val * (0f - modlfo_to_vol));
					num2 = fluid_conv.fluid_atten2amp(min_attenuation_cB) * volenv_val;
					if (num2 <= synth.MPTK_CutOffVolume)
					{
						if (synth.VerboseVoice)
						{
							DebugVolEnv($"CutOff {num2:F2} < {synth.MPTK_CutOffVolume:F2}");
						}
						fluid_voice_off();
						goto IL_0639;
					}
				}
				amp_incr = (num3 - amp) / (float)synth.FLUID_BUFSIZE;
				if (synth.VerboseVolume)
				{
					DebugVolume($"amp_max:{num2:F2} target_amp:{num3:F2} amp:{amp:F2} CutOff:{synth.MPTK_CutOffVolume:F2}");
				}
				if (amp != 0f || amp_incr != 0f)
				{
					phase_incr = fluid_conv.fluid_ct2hz_real(pitch_update + modlfo_val * modlfo_to_pitch + viblfo_val * viblfo_to_pitch + modenv_val * modenv_to_pitch) / root_pitch;
					if (phase_incr == 0f)
					{
						phase_incr = 1f;
					}
					int num4 = 0;
					num4 = synth.InterpolationMethod switch
					{
						fluid_interp.None => fluid_dsp_float.fluid_dsp_float_interpolate_none(this), 
						fluid_interp.Cubic => fluid_dsp_float.fluid_dsp_float_interpolate_4th_order(this), 
						fluid_interp.Order7 => fluid_dsp_float.fluid_dsp_float_interpolate_7th_order(this), 
						_ => fluid_dsp_float.fluid_dsp_float_interpolate_linear(this), 
					};
					CalcAndApplyFilter(num4);
					if (num4 > 0)
					{
						fluid_voice_effects(num4, dsp_left_buf, dsp_right_buf, dsp_reverb_buf, dsp_chorus_buf);
					}
					if (num4 < synth.FLUID_BUFSIZE)
					{
						fluid_voice_off();
					}
				}
			}
			goto IL_0639;
			IL_0639:
			FluidTicks += (uint)synth.FLUID_BUFSIZE;
			return 0;
		}

		private void fluid_voice_effects(int count, float[] dsp_left_buf, float[] dsp_right_buf, float[] dsp_reverb_buf, float[] dsp_chorus_buf)
		{
			if (!synth.MPTK_EnablePanChange || (-0.5f < pan && pan < 0.5f))
			{
				for (int i = 0; i < count; i++)
				{
					float num = amp_left * dsp_buf[i];
					dsp_left_buf[i] += num;
					dsp_right_buf[i] += num;
				}
			}
			else
			{
				if (amp_left != 0f)
				{
					for (int i = 0; i < count; i++)
					{
						dsp_left_buf[i] += amp_left * dsp_buf[i];
					}
				}
				if (amp_right != 0f)
				{
					for (int i = 0; i < count; i++)
					{
						dsp_right_buf[i] += amp_right * dsp_buf[i];
					}
				}
			}
			ApplyEffect(count, dsp_reverb_buf, dsp_chorus_buf);
		}

		public IEnumerator<float> Release()
		{
			fluid_voice_noteoff(force: true);
			yield return 0f;
		}

		public void fluid_voice_noteoff(bool force = false)
		{
			if (status != fluid_voice_status.FLUID_VOICE_ON && status != fluid_voice_status.FLUID_VOICE_SUSTAINED)
			{
				return;
			}
			if (!weakDevice)
			{
				if (!force && midiChannel != null && midiChannel.cc[64] >= 64)
				{
					status = fluid_voice_status.FLUID_VOICE_SUSTAINED;
					return;
				}
				if (volenv_section == fluid_voice_envelope_index.FLUID_VOICE_ENVATTACK)
				{
					if (volenv_val > 0f)
					{
						float num2;
						if (synth.MPTK_ApplyModLfo)
						{
							float num = modlfo_val * (0f - modlfo_to_vol);
							float f = volenv_val * Mathf.Pow(10f, num / -200f);
							num2 = 0f - ((-200f * Mathf.Log(f) / Mathf.Log(10f) - num) / 960f - 1f);
						}
						else
						{
							num2 = Convert.ToInt64(0f - (-200f * Mathf.Log(volenv_val) / Mathf.Log(10f) / 960f - 1f));
						}
						volenv_val = ((num2 > 1f) ? 1f : ((num2 < 0f) ? 0f : num2));
					}
					if (synth.VerboseEnvVolume)
					{
						DebugVolEnv("noteoff ATTACK");
					}
				}
				volenv_section = fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE;
				volenv_count = 0L;
				if (synth.VerboseEnvVolume)
				{
					DebugVolEnv("noteoff");
				}
				modenv_section = fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE;
				modenv_count = 0L;
				if (synth.VerboseEnvModulation)
				{
					DebugModEnv("noteoff");
				}
			}
			else
			{
				volenv_section = fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE;
				volenv_count = 0L;
			}
		}

		public int fluid_voice_kill_excl()
		{
			if (status != fluid_voice_status.FLUID_VOICE_ON || status == fluid_voice_status.FLUID_VOICE_SUSTAINED)
			{
				return 0;
			}
			gens[57].Val = 0f;
			gens[57].flags = fluid_gen_flags.GEN_SET_INSTRUMENT;
			if (synth.VerboseKillByExclusive)
			{
				DebugKillByExclusive($"Release sample with class {gens[57].Val}");
			}
			if (volenv_section != fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE)
			{
				volenv_section = fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE;
				volenv_count = 0L;
				modenv_section = fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE;
				modenv_count = 0L;
			}
			gens[38].Val = -200f;
			gens[38].flags = fluid_gen_flags.GEN_SET_INSTRUMENT;
			fluid_voice_update_param(38);
			gens[30].Val = -200f;
			gens[30].flags = fluid_gen_flags.GEN_SET_INSTRUMENT;
			fluid_voice_update_param(30);
			return 0;
		}

		public void fluid_voice_off()
		{
			chan = 255;
			volenv_section = fluid_voice_envelope_index.FLUID_VOICE_ENVFINISHED;
			if (synth.VerboseVoice)
			{
				DebugSynth("fluid_voice_off");
			}
			volenv_count = 0L;
			if (VoiceAudio != null && VoiceAudio.Audiosource != null)
			{
				VoiceAudio.Audiosource.volume = 0f;
			}
			modenv_section = fluid_voice_envelope_index.FLUID_VOICE_ENVFINISHED;
			modenv_count = 0L;
			status = fluid_voice_status.FLUID_VOICE_OFF;
		}

		public void DebugKillByExclusive(string info)
		{
			Debug.LogFormat($"KillByExclusive - [{IdVoice,4}] TimeFromStart:{TicksToMilli(ticks - TimeAtStart)} ms Delta:{TicksToMilliF(DeltaTimeWrite):F2} ms {sample.Name} {info}");
		}

		public void DebugSynth(string info)
		{
			Debug.LogFormat($"Synth - [{IdVoice,4}] TimeFromStart:{TicksToMilli(ticks - TimeAtStart)} ms Delta:{TicksToMilliF(DeltaTimeWrite):F2} ms {info}");
		}

		public void DebugOverload(string info)
		{
			Debug.LogFormat($"Overload - [{IdVoice,4}] TimeFromStart:{TicksToMilli(ticks - TimeAtStart)} ms Delta:{TicksToMilliF(DeltaTimeWrite):F2} ms {info}");
		}

		public void DebugVolume(string info)
		{
			Debug.LogFormat($"Volume - [{IdVoice,4}] TimeFromStart:{TicksToMilli(ticks - TimeAtStart)} ms Delta:{TicksToMilliF(DeltaTimeWrite):F2} ms {volenv_section} {info}");
		}

		public void DebugVolEnv(string info)
		{
			Debug.LogFormat("VolEnv - [{0,4}] {1,-25} TimeFromStart:{2} ms Delta:{3:F2} ms section:{4} volenv_val:{5:0.000} volenv_count:{6} incr:{7:0.0000} coeff:{8:0.00}", IdVoice, info, TicksToMilli(ticks - TimeAtStart), TicksToMilliF(DeltaTimeWrite), volenv_section, volenv_val, volenv_data[(int)volenv_section].count, volenv_data[(int)volenv_section].incr, volenv_data[(int)volenv_section].coeff);
		}

		public void DebugModEnv(string info)
		{
			Debug.LogFormat("ModEnv - [{0,4}] {1,-15} TimeFromStart:{2:0.000} Delta:{3:0.000} section:{4} modenv_val:{5:0.000} modenv_count:{6} incr:{7:0.0000}", IdVoice, info, TicksToMilli(ticks - TimeAtStart), TicksToMilliF(DeltaTimeWrite), modenv_section, modenv_val, modenv_data[(int)modenv_section].count, modenv_data[(int)modenv_section].incr);
		}

		public void DebugLFO(string info)
		{
			Debug.LogFormat("[{0,4}] {1,-15} TimeFromStart:{2:00000.000} Delta:{3:0.000} modlfo_delay:{4} modlfo_incr:{5:0.000} modlfo_val:{6:0.000} modlfo_to_vol:{7:0.000}", IdVoice, info, TicksToMilli(ticks - TimeAtStart), TicksToMilliF(DeltaTimeWrite), modlfo_delay, modlfo_incr, modlfo_val, modlfo_to_vol);
		}

		public void DebugVib(string info)
		{
			Debug.LogFormat("[{0,4}] {1,-15} TimeFromStart:{2:00000.000} Delta:{3:0.000} viblfo_delay:{4} viblfo_incr:{5:0.000} viblfo_val:{6:0.000} viblfo_to_pitch:{7:0.000} -. pitch mod:{8:0.000}", IdVoice, info, TicksToMilli(ticks - TimeAtStart), TicksToMilliF(DeltaTimeWrite), viblfo_delay, viblfo_incr, viblfo_val, viblfo_to_pitch, (float)(1.0 + (double)(viblfo_val * viblfo_to_pitch) / 1000.0));
		}

		private void InitFilter()
		{
			resonant_filter = new fluid_iir_filter(synth.FLUID_BUFSIZE);
			resonant_filter.fluid_iir_filter_init(fluid_iir_filter_type.FLUID_IIR_LOWPASS, fluid_iir_filter_flags.FLUID_IIR_NOFLAGS);
		}

		private void CalcAndApplyFilter(int count)
		{
			if (synth.MPTK_ApplySFFilter)
			{
				resonant_filter.fluid_iir_filter_calc(output_rate, modlfo_val * modlfo_to_fc + modenv_val * modenv_to_fc, synth.MPTK_SFFilterFreqOffset);
				resonant_filter.fluid_iir_filter_apply(dsp_buf, count);
			}
		}

		private void ApplyEffect(int count, float[] dsp_reverb_buf, float[] dsp_chorus_buf)
		{
			float num = amp_reverb + synth.MPTK_SFReverbAmplify;
			if (num > 1f)
			{
				num = 1f;
			}
			if (dsp_reverb_buf != null && num > 0f)
			{
				for (int i = 0; i < count; i++)
				{
					dsp_reverb_buf[i] += num * dsp_buf[i];
				}
			}
			float num2 = amp_chorus + synth.MPTK_SFChorusAmplify;
			if (num2 > 1f)
			{
				num2 = 1f;
			}
			if (dsp_chorus_buf != null && num2 > 0f)
			{
				for (int i = 0; i < count; i++)
				{
					dsp_chorus_buf[i] += num2 * dsp_buf[i];
				}
			}
		}
	}
}
