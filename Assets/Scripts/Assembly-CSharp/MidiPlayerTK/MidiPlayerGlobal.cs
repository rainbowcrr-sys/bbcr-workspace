using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using MEC;
using UnityEngine;
using UnityEngine.Events;

namespace MidiPlayerTK
{
	[HelpURL("https://paxstellar.fr/midiplayerglobal/")]
	public class MidiPlayerGlobal : MonoBehaviour
	{
		private static MidiPlayerGlobal instance;

		public const string SoundfontsDB = "SoundfontsDB";

		public const string MidiFilesDB = "MidiDB";

		public const string SongFilesDB = "SongDB";

		public const string ExtensionMidiFile = ".bytes";

		public const string ExtensionSoundFileDot = ".txt";

		public const string ExtensionSoundFileFileData = "_data.bytes";

		public const string FilenameMidiSet = "MidiSet";

		public const string PathSF2 = "SoundFont";

		public const string PathToWave = "wave";

		public const string ErrorNoSoundFont = "No SoundFont found. Choose a SoundFont from the Unity menu 'MPTK' (Alt-f) or load in live a SoundFont with the API [PRO].";

		public const string ErrorNoMidiFile = "No Midi defined. Add Midi file from the Unity menu 'MPTK' or Alt-m";

		public const string HelpDefSoundFont = "Add or Select SoundFont from the Unity menu 'MPTK' (Alt-f)";

		[HideInInspector]
		public string PathToResources;

		public static string PathToSoundfonts;

		public static string PathToMidiFile;

		public static string PathToMidiSet;

		public static int MPTK_CountWaveLoaded;

		public static bool MPTK_SoundFontLoaded = false;

		public bool LoadSoundFontAtStartup = true;

		public bool LoadWaveAtStartup;

		public static TimeSpan timeToLoadSoundFont = TimeSpan.Zero;

		public static TimeSpan timeToLoadWave = TimeSpan.Zero;

		public static ImSoundFont ImSFCurrent;

		public UnityEvent InstanceOnEventPresetLoaded = new UnityEvent();

		public static MidiSet CurrentMidiSet;

		public static string WavePath;

		private static AudioListener AudioListener;

		private static bool Initialized = false;

		public static List<MPTKListItem> MPTK_ListMidi;

		public static List<MPTKListItem> MPTK_ListPreset;

		public static List<MPTKListItem> MPTK_ListBank;

		public static List<MPTKListItem> MPTK_ListPresetDrum;

		private static float startupdate = float.MinValue;

		public string MPTK_LiveSoundFont;

		public static MidiPlayerGlobal Instance => instance;

		public static string MPTK_PathToResources
		{
			get
			{
				if (instance != null && !string.IsNullOrEmpty(instance.PathToResources))
				{
					return instance.PathToResources + "/Resources/";
				}
				return "MidiPlayer/Resources/";
			}
		}

		public static TimeSpan MPTK_TimeToLoadSoundFont => timeToLoadSoundFont;

		public static TimeSpan MPTK_TimeToLoadWave => timeToLoadWave;

		public static int MPTK_CountPresetLoaded
		{
			get
			{
				int num = 0;
				if (ImSFCurrent != null)
				{
					if (ImSFCurrent.DefaultBankNumber >= 0 && ImSFCurrent.DefaultBankNumber < ImSFCurrent.Banks.Length)
					{
						num = ImSFCurrent.Banks[ImSFCurrent.DefaultBankNumber].PatchCount;
					}
					if (ImSFCurrent.DrumKitBankNumber >= 0 && ImSFCurrent.DrumKitBankNumber < ImSFCurrent.Banks.Length)
					{
						num += ImSFCurrent.Banks[ImSFCurrent.DrumKitBankNumber].PatchCount;
					}
				}
				return num;
			}
		}

