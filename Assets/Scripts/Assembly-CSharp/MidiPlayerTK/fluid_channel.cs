using System;
using UnityEngine;

namespace MidiPlayerTK
{
	public class fluid_channel
	{
		public int channum;

		public int banknum;

		public int prognum;

		public HiPreset preset;

		private MidiSynth synth;

		public short key_pressure;

		public short channel_pressure;

		public short pitch_bend;

		public short pitch_wheel_sensitivity;

		public short[] cc;

		public fluid_tuning tuning;

		public double[] gens;

		public bool[] gen_abs;

		public mptk_channel mptkChannel;

		public fluid_channel()
		{
		}

		public fluid_channel(MidiSynth psynth, int pchanum)
		{
			gens = new double[Enum.GetNames(typeof(fluid_gen_type)).Length];
			gen_abs = new bool[Enum.GetNames(typeof(fluid_gen_type)).Length];
			cc = new short[128];
			synth = psynth;
			channum = pchanum;
			preset = null;
			tuning = null;
			fluid_channel_init();
			fluid_channel_init_ctrl();
		}

		private void fluid_channel_init()
		{
			prognum = 0;
			if (MidiPlayerGlobal.ImSFCurrent != null)
			{
				banknum = ((channum == 9) ? MidiPlayerGlobal.ImSFCurrent.DrumKitBankNumber : MidiPlayerGlobal.ImSFCurrent.DefaultBankNumber);
				preset = synth.fluid_synth_find_preset(banknum, prognum);
			}
		}

		private void fluid_channel_init_ctrl()
		{
			key_pressure = 0;
			channel_pressure = 0;
			pitch_bend = 8192;
			pitch_wheel_sensitivity = 2;
			for (int i = 0; i < gens.Length; i++)
			{
				gens[i] = 0.0;
				gen_abs[i] = false;
			}
			for (int j = 0; j < 128; j++)
			{
				cc[j] = 0;
			}
			cc[100] = 127;
			cc[101] = 127;
			cc[98] = 127;
			cc[99] = 127;
			cc[11] = 127;
			cc[43] = 127;
			for (int k = 70; k <= 79; k++)
			{
				cc[k] = 64;
			}
			cc[7] = 100;
			cc[39] = 0;
			cc[10] = 64;
			cc[42] = 0;
			cc[8] = 64;
			cc[40] = 0;
		}

		public void fluid_channel_cc(MPTKController numController, int valueController)
		{
			cc[(uint)numController] = (short)valueController;
			if (synth.VerboseController)
			{
				Debug.LogFormat("ChangeController\tChannel:{0}\tControl:{1}\tValue:{2}", channum, numController, valueController);
			}
			switch (numController)
			{
			case MPTKController.Sustain:
				if (valueController < 64)
				{
					synth.fluid_synth_damp_voices(channum);
				}
				break;
			case MPTKController.BankSelectMsb:
				banknum = valueController & 0x7F;
				mptkChannel.lastBank = banknum;
				synth.fluid_synth_program_change(channum, prognum);
				break;
			case MPTKController.AllNotesOff:
				synth.fluid_synth_noteoff(channum, -1);
				break;
			case MPTKController.AllSoundOff:
				synth.fluid_synth_soundoff(channum);
				break;
			case MPTKController.ResetAllControllers:
				fluid_channel_init_ctrl();
				synth.fluid_synth_modulate_voices_all(channum);
				break;
			case MPTKController.DATA_ENTRY_MSB:
				if (cc[100] == 0)
				{
					pitch_wheel_sensitivity = (short)valueController;
				}
				break;
			default:
				if (synth.MPTK_ApplyRealTimeModulator)
				{
					synth.fluid_synth_modulate_voices(channum, 1, (int)numController);
				}
				break;
			case MPTKController.BankSelectLsb:
			case MPTKController.DATA_ENTRY_LSB:
				break;
			}
		}

		public void fluid_channel_pitch_bend(int val)
		{
			if (synth.VerboseController)
			{
				Debug.LogFormat("PitchChange\tChannel:{0}\tValue:{1}", channum, val);
			}
			pitch_bend = (short)val;
			synth.fluid_synth_modulate_voices(channum, 0, 14);
		}
	}
}
