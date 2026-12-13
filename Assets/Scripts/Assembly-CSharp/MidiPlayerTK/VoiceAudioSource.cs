using System;
using System.Collections.Generic;
using MEC;
using UnityEngine;

namespace MidiPlayerTK
{
	public class VoiceAudioSource : MonoBehaviour
	{
		public MidiSynth synth;

		public fluid_voice fluidvoice;

		public AudioSource Audiosource;

		public AudioLowPassFilter LowPassFilter;

		public AudioReverbFilter ReverbFilter;

		public AudioChorusFilter ChorusFilter;

		public void Awake()
		{
			if (Audiosource == null)
			{
				Debug.LogWarning("No AudioSource attached to the VoiceAudioSource. Check VoiceAudioSource in your Hierarchy.");
			}
		}

		public void Start()
		{
		}

		public void RunUnityThread()
		{
			Routine.RunCoroutine(ThreadPlayNote(), Segment.RealtimeUpdate);
		}

		protected IEnumerator<float> ThreadPlayNote()
		{
			if (Audiosource != null && Audiosource.gameObject.activeInHierarchy)
			{
				Audiosource.volume = fluidvoice.StartVolume;
				Audiosource.loop = fluidvoice.IsLoop;
				Audiosource.panStereo = ((!synth.MPTK_EnablePanChange) ? 0f : Mathf.Lerp(-1f, 1f, (fluidvoice.pan + 500f) / 1000f));
				Audiosource.pitch = Mathf.Pow(1.0594631f, (fluidvoice.pitch_update - fluidvoice.root_pitch) / 100f);
				if (synth.VerboseVoice)
				{
					Debug.LogFormat("   fluid_voice_start Audiosource volume:{0:0.000} loop:{1} pan:{2:0.000} pitch:{3:0.000} {4}", Audiosource.volume, Audiosource.loop, Audiosource.panStereo, Audiosource.pitch, synth.MPTK_WeakDevice ? "[WEAK]" : "[FULL]");
				}
				yield return 0f;
				Audiosource.Play();
				while (fluidvoice.status != fluid_voice_status.FLUID_VOICE_OFF && !(Audiosource == null) && Audiosource.gameObject.activeInHierarchy)
				{
					if (!fluidvoice.weakDevice)
					{
						Audiosource.panStereo = ((!synth.MPTK_EnablePanChange) ? 0f : Mathf.Lerp(-1f, 1f, (fluidvoice.pan + 500f) / 1000f));
						fluid_voice_audiosource_write(DateTime.UtcNow.Ticks);
					}
					else
					{
						fluid_weakvoice_write(DateTime.UtcNow.Ticks);
					}
					yield return Routine.WaitForSeconds(0.01f);
				}
			}
			try
			{
				Audiosource.Stop();
			}
			catch (Exception)
			{
			}
		}