		public static bool MPTK_LoadSoundFontAtStartup
		{
			get
			{
				if (!(instance != null))
				{
					return false;
				}
				return instance.LoadSoundFontAtStartup;
			}
			set
			{
				if (instance != null)
				{
					instance.LoadSoundFontAtStartup = value;
				}
				else
				{
					UnityEngine.Debug.LogWarning("MPTK_LoadWaveAtStartup: no MidiPlayerGlobal instance found");
				}
			}
		}

		public static bool MPTK_LoadWaveAtStartup
		{
			get
			{
				if (!(instance != null))
				{
					return false;
				}
				return instance.LoadWaveAtStartup;
			}
			set
			{
				if (instance != null)
				{
					instance.LoadWaveAtStartup = value;
				}
				else
				{
					UnityEngine.Debug.LogWarning("MPTK_LoadWaveAtStartup: no MidiPlayerGlobal instance found");
				}
			}
		}

		public static UnityEvent OnEventPresetLoaded
		{
			get
			{
				if (!(Instance != null))
				{
					return null;
				}
				return Instance.InstanceOnEventPresetLoaded;
			}
			set
			{
				Instance.InstanceOnEventPresetLoaded = value;
			}
		}

		public static List<string> MPTK_ListSoundFont
		{
			get
			{
				if (CurrentMidiSet != null && CurrentMidiSet.SoundFonts != null)
				{
					List<string> list = new List<string>();
					{
						foreach (SoundFontInfo soundFont in CurrentMidiSet.SoundFonts)
						{
							list.Add(soundFont.Name);
						}
						return list;
					}
				}
				return null;
			}
		}

		private MidiPlayerGlobal()
		{
		}

		public static int MPTK_FindMidi(string name)
		{
			int result = -1;
			try
			{
				if (!string.IsNullOrEmpty(name) && CurrentMidiSet != null && CurrentMidiSet.MidiFiles != null)
				{
					result = CurrentMidiSet.MidiFiles.FindIndex((string s) => s == name);
				}
			}
			catch (Exception ex)
			{
				ErrorDetail(ex);
			}
			return result;
		}

		public static float MPTK_DistanceToListener(Transform trf)
		{
			float result = 0f;
			try
			{
				if (AudioListener != null)
				{
					result = Vector3.Distance(AudioListener.transform.position, trf.position);
				}
			}
			catch (Exception ex)
			{
				ErrorDetail(ex);
			}
			return result;
		}

		public static void InitPath()
		{
			PathToSoundfonts = MPTK_PathToResources + "SoundfontsDB";
			PathToMidiFile = MPTK_PathToResources + "MidiDB";
			PathToMidiSet = MPTK_PathToResources + "MidiSet.txt";
		}

		private void Awake()
		{
			HelperNoteLabel.Init();
			if (instance != null && instance != this)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
			else
			{
				instance = this;
				Routine.RunCoroutine(instance.InitThread(), Segment.RealtimeUpdate);
			}
			InitPath();
		}

		private void OnApplicationQuit()
		{
		}

		public static string MPTK_PresetName(int patch)
		{
			if (MPTK_ListPreset != null && patch >= 0 && patch < MPTK_ListPreset.Count && MPTK_ListPreset[patch] != null)
			{
				return MPTK_ListPreset[patch].Label;
			}
			return "";
		}

