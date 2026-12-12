using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using MEC;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MidiSynth : MonoBehaviour
	{
		public class SynthCommand
		{
			public enum enCmd
			{
				StartEvent = 0,
				StopEvent = 1,
				ClearAllVoices = 2,
				NoteOffAll = 3
			}

			public enCmd Command;

			public int IdSession;

			public MPTKEvent MidiEvent;
		}

		public delegate void OnAudioFrameStartHandler(double synthTime);

		public enum ModeSpatializer
		{
			Channel = 0,
			Track = 1
		}

		public AudioSource CoreAudioSource;

		[HideInInspector]
		public AudioReverbFilter ReverbFilter;

		[HideInInspector]
		public AudioChorusFilter ChorusFilter;

		protected double timeMidiFromStartPlay;

		[HideInInspector]
		[Range(1f, 30f)]
		public int waitThreadMidi = 10;

		[HideInInspector]
		[Range(1f, 100f)]
		public int DevicePerformance = 40;

		protected double lastTimeMidi;

		public Stopwatch watchPerfMidi;

		[HideInInspector]
		[Range(0f, 100f)]
		public float MaxDspLoad = 40f;

		private static int lastIdSynth;

		public int IdSynth;

		public int IdSession;

		[Tooltip("Extended channel information as volume, forced instrument, can be resetted when a MIDI is starting playing")]
		public bool MPTK_ResetChannel = true;

		public bool playOnlyFirstWave;

		[HideInInspector]
		public bool MPTK_EnablePresetDrum;

		[HideInInspector]
		public bool MPTK_ReleaseSameNote = true;

		[HideInInspector]
		public bool MPTK_KillByExclusiveClass = true;

		[Tooltip("Modify the default value of the release time")]
		[Range(0.1f, 10f)]
		[HideInInspector]
		public float MPTK_ReleaseTimeMod = 1f;

		[Range(0.01f, 0.5f)]
		[HideInInspector]
		[Tooltip("Sample is stopped when amplitude is below this value")]
		public float MPTK_CutOffVolume = 0.05f;

		[Range(0.001f, 1f)]
		[HideInInspector]
		[Tooltip("Lean startup of the volume of the synth is usefull to avoid weird sound at the beginning of the application. Set to 1 for an immediate full volume at startup.")]
		public float MPTK_LeanSynthStarting = 0.05f;

		[Tooltip("Enable bufferring Voice to enhance performance.")]
		public bool MPTK_AutoBuffer = true;

		[Tooltip("Auto Clean Voice Greater Than")]
		[Range(0f, 1000f)]
		public int MPTK_AutoCleanVoiceLimit;

		[Tooltip("Auto Clean Voice Older Than (millisecond)")]
		[Range(1000f, 100000f)]
		public float MPTK_AutoCleanVoiceTime;

		[HideInInspector]
		public bool MPTK_ApplyRealTimeModulator;

		[HideInInspector]
		public bool MPTK_ApplyModLfo;

		[HideInInspector]
		public bool MPTK_ApplyVibLfo;

		[Header("DSP Statistics")]
		public float StatDspLoadPCT;

		public float StatDspLoadMIN;

		public float StatDspLoadMAX;

		public float StatDspLoadAVG;

		public int StatDspBufferSize;

		public int StatDspChannelCount;

		public MovingAverage StatSynthLatency;

		public float StatSynthLatencyLAST;

		public float StatSynthLatencyAVG;

		public float StatSynthLatencyMIN;

		public float StatSynthLatencyMAX;

		public MovingAverage StatDspLoadMA;

		[Header("MIDI Sequencer Statistics")]
		public double StatDeltaThreadMidiMS;

		public double StatDeltaThreadMidiMAX;

		public double StatDeltaThreadMidiMIN;

		public float StatDeltaThreadMidiAVG;

		public MovingAverage StatDeltaThreadMidiMA;

		public float StatReadMidiMS;

		public float StatEnqueueMidiMS;

		public float StatProcessMidiMS;

		public float StatProcessMidiMAX;

		[Header("MIDI Synth Statistics")]
		public double StatDeltaAudioFilterReadMS;

		public float StatAudioFilterReadMS;

		public double StatAudioFilterReadMAX;

		public double StatAudioFilterReadMIN;

		public float StatAudioFilterReadAVG;

		public MovingAverage StatAudioFilterReadMA;

		public float StatSampleWriteMS;

		public float StatSampleWriteAVG;

		public MovingAverage StatSampleWriteMA;

		public float StatProcessListMS;

		public float StatProcessListAVG;

		public MovingAverage StatProcessListMA;

		protected double lastTimePlayCore;

		private Stopwatch watchOnAudioFilterRead = new Stopwatch();

		protected Stopwatch watchMidi = new Stopwatch();

		protected Stopwatch pauseMidi = new Stopwatch();

		protected long EllapseMidi;

		private Thread midiThread;

		private bool needClearingFreeVoices;

		[SerializeField]
		[HideInInspector]
		public bool keepPlayingNonLooped;

		[HideInInspector]
		public bool MPTK_CorePlayer;

		[HideInInspector]
		public bool MPTK_AudioSettingFromUnity;

		[HideInInspector]
		public bool MPTK_EnableFreeSynthRate;

		[SerializeField]
		[HideInInspector]
		private int indexSynthRate = -1;

		private int[] tabDspBufferSize = new int[6] { 64, 128, 256, 512, 1024, 2048 };

		[SerializeField]
		[HideInInspector]
		private int indexBuffSize = -1;

		[HideInInspector]
		public bool MPTK_DirectSendToPlayer;

		[HideInInspector]
		public bool MPTK_EnableChangeTempo;

		[SerializeField]
		[HideInInspector]
		private float maxDistance;

		public static List<MidiFilePlayer> SpatialSynths;

		private int spatialSynthIndex = -1;

		[HideInInspector]
		public bool MPTK_EnablePanChange;

		[SerializeField]
		[HideInInspector]
		private float volumeGlobal = 0.5f;

		[HideInInspector]
		protected float volumeStartStop = 1f;

		[HideInInspector]
		public bool MPTK_LogWave;

		[Header("Voice Statistics")]
		public int MPTK_StatVoiceCountActive;

		public int MPTK_StatVoiceCountFree;

		public float MPTK_StatVoiceRatioReused;

		public int MPTK_StatVoicePlayed;

		public MidiLoad midiLoaded;

		protected bool sequencerPause;

		protected double SynthElapsedMilli;

		protected float timeToPauseMilliSeconde = -1f;

		[SerializeField]
		[HideInInspector]
		protected bool playPause;

		[HideInInspector]
		public float distanceToListener;

		[SerializeField]
		[HideInInspector]
		public int transpose;

		[SerializeField]
		[HideInInspector]
		public int transExcludedChannel = 9;

		public mptk_channel[] MptkChannels;

		public fluid_channel[] Channels;

		public List<fluid_voice> ActiveVoices;

		private List<fluid_voice> FreeVoices;

		protected Queue<SynthCommand> QueueSynthCommand;

		protected Queue<List<MPTKEvent>> QueueMidiEvents;

		[HideInInspector]
		public int FLUID_BUFSIZE = 64;

		[HideInInspector]
		public fluid_interp InterpolationMethod = fluid_interp.Linear;

		[HideInInspector]
		public float gain = 1f;

		[Header("Enable Debug Log")]
		public bool VerboseSynth;

		public bool VerboseOverload;

		public bool VerboseVoice;

		public bool VerboseKillByExclusive;

		public bool VerboseGenerator;

		public bool VerboseCalcGen;

		public bool VerboseController;

		public bool VerboseEnvVolume;

		public bool VerboseEnvModulation;

		public bool VerboseFilter;

		public bool VerboseVolume;

		[HideInInspector]
		public float OutputRate;

		[HideInInspector]
		public int DspBufferSize;

		public fluid_synth_status state;

		[Header("Attributes below applies only with AudioSource mode (Core Audio unchecked)")]
		public VoiceAudioSource AudiosourceTemplate;

		[Tooltip("Apply only with AudioSource mode (no Core Audio)")]
		public bool AdsrSimplified;

		[Tooltip("Apply only with AudioSource mode (no Core Audio)")]
		public bool MPTK_WeakDevice;

		[Range(0f, 5000000f)]
		[Tooltip("Apply only with AudioSource mode (no Core Audio)")]
		public uint MPTK_ReleaseTimeMin = 500000u;

		[Range(0f, 100f)]
		[Tooltip("Smooth Volume Change")]
		public int DampVolume;

		[HideInInspector]
		public EventSynthClass OnEventSynthAwake;

		[HideInInspector]
		public EventSynthClass OnEventSynthStarted;

		private float[] left_buf;

		private float[] right_buf;

		private static HiMod default_vel2att_mod = new HiMod();

		private static HiMod default_vel2filter_mod = new HiMod();

		private static HiMod default_at2viblfo_mod = new HiMod();

		private static HiMod default_mod2viblfo_mod = new HiMod();

		private static HiMod default_att_mod = new HiMod();

		private static HiMod default_pan_mod = new HiMod();

		private static HiMod default_expr_mod = new HiMod();

		private static HiMod default_reverb_mod = new HiMod();

		private static HiMod default_chorus_mod = new HiMod();

		private static HiMod default_pitch_bend_mod = new HiMod();

		private int countvoiceReused;

		[HideInInspector]
		public bool showMidiInfo;

		[HideInInspector]
		public bool showSynthParameter;

		[HideInInspector]
		public bool showSpatialization;

		[HideInInspector]
		public bool showUnitySynthParameter;

		[HideInInspector]
		public bool showUnityPerformanceParameter;

		[HideInInspector]
		public bool showSoundFontEffect;

		[HideInInspector]
		public bool showUnitySynthEffect;

		[HideInInspector]
		public bool showMidiParameter;

		[HideInInspector]
		public bool showSynthEvents;

		[HideInInspector]
		public bool showEvents;

		[HideInInspector]
		public bool showDefault;

		[HideInInspector]
		public bool spatialize;

		public int AudioBufferLenght;

		public int AudioNumBuffers;

		public Action<MPTKEvent> OnMidiEvent;

		[HideInInspector]
		public bool MPTK_ApplySFFilter;

		[Range(-2000f, 3000f)]
		[HideInInspector]
		public float MPTK_SFFilterFreqOffset;

		[HideInInspector]
		[SerializeField]
		private float filterQModOffset;

		[HideInInspector]
		public bool MPTK_ApplySFReverb;

		[HideInInspector]
		[Range(-1f, 1f)]
		public float MPTK_SFReverbAmplify;

		[HideInInspector]
		public bool MPTK_ApplySFChorus;

		[HideInInspector]
		[Range(-1f, 1f)]
		public float MPTK_SFChorusAmplify;

		private fluid_revmodel reverb;

		private float[] fx_reverb;

		private fluid_chorus chorus;

		private float[] fx_chorus;

		[HideInInspector]
		[SerializeField]
		private float sfReverbRoomSize = 0.2f;

		[HideInInspector]
		[SerializeField]
		private float sfReverbDamp;

		[HideInInspector]
		[SerializeField]
		private float sfReverbWidth = 0.5f;

		[HideInInspector]
		[SerializeField]
		private float sfReverbLevel = 0.9f;

		private const int FLUID_CHORUS_DEFAULT_N = 3;

		[HideInInspector]
		[SerializeField]
		private float sfChorusLevel = 0.9f;

		[HideInInspector]
		[SerializeField]
		private float sfChorusSpeed = 0.3f;

		[HideInInspector]
		[SerializeField]
		private float sfChorusDepth = 8f;

		[HideInInspector]
		[SerializeField]
		private float sfChorusWidth = 10f;

		private const fluid_chorus.fluid_chorus_mod FLUID_CHORUS_DEFAULT_TYPE = fluid_chorus.fluid_chorus_mod.FLUID_CHORUS_MOD_SINE;

		[HideInInspector]
		[SerializeField]
		private bool applyReverb;

		[HideInInspector]
		[SerializeField]
		private float reverbRoom;

		[HideInInspector]
		[SerializeField]
		private float reverbRoomHF;

		[HideInInspector]
		[SerializeField]
		private float reverbRoomLF;

		[HideInInspector]
		[SerializeField]
		private float reverbReflectionLevel;

		[HideInInspector]
		[SerializeField]
		private float reverbReflectionDelay;

		[HideInInspector]
		[SerializeField]
		private float reverbDryLevel;

		[HideInInspector]
		[SerializeField]
		private float reverbDecayTime;

		[HideInInspector]
		[SerializeField]
		private float reverbDecayHFRatio;

		[HideInInspector]
		[SerializeField]
		private float reverbLevel;

		[HideInInspector]
		[SerializeField]
		private float reverbDelay;

		[HideInInspector]
		[SerializeField]
		private float reverbHfReference;

		[HideInInspector]
		[SerializeField]
		private float reverbLfReference;

		[HideInInspector]
		[SerializeField]
		private float reverbDiffusion;

		[HideInInspector]
		[SerializeField]
		private float reverbDensity;

		[HideInInspector]
		[SerializeField]
		private bool applyChorus;

		[HideInInspector]
		[SerializeField]
		private float chorusDryMix;

		[HideInInspector]
		[SerializeField]
		private float chorusWetMix1;

		[HideInInspector]
		[SerializeField]
		private float chorusWetMix2;

		[HideInInspector]
		[SerializeField]
		private float chorusWetMix3;

		[HideInInspector]
		[SerializeField]
		private float chorusDelay;

		[HideInInspector]
		[SerializeField]
		private float chorusRate;

		[HideInInspector]
		[SerializeField]
		private float chorusDepth;

		protected bool isSpatialSynthMaster = true;

		[HideInInspector]
		public ModeSpatializer MPTK_ModeSpatializer;

		[HideInInspector]
		public int MPTK_MaxSpatialSynth;

		[HideInInspector]
		public bool MPTK_SpatialSynthEnabled;

		protected string instrumentPlayed;

		protected string trackName;

		public bool MPTK_KeepPlayingNonLooped
		{
			get
			{
				return keepPlayingNonLooped;
			}
			set
			{
				keepPlayingNonLooped = value;
			}
		}

		public int MPTK_SynthRate
		{
			get
			{
				return (int)OutputRate;
			}
			set
			{
				if (MPTK_EnableFreeSynthRate)
				{
					int num = Mathf.Clamp(value, 12000, 96000);
					if (OutputRate == (float)value)
					{
						return;
					}
					AudioConfiguration configuration = AudioSettings.GetConfiguration();
					if (configuration.sampleRate != num)
					{
						if (VerboseSynth)
						{
							UnityEngine.Debug.Log($"Change Sample Rate from {configuration.sampleRate} to {num}");
						}
						configuration.sampleRate = num;
						ResetAudio(configuration);
					}
					OutputRate = num;
					InitEffect();
					if (ActiveVoices != null)
					{
						for (int i = 0; i < ActiveVoices.Count; i++)
						{
							ActiveVoices[i].output_rate = configuration.sampleRate;
						}
					}
					needClearingFreeVoices = true;
				}
				else
				{
					UnityEngine.Debug.LogWarning("Set MPTK_SynthRate: MPTK_EnableFreeSynthRate must be set to true");
				}
			}
		}

		public int MPTK_IndexSynthRate
		{
			get
			{
				return indexSynthRate;
			}
			set
			{
				if (MPTK_AudioSettingFromUnity)
				{
					return;
				}
				indexSynthRate = value;
				if (VerboseSynth)
				{
					UnityEngine.Debug.Log("MPTK_ChangeSynthRate " + indexSynthRate);
				}
				if (indexSynthRate < 0)
				{
					OnAudioConfigurationChanged(deviceWasChanged: false);
					return;
				}
				if (indexSynthRate > 6)
				{
					indexSynthRate = 6;
				}
				int num = 24000 + indexSynthRate * 12000;
				AudioConfiguration configuration = AudioSettings.GetConfiguration();
				if (configuration.sampleRate != num)
				{
					if (VerboseSynth)
					{
						UnityEngine.Debug.Log($"Change Sample Rate from {configuration.sampleRate} to {num}");
					}
					configuration.sampleRate = num;
					ResetAudio(configuration);
				}
				if (ActiveVoices != null)
				{
					for (int i = 0; i < ActiveVoices.Count; i++)
					{
						ActiveVoices[i].output_rate = OutputRate;
					}
				}
				if (FreeVoices != null)
				{
					for (int j = 0; j < FreeVoices.Count; j++)
					{
						FreeVoices[j].output_rate = OutputRate;
					}
				}
			}
		}

		public int MPTK_IndexSynthBuffSize
		{
			get
			{
				return indexBuffSize;
			}
			set
			{
				if (MPTK_AudioSettingFromUnity)
				{
					return;
				}
				indexBuffSize = value;
				if (VerboseSynth)
				{
					UnityEngine.Debug.Log("MPTK_IndexSynthBuffSize " + indexBuffSize);
				}
				if (indexBuffSize < 0)
				{
					OnAudioConfigurationChanged(deviceWasChanged: false);
					return;
				}
				if (indexBuffSize > 5)
				{
					indexBuffSize = 5;
				}
				int num = tabDspBufferSize[indexBuffSize];
				AudioConfiguration configuration = AudioSettings.GetConfiguration();
				if (configuration.dspBufferSize != num)
				{
					if (VerboseSynth)
					{
						UnityEngine.Debug.Log($"Change Buffer Size from {configuration.dspBufferSize} to {num}");
					}
					configuration.dspBufferSize = num;
					ResetAudio(configuration);
				}
			}
		}

		[HideInInspector]
		public float MPTK_MaxDistance
		{
			get
			{
				return maxDistance;
			}
			set
			{
				try
				{
					maxDistance = value;
					SetSpatialization();
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
			}
		}

		[HideInInspector]
		public bool MPTK_PauseOnDistance
		{
			get
			{
				UnityEngine.Debug.LogWarning("MPTK_PauseOnDistance is obsolete, replaced by MPTK_Spatialize");
				return spatialize;
			}
			set
			{
				UnityEngine.Debug.LogWarning("MPTK_PauseOnDistance is obsolete, replaced by MPTK_Spatialize");
				spatialize = value;
			}
		}

		[HideInInspector]
		public bool MPTK_Spatialize
		{
			get
			{
				return spatialize;
			}
			set
			{
				spatialize = value;
				SetSpatialization();
			}
		}

		public int MPTK_SpatialSynthIndex => spatialSynthIndex;

		[HideInInspector]
		public float MPTK_Volume
		{
			get
			{
				return volumeGlobal;
			}
			set
			{
				if (value >= 0f && value <= 1f)
				{
					volumeGlobal = value;
				}
				else
				{
					UnityEngine.Debug.LogWarning($"Set Volume value {value} not valid, must be between 0 and 1");
				}
			}
		}

		[HideInInspector]
		public int MPTK_Transpose
		{
			get
			{
				return transpose;
			}
			set
			{
				if (value >= -24 && value <= 24)
				{
					transpose = value;
				}
				else
				{
					UnityEngine.Debug.LogWarning("Set Transpose value not valid : " + value);
				}
			}
		}

		[HideInInspector]
		public int MPTK_TransExcludedChannel
		{
			get
			{
				return transExcludedChannel;
			}
			set
			{
				if (value < 16 && value >= -1)
				{
					transExcludedChannel = value;
				}
				else
				{
					UnityEngine.Debug.LogWarning("Set Transpose Excluded Channel value not valid : " + value);
				}
			}
		}

		[HideInInspector]
		public float MPTK_SFFilterQModOffset
		{
			get
			{
				return filterQModOffset;
			}
			set
			{
				if (filterQModOffset == value)
				{
					return;
				}
				filterQModOffset = Mathf.Clamp(value, -96f, 96f);
				if (ActiveVoices == null)
				{
					return;
				}
				foreach (fluid_voice activeVoice in ActiveVoices)
				{
					if (activeVoice.resonant_filter != null)
					{
						activeVoice.resonant_filter.fluid_iir_filter_set_q(activeVoice.q_dB, filterQModOffset);
					}
				}
			}
		}

		[HideInInspector]
		public float MPTK_SFReverbRoomSize
		{
			get
			{
				return sfReverbRoomSize;
			}
			set
			{
				float num = Mathf.Clamp(value, 0f, 1f);
				if (sfReverbRoomSize != num)
				{
					sfReverbRoomSize = num;
					SetParamSfReverb();
				}
			}
		}

		[HideInInspector]
		public float MPTK_SFReverbDamp
		{
			get
			{
				return sfReverbDamp;
			}
			set
			{
				float num = Mathf.Clamp(value, 0f, 1f);
				if (sfReverbDamp != num)
				{
					sfReverbDamp = num;
					SetParamSfReverb();
				}
			}
		}

		[HideInInspector]
		public float MPTK_SFReverbWidth
		{
			get
			{
				return sfReverbWidth;
			}
			set
			{
				float num = Mathf.Clamp(value, 0f, 100f);
				if (sfReverbWidth != num)
				{
					sfReverbWidth = num;
					SetParamSfReverb();
				}
			}
		}

		[HideInInspector]
		public float MPTK_SFReverbLevel
		{
			get
			{
				return sfReverbLevel;
			}
			set
			{
				float num = Mathf.Clamp(value, 0f, 1f);
				if (sfReverbLevel != num)
				{
					sfReverbLevel = num;
					SetParamSfReverb();
				}
			}
		}

		[HideInInspector]
		public float MPTK_SFChorusLevel
		{
			get
			{
				return sfChorusLevel;
			}
			set
			{
				float num = Mathf.Clamp(value, 0f, 10f);
				if (sfChorusLevel != num)
				{
					sfChorusLevel = num;
					SetParamSfChorus();
				}
			}
		}

		[HideInInspector]
		public float MPTK_SFChorusSpeed
		{
			get
			{
				return sfChorusSpeed;
			}
			set
			{
				float num = Mathf.Clamp(value, 0.1f, 5f);
				if (sfChorusSpeed != num)
				{
					sfChorusSpeed = num;
					SetParamSfChorus();
				}
			}
		}

		[HideInInspector]
		public float MPTK_SFChorusDepth
		{
			get
			{
				return sfChorusDepth;
			}
			set
			{
				float num = Mathf.Clamp(value, 0f, 256f);
				if (sfChorusDepth != num)
				{
					sfChorusDepth = num;
					SetParamSfChorus();
				}
			}
		}

		[HideInInspector]
		public float MPTK_SFChorusWidth
		{
			get
			{
				return sfChorusWidth;
			}
			set
			{
				float num = Mathf.Clamp(value, 0f, 10f);
				if (sfChorusWidth != num)
				{
					sfChorusWidth = num;
					SetParamSfChorus();
				}
			}
		}

		[HideInInspector]
		public bool MPTK_ApplyUnityReverb
		{
			get
			{
				return applyReverb;
			}
			set
			{
				if (ReverbFilter != null)
				{
					ReverbFilter.enabled = value;
				}
				applyReverb = value;
			}
		}

		[HideInInspector]
		public float MPTK_ReverbDryLevel
		{
			get
			{
				return reverbDryLevel;
			}
			set
			{
				reverbDryLevel = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.dryLevel = Mathf.Lerp(-10000f, 0f, reverbDryLevel);
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbRoom
		{
			get
			{
				return reverbRoom;
			}
			set
			{
				reverbRoom = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.room = Mathf.Lerp(-10000f, 0f, reverbRoom);
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbRoomHF
		{
			get
			{
				return reverbRoomHF;
			}
			set
			{
				reverbRoomHF = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.roomHF = Mathf.Lerp(-10000f, 0f, reverbRoomHF);
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbRoomLF
		{
			get
			{
				return reverbRoomLF;
			}
			set
			{
				reverbRoomLF = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.roomLF = Mathf.Lerp(-10000f, 0f, reverbRoomLF);
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbDecayTime
		{
			get
			{
				return reverbDecayTime;
			}
			set
			{
				reverbDecayTime = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.decayTime = reverbDecayTime;
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbDecayHFRatio
		{
			get
			{
				return reverbDecayHFRatio;
			}
			set
			{
				reverbDecayHFRatio = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.decayHFRatio = reverbDecayHFRatio;
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbReflectionLevel
		{
			get
			{
				return reverbReflectionLevel;
			}
			set
			{
				reverbReflectionLevel = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.reflectionsLevel = Mathf.Lerp(-10000f, 1000f, reverbReflectionLevel);
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbReflectionDelay
		{
			get
			{
				return reverbReflectionDelay;
			}
			set
			{
				reverbReflectionDelay = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.reflectionsDelay = Mathf.Lerp(-10000f, 1000f, reverbReflectionDelay);
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbLevel
		{
			get
			{
				return reverbLevel;
			}
			set
			{
				reverbLevel = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.reverbLevel = Mathf.Lerp(-10000f, 2000f, reverbLevel);
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbDelay
		{
			get
			{
				return reverbDelay;
			}
			set
			{
				reverbDelay = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.reverbDelay = reverbDelay;
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbHFReference
		{
			get
			{
				return reverbHfReference;
			}
			set
			{
				reverbHfReference = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.hfReference = reverbHfReference;
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbLFReference
		{
			get
			{
				return reverbLfReference;
			}
			set
			{
				reverbLfReference = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.lfReference = reverbLfReference;
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbDiffusion
		{
			get
			{
				return reverbDiffusion;
			}
			set
			{
				reverbDiffusion = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.diffusion = Mathf.Lerp(0f, 100f, reverbDiffusion);
				}
			}
		}

		[HideInInspector]
		public float MPTK_ReverbDensity
		{
			get
			{
				return reverbDensity;
			}
			set
			{
				reverbDensity = value;
				if (ReverbFilter != null)
				{
					ReverbFilter.density = Mathf.Lerp(0f, 100f, reverbDensity);
				}
			}
		}

		[HideInInspector]
		public bool MPTK_ApplyUnityChorus
		{
			get
			{
				return applyChorus;
			}
			set
			{
				if (ChorusFilter != null)
				{
					ChorusFilter.enabled = value;
				}
				applyChorus = value;
			}
		}

		[HideInInspector]
		public float MPTK_ChorusDryMix
		{
			get
			{
				return chorusDryMix;
			}
			set
			{
				chorusDryMix = value;
				if (ChorusFilter != null)
				{
					ChorusFilter.dryMix = chorusDryMix;
				}
			}
		}

		[HideInInspector]
		public float MPTK_ChorusWetMix1
		{
			get
			{
				return chorusWetMix1;
			}
			set
			{
				chorusWetMix1 = value;
				if (ChorusFilter != null)
				{
					ChorusFilter.wetMix1 = chorusWetMix1;
				}
			}
		}

		[HideInInspector]
		public float MPTK_ChorusWetMix2
		{
			get
			{
				return chorusWetMix2;
			}
			set
			{
				chorusWetMix2 = value;
				if (ChorusFilter != null)
				{
					ChorusFilter.wetMix2 = chorusWetMix2;
				}
			}
		}

		[HideInInspector]
		public float MPTK_ChorusWetMix3
		{
			get
			{
				return chorusWetMix3;
			}
			set
			{
				chorusWetMix3 = value;
				if (ChorusFilter != null)
				{
					ChorusFilter.wetMix3 = chorusWetMix3;
				}
			}
		}

		[HideInInspector]
		public float MPTK_ChorusDelay
		{
			get
			{
				return chorusDelay;
			}
			set
			{
				chorusDelay = value;
				if (ChorusFilter != null)
				{
					ChorusFilter.delay = chorusDelay;
				}
			}
		}

		[HideInInspector]
		public float MPTK_ChorusRate
		{
			get
			{
				return chorusRate;
			}
			set
			{
				chorusRate = value;
				if (ChorusFilter != null)
				{
					ChorusFilter.rate = chorusRate;
				}
			}
		}

		[HideInInspector]
		public float MPTK_ChorusDepth
		{
			get
			{
				return chorusDepth;
			}
			set
			{
				chorusDepth = value;
				if (ChorusFilter != null)
				{
					ChorusFilter.depth = chorusDepth;
				}
			}
		}

		public bool MPTK_IsSpatialSynthMaster => isSpatialSynthMaster;

		public string MPTK_InstrumentPlayed
		{
			get
			{
				if (!string.IsNullOrEmpty(instrumentPlayed))
				{
					return instrumentPlayed;
				}
				return "";
			}
		}

		public string MPTK_TrackName
		{
			get
			{
				if (!string.IsNullOrEmpty(trackName))
				{
					return trackName;
				}
				return "";
			}
		}

		public event OnAudioFrameStartHandler OnAudioFrameStart;

		private static void ResetAudio(AudioConfiguration ac)
		{
			AudioSettings.Reset(ac);
			AudioSource[] array = UnityEngine.Object.FindObjectsOfType<AudioSource>();
			foreach (AudioSource audioSource in array)
			{
				if (audioSource.name.Contains("Midi"))
				{
					audioSource.Play();
				}
			}
		}

		protected void SetSpatialization()
		{
			if (MPTK_CorePlayer)
			{
				if (!(CoreAudioSource != null))
				{
					return;
				}
				if (MPTK_Spatialize)
				{
					CoreAudioSource.maxDistance = maxDistance;
					CoreAudioSource.spatialBlend = 1f;
					CoreAudioSource.spatialize = true;
					CoreAudioSource.spatializePostEffects = true;
					CoreAudioSource.loop = true;
					CoreAudioSource.volume = 1f;
					if (!CoreAudioSource.isPlaying)
					{
						CoreAudioSource.Play();
					}
				}
				else
				{
					CoreAudioSource.spatialBlend = 0f;
					CoreAudioSource.spatialize = false;
					CoreAudioSource.spatializePostEffects = false;
				}
				return;
			}
			AudiosourceTemplate.Audiosource.maxDistance = maxDistance;
			if (ActiveVoices != null)
			{
				for (int i = 0; i < ActiveVoices.Count; i++)
				{
					fluid_voice fluid_voice2 = ActiveVoices[i];
					if (fluid_voice2.VoiceAudio != null)
					{
						fluid_voice2.VoiceAudio.Audiosource.maxDistance = maxDistance;
					}
				}
			}
			if (FreeVoices == null)
			{
				return;
			}
			for (int j = 0; j < FreeVoices.Count; j++)
			{
				fluid_voice fluid_voice3 = FreeVoices[j];
				if (fluid_voice3.VoiceAudio != null)
				{
					fluid_voice3.VoiceAudio.Audiosource.maxDistance = maxDistance;
				}
			}
		}

		public void Awake()
		{
			IdSynth = lastIdSynth++;
			try
			{
				if (OnEventSynthAwake != null)
				{
					OnEventSynthAwake.Invoke(base.name);
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogError("OnEventSynthAwake: exception detected. Check the callback code");
				UnityEngine.Debug.LogException(exception);
			}
			MidiPlayerGlobal.InitPath();
			if (!MPTK_CorePlayer && AudiosourceTemplate == null)
			{
				if (VerboseSynth)
				{
					UnityEngine.Debug.LogWarningFormat("AudiosourceTemplate not defined in the {0} inspector, search one", base.name);
				}
				AudiosourceTemplate = UnityEngine.Object.FindObjectOfType<VoiceAudioSource>();
			}
			if (CoreAudioSource == null)
			{
				CoreAudioSource = GetComponent<AudioSource>();
				if (CoreAudioSource == null)
				{
					UnityEngine.Debug.LogErrorFormat("No AudioSource defined in the MPTK prefab '{0}'", base.name);
				}
			}
		}

		public void Start()
		{
			if (OnEventSynthAwake == null)
			{
				OnEventSynthAwake = new EventSynthClass();
			}
			if (OnEventSynthStarted == null)
			{
				OnEventSynthStarted = new EventSynthClass();
			}
			left_buf = new float[FLUID_BUFSIZE];
			right_buf = new float[FLUID_BUFSIZE];
			try
			{
				BuildSpatialSynth();
				Routine.RunCoroutine(ThreadLeanStartAudio(CoreAudioSource), Segment.FixedUpdate);
				AudioSettings.OnAudioConfigurationChanged += OnAudioConfigurationChanged;
				if (!MPTK_AudioSettingFromUnity)
				{
					if (MPTK_EnableFreeSynthRate)
					{
						MPTK_SynthRate = (int)OutputRate;
					}
					else
					{
						MPTK_IndexSynthRate = indexSynthRate;
					}
					MPTK_IndexSynthBuffSize = indexBuffSize;
				}
				fluid_dsp_float.fluid_dsp_float_config();
				GetInfoAudio();
				InitEffect();
				try
				{
					if (OnEventSynthStarted != null)
					{
						OnEventSynthStarted.Invoke(base.name);
					}
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogError("OnEventSynthStarted: exception detected. Check the callback code");
					UnityEngine.Debug.LogException(exception);
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public IEnumerator<float> ThreadLeanStartAudio(AudioSource audioSource)
		{
			audioSource.volume = 0f;
			float increment = Mathf.Clamp(MPTK_LeanSynthStarting, 0.001f, 1f);
			if (increment >= 1f)
			{
				audioSource.volume = 1f;
			}
			else
			{
				while (audioSource.volume < 1f)
				{
					audioSource.volume += increment;
					yield return 0f;
				}
			}
			yield return 0f;
		}

		private void OnAudioConfigurationChanged(bool deviceWasChanged)
		{
			AudioConfiguration configuration = AudioSettings.GetConfiguration();
			OutputRate = configuration.sampleRate;
			DspBufferSize = configuration.dspBufferSize;
			if (VerboseSynth)
			{
				UnityEngine.Debug.Log("OnAudioConfigurationChanged - " + (deviceWasChanged ? "Device was changed" : "Reset was called"));
				UnityEngine.Debug.Log("   dspBufferSize:" + DspBufferSize);
				UnityEngine.Debug.Log("   OutputRate:" + OutputRate);
			}
		}

		private void GetInfoAudio()
		{
			AudioSettings.GetDSPBufferSize(out AudioBufferLenght, out AudioNumBuffers);
			AudioConfiguration configuration = AudioSettings.GetConfiguration();
			OutputRate = configuration.sampleRate;
			DspBufferSize = configuration.dspBufferSize;
			if (VerboseSynth)
			{
				UnityEngine.Debug.Log("------InfoAudio------");
				UnityEngine.Debug.Log("  " + (MPTK_CorePlayer ? "Core Player Activated" : "AudioSource Player Activated"));
				UnityEngine.Debug.Log("  bufferLenght:" + AudioBufferLenght + " 2nd method: " + configuration.dspBufferSize);
				UnityEngine.Debug.Log("  numBuffers:" + AudioNumBuffers);
				UnityEngine.Debug.Log("  outputSampleRate:" + AudioSettings.outputSampleRate + " 2nd method: " + configuration.sampleRate);
				UnityEngine.Debug.Log("  speakerMode:" + AudioSettings.speakerMode);
				UnityEngine.Debug.Log("---------------------");
			}
		}

		public void MPTK_InitSynth(int channelCount = 16)
		{
			fluid_voice.LastId = 0;
			if (channelCount > 32)
			{
				channelCount = 32;
			}
			if (MptkChannels == null)
			{
				MptkChannels = new mptk_channel[32];
				for (int i = 0; i < MptkChannels.Length; i++)
				{
					MptkChannels[i] = new mptk_channel(this, i);
				}
			}
			Channels = new fluid_channel[channelCount];
			for (int j = 0; j < Channels.Length; j++)
			{
				Channels[j] = new fluid_channel(this, j);
				Channels[j].mptkChannel = MptkChannels[j];
			}
			if (VerboseSynth)
			{
				UnityEngine.Debug.Log($"MPTK_InitSynth. IdSynth:{IdSynth}, Channels:{Channels.Length}");
			}
			if (ActiveVoices == null)
			{
				ActiveVoices = new List<fluid_voice>();
			}
			FreeVoices = new List<fluid_voice>();
			QueueSynthCommand = new Queue<SynthCommand>();
			QueueMidiEvents = new Queue<List<MPTKEvent>>();
			fluid_conv.fluid_conversion_config();
			fluid_mod_set_source1(default_vel2att_mod, 2, 5);
			fluid_mod_set_source2(default_vel2att_mod, 0, 0);
			fluid_mod_set_dest(default_vel2att_mod, 48);
			fluid_mod_set_amount(default_vel2att_mod, 960f);
			fluid_mod_set_source1(default_vel2filter_mod, 2, 1);
			fluid_mod_set_source2(default_vel2filter_mod, 2, 12);
			fluid_mod_set_dest(default_vel2filter_mod, 8);
			fluid_mod_set_amount(default_vel2filter_mod, -2400f);
			fluid_mod_set_source1(default_at2viblfo_mod, 13, 0);
			fluid_mod_set_source2(default_at2viblfo_mod, 0, 0);
			fluid_mod_set_dest(default_at2viblfo_mod, 6);
			fluid_mod_set_amount(default_at2viblfo_mod, 50f);
			fluid_mod_set_source1(default_mod2viblfo_mod, 1, 16);
			fluid_mod_set_source2(default_mod2viblfo_mod, 0, 0);
			fluid_mod_set_dest(default_mod2viblfo_mod, 6);
			fluid_mod_set_amount(default_mod2viblfo_mod, 50f);
			fluid_mod_set_source1(default_att_mod, 7, 21);
			fluid_mod_set_source2(default_att_mod, 0, 0);
			fluid_mod_set_dest(default_att_mod, 48);
			fluid_mod_set_amount(default_att_mod, 960f);
			fluid_mod_set_source1(default_pan_mod, 10, 18);
			fluid_mod_set_source2(default_pan_mod, 0, 0);
			fluid_mod_set_dest(default_pan_mod, 17);
			fluid_mod_set_amount(default_pan_mod, 500f);
			fluid_mod_set_source1(default_expr_mod, 11, 21);
			fluid_mod_set_source2(default_expr_mod, 0, 0);
			fluid_mod_set_dest(default_expr_mod, 48);
			fluid_mod_set_amount(default_expr_mod, 960f);
			fluid_mod_set_source1(default_reverb_mod, 91, 16);
			fluid_mod_set_source2(default_reverb_mod, 0, 0);
			fluid_mod_set_dest(default_reverb_mod, 16);
			fluid_mod_set_amount(default_reverb_mod, 200f);
			fluid_mod_set_source1(default_chorus_mod, 93, 16);
			fluid_mod_set_source2(default_chorus_mod, 0, 0);
			fluid_mod_set_dest(default_chorus_mod, 15);
			fluid_mod_set_amount(default_chorus_mod, 200f);
			fluid_mod_set_source1(default_pitch_bend_mod, 14, 2);
			fluid_mod_set_source2(default_pitch_bend_mod, 16, 0);
			fluid_mod_set_dest(default_pitch_bend_mod, 59);
			fluid_mod_set_amount(default_pitch_bend_mod, 12700f);
			MPTK_ResetStat();
			state = fluid_synth_status.FLUID_SYNTH_PLAYING;
		}

		public void MPTK_StartSequencerMidi()
		{
			if (VerboseSynth)
			{
				UnityEngine.Debug.LogFormat("MPTK_InitSequencerMidi {0} {1}", base.name, "thread is " + ((midiThread == null) ? "null" : ("alive:" + midiThread.IsAlive)));
			}
			if (midiThread == null || !midiThread.IsAlive)
			{
				if (VerboseSynth)
				{
					UnityEngine.Debug.Log($"MPTK_InitSequencerMidi {base.name} {IdSynth}");
				}
				midiThread = new Thread(ThreadMidiPlayer);
				midiThread.Start();
			}
			else if (VerboseSynth)
			{
				UnityEngine.Debug.LogFormat("MPTK_InitSequencerMidi: thread is already alive");
			}
		}

		public void MPTK_StopSynth()
		{
			state = fluid_synth_status.FLUID_SYNTH_STOPPED;
		}

		public void MPTK_ClearAllSound(bool destroyAudioSource = false, int _idSession = -1)
		{
			Routine.RunCoroutine(ThreadClearAllSound(destroyAudioSource: true), Segment.RealtimeUpdate);
		}

		public IEnumerator<float> ThreadClearAllSound(bool destroyAudioSource = false, int _idSession = -1)
		{
			MPTK_ResetStat();
			if (MPTK_CorePlayer)
			{
				if (SpatialSynths != null && spatialSynthIndex == -1)
				{
					foreach (MidiFilePlayer spatialSynth in SpatialSynths)
					{
						if (spatialSynth.QueueSynthCommand != null)
						{
							spatialSynth.QueueSynthCommand.Enqueue(new SynthCommand
							{
								Command = SynthCommand.enCmd.NoteOffAll,
								IdSession = _idSession
							});
						}
					}
				}
				else if (QueueSynthCommand != null)
				{
					QueueSynthCommand.Enqueue(new SynthCommand
					{
						Command = SynthCommand.enCmd.NoteOffAll,
						IdSession = _idSession
					});
				}
			}
			else if (ActiveVoices != null)
			{
				for (int i = 0; i < ActiveVoices.Count; i++)
				{
					fluid_voice fluid_voice2 = ActiveVoices[i];
					if (fluid_voice2 != null && (fluid_voice2.status == fluid_voice_status.FLUID_VOICE_ON || fluid_voice2.status == fluid_voice_status.FLUID_VOICE_SUSTAINED))
					{
						yield return Routine.WaitUntilDone(Routine.RunCoroutine(fluid_voice2.Release(), Segment.RealtimeUpdate));
					}
				}
				if (destroyAudioSource)
				{
					yield return Routine.WaitUntilDone(Routine.RunCoroutine(ThreadDestroyAllVoice(), Segment.RealtimeUpdate), warnOnIssue: false);
				}
			}
			yield return 0f;
		}

		public IEnumerator MPTK_WaitAllNotesOff(int _idSession = -1)
		{
			int count = 999;
			DateTime start = DateTime.Now;
			if (ActiveVoices != null)
			{
				while (count != 0 && (DateTime.Now - start).TotalMilliseconds < 3000.0)
				{
					count = 0;
					foreach (fluid_voice activeVoice in ActiveVoices)
					{
						if (activeVoice != null && (_idSession == -1 || activeVoice.IdSession == _idSession) && (activeVoice.status == fluid_voice_status.FLUID_VOICE_ON || activeVoice.status == fluid_voice_status.FLUID_VOICE_SUSTAINED))
						{
							count++;
						}
					}
					yield return new WaitForSeconds(0.1f);
				}
			}
			yield return 0;
		}

		public IEnumerator<float> ThreadWaitAllStop(int _idSession = -1)
		{
			int count = 999;
			DateTime start = DateTime.Now;
			if (ActiveVoices != null)
			{
				while (count != 0 && (DateTime.Now - start).TotalMilliseconds < 3000.0)
				{
					count = 0;
					foreach (fluid_voice activeVoice in ActiveVoices)
					{
						if (activeVoice != null && (_idSession == -1 || activeVoice.IdSession == _idSession) && (activeVoice.status == fluid_voice_status.FLUID_VOICE_ON || activeVoice.status == fluid_voice_status.FLUID_VOICE_SUSTAINED))
						{
							count++;
						}
					}
					yield return Routine.WaitForSeconds(0.2f);
				}
			}
			yield return 0f;
		}

		protected IEnumerator<float> ThreadDestroyAllVoice()
		{
			try
			{
				if (ActiveVoices != null)
				{
					if (MPTK_CorePlayer)
					{
						QueueSynthCommand.Enqueue(new SynthCommand
						{
							Command = SynthCommand.enCmd.ClearAllVoices
						});
					}
					else
					{
						for (int i = 0; i < ActiveVoices.Count; i++)
						{
							try
							{
								fluid_voice fluid_voice2 = ActiveVoices[i];
								if (fluid_voice2 != null && fluid_voice2.VoiceAudio != null && fluid_voice2.VoiceAudio.name.StartsWith("VoiceAudioId_"))
								{
									UnityEngine.Object.Destroy(fluid_voice2.VoiceAudio.gameObject);
								}
							}
							catch (Exception ex)
							{
								MidiPlayerGlobal.ErrorDetail(ex);
							}
						}
						ActiveVoices.Clear();
					}
				}
			}
			catch (Exception ex2)
			{
				MidiPlayerGlobal.ErrorDetail(ex2);
			}
			yield return 0f;
		}

		private void OnApplicationQuit()
		{
			state = fluid_synth_status.FLUID_SYNTH_STOPPED;
		}

		private void OnApplicationPause(bool pause)
		{
		}

		protected void ResetMidi()
		{
			timeMidiFromStartPlay = 0.0;
			lastTimeMidi = 0.0;
			watchMidi.Reset();
			watchMidi.Start();
			if (midiLoaded != null)
			{
				midiLoaded.StartMidi();
			}
		}

		protected void ResetMPTKChannels()
		{
			if (MPTK_ResetChannel)
			{
				mptk_channel[] mptkChannels = MptkChannels;
				foreach (mptk_channel obj in mptkChannels)
				{
					obj.forcedBank = -1;
					obj.forcedPreset = -1;
					obj.lastBank = 0;
					obj.lastPreset = 0;
					obj.enabled = true;
					obj.volume = 1f;
				}
			}
		}

		public void MPTK_ResetStat()
		{
			MPTK_StatVoicePlayed = 0;
			countvoiceReused = 0;
			MPTK_StatVoiceRatioReused = 0f;
			StatDspLoadPCT = 0f;
			StatDspLoadMIN = float.MaxValue;
			StatDspLoadMAX = 0f;
			if (MptkChannels != null)
			{
				mptk_channel[] mptkChannels = MptkChannels;
				for (int i = 0; i < mptkChannels.Length; i++)
				{
					mptkChannels[i].count = 0;
				}
			}
			StatSynthLatency = new MovingAverage();
			StatSynthLatencyAVG = 0f;
			StatSynthLatencyMIN = float.MaxValue;
			StatSynthLatencyMAX = 0f;
		}

		private void fluid_mod_set_source1(HiMod mod, int src, int flags)
		{
			mod.Src1 = (byte)src;
			mod.Flags1 = (byte)flags;
		}

		private void fluid_mod_set_source2(HiMod mod, int src, int flags)
		{
			mod.Src2 = (byte)src;
			mod.Flags2 = (byte)flags;
		}

		private void fluid_mod_set_dest(HiMod mod, int dest)
		{
			mod.Dest = (byte)dest;
		}

		private void fluid_mod_set_amount(HiMod mod, float amount)
		{
			mod.Amount = amount;
		}

		public string MPTK_ChannelInfo(int channel)
		{
			string text = "Channel:";
			if (MptkChannels != null && channel >= 0 && channel < MptkChannels.Length)
			{
				string text2 = "";
				int num = MPTK_ChannelForcedPresetGet(channel);
				text2 = ((num != -1) ? $"F{num}" : MPTK_ChannelPresetGetIndex(channel).ToString());
				string text3 = (MPTK_ChannelEnableGet(channel) ? "Enabled" : "Muted");
				text += $"{channel}\t";
				text = text + text3 + "\t";
				text = text + "[Preset:" + text2 + ", ";
				text += $"Bank:{MPTK_ChannelBankGetIndex(channel)}]\t";
				text = text + "'" + MPTK_ChannelPresetGetName(channel) + "'\t";
				text += $"Count:{MPTK_ChannelNoteCount(channel)}\t";
				text += $"Volume:{MPTK_ChannelVolumeGet(channel):F2}\t";
			}
			return text;
		}

		public void MPTK_ChannelEnableSet(int channel, bool enable)
		{
			if (MptkChannels != null && channel >= 0 && channel < MptkChannels.Length)
			{
				MptkChannels[channel].enabled = enable;
			}
		}

		public bool MPTK_ChannelEnableGet(int channel)
		{
			if (MptkChannels != null && channel >= 0 && channel < MptkChannels.Length)
			{
				return MptkChannels[channel].enabled;
			}
			return false;
		}

		public int MPTK_ChannelNoteCount(int channel)
		{
			if (MptkChannels != null && channel >= 0 && channel < MptkChannels.Length)
			{
				return MptkChannels[channel].count;
			}
			return 0;
		}

		public void MPTK_ChannelVolumeSet(int channel, float volume)
		{
			if (MptkChannels != null && channel < MptkChannels.Length)
			{
				if (channel >= 0)
				{
					MptkChannels[channel].volume = volume;
				}
				else if (channel == -1)
				{
					for (int i = 0; i < 16; i++)
					{
						MptkChannels[i].volume = volume;
					}
				}
			}
			for (int j = 0; j < ActiveVoices.Count; j++)
			{
				fluid_voice fluid_voice2 = ActiveVoices[j];
				if (channel == -1 || fluid_voice2.chan == channel)
				{
					fluid_voice2.fluid_voice_update_param(17);
				}
			}
		}

		public float MPTK_ChannelVolumeGet(int channel)
		{
			if (MptkChannels != null && channel >= 0 && channel < MptkChannels.Length)
			{
				return MptkChannels[channel].volume;
			}
			return 0f;
		}

		public int MPTK_ChannelPresetGetIndex(int channel)
		{
			if (CheckParamChannel(channel))
			{
				return Channels[channel].prognum;
			}
			return -1;
		}

		public int MPTK_ChannelBankGetIndex(int channel)
		{
			if (CheckParamChannel(channel))
			{
				return Channels[channel].banknum;
			}
			return -1;
		}

		public string MPTK_ChannelPresetGetName(int channel)
		{
			try
			{
				if (CheckParamChannel(channel) && Channels[channel].preset != null)
				{
					return Channels[channel].preset.Name;
				}
				return "";
			}
			catch (Exception)
			{
				throw;
			}
		}

		public int MPTK_ChannelCount()
		{
			if (Channels != null)
			{
				return Channels.Length;
			}
			return 0;
		}

		private bool CheckParamChannel(int channel)
		{
			if (Channels == null)
			{
				return false;
			}
			if (channel < 0 || channel >= Channels.Length)
			{
				return false;
			}
			if (Channels[channel] == null)
			{
				return false;
			}
			return true;
		}

		public int MPTK_ChannelForcedPresetGet(int channel)
		{
			if (CheckParamChannel(channel))
			{
				return MptkChannels[channel].forcedPreset;
			}
			return -1;
		}

		public bool MPTK_ChannelForcedPresetSet(int channel, int preset, int bank = -1)
		{
			if (CheckParamChannel(channel))
			{
				int num = ((bank < 0) ? Channels[channel].banknum : bank);
				ImSoundFont imSFCurrent = MidiPlayerGlobal.ImSFCurrent;
				if (imSFCurrent == null)
				{
					UnityEngine.Debug.LogWarningFormat("MPTK_ChannelPresetChange: no soundfont defined");
					return false;
				}
				if (num < 0 || num >= imSFCurrent.Banks.Length)
				{
					UnityEngine.Debug.LogWarningFormat($"MPTK_ChannelPresetChange: bank {num} is outside the limits [0 - {imSFCurrent.Banks.Length}] for sfont {imSFCurrent.SoundFontName}");
					return false;
				}
				if (bank >= 0)
				{
					MptkChannels[channel].forcedBank = bank;
				}
				if (preset >= 0)
				{
					MptkChannels[channel].forcedPreset = preset;
				}
				else
				{
					MptkChannels[channel].forcedPreset = -1;
					MptkChannels[channel].forcedBank = -1;
					preset = MptkChannels[channel].lastPreset;
					Channels[channel].banknum = MptkChannels[channel].lastBank;
				}
				fluid_synth_program_change(channel, preset);
				if (imSFCurrent.Banks[num] != null && imSFCurrent.Banks[num].defpresets != null && preset >= 0 && preset < imSFCurrent.Banks[num].defpresets.Length && imSFCurrent.Banks[num].defpresets[preset] != null)
				{
					return true;
				}
				return false;
			}
			return false;
		}

		public bool MPTK_ChannelPresetChange(int channel, int preset, int bank = -1)
		{
			if (CheckParamChannel(channel))
			{
				int num = ((bank < 0) ? Channels[channel].banknum : bank);
				ImSoundFont imSFCurrent = MidiPlayerGlobal.ImSFCurrent;
				if (imSFCurrent == null)
				{
					UnityEngine.Debug.LogWarningFormat("MPTK_ChannelPresetChange: no soundfont defined");
					return false;
				}
				if (num < 0 || num >= imSFCurrent.Banks.Length)
				{
					UnityEngine.Debug.LogWarningFormat($"MPTK_ChannelPresetChange: bank {num} is outside the limits [0 - {imSFCurrent.Banks.Length}] for sfont {imSFCurrent.SoundFontName}");
					return false;
				}
				int result = ((imSFCurrent.Banks[num] != null && imSFCurrent.Banks[num].defpresets != null && preset >= 0 && preset < imSFCurrent.Banks[num].defpresets.Length && imSFCurrent.Banks[num].defpresets[preset] != null) ? 1 : 0);
				Channels[channel].banknum = num;
				MptkChannels[channel].lastPreset = preset;
				MptkChannels[channel].lastBank = num;
				fluid_synth_program_change(channel, preset);
				return (byte)result != 0;
			}
			return false;
		}

		public fluid_voice fluid_synth_alloc_voice(HiSample hiSample, int chan, int _idSession, int key, int vel)
		{
			fluid_voice fluid_voice2 = null;
			fluid_channel fluid_channel2 = null;
			MPTK_StatVoicePlayed++;
			for (int i = 0; i < FreeVoices.Count; i++)
			{
				fluid_voice fluid_voice3 = FreeVoices[i];
				if (fluid_voice3.sample.Name == hiSample.Name && _idSession == fluid_voice3.IdSession)
				{
					fluid_voice2 = fluid_voice3;
					FreeVoices.RemoveAt(i);
					countvoiceReused++;
					if (VerboseVoice)
					{
						UnityEngine.Debug.Log($"Voice {fluid_voice2.IdVoice} - Reuse - Sample:'{hiSample.Name}'");
					}
					break;
				}
			}
			if (fluid_voice2 == null)
			{
				if (VerboseVoice)
				{
					UnityEngine.Debug.Log($"Voice idSession:{_idSession} idVoice:{fluid_voice.LastId} - Create - Sample:'{hiSample.Name}' Rate:{hiSample.SampleRate} hz");
				}
				fluid_voice2 = new fluid_voice(this);
				fluid_voice2.IdSession = _idSession;
				if (MPTK_CorePlayer)
				{
					if (MidiPlayerGlobal.ImSFCurrent.LiveSF)
					{
						hiSample.Data = MidiPlayerGlobal.ImSFCurrent.SamplesData;
						fluid_voice2.sample = hiSample;
					}
					else
					{
						fluid_voice2.VoiceAudio = null;
						fluid_voice2.sample = DicAudioWave.GetWave(hiSample.Name);
					}
					if (fluid_voice2.sample == null)
					{
						UnityEngine.Debug.LogWarningFormat("fluid_synth_alloc_voice - Clip {0} data not loaded", hiSample.Name);
						return null;
					}
				}
				else
				{
					AudioClip audioClip = DicAudioClip.Get(hiSample.Name);
					if (audioClip == null)
					{
						AudioClip audioClip2 = Resources.Load<AudioClip>(MidiPlayerGlobal.WavePath + "/" + Path.GetFileNameWithoutExtension(hiSample.Name));
						if (audioClip2 != null)
						{
							DicAudioClip.Add(hiSample.Name, audioClip2);
						}
						audioClip = DicAudioClip.Get(hiSample.Name);
						if (audioClip == null || audioClip.loadState != AudioDataLoadState.Loaded)
						{
							UnityEngine.Debug.LogWarningFormat("fluid_synth_alloc_voice - Clip {0} not found", hiSample.Name);
							return null;
						}
						if (audioClip.loadState != AudioDataLoadState.Loaded)
						{
							UnityEngine.Debug.LogWarningFormat("fluid_synth_alloc_voice - Clip {0} not ready to play {1}", hiSample.Name, audioClip.loadState);
							return null;
						}
					}
					fluid_voice2.sample = hiSample;
					fluid_voice2.VoiceAudio = UnityEngine.Object.Instantiate(AudiosourceTemplate);
					fluid_voice2.VoiceAudio.fluidvoice = fluid_voice2;
					fluid_voice2.VoiceAudio.synth = this;
					fluid_voice2.VoiceAudio.transform.position = AudiosourceTemplate.transform.position;
					fluid_voice2.VoiceAudio.transform.SetParent(AudiosourceTemplate.transform.parent);
					fluid_voice2.VoiceAudio.name = "VoiceAudioId_" + fluid_voice2.IdVoice;
					fluid_voice2.VoiceAudio.Audiosource.clip = audioClip;
					fluid_voice2.VoiceAudio.hideFlags = ((!VerboseVoice) ? HideFlags.HideInHierarchy : HideFlags.None);
				}
			}
			if (!MPTK_CorePlayer)
			{
				if (fluid_voice2.VoiceAudio != null)
				{
					fluid_voice2.VoiceAudio.Audiosource.spatialBlend = (MPTK_Spatialize ? 1f : 0f);
				}
				MoveVoiceToFree();
				if (MPTK_AutoBuffer)
				{
					AutoCleanVoice(DateTime.UtcNow.Ticks);
				}
			}
			if (chan < 0 || chan >= Channels.Length)
			{
				UnityEngine.Debug.LogFormat("Channel out of range chan:{0}", chan);
				chan = 0;
			}
			fluid_channel2 = Channels[chan];
			fluid_voice2.fluid_voice_init(MptkChannels[chan], fluid_channel2, key, vel);
			fluid_voice2.mods = new List<HiMod>();
			fluid_voice2.fluid_voice_add_mod(default_vel2att_mod, fluid_voice_addorover_mod.FLUID_VOICE_DEFAULT);
			fluid_voice2.fluid_voice_add_mod(default_vel2filter_mod, fluid_voice_addorover_mod.FLUID_VOICE_DEFAULT);
			fluid_voice2.fluid_voice_add_mod(default_at2viblfo_mod, fluid_voice_addorover_mod.FLUID_VOICE_DEFAULT);
			fluid_voice2.fluid_voice_add_mod(default_mod2viblfo_mod, fluid_voice_addorover_mod.FLUID_VOICE_DEFAULT);
			fluid_voice2.fluid_voice_add_mod(default_att_mod, fluid_voice_addorover_mod.FLUID_VOICE_DEFAULT);
			fluid_voice2.fluid_voice_add_mod(default_pan_mod, fluid_voice_addorover_mod.FLUID_VOICE_DEFAULT);
			fluid_voice2.fluid_voice_add_mod(default_expr_mod, fluid_voice_addorover_mod.FLUID_VOICE_DEFAULT);
			fluid_voice2.fluid_voice_add_mod(default_reverb_mod, fluid_voice_addorover_mod.FLUID_VOICE_DEFAULT);
			fluid_voice2.fluid_voice_add_mod(default_chorus_mod, fluid_voice_addorover_mod.FLUID_VOICE_DEFAULT);
			fluid_voice2.fluid_voice_add_mod(default_pitch_bend_mod, fluid_voice_addorover_mod.FLUID_VOICE_DEFAULT);
			ActiveVoices.Add(fluid_voice2);
			fluid_voice2.IndexActive = ActiveVoices.Count - 1;
			MPTK_StatVoiceCountActive = ActiveVoices.Count;
			MPTK_StatVoiceCountFree = FreeVoices.Count;
			MPTK_StatVoiceRatioReused = (float)countvoiceReused * 100f / (float)MPTK_StatVoicePlayed;
			return fluid_voice2;
		}

		public void fluid_synth_kill_by_exclusive_class(fluid_voice new_voice)
		{
			int num = (int)new_voice.gens[57].Val;
			if (num == 0)
			{
				return;
			}
			for (int i = 0; i < ActiveVoices.Count; i++)
			{
				fluid_voice fluid_voice2 = ActiveVoices[i];
				if (fluid_voice2.status != fluid_voice_status.FLUID_VOICE_ON || fluid_voice2.status == fluid_voice_status.FLUID_VOICE_SUSTAINED || fluid_voice2.chan != new_voice.chan || (int)fluid_voice2.gens[57].Val != num)
				{
					continue;
				}
				if (fluid_voice2.IdVoice == new_voice.IdVoice)
				{
					if (VerboseKillByExclusive)
					{
						fluid_voice2.DebugKillByExclusive("voice.IdVoice == new_voice.IdVoice");
					}
				}
				else
				{
					fluid_voice2.fluid_voice_kill_excl();
				}
			}
		}

		public HiPreset fluid_synth_find_preset(int banknum, int prognum)
		{
			ImSoundFont imSFCurrent = MidiPlayerGlobal.ImSFCurrent;
			if (banknum >= 0 && banknum < imSFCurrent.Banks.Length && imSFCurrent.Banks[banknum] != null && imSFCurrent.Banks[banknum].defpresets != null && prognum < imSFCurrent.Banks[banknum].defpresets.Length && imSFCurrent.Banks[banknum].defpresets[prognum] != null)
			{
				return imSFCurrent.Banks[banknum].defpresets[prognum];
			}
			ImBank[] banks = imSFCurrent.Banks;
			foreach (ImBank imBank in banks)
			{
				if (imBank == null)
				{
					continue;
				}
				HiPreset[] defpresets = imBank.defpresets;
				foreach (HiPreset hiPreset in defpresets)
				{
					if (hiPreset != null)
					{
						return hiPreset;
					}
				}
			}
			return null;
		}

		public void synth_noteon(MPTKEvent note)
		{
			List<HiMod> list = new List<HiMod>();
			int num = note.Value;
			if (MPTK_Transpose != 0 && note.Channel != MPTK_TransExcludedChannel)
			{
				num += MPTK_Transpose;
			}
			int velocity = note.Velocity;
			MptkChannels[note.Channel].count++;
			if (!MptkChannels[note.Channel].enabled)
			{
				if (MPTK_LogWave)
				{
					UnityEngine.Debug.LogFormat("Channel {0} disabled, cancel playing note: {1}", note.Channel, note.Value);
				}
				return;
			}
			HiPreset preset = Channels[note.Channel].preset;
			if (preset == null)
			{
				if (MPTK_LogWave)
				{
					UnityEngine.Debug.LogWarningFormat("No preset associated to this channel {0}, set first preset, note: {1}", note.Channel, note.Value);
				}
				fluid_synth_program_change(note.Channel, 0);
				preset = Channels[note.Channel].preset;
				if (preset == null)
				{
					UnityEngine.Debug.LogWarningFormat("No preset associated to this channel {0}, cancel playing note: {1}", note.Channel, note.Value);
					return;
				}
			}
			if (MPTK_ReleaseSameNote)
			{
				fluid_synth_release_voice_on_same_note(note.Channel, num);
			}
			ImSoundFont imSFCurrent = MidiPlayerGlobal.ImSFCurrent;
			note.Voices = new List<fluid_voice>();
			HiZone[] zone = preset.Zone;
			foreach (HiZone hiZone in zone)
			{
				if (hiZone.KeyLo > num || hiZone.KeyHi < num || hiZone.VelLo > velocity || hiZone.VelHi < velocity || hiZone.Index < 0)
				{
					continue;
				}
				HiInstrument hiInstrument = imSFCurrent.HiSf.inst[hiZone.Index];
				HiZone globalZone = hiInstrument.GlobalZone;
				HiZone[] zone2 = hiInstrument.Zone;
				foreach (HiZone hiZone2 in zone2)
				{
					if (hiZone2.Index < 0 || hiZone2.Index >= imSFCurrent.HiSf.Samples.Length)
					{
						continue;
					}
					HiSample hiSample = imSFCurrent.HiSf.Samples[hiZone2.Index];
					if (hiSample == null)
					{
						continue;
					}
					if (hiZone2.KeyLo <= num && hiZone2.KeyHi >= num && hiZone2.VelLo <= velocity && hiZone2.VelHi >= velocity)
					{
						fluid_voice fluid_voice2 = fluid_synth_alloc_voice(hiSample, note.Channel, note.IdSession, num, velocity);
						if (fluid_voice2 == null)
						{
							return;
						}
						fluid_voice2.MptkEvent = note;
						note.Voices.Add(fluid_voice2);
						fluid_voice2.Duration = note.Duration;
						fluid_voice2.DurationTick = ((note.Duration >= 0) ? (note.Duration * 10000) : (-1));
						if (globalZone != null && globalZone.gens != null)
						{
							HiGen[] gens = globalZone.gens;
							foreach (HiGen hiGen in gens)
							{
								fluid_voice2.gens[(int)hiGen.type].Val = hiGen.Val;
								fluid_voice2.gens[(int)hiGen.type].flags = fluid_gen_flags.GEN_SET_INSTRUMENT;
							}
						}
						if (hiZone2.gens != null && hiZone2.gens != null)
						{
							HiGen[] gens = hiZone2.gens;
							foreach (HiGen hiGen2 in gens)
							{
								fluid_voice2.gens[(int)hiGen2.type].Val = hiGen2.Val;
								fluid_voice2.gens[(int)hiGen2.type].flags = fluid_gen_flags.GEN_SET_INSTRUMENT;
							}
						}
						list = new List<HiMod>();
						if (globalZone != null && globalZone.mods != null)
						{
							HiMod[] mods = globalZone.mods;
							foreach (HiMod item in mods)
							{
								list.Add(item);
							}
						}
						if (hiZone2.mods != null)
						{
							HiMod[] mods = hiZone2.mods;
							foreach (HiMod hiMod in mods)
							{
								foreach (HiMod item3 in list)
								{
									if (item3.Dest == hiMod.Dest && item3.Src1 == hiMod.Src1 && item3.Src2 == hiMod.Src2 && item3.Flags1 == hiMod.Flags1 && item3.Flags2 == hiMod.Flags2)
									{
										item3.Amount = hiMod.Amount;
										break;
									}
								}
							}
						}
						foreach (HiMod item4 in list)
						{
							fluid_voice2.fluid_voice_add_mod(item4, fluid_voice_addorover_mod.FLUID_VOICE_OVERWRITE);
						}
						if (hiZone.gens != null)
						{
							HiGen[] gens = hiZone.gens;
							foreach (HiGen hiGen3 in gens)
							{
								fluid_voice2.gens[(int)hiGen3.type].Val += hiGen3.Val;
								fluid_voice2.gens[(int)hiGen3.type].flags = fluid_gen_flags.GEN_SET_PRESET;
							}
						}
						if (preset.GlobalZone != null && preset.GlobalZone.gens != null)
						{
							HiGen[] gens = preset.GlobalZone.gens;
							foreach (HiGen hiGen4 in gens)
							{
								if (fluid_voice2.gens[(int)hiGen4.type].flags != fluid_gen_flags.GEN_SET_PRESET)
								{
									fluid_voice2.gens[(int)hiGen4.type].Val += hiGen4.Val;
									fluid_voice2.gens[(int)hiGen4.type].flags = fluid_gen_flags.GEN_SET_PRESET;
								}
							}
						}
						list = new List<HiMod>();
						if (preset.GlobalZone != null && preset.GlobalZone.mods != null)
						{
							HiMod[] mods = preset.GlobalZone.mods;
							foreach (HiMod item2 in mods)
							{
								list.Add(item2);
							}
						}
						if (hiZone.mods != null)
						{
							HiMod[] mods = hiZone.mods;
							foreach (HiMod hiMod2 in mods)
							{
								foreach (HiMod item5 in list)
								{
									if (item5.Dest == hiMod2.Dest && item5.Src1 == hiMod2.Src1 && item5.Src2 == hiMod2.Src2 && item5.Flags1 == hiMod2.Flags1 && item5.Flags2 == hiMod2.Flags2)
									{
										item5.Amount = hiMod2.Amount;
										break;
									}
								}
							}
						}
						foreach (HiMod item6 in list)
						{
							if ((double)item6.Amount != 0.0)
							{
								fluid_voice2.fluid_voice_add_mod(item6, fluid_voice_addorover_mod.FLUID_VOICE_ADD);
							}
						}
						if (MPTK_KillByExclusiveClass)
						{
							fluid_synth_kill_by_exclusive_class(fluid_voice2);
						}
						fluid_voice2.fluid_voice_start(note);
						if (MPTK_LogWave)
						{
							UnityEngine.Debug.LogFormat("NoteOn [C:{0:00} B:{1:000} P:{2:000}]\t{3,-21}\tKey:{4,-3}({5})\tVel:{6,-3}\tDuration:{7:0.000}\tInstr:{8,-21}\t\tSample:{9,-21}\tAtt:{10:0.00}\tPan:{11:0.00}", note.Channel + 1, Channels[note.Channel].banknum, Channels[note.Channel].prognum, preset.Name, num, HelperNoteLabel.LabelFromMidi(num), velocity, note.Duration, hiInstrument.Name, imSFCurrent.HiSf.Samples[hiZone2.Index].Name, fluid_conv.fluid_atten2amp(fluid_voice2.attenuation), fluid_voice2.pan);
						}
						if (VerboseGenerator)
						{
							HiGen[] gens = fluid_voice2.gens;
							foreach (HiGen hiGen5 in gens)
							{
								if (hiGen5 != null && hiGen5.flags > fluid_gen_flags.GEN_UNUSED)
								{
									UnityEngine.Debug.LogFormat("Gen Id:{1,-50}\t{0}\tValue:{2:0.00}\tMod:{3:0.00}\tflags:{4,-50}", (int)hiGen5.type, hiGen5.type, hiGen5.Val, hiGen5.Mod, hiGen5.flags);
								}
							}
						}
					}
					if (playOnlyFirstWave && note.Voices.Count > 0)
					{
						return;
					}
				}
			}
			if (MPTK_LogWave && note.Voices.Count == 0)
			{
				UnityEngine.Debug.LogFormat("NoteOn [{0:00} {1:000} {2:000}]\t{3,-21}\tKey:{4,-3}\tVel:{5,-3}\tDuration:{6:0.000}\tInstr:{7,-21}", note.Channel, Channels[note.Channel].banknum, Channels[note.Channel].prognum, preset.Name, num, velocity, note.Duration, "*** no wave found ***");
			}
		}

		private void fluid_synth_release_voice_on_same_note(int chan, int key)
		{
			for (int i = 0; i < ActiveVoices.Count; i++)
			{
				fluid_voice fluid_voice2 = ActiveVoices[i];
				if (fluid_voice2.chan == chan && fluid_voice2.key == key)
				{
					fluid_voice2.fluid_voice_noteoff(force: true);
					if (VerboseVoice)
					{
						UnityEngine.Debug.Log($"Voice {fluid_voice2.IdVoice} - Same note, send note off");
					}
				}
			}
		}

		public void fluid_synth_noteoff(int pchan, int pkey)
		{
			for (int i = 0; i < ActiveVoices.Count; i++)
			{
				fluid_voice fluid_voice2 = ActiveVoices[i];
				if (fluid_voice2.status == fluid_voice_status.FLUID_VOICE_ON && fluid_voice2.volenv_section < fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE && fluid_voice2.chan == pchan && (fluid_voice2.IsLoop || !keepPlayingNonLooped) && (pkey == -1 || fluid_voice2.key == pkey))
				{
					fluid_voice2.fluid_voice_noteoff();
				}
			}
		}

		public void fluid_synth_soundoff(int pchan)
		{
			for (int i = 0; i < ActiveVoices.Count; i++)
			{
				fluid_voice fluid_voice2 = ActiveVoices[i];
				if (fluid_voice2.status == fluid_voice_status.FLUID_VOICE_ON && fluid_voice2.volenv_section < fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE && fluid_voice2.chan == pchan)
				{
					fluid_voice2.fluid_voice_off();
				}
			}
		}

		public void fluid_synth_damp_voices(int pchan)
		{
			for (int i = 0; i < ActiveVoices.Count; i++)
			{
				fluid_voice fluid_voice2 = ActiveVoices[i];
				if (fluid_voice2.chan == pchan && fluid_voice2.status == fluid_voice_status.FLUID_VOICE_SUSTAINED)
				{
					fluid_voice2.fluid_voice_noteoff(force: true);
				}
			}
		}

		public void fluid_synth_cc(int chan, MPTKController num, int val)
		{
			Channels[chan].fluid_channel_cc(num, val);
		}

		public void fluid_synth_modulate_voices(int chan, int is_cc, int ctrl)
		{
			for (int i = 0; i < ActiveVoices.Count; i++)
			{
				fluid_voice fluid_voice2 = ActiveVoices[i];
				if (fluid_voice2.chan == chan && fluid_voice2.status != fluid_voice_status.FLUID_VOICE_OFF)
				{
					fluid_voice2.fluid_voice_modulate(is_cc, ctrl);
				}
			}
		}

		public void fluid_synth_modulate_voices_all(int chan)
		{
			for (int i = 0; i < ActiveVoices.Count; i++)
			{
				fluid_voice fluid_voice2 = ActiveVoices[i];
				if (fluid_voice2.chan == chan)
				{
					fluid_voice2.fluid_voice_modulate_all();
				}
			}
		}

		public void fluid_synth_program_change(int pchan, int preset)
		{
			if (pchan != 9 || MPTK_EnablePresetDrum)
			{
				if (MptkChannels[pchan].forcedPreset >= 0)
				{
					preset = MptkChannels[pchan].forcedPreset;
				}
				fluid_channel fluid_channel2 = Channels[pchan];
				int num = ((MptkChannels[pchan].forcedBank >= 0) ? MptkChannels[pchan].forcedBank : fluid_channel2.banknum);
				fluid_channel2.prognum = preset;
				fluid_channel2.banknum = num;
				if (VerboseVoice)
				{
					UnityEngine.Debug.LogFormat("ProgramChange\tChannel:{0}\tBank:{1}\tPreset:{2}", pchan, num, preset);
				}
				HiPreset preset2 = fluid_synth_find_preset(num, preset);
				fluid_channel2.preset = preset2;
			}
		}

		private void fluid_synth_pitch_bend(int chan, int val)
		{
			if (MPTK_ApplyRealTimeModulator)
			{
				if (chan < 0 || chan >= Channels.Length)
				{
					UnityEngine.Debug.LogFormat("Channel out of range chan:{0}", chan);
				}
				else
				{
					Channels[chan].fluid_channel_pitch_bend(val);
				}
			}
		}

		protected void PlayEvents(List<MPTKEvent> midievents, bool playNoteOff = true)
		{
			if (!MidiPlayerGlobal.MPTK_SoundFontLoaded || midievents == null)
			{
				return;
			}
			foreach (MPTKEvent midievent in midievents)
			{
				MPTK_PlayDirectEvent(midievent, playNoteOff);
			}
		}

		protected void StopEvent(MPTKEvent midievent)
		{
			try
			{
				if (midievent == null || midievent.Voices == null)
				{
					return;
				}
				for (int i = 0; i < midievent.Voices.Count; i++)
				{
					fluid_voice fluid_voice2 = midievent.Voices[i];
					if (fluid_voice2.volenv_section != fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE && fluid_voice2.status != fluid_voice_status.FLUID_VOICE_OFF)
					{
						fluid_voice2.fluid_voice_noteoff();
					}
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_PlayDirectEvent(MPTKEvent midiEvent, bool playNoteOff = true)
		{
			try
			{
				if (MidiPlayerGlobal.ImSFCurrent == null)
				{
					UnityEngine.Debug.Log("No SoundFont selected for MPTK_PlayNote ");
					return;
				}
				switch (midiEvent.Command)
				{
				case MPTKCommand.NoteOn:
					if (midiEvent.Velocity != 0)
					{
						synth_noteon(midiEvent);
					}
					else
					{
						fluid_synth_noteoff(midiEvent.Channel, midiEvent.Value);
					}
					break;
				case MPTKCommand.NoteOff:
					if (playNoteOff)
					{
						fluid_synth_noteoff(midiEvent.Channel, midiEvent.Value);
					}
					break;
				case MPTKCommand.ControlChange:
					if (MPTK_ApplyRealTimeModulator)
					{
						Channels[midiEvent.Channel].fluid_channel_cc(midiEvent.Controller, midiEvent.Value);
					}
					break;
				case MPTKCommand.PatchChange:
					if (midiEvent.Channel != 9 || MPTK_EnablePresetDrum)
					{
						MptkChannels[midiEvent.Channel].lastPreset = midiEvent.Value;
						fluid_synth_program_change(midiEvent.Channel, midiEvent.Value);
					}
					break;
				case MPTKCommand.PitchWheelChange:
					fluid_synth_pitch_bend(midiEvent.Channel, midiEvent.Value);
					break;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		private void OnAudioFilterRead(float[] data, int channels)
		{
			if (!MPTK_CorePlayer || state != fluid_synth_status.FLUID_SYNTH_PLAYING)
			{
				return;
			}
			long ticks = DateTime.UtcNow.Ticks;
			if (lastTimePlayCore == 0.0)
			{
				lastTimePlayCore = AudioSettings.dspTime * 1000.0;
				return;
			}
			watchOnAudioFilterRead.Reset();
			watchOnAudioFilterRead.Start();
			SynthElapsedMilli = AudioSettings.dspTime * 1000.0;
			StatDeltaAudioFilterReadMS = SynthElapsedMilli - lastTimePlayCore;
			lastTimePlayCore = SynthElapsedMilli;
			StartFrame();
			lock (this)
			{
				ProcessQueueCommand();
				MoveVoiceToFree();
				if (MPTK_AutoBuffer)
				{
					AutoCleanVoice(ticks);
				}
				MPTK_StatVoiceCountActive = ActiveVoices.Count;
				MPTK_StatVoiceCountFree = FreeVoices.Count;
				int i = 0;
				if (ActiveVoices.Count > 0)
				{
					for (; i < DspBufferSize; i += FLUID_BUFSIZE)
					{
						Array.Clear(left_buf, 0, FLUID_BUFSIZE);
						Array.Clear(right_buf, 0, FLUID_BUFSIZE);
						float[] reverb_buf = null;
						float[] chorus_buf = null;
						PrepareBufferEffect(out reverb_buf, out chorus_buf);
						WriteAllSamples(ticks, reverb_buf, chorus_buf);
						ProcessEffect(reverb_buf, chorus_buf);
						float num = MPTK_Volume * volumeStartStop;
						for (int j = 0; j < FLUID_BUFSIZE; j++)
						{
							int num2 = (i + j) * 2;
							data[num2] = left_buf[j] * num;
							data[num2 + 1] = right_buf[j] * num;
						}
					}
				}
				StatAudioFilterReadMS = (float)watchOnAudioFilterRead.ElapsedTicks / ((float)Stopwatch.Frequency / 1000f);
				StatDspLoadPCT = ((StatDeltaAudioFilterReadMS > 0.0) ? (StatAudioFilterReadMS * 100f / (float)StatDeltaAudioFilterReadMS) : 0f);
			}
		}

		private void WriteAllSamples(long ticks, float[] reverb_buf, float[] chorus_buf)
		{
			for (int i = 0; i < ActiveVoices.Count; i++)
			{
				fluid_voice fluid_voice2 = ActiveVoices[i];
				try
				{
					if (fluid_voice2.LatenceTick < 0)
					{
						fluid_voice2.LatenceTick = fluid_voice2.MptkEvent.MPTK_DeltaTimeTick;
						StatSynthLatency.Add(Convert.ToInt32(fluid_voice2.LatenceTick));
						StatSynthLatencyLAST = (float)fluid_voice2.LatenceTick / 10000f;
						if (StatSynthLatencyLAST > StatSynthLatencyMAX)
						{
							StatSynthLatencyMAX = StatSynthLatencyLAST;
						}
						if (StatSynthLatencyLAST < StatSynthLatencyMIN)
						{
							StatSynthLatencyMIN = StatSynthLatencyLAST;
						}
						StatSynthLatencyAVG = (float)StatSynthLatency.Average / 10000f;
					}
					if (fluid_voice2.TimeAtStart <= ticks && (fluid_voice2.status == fluid_voice_status.FLUID_VOICE_ON || fluid_voice2.status == fluid_voice_status.FLUID_VOICE_SUSTAINED))
					{
						fluid_voice2.fluid_voice_write(ticks, left_buf, right_buf, reverb_buf, chorus_buf);
					}
				}
				catch (Exception ex)
				{
					if (VerboseSynth)
					{
						UnityEngine.Debug.LogWarning(ex.Message);
					}
				}
			}
		}

		private void ProcessQueueCommand()
		{
			try
			{
				while (QueueSynthCommand.Count > 0)
				{
					SynthCommand synthCommand = QueueSynthCommand.Dequeue();
					if (synthCommand != null)
					{
						switch (synthCommand.Command)
						{
						case SynthCommand.enCmd.StartEvent:
							MPTK_PlayDirectEvent(synthCommand.MidiEvent);
							break;
						case SynthCommand.enCmd.StopEvent:
							StopEvent(synthCommand.MidiEvent);
							break;
						case SynthCommand.enCmd.ClearAllVoices:
							ActiveVoices.Clear();
							break;
						case SynthCommand.enCmd.NoteOffAll:
						{
							for (int i = 0; i < ActiveVoices.Count; i++)
							{
								fluid_voice fluid_voice2 = ActiveVoices[i];
								if ((fluid_voice2.IdSession == synthCommand.IdSession || synthCommand.IdSession == -1) && (fluid_voice2.status == fluid_voice_status.FLUID_VOICE_ON || fluid_voice2.status == fluid_voice_status.FLUID_VOICE_SUSTAINED))
								{
									fluid_voice2.fluid_voice_noteoff(force: true);
								}
							}
							break;
						}
						}
					}
					else
					{
						UnityEngine.Debug.LogWarning("OnAudioFilterRead SynthCommand null");
					}
				}
			}
			catch (Exception ex)
			{
				if (VerboseSynth)
				{
					UnityEngine.Debug.LogWarning(ex.Message);
				}
			}
		}

		public void MoveVoiceToFree(fluid_voice v)
		{
			ActiveVoices.RemoveAt(v.IndexActive);
			FreeVoices.Add(v);
		}

		public void DebugVoice()
		{
			foreach (fluid_voice activeVoice in ActiveVoices)
			{
				UnityEngine.Debug.LogFormat("", activeVoice.LastTimeWrite);
			}
		}

		private void MoveVoiceToFree()
		{
			bool flag = false;
			_ = ActiveVoices.Count;
			int num = 0;
			while (num < ActiveVoices.Count)
			{
				try
				{
					fluid_voice fluid_voice2 = ActiveVoices[num];
					if (StatDspLoadPCT > MaxDspLoad)
					{
						if (VerboseOverload)
						{
							fluid_voice2.DebugOverload($"ActiveVoice:{MPTK_StatVoiceCountActive} StatDspLoadPCT:{StatDspLoadPCT} StatAudioFilterReadMS:{StatAudioFilterReadMS}");
						}
						if (fluid_voice2.status == fluid_voice_status.FLUID_VOICE_SUSTAINED)
						{
							if (VerboseOverload)
							{
								fluid_voice2.DebugOverload("Send noteoff");
							}
							fluid_voice2.fluid_voice_noteoff(force: true);
						}
						if (fluid_voice2.volenv_section == fluid_voice_envelope_index.FLUID_VOICE_ENVRELEASE)
						{
							if (VerboseOverload)
							{
								fluid_voice2.DebugOverload("Reduce release time");
							}
							float num2 = fluid_voice2.volenv_data[5].count;
							num2 *= (float)DevicePerformance / 100f;
							fluid_voice2.volenv_data[5].count = (uint)num2;
						}
						if (!flag && DevicePerformance <= 25 && (fluid_voice2.volenv_section == fluid_voice_envelope_index.FLUID_VOICE_ENVHOLD || fluid_voice2.volenv_section == fluid_voice_envelope_index.FLUID_VOICE_ENVSUSTAIN))
						{
							flag = true;
							if (VerboseOverload)
							{
								fluid_voice2.DebugOverload("Send noteoff");
							}
							fluid_voice2.fluid_voice_noteoff(force: true);
						}
					}
					if (fluid_voice2.status == fluid_voice_status.FLUID_VOICE_OFF)
					{
						if (VerboseVoice)
						{
							UnityEngine.Debug.Log($"Voice {fluid_voice2.IdVoice} - Voice Off, move to FreeVoices");
						}
						ActiveVoices.RemoveAt(num);
						if (MPTK_AutoBuffer)
						{
							FreeVoices.Add(fluid_voice2);
						}
					}
					else
					{
						num++;
					}
				}
				catch (Exception ex)
				{
					if (VerboseSynth)
					{
						UnityEngine.Debug.LogWarning(ex.Message);
					}
				}
			}
		}

		private void AutoCleanVoice(long ticks)
		{
			int num = 0;
			while (num < FreeVoices.Count)
			{
				try
				{
					if (FreeVoices.Count <= MPTK_AutoCleanVoiceLimit && !needClearingFreeVoices)
					{
						break;
					}
					fluid_voice fluid_voice2 = FreeVoices[num];
					if ((float)((ticks - fluid_voice2.TimeAtStart) / 10000) > MPTK_AutoCleanVoiceTime || needClearingFreeVoices)
					{
						if (VerboseVoice)
						{
							UnityEngine.Debug.Log($"AutoCleanVoice:{FreeVoices.Count} id:{fluid_voice2.IdVoice} start:{(ticks - fluid_voice2.TimeAtStart) / 10000}");
						}
						FreeVoices.RemoveAt(num);
						if (fluid_voice2.VoiceAudio != null)
						{
							UnityEngine.Object.Destroy(fluid_voice2.VoiceAudio.gameObject);
						}
					}
					else
					{
						num++;
					}
					continue;
				}
				catch (Exception ex)
				{
					if (VerboseSynth)
					{
						UnityEngine.Debug.LogWarning(ex.Message);
					}
					continue;
				}
			}
			needClearingFreeVoices = false;
		}

		private void ThreadMidiPlayer()
		{
			if (VerboseSynth)
			{
				UnityEngine.Debug.Log($"START ThreadMidiPlayer IdSynth:{IdSynth} state:{state}");
			}
			if (MPTK_SpatialSynthIndex < 0)
			{
				while (state == fluid_synth_status.FLUID_SYNTH_PLAYING)
				{
					Thread.Sleep(waitThreadMidi);
					double num = (double)watchMidi.ElapsedTicks / ((double)Stopwatch.Frequency / 1000.0);
					StatDeltaThreadMidiMS = num - lastTimeMidi;
					lastTimeMidi = num;
					if (midiLoaded == null)
					{
						continue;
					}
					if (!sequencerPause)
					{
						if (midiLoaded.ReadyToPlay)
						{
							lock (this)
							{
								timeMidiFromStartPlay += StatDeltaThreadMidiMS;
								PlayMidi();
							}
						}
					}
					else if (timeToPauseMilliSeconde > -1f && (float)pauseMidi.ElapsedMilliseconds > timeToPauseMilliSeconde)
					{
						if (timeMidiFromStartPlay <= 0.0)
						{
							watchMidi.Reset();
						}
						watchMidi.Start();
						pauseMidi.Stop();
						playPause = false;
						sequencerPause = false;
					}
				}
			}
			if (VerboseSynth)
			{
				UnityEngine.Debug.Log($"STOP ThreadMidiPlayer IdSynth:{IdSynth} state:{state}");
			}
			midiThread.Abort();
		}

		private void PlayMidi()
		{
			EllapseMidi = watchMidi.ElapsedMilliseconds;
			List<MPTKEvent> list = midiLoaded.fluid_player_callback((int)EllapseMidi, IdSession);
			if (list == null || list.Count <= 0)
			{
				return;
			}
			QueueMidiEvents.Enqueue(list);
			if (!MPTK_DirectSendToPlayer)
			{
				return;
			}
			foreach (MPTKEvent item in list)
			{
				try
				{
					StartMidiEvent(item);
					if (SpatialSynths != null)
					{
						PlaySpatialEvent(item);
					}
					else
					{
						MPTK_PlayDirectEvent(item, playNoteOff: false);
					}
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
			}
		}

		public void MPTK_SFFilterSetDefault()
		{
			MPTK_SFFilterFreqOffset = 0f;
			MPTK_SFFilterQModOffset = 0f;
		}

		[HideInInspector]
		public void MPTK_SFReverbSetDefault()
		{
			MPTK_SFReverbAmplify = 0f;
			MPTK_SFReverbRoomSize = 0.2f;
			MPTK_SFReverbDamp = 0f;
			MPTK_SFReverbWidth = 0.5f;
			MPTK_SFReverbLevel = 0.9f;
		}

		public void MPTK_SFChorusSetDefault()
		{
			MPTK_SFChorusAmplify = 0f;
			MPTK_SFChorusLevel = 0.9f;
			MPTK_SFChorusSpeed = 0.3f;
			MPTK_SFChorusDepth = 8f;
			MPTK_SFChorusWidth = 10f;
		}

		public void MPTK_ReverbSetDefault()
		{
			MPTK_ReverbDryLevel = Mathf.InverseLerp(-10000f, 0f, 0f);
			MPTK_ReverbRoom = Mathf.InverseLerp(-10000f, 0f, -1000f);
			MPTK_ReverbRoomHF = Mathf.InverseLerp(-10000f, 0f, -100f);
			MPTK_ReverbRoomLF = Mathf.InverseLerp(-10000f, 0f, 0f);
			MPTK_ReverbDecayTime = 1.49f;
			MPTK_ReverbDecayHFRatio = 0.83f;
			MPTK_ReverbReflectionLevel = Mathf.InverseLerp(-10000f, 1000f, -2602f);
			MPTK_ReverbReflectionDelay = Mathf.InverseLerp(-10000f, 1000f, -10000f);
			MPTK_ReverbLevel = Mathf.InverseLerp(-10000f, 2000f, 200f);
			MPTK_ReverbDelay = 0.011f;
			MPTK_ReverbHFReference = 5000f;
			MPTK_ReverbLFReference = 250f;
			MPTK_ReverbDiffusion = Mathf.InverseLerp(0f, 100f, 100f);
			MPTK_ReverbDensity = Mathf.InverseLerp(0f, 100f, 100f);
		}

		public void MPTK_ChorusSetDefault()
		{
			MPTK_ChorusDryMix = 0.5f;
			MPTK_ChorusWetMix1 = 0.5f;
			MPTK_ChorusWetMix2 = 0.5f;
			MPTK_ChorusWetMix3 = 0.5f;
			MPTK_ChorusDelay = 40f;
			MPTK_ChorusRate = 0.8f;
			MPTK_ChorusDepth = 0.03f;
		}

		private void InitEffect()
		{
			GenModifier.InitListGenerator();
			if (CoreAudioSource != null)
			{
				ReverbFilter = CoreAudioSource.GetComponent<AudioReverbFilter>();
				ReverbFilter.enabled = MPTK_ApplyUnityReverb;
				ChorusFilter = CoreAudioSource.GetComponent<AudioChorusFilter>();
				ChorusFilter.enabled = MPTK_ApplyUnityChorus;
				fx_reverb = new float[FLUID_BUFSIZE];
				reverb = new fluid_revmodel(OutputRate, FLUID_BUFSIZE);
				SetParamSfReverb();
				fx_chorus = new float[FLUID_BUFSIZE];
				chorus = new fluid_chorus(OutputRate, FLUID_BUFSIZE);
				SetParamSfChorus();
			}
		}

		private void SetParamSfReverb()
		{
			if (reverb != null)
			{
				reverb.fluid_revmodel_set(255, MPTK_SFReverbRoomSize, MPTK_SFReverbDamp, MPTK_SFReverbWidth, MPTK_SFReverbLevel);
			}
		}

		public void SetParamSfChorus()
		{
			if (chorus != null)
			{
				chorus.fluid_chorus_set(31, 3, MPTK_SFChorusLevel, MPTK_SFChorusSpeed, MPTK_SFChorusDepth, fluid_chorus.fluid_chorus_mod.FLUID_CHORUS_MOD_SINE, MPTK_SFChorusWidth);
			}
		}

		private void PrepareBufferEffect(out float[] reverb_buf, out float[] chorus_buf)
		{
			if (MPTK_ApplySFReverb)
			{
				Array.Clear(fx_reverb, 0, FLUID_BUFSIZE);
				reverb_buf = fx_reverb;
			}
			else
			{
				reverb_buf = null;
			}
			if (MPTK_ApplySFChorus)
			{
				Array.Clear(fx_chorus, 0, FLUID_BUFSIZE);
				chorus_buf = fx_chorus;
			}
			else
			{
				chorus_buf = null;
			}
		}

		private void ProcessEffect(float[] reverb_buf, float[] chorus_buf)
		{
			if (MPTK_ApplySFReverb && reverb_buf != null)
			{
				reverb.fluid_revmodel_processmix(reverb_buf, left_buf, right_buf);
			}
			if (MPTK_ApplySFChorus && chorus_buf != null)
			{
				chorus.fluid_chorus_processmix(chorus_buf, left_buf, right_buf);
			}
		}

		private void PlaySpatialEvent(MPTKEvent midievent)
		{
			if (MPTK_ModeSpatializer == ModeSpatializer.Channel)
			{
				SpatialSynths[midievent.Channel].MPTK_PlayDirectEvent(midievent, playNoteOff: false);
			}
			else
			{
				if (midievent.Track < MPTK_MaxSpatialSynth)
				{
					MidiSpatializer midiSpatializer = (MidiSpatializer)SpatialSynths[(int)midievent.Track];
					if (!midiSpatializer.MPTK_SpatialSynthEnabled)
					{
						return;
					}
					switch (midievent.Command)
					{
					case MPTKCommand.NoteOn:
						midiSpatializer.instrumentPlayed = midiSpatializer.MPTK_ChannelPresetGetName(midievent.Channel);
						midiSpatializer.MPTK_PlayDirectEvent(midievent, playNoteOff: false);
						return;
					case MPTKCommand.MetaEvent:
						if (midievent.Meta == MPTKMeta.SequenceTrackName)
						{
							midiSpatializer.trackName = midievent.Info;
						}
						{
							foreach (MidiFilePlayer spatialSynth in SpatialSynths)
							{
								spatialSynth.MPTK_PlayDirectEvent(midievent, playNoteOff: false);
							}
							return;
						}
					}
					{
						foreach (MidiFilePlayer spatialSynth2 in SpatialSynths)
						{
							spatialSynth2.MPTK_PlayDirectEvent(midievent, playNoteOff: false);
						}
						return;
					}
				}
				UnityEngine.Debug.LogWarning($"Not enough Spatial Synths available Track:{midievent.Track} Max:{MPTK_MaxSpatialSynth}");
			}
		}

		protected void SpatialSendEvents(List<MPTKEvent> midievents)
		{
			if (midievents.Count == 1)
			{
				int index = (int)((MPTK_ModeSpatializer == ModeSpatializer.Channel) ? midievents[0].Channel : midievents[0].Track);
				try
				{
					SpatialSynths[index].OnEventNotesMidi.Invoke(midievents);
					return;
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogError("OnEventNotesMidi: exception detected. Check the callback code");
					UnityEngine.Debug.LogException(exception);
					return;
				}
			}
			List<MPTKEvent> list = new List<MPTKEvent>();
			foreach (MPTKEvent midievent in midievents)
			{
				int index2 = (int)((MPTK_ModeSpatializer == ModeSpatializer.Channel) ? midievent.Channel : midievent.Track);
				if (SpatialSynths[index2].OnEventNotesMidi != null)
				{
					list.Clear();
					list.Add(midievent);
					try
					{
						SpatialSynths[index2].OnEventNotesMidi.Invoke(list);
					}
					catch (Exception exception2)
					{
						UnityEngine.Debug.LogError("OnEventNotesMidi: exception detected. Check the callback code");
						UnityEngine.Debug.LogException(exception2);
					}
				}
			}
		}

		private void BuildSpatialSynth()
		{
			if (!(this is MidiSpatializer) || MPTK_SpatialSynthIndex >= 0)
			{
				return;
			}
			MPTK_MaxSpatialSynth = Mathf.Clamp(MPTK_MaxSpatialSynth, 16, 100);
			SpatialSynths = new List<MidiFilePlayer>();
			for (int i = 0; i < MPTK_MaxSpatialSynth; i++)
			{
				if (lastIdSynth > 100)
				{
					break;
				}
				MidiFilePlayer midiFilePlayer = UnityEngine.Object.Instantiate((MidiFilePlayer)this);
				midiFilePlayer.spatialSynthIndex = i;
				midiFilePlayer.name = $"Synth Id{i + 1}";
				midiFilePlayer.MPTK_PlayOnStart = false;
				midiFilePlayer.MPTK_InitSynth();
				midiFilePlayer.MPTK_Spatialize = true;
				midiFilePlayer.isSpatialSynthMaster = false;
				midiFilePlayer.trackName = "";
				midiFilePlayer.instrumentPlayed = "";
				SpatialSynths.Add(midiFilePlayer);
			}
			foreach (MidiFilePlayer spatialSynth in SpatialSynths)
			{
				spatialSynth.transform.SetParent(base.transform);
			}
		}

		private void StartFrame()
		{
			try
			{
				if (OnAudioFrameStart != null)
				{
					OnAudioFrameStart(SynthElapsedMilli);
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogError("OnAudioFrameStart: exception detected. Check the callback code");
				UnityEngine.Debug.LogException(exception);
			}
		}

		private void StartMidiEvent(MPTKEvent midi)
		{
			try
			{
				if (OnMidiEvent != null)
				{
					OnMidiEvent(midi);
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogError("OnMidiEvent: exception detected. Check the callback code");
				UnityEngine.Debug.LogException(exception);
			}
		}
	}
}