		public void fluid_voice_audiosource_write(long ticks)
		{
			fluidvoice.NewTimeWrite = ticks;
			fluidvoice.DeltaTimeWrite = fluidvoice.NewTimeWrite - fluidvoice.LastTimeWrite;
			fluidvoice.LastTimeWrite = fluidvoice.NewTimeWrite;
			fluidvoice.TimeFromStart = fluidvoice.NewTimeWrite - fluidvoice.TimeAtStart;
			if (fluidvoice.DeltaTimeWrite <= 0)
			{
				return;
			}
			if (fluidvoice.DurationTick >= 0 && fluidvoice.volenv_section != fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE && fluidvoice.TimeFromStart > fluidvoice.DurationTick)
			{
				fluidvoice.fluid_voice_noteoff();
			}
			fluid_env_data fluid_env_data2 = fluidvoice.volenv_data[(int)fluidvoice.volenv_section];
			while (fluidvoice.volenv_count >= fluid_env_data2.count)
			{
				fluidvoice.volenv_section++;
				fluid_env_data2 = fluidvoice.volenv_data[(int)fluidvoice.volenv_section];
				fluidvoice.volenv_count = 0L;
				if (synth.VerboseEnvVolume)
				{
					fluidvoice.DebugVolEnv("Next");
				}
			}
			float num = fluidvoice.volenv_val;
			if (fluid_env_data2.incr > 0f)
			{
				num += (float)fluidvoice.DeltaTimeWrite / (float)fluid_env_data2.count;
			}
			else if (fluid_env_data2.incr < 0f)
			{
				num -= (float)fluidvoice.DeltaTimeWrite / (float)fluid_env_data2.count;
			}
			if (num < fluid_env_data2.min)
			{
				num = fluid_env_data2.min;
				if (synth.VerboseEnvVolume)
				{
					fluidvoice.DebugVolEnv("Min");
				}
			}
			else if (num > fluid_env_data2.max)
			{
				num = fluid_env_data2.max;
				if (synth.VerboseEnvVolume)
				{
					fluidvoice.DebugVolEnv("Max");
				}
			}
			fluidvoice.volenv_val = num;
			fluidvoice.volenv_count += fluidvoice.DeltaTimeWrite;
			if (fluidvoice.volenv_section == fluid_voice_envelope_index.FLUID_VOICE_ENVFINISHED)
			{
				fluidvoice.fluid_voice_off();
			}
			else
			{
				if (fluidvoice.volenv_section == fluid_voice_envelope_index.FLUID_VOICE_ENVDELAY)
				{
					return;
				}
				float num2;
				if (!synth.AdsrSimplified && fluidvoice.volenv_section == fluid_voice_envelope_index.FLUID_VOICE_ENVATTACK)
				{
					num2 = ((!synth.MPTK_ApplyModLfo) ? (fluid_conv.fluid_atten2amp(fluidvoice.attenuation) * fluidvoice.volenv_val * synth.MPTK_Volume) : (fluid_conv.fluid_atten2amp(fluidvoice.attenuation) * fluid_conv.fluid_cb2amp(fluidvoice.modlfo_val * (0f - fluidvoice.modlfo_to_vol)) * fluidvoice.volenv_val * synth.MPTK_Volume));
				}
				else
				{
					if ((fluidvoice.volenv_section == fluid_voice_envelope_index.FLUID_VOICE_ENVSUSTAIN || fluidvoice.volenv_section == fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE) && fluidvoice.volenv_val <= 0f)
					{
						fluidvoice.fluid_voice_off();
						return;
					}
					num2 = fluid_conv.fluid_atten2amp(fluidvoice.attenuation) * fluid_conv.fluid_cb2amp(960f * (1f - fluidvoice.volenv_val)) * synth.MPTK_Volume;
				}
				if (!Mathf.Approximately(Audiosource.volume, num2))
				{
					if (synth.DampVolume <= 0)
					{
						Audiosource.volume = num2;
					}
					else
					{
						float currentVelocity = 0f;
						Audiosource.volume = Mathf.SmoothDamp(Audiosource.volume, num2, ref currentVelocity, (float)synth.DampVolume * 0.001f);
					}
					if (synth.VerboseVolume)
					{
						Debug.LogFormat("Volume [Id:{0}] {1} TimeFromStart:{2} Delta:{3} Att:{4,0:F2} modlfo_val:{5,0:F2} modlfo_to_vol:{6,0:F2} volenv_val:{7,0:F2} modenv_val:{8,0:F2} Amp:{9,0:F3} --> volume:{10,0:F3} {11}", fluidvoice.IdVoice, "", fluidvoice.TimeFromStart / 10000, fluidvoice.DeltaTimeWrite / 10000, fluidvoice.attenuation, fluidvoice.modlfo_val, fluidvoice.modlfo_to_vol, fluidvoice.volenv_val, fluidvoice.modenv_val, num2, Audiosource.volume, fluidvoice.volenv_section);
					}
				}
			}
		}

		public void fluid_weakvoice_write(long ticks)
		{
			fluidvoice.DeltaTimeWrite = ticks - fluidvoice.LastTimeWrite;
			fluidvoice.LastTimeWrite = ticks;
			fluidvoice.TimeFromStart = fluidvoice.LastTimeWrite - fluidvoice.TimeAtStart;
			if (fluidvoice.DeltaTimeWrite <= 0)
			{
				return;
			}
			if (fluidvoice.volenv_section != fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE)
			{
				if (fluidvoice.DurationTick < 0 || fluidvoice.TimeFromStart <= fluidvoice.DurationTick)
				{
					return;
				}
				fluidvoice.fluid_voice_noteoff();
			}
			if (Audiosource.volume <= 0f || synth.MPTK_ReleaseTimeMin == 0)
			{
				fluidvoice.fluid_voice_off();
				return;
			}
			Audiosource.volume = Mathf.Lerp(Audiosource.volume, 0f, fluidvoice.volenv_count / synth.MPTK_ReleaseTimeMin);
			if (synth.VerboseEnvVolume)
			{
				Debug.LogFormat("[Weak] Volume - [{0,4}] TimeFromStart:{1:0.000} Delta:{2:0.000} synth.ReleaseTimeMin:{3:0.000} volenv_count:{4:0.000} Volume:{5:0.0000}", fluidvoice.IdVoice, fluidvoice.TimeFromStart / 10000, fluidvoice.DeltaTimeWrite / 10000, synth.MPTK_ReleaseTimeMin / 10000, fluidvoice.volenv_count, Audiosource.volume);
			}
			fluidvoice.volenv_count += fluidvoice.DeltaTimeWrite;
		}

		public IEnumerator<float> Release()
		{
			fluidvoice.fluid_voice_noteoff(force: true);
			yield return 0f;
		}
	}
}