		private IEnumerator<float> InitThread()
		{
			if (Initialized)
			{
				yield break;
			}
			Initialized = true;
			ImSFCurrent = null;
			try
			{
				AudioListener = UnityEngine.Object.FindObjectOfType<AudioListener>();
				if (AudioListener == null)
				{
					UnityEngine.Debug.LogWarning("No audio listener found. Add one and only one AudioListener component to your hierarchy.");
				}
			}
			catch (Exception ex)
			{
				ErrorDetail(ex);
			}
			try
			{
				AudioListener[] array = UnityEngine.Object.FindObjectsOfType<AudioListener>();
				if (array != null && array.Length > 1)
				{
					UnityEngine.Debug.LogWarning("More than one audio listener found. Some unexpected behaviors could happen.");
				}
			}
			catch (Exception ex2)
			{
				ErrorDetail(ex2);
			}
			try
			{
				LoadMidiSetFromRsc();
				DicAudioWave.Init();
				DicAudioClip.Init();
			}
			catch (Exception ex3)
			{
				ErrorDetail(ex3);
			}
			if (CurrentMidiSet == null)
			{
				UnityEngine.Debug.LogWarning("No Midi defined. Add Midi file from the Unity menu 'MPTK' or Alt-m");
				yield return float.NegativeInfinity;
			}
			else if (CurrentMidiSet.ActiveSounFontInfo == null)
			{
				UnityEngine.Debug.Log("No SoundFont found. Choose a SoundFont from the Unity menu 'MPTK' (Alt-f) or load in live a SoundFont with the API [PRO].");
				yield return float.NegativeInfinity;
			}
			BuildMidiList();
			if (MPTK_LoadSoundFontAtStartup)
			{
				LoadCurrentSF();
			}
		}

		public static void MPTK_Stop()
		{
			MidiSynth[] array = UnityEngine.Object.FindObjectsOfType<MidiSynth>();
			if (array == null)
			{
				return;
			}
			MidiSynth[] array2 = array;
			foreach (MidiSynth midiSynth in array2)
			{
				if (midiSynth is MidiFilePlayer)
				{
					MidiFilePlayer midiFilePlayer = (MidiFilePlayer)midiSynth;
					if (midiFilePlayer.MPTK_IsPlaying)
					{
						midiFilePlayer.MPTK_Stop();
					}
				}
				midiSynth.MPTK_StopSynth();
			}
		}

		public static void MPTK_Quit()
		{
			MPTK_Stop();
			Application.Quit();
		}

		public static bool MPTK_IsReady(float delay = 0.5f)
		{
			if (startupdate < 0f)
			{
				startupdate = Time.realtimeSinceStartup;
			}
			if (!MPTK_SoundFontLoaded)
			{
				return false;
			}
			if (Time.realtimeSinceStartup - startupdate < 0.5f)
			{
				return false;
			}
			return true;
		}

		public static bool MPTK_SelectBankInstrument(int nbank)
		{
			if (nbank >= 0 && nbank < ImSFCurrent.Banks.Length)
			{
				if (ImSFCurrent.Banks[nbank] != null)
				{
					ImSFCurrent.DefaultBankNumber = nbank;
					BuildPresetList(forInstrument: true);
					return true;
				}
				UnityEngine.Debug.LogWarningFormat("MPTK_SelectBankInstrument: bank {0} is not defined", nbank);
			}
			else
			{
				UnityEngine.Debug.LogWarningFormat("MPTK_SelectBankInstrument: bank {0} outside of range", nbank);
			}
			return false;
		}

		public static void MPTK_SelectBankDrum(int nbank)
		{
			if (nbank >= 0 && nbank < ImSFCurrent.Banks.Length)
			{
				if (ImSFCurrent.Banks[nbank] != null)
				{
					ImSFCurrent.DrumKitBankNumber = nbank;
					BuildPresetList(forInstrument: false);
				}
				else
				{
					UnityEngine.Debug.LogWarningFormat("MPTK_SelectBankDrum: bank {0} is not defined", nbank);
				}
			}
			else
			{
				UnityEngine.Debug.LogWarningFormat("MPTK_SelectBankDrum: bank {0} outside of range", nbank);
			}
		}

		public static string MPTK_GetPatchName(int bank, int patch)
		{
			string result = "";
			if (ImSFCurrent != null && ImSFCurrent.Banks != null && bank >= 0 && bank < ImSFCurrent.Banks.Length && ImSFCurrent.Banks[bank] != null && ImSFCurrent.Banks[bank].defpresets != null && patch >= 0 && patch < ImSFCurrent.Banks[bank].defpresets.Length && ImSFCurrent.Banks[bank].defpresets[patch] != null)
			{
				result = ImSFCurrent.Banks[bank].defpresets[patch].Name;
			}
			return result;
		}

