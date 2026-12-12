using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using MEC;
using UnityEngine;
using UnityEngine.Networking;

namespace MidiPlayerTK
{
	[Serializable]
	public class ImSoundFont
	{
		public string SoundFontName;

		public int DefaultBankNumber;

		public int DrumKitBankNumber;

		public const int MAXBANKPRESET = 129;

		public string StrBankSelected;

		[XmlIgnore]
		public bool LiveSF;

		[XmlIgnore]
		public bool[] BankSelected;

		[XmlIgnore]
		public SFData HiSf;

		[XmlIgnore]
		public float[] SamplesData;

		[XmlIgnore]
		public ImBank[] Banks;

		public int IndexInstrumentBank
		{
			get
			{
				if (DefaultBankNumber >= 0)
				{
					for (int i = 0; i < Banks.Length; i++)
					{
						if (Banks[i] != null && Banks[i].BankNumber == DefaultBankNumber)
						{
							return i;
						}
					}
				}
				return 0;
			}
		}

		public int IndexDrumBank
		{
			get
			{
				if (DrumKitBankNumber >= 0)
				{
					for (int i = 0; i < Banks.Length; i++)
					{
						if (Banks[i] != null && Banks[i].BankNumber == DrumKitBankNumber)
						{
							return i;
						}
					}
				}
				return 0;
			}
		}

		public ImSoundFont()
		{
			DefaultBankNumber = -1;
			DrumKitBankNumber = -1;
			BankSelected = new bool[129];
		}

		public void SelectAllBanks()
		{
			for (int i = 0; i < BankSelected.Length; i++)
			{
				BankSelected[i] = true;
			}
		}

		public void UnSelectAllBanks()
		{
			for (int i = 0; i < BankSelected.Length; i++)
			{
				BankSelected[i] = false;
			}
		}

		public void InverseSelectedBanks()
		{
			for (int i = 0; i < BankSelected.Length; i++)
			{
				BankSelected[i] = !BankSelected[i];
			}
		}