		private static IEnumerator<float> LoadSoundFontThread(bool restartPlayer = true)
		{
			MidiSynth[] synths = UnityEngine.Object.FindObjectsOfType<MidiSynth>();
			List<MidiFilePlayer> playerToRestart = new List<MidiFilePlayer>();
			MPTK_SoundFontLoaded = false;
			if (Application.isPlaying)
			{
				if (synths != null)
				{
					MidiSynth[] array = synths;
					foreach (MidiSynth synth in array)
					{
						if (synth is MidiFilePlayer)
						{
							MidiFilePlayer midiFilePlayer = (MidiFilePlayer)synth;
							if (midiFilePlayer.MPTK_IsPlaying)
							{
								playerToRestart.Add(midiFilePlayer);
								midiFilePlayer.MPTK_Stop();
							}
						}
						yield return Routine.WaitUntilDone(Routine.RunCoroutine(synth.ThreadWaitAllStop(), Segment.RealtimeUpdate), warnOnIssue: false);
						synth.MPTK_StopSynth();
					}
				}
				DicAudioClip.Init();
				DicAudioWave.Init();
			}
			LoadCurrentSF();
			if (synths == null)
			{
				yield break;
			}
			MidiSynth[] array2 = synths;
			foreach (MidiSynth midiSynth in array2)
			{
				midiSynth.MPTK_InitSynth();
				if (midiSynth is MidiFilePlayer)
				{
					midiSynth.MPTK_StartSequencerMidi();
				}
			}
			if (!restartPlayer)
			{
				yield break;
			}
			foreach (MidiFilePlayer item in playerToRestart)
			{
				item.MPTK_RePlay();
			}
		}

		private static void LoadSoundFont()
		{
			if (ImSFCurrent != null)
			{
				UnityEngine.Debug.Log("Load MidiPlayerGlobal.ImSFCurrent: " + ImSFCurrent.SoundFontName);
				UnityEngine.Debug.Log("Load CurrentMidiSet.ActiveSounFontInfo: " + CurrentMidiSet.ActiveSounFontInfo.Name);
				LoadCurrentSF();
				UnityEngine.Debug.Log("Time To Load SoundFont: " + Math.Round(MPTK_TimeToLoadSoundFont.TotalSeconds, 3) + " second");
				if (Application.isPlaying)
				{
					UnityEngine.Debug.Log("Time To Load Samples: " + Math.Round(MPTK_TimeToLoadWave.TotalSeconds, 3) + " second");
				}
			}
		}

		public static void LoadCurrentSF()
		{
			MPTK_SoundFontLoaded = false;
			try
			{
				DateTime now = DateTime.Now;
				if (CurrentMidiSet == null)
				{
					UnityEngine.Debug.Log("No SoundFont found. Choose a SoundFont from the Unity menu 'MPTK' (Alt-f) or load in live a SoundFont with the API [PRO].");
				}
				else
				{
					SoundFontInfo activeSounFontInfo = CurrentMidiSet.ActiveSounFontInfo;
					if (activeSounFontInfo == null)
					{
						UnityEngine.Debug.Log("No SoundFont found. Choose a SoundFont from the Unity menu 'MPTK' (Alt-f) or load in live a SoundFont with the API [PRO].");
					}
					else
					{
						string text = Path.Combine("SoundfontsDB/", activeSounFontInfo.Name);
						WavePath = Path.Combine(text + "/", "wave");
						ImSFCurrent = ImSoundFont.LoadMPTKSoundFont(text, activeSounFontInfo.Name);
						if (ImSFCurrent == null)
						{
							UnityEngine.Debug.LogWarning("Error loading " + activeSounFontInfo.Name);
						}
						else
						{
							BuildBankList();
							BuildPresetList(forInstrument: true);
							BuildPresetList(forInstrument: false);
							timeToLoadSoundFont = DateTime.Now - now;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ErrorDetail(ex);
			}
			if (ImSFCurrent == null)
			{
				UnityEngine.Debug.LogWarning("SoundFont not loaded.");
				return;
			}
			if (Application.isPlaying)
			{
				try
				{
					MPTK_CountWaveLoaded = 0;
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					if (MPTK_LoadWaveAtStartup)
					{
						LoadAudioClip();
					}
					LoadWave();
					timeToLoadWave = stopwatch.Elapsed;
				}
				catch (Exception ex2)
				{
					ErrorDetail(ex2);
				}
			}
			if (ImSFCurrent != null)
			{
				MPTK_SoundFontLoaded = true;
			}
			try
			{
				if (OnEventPresetLoaded != null)
				{
					OnEventPresetLoaded.Invoke();
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogError("OnEventPresetLoaded: exception detected. Check the callback code");
				UnityEngine.Debug.LogException(exception);
			}
		}

		private static void LoadAudioClip()
		{
			try
			{
				_ = Time.realtimeSinceStartup;
				if (ImSFCurrent != null)
				{
					HiSample[] samples = ImSFCurrent.HiSf.Samples;
					foreach (HiSample hiSample in samples)
					{
						if (hiSample.Name != null && !DicAudioClip.Exist(hiSample.Name))
						{
							AudioClip audioClip = Resources.Load<AudioClip>(WavePath + "/" + Path.GetFileNameWithoutExtension(hiSample.Name));
							if (audioClip != null)
							{
								DicAudioClip.Add(hiSample.Name, audioClip);
								MPTK_CountWaveLoaded++;
							}
						}
					}
				}
				else
				{
					UnityEngine.Debug.Log("SoundFont not loaded ");
				}
			}
			catch (Exception ex)
			{
				ErrorDetail(ex);
			}
		}

		private static void LoadWave()
		{
			try
			{
				_ = Time.realtimeSinceStartup;
				if (ImSFCurrent != null)
				{
					HiSample[] samples = ImSFCurrent.HiSf.Samples;
					foreach (HiSample hiSample in samples)
					{
						if (hiSample.Name != null && !DicAudioWave.Exist(hiSample.Name))
						{
							LoadWave(hiSample);
							MPTK_CountWaveLoaded++;
						}
					}
				}
				else
				{
					UnityEngine.Debug.Log("SoundFont not loaded ");
				}
			}
			catch (Exception ex)
			{
				ErrorDetail(ex);
			}
		}

		public static void LoadWave(HiSample smpl)
		{
			AudioClip audioClip = Resources.Load<AudioClip>(WavePath + "/" + Path.GetFileNameWithoutExtension(smpl.Name));
			if (audioClip != null)
			{
				float[] data = new float[audioClip.samples * audioClip.channels];
				if (audioClip.GetData(data, 0))
				{
					smpl.SampleRate = (uint)audioClip.frequency;
					smpl.Data = data;
					DicAudioWave.Add(smpl);
				}
			}
		}

		public static void BuildBankList()
		{
			MPTK_ListBank = new List<MPTKListItem>();
			try
			{
				if (ImSFCurrent != null && CurrentMidiSet != null)
				{
					ImBank[] banks = ImSFCurrent.Banks;
					foreach (ImBank imBank in banks)
					{
						if (imBank != null)
						{
							MPTK_ListBank.Add(new MPTKListItem
							{
								Index = imBank.BankNumber,
								Label = "Bank " + imBank.BankNumber
							});
						}
						else
						{
							MPTK_ListBank.Add(null);
						}
					}
				}
				else
				{
					UnityEngine.Debug.Log("No SoundFont found. Choose a SoundFont from the Unity menu 'MPTK' (Alt-f) or load in live a SoundFont with the API [PRO].");
				}
			}
			catch (Exception ex)
			{
				ErrorDetail(ex);
			}
		}

		public static void BuildPresetList(bool forInstrument)
		{
			List<MPTKListItem> list = new List<MPTKListItem>();
			try
			{
				if (ImSFCurrent != null)
				{
					if ((forInstrument && ImSFCurrent.DefaultBankNumber >= 0 && ImSFCurrent.DefaultBankNumber < ImSFCurrent.Banks.Length) || (!forInstrument && ImSFCurrent.DrumKitBankNumber >= 0 && ImSFCurrent.DrumKitBankNumber < ImSFCurrent.Banks.Length))
					{
						int num = (forInstrument ? ImSFCurrent.DefaultBankNumber : ImSFCurrent.DrumKitBankNumber);
						if (ImSFCurrent.Banks[num] != null)
						{
							ImSFCurrent.Banks[num].PatchCount = 0;
							for (int i = 0; i < ImSFCurrent.Banks[num].defpresets.Length; i++)
							{
								HiPreset hiPreset = ImSFCurrent.Banks[num].defpresets[i];
								if (hiPreset != null)
								{
									list.Add(new MPTKListItem
									{
										Index = hiPreset.Num,
										Label = hiPreset.Num + " - " + hiPreset.Name,
										Position = list.Count
									});
									ImSFCurrent.Banks[num].PatchCount++;
								}
							}
						}
						else
						{
							UnityEngine.Debug.LogWarningFormat("Default bank {0} for {1} is not defined.", num, forInstrument ? "Instrument" : "Drum");
						}
					}
					else
					{
						UnityEngine.Debug.LogWarningFormat("No default bank defined for {0}.", forInstrument ? "Instrument" : "Drum");
					}
					ImBank[] banks = ImSFCurrent.Banks;
					foreach (ImBank imBank in banks)
					{
						if (imBank == null)
						{
							continue;
						}
						imBank.PatchCount = 0;
						HiPreset[] defpresets = imBank.defpresets;
						for (int k = 0; k < defpresets.Length; k++)
						{
							if (defpresets[k] != null)
							{
								imBank.PatchCount++;
							}
						}
					}
				}
				else
				{
					UnityEngine.Debug.Log("No SoundFont found. Choose a SoundFont from the Unity menu 'MPTK' (Alt-f) or load in live a SoundFont with the API [PRO].");
				}
			}
			catch (Exception ex)
			{
				ErrorDetail(ex);
			}
			if (forInstrument)
			{
				MPTK_ListPreset = list;
			}
			else
			{
				MPTK_ListPresetDrum = list;
			}
		}

		public static void BuildMidiList()
		{
			MPTK_ListMidi = new List<MPTKListItem>();
			if (CurrentMidiSet == null || CurrentMidiSet.MidiFiles == null)
			{
				return;
			}
			foreach (string midiFile in CurrentMidiSet.MidiFiles)
			{
				MPTK_ListMidi.Add(new MPTKListItem
				{
					Index = MPTK_ListMidi.Count,
					Label = midiFile,
					Position = MPTK_ListMidi.Count
				});
			}
		}

		private static void LoadMidiSetFromRsc()
		{
			try
			{
				TextAsset textAsset = Resources.Load<TextAsset>("MidiSet");
				if (textAsset == null)
				{
					UnityEngine.Debug.LogWarning("No Midi defined. Add Midi file from the Unity menu 'MPTK' or Alt-m");
				}
				else
				{
					CurrentMidiSet = MidiSet.LoadRsc(textAsset.text);
				}
			}
			catch (Exception ex)
			{
				ErrorDetail(ex);
			}
		}

		public void EndLoadingSF()
		{
			UnityEngine.Debug.Log("End loading SF, MPTK is ready to play");
			UnityEngine.Debug.Log("Load statistique");
			UnityEngine.Debug.Log("   Time To Load SoundFont: " + Math.Round(MPTK_TimeToLoadSoundFont.TotalSeconds, 3) + " second");
			UnityEngine.Debug.Log("   Time To Load Samples: " + Math.Round(MPTK_TimeToLoadWave.TotalSeconds, 3) + " second");
			UnityEngine.Debug.Log("   Presets Loaded: " + MPTK_CountPresetLoaded);
			UnityEngine.Debug.Log("   Samples Loaded: " + MPTK_CountWaveLoaded);
		}

		public static void ErrorDetail(Exception ex)
		{
			UnityEngine.Debug.LogWarning("Maestro Error " + ex.Message);
		}

		public static void MPTK_SelectSoundFont(string name, bool restartPlayer = true)
		{
			if (Application.isPlaying)
			{
				Routine.RunCoroutine(SelectSoundFontThread(name, restartPlayer), Segment.RealtimeUpdate);
			}
			else
			{
				SelectSoundFont(name);
			}
		}

		private static IEnumerator<float> SelectSoundFontThread(string name, bool restartPlayer = true)
		{
			if (!string.IsNullOrEmpty(name))
			{
				int num = CurrentMidiSet.SoundFonts.FindIndex((SoundFontInfo s) => s.Name == name);
				if (num >= 0)
				{
					CurrentMidiSet.SetActiveSoundFont(num);
					CurrentMidiSet.Save();
				}
				else
				{
					UnityEngine.Debug.LogWarning("SoundFont not found: " + name);
					yield return 0f;
				}
			}
			yield return Routine.WaitUntilDone(Routine.RunCoroutine(LoadSoundFontThread(restartPlayer), Segment.RealtimeUpdate));
		}

		private static void SelectSoundFont(string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				int num = CurrentMidiSet.SoundFonts.FindIndex((SoundFontInfo s) => s.Name == name);
				if (num >= 0)
				{
					CurrentMidiSet.SetActiveSoundFont(num);
					CurrentMidiSet.Save();
					LoadSoundFont();
				}
				else
				{
					UnityEngine.Debug.LogWarning("SoundFont not found " + name);
				}
			}
		}

		public static bool MPTK_LoadLiveSF(string pPathSF = null, int defaultBank = -1, int drumBank = -1, bool restartPlayer = true)
		{
			string text = (string.IsNullOrEmpty(pPathSF) ? instance.MPTK_LiveSoundFont : pPathSF);
			if (string.IsNullOrEmpty(text))
			{
				UnityEngine.Debug.LogWarning("MPTK_LoadLiveSF: SoundFont path not defined");
			}
			else
			{
				if (text.ToLower().StartsWith("file://") || text.ToLower().StartsWith("http://") || text.ToLower().StartsWith("https://"))
				{
					MidiSynth[] synths = UnityEngine.Object.FindObjectsOfType<MidiSynth>();
					Routine.RunCoroutine(ImSoundFont.LoadLiveSF(text, defaultBank, drumBank, synths, restartPlayer), Segment.RealtimeUpdate);
					return true;
				}
				UnityEngine.Debug.LogWarning("MPTK_LoadLiveSF: path to SoundFont must start with file:// or http:// or https:// - found: '" + text + "'");
			}
			return false;
		}

		public static bool MPTK_MergeLiveSF(string pPathSF)
		{
			string text = (string.IsNullOrEmpty(pPathSF) ? instance.MPTK_LiveSoundFont : pPathSF);
			if (string.IsNullOrEmpty(text))
			{
				UnityEngine.Debug.LogWarning("MPTK_MergeLiveSF: SoundFont path not defined");
			}
			else
			{
				if (text.ToLower().StartsWith("file://") || text.ToLower().StartsWith("http://") || text.ToLower().StartsWith("https://"))
				{
					return true;
				}
				UnityEngine.Debug.LogWarning("MPTK_MergeLiveSF: path to SoundFont must start with file:// or http:// or https:// - found: '" + text + "'");
			}
			return false;
		}
	}
}