		public int FirstBank()
		{
			int i = 0;
			try
			{
				for (; Banks[i] == null && i < Banks.Length; i++)
				{
				}
				if (i == Banks.Length)
				{
					i = 0;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return i;
		}

		public int LastBank()
		{
			int num = Banks.Length - 1;
			try
			{
				while (Banks[num] == null && num >= 0)
				{
					num--;
				}
				if (num < 0)
				{
					num = 0;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return num;
		}

		public static ImSoundFont LoadMPTKSoundFont(string path, string name)
		{
			ImSoundFont imSoundFont = null;
			try
			{
				TextAsset textAsset = Resources.Load<TextAsset>(path + "/" + name);
				if (textAsset == null || textAsset.bytes.Length == 0)
				{
					UnityEngine.Debug.LogWarningFormat("SoundFont {0} not found in Unity resource {1}", name, path);
				}
				else if (textAsset != null && !string.IsNullOrEmpty(textAsset.text))
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(ImSoundFont));
					using (TextReader textReader = new StringReader(textAsset.text))
					{
						imSoundFont = xmlSerializer.Deserialize(textReader) as ImSoundFont;
					}
					if (imSoundFont == null)
					{
						UnityEngine.Debug.LogWarningFormat("Error when reading SoundFont {0} from {1}", name, path);
					}
					else
					{
						TextAsset textAsset2 = Resources.Load<TextAsset>(path + "/" + name + "_data");
						if (textAsset2 == null)
						{
							UnityEngine.Debug.LogWarningFormat("Error when reading SoundFont data {0} from {1}", name, path);
						}
						else
						{
							SFLoad sFLoad = new SFLoad(textAsset2.bytes, SFFile.SfSource.MPTK);
							if (sFLoad == null || sFLoad.SfData == null)
							{
								UnityEngine.Debug.LogWarningFormat("Error when decoding SoundFont data {0} from {1}", name, path);
							}
							else
							{
								imSoundFont.HiSf = sFLoad.SfData;
								LoadBanks(imSoundFont);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return imSoundFont;
		}

		public static void LoadBanks(ImSoundFont imsf)
		{
			imsf.BankSelected = new bool[129];
			for (int i = 0; i < imsf.BankSelected.Length; i++)
			{
				imsf.BankSelected[i] = false;
			}
			if (imsf.StrBankSelected != null)
			{
				string[] array = imsf.StrBankSelected.Split(',');
				if (array != null)
				{
					string[] array2 = array;
					foreach (string value in array2)
					{
						if (!string.IsNullOrEmpty(value))
						{
							int num = Convert.ToInt32(value);
							if (num >= 0 && num < 129)
							{
								imsf.BankSelected[num] = true;
							}
						}
					}
				}
			}
			imsf.Banks = new ImBank[129];
			HiPreset[] preset = imsf.HiSf.preset;
			foreach (HiPreset hiPreset in preset)
			{
				if (hiPreset != null)
				{
					if (imsf.Banks[hiPreset.Bank] == null)
					{
						imsf.Banks[hiPreset.Bank] = new ImBank
						{
							BankNumber = hiPreset.Bank,
							defpresets = new HiPreset[129]
						};
					}
					imsf.Banks[hiPreset.Bank].defpresets[hiPreset.Num] = hiPreset;
				}
			}
		}

		public void SaveMPTK(string path, string name, bool onlyXML)
		{
			try
			{
				if (!onlyXML)
				{
					new SFSave(path + "/" + name + "_data.bytes", HiSf, SFFile.SfSource.MPTK);
				}
				StrBankSelected = "";
				for (int i = 0; i < BankSelected.Length; i++)
				{
					if (BankSelected[i])
					{
						StrBankSelected = StrBankSelected + i + ",";
					}
				}
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(ImSoundFont));
				using FileStream stream = new FileStream(path + "/" + name + ".txt", FileMode.Create);
				xmlSerializer.Serialize(stream, this);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public static IEnumerator<float> LoadLiveSF(string pathSF, int defaultBank = -1, int drumBank = -1, MidiSynth[] synths = null, bool restartPlayer = true)
		{
			UnityEngine.Debug.Log("LoadLiveSF " + pathSF);
			MidiPlayerGlobal.MPTK_SoundFontLoaded = false;
			List<MidiFilePlayer> playerToRestart = new List<MidiFilePlayer>();
			if (synths != null)
			{
				foreach (MidiSynth synth in synths)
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
			using UnityWebRequest req = UnityWebRequest.Get(pathSF);
			yield return Routine.WaitUntilDone(req.SendWebRequest());
			if (req.result == UnityWebRequest.Result.InProgress || req.result == UnityWebRequest.Result.Success)
			{
				try
				{
					byte[] data = req.downloadHandler.data;
					if (data != null && data.Length > 4 && Encoding.Default.GetString(data, 0, 4) == "RIFF")
					{
						Stopwatch stopwatch = new Stopwatch();
						stopwatch.Start();
						CreateDefaultSoundFont(new SFLoad(data, SFFile.SfSource.SF2).SfData, defaultBank, drumBank, synths, restartPlayer, playerToRestart);
						MidiPlayerGlobal.ImSFCurrent.SoundFontName = Path.GetFileNameWithoutExtension(pathSF);
						MidiPlayerGlobal.timeToLoadSoundFont = stopwatch.Elapsed;
					}
					else
					{
						UnityEngine.Debug.LogWarning("SoundFont not find or not a SoundFont - " + pathSF);
					}
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
			}
			else
			{
				UnityEngine.Debug.LogWarning("Network error - " + pathSF);
			}
		}

		public static void CreateDefaultSoundFont(SFData sfData, int defaultBank, int drumBank, MidiSynth[] synths = null, bool restartPlayer = true, List<MidiFilePlayer> playerToRestart = null)
		{
			ImSoundFont imSoundFont = new ImSoundFont();
			imSoundFont.HiSf = sfData;
			imSoundFont.LiveSF = true;
			imSoundFont.Banks = new ImBank[129];
			HiPreset[] preset = imSoundFont.HiSf.preset;
			foreach (HiPreset hiPreset in preset)
			{
				imSoundFont.BankSelected[hiPreset.Bank] = true;
				if (imSoundFont.Banks[hiPreset.Bank] == null)
				{
					imSoundFont.Banks[hiPreset.Bank] = new ImBank
					{
						BankNumber = hiPreset.Bank,
						defpresets = new HiPreset[129]
					};
				}
				imSoundFont.Banks[hiPreset.Bank].defpresets[hiPreset.Num] = hiPreset;
			}
			ImBank[] banks = imSoundFont.Banks;
			foreach (ImBank imBank in banks)
			{
				if (imBank == null)
				{
					continue;
				}
				imBank.PatchCount = 0;
				preset = imBank.defpresets;
				for (int j = 0; j < preset.Length; j++)
				{
					if (preset[j] != null)
					{
						imBank.PatchCount++;
					}
				}
			}
			imSoundFont.DefaultBankNumber = ((defaultBank < 0) ? imSoundFont.FirstBank() : defaultBank);
			imSoundFont.DrumKitBankNumber = ((drumBank < 0) ? imSoundFont.LastBank() : drumBank);
			if (MidiPlayerGlobal.ImSFCurrent != null)
			{
				MidiPlayerGlobal.ImSFCurrent.SamplesData = null;
				GC.Collect();
			}
			MidiPlayerGlobal.ImSFCurrent = imSoundFont;
			MidiPlayerGlobal.BuildBankList();
			MidiPlayerGlobal.BuildPresetList(forInstrument: true);
			MidiPlayerGlobal.BuildPresetList(forInstrument: false);
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			imSoundFont.SamplesData = new float[imSoundFont.HiSf.SampleData.Length / 2];
			int num = imSoundFont.HiSf.SampleData.Length / 2 - 1;
			int num2 = 0;
			int num3 = 0;
			while (num2 <= num)
			{
				imSoundFont.SamplesData[num2] = (float)(short)((imSoundFont.HiSf.SampleData[num3 + 1] << 8) | imSoundFont.HiSf.SampleData[num3]) / 32768f;
				num2++;
				num3 += 2;
			}
			MidiPlayerGlobal.timeToLoadWave = stopwatch.Elapsed;
			MidiPlayerGlobal.MPTK_SoundFontLoaded = true;
			try
			{
				if (MidiPlayerGlobal.OnEventPresetLoaded != null)
				{
					MidiPlayerGlobal.OnEventPresetLoaded.Invoke();
				}
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogError("OnEventPresetLoaded: exception detected. Check the callback code");
				UnityEngine.Debug.LogException(exception);
			}
			if (synths == null)
			{
				return;
			}
			foreach (MidiSynth midiSynth in synths)
			{
				midiSynth.MPTK_InitSynth();
				if (midiSynth is MidiFilePlayer)
				{
					midiSynth.MPTK_StartSequencerMidi();
				}
			}
			if (!restartPlayer || playerToRestart == null)
			{
				return;
			}
			foreach (MidiFilePlayer item in playerToRestart)
			{
				item.MPTK_RePlay();
			}
		}
	}
}
