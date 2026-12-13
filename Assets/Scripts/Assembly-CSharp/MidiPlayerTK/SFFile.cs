using System;
using System.IO;
using UnityEngine;

namespace MidiPlayerTK
{
	public class SFFile
	{
		public enum LogLevel
		{
			Panic = 0,
			Error = 1,
			Warn = 2,
			Info = 3,
			Debug = 4
		}

		public enum SfSource
		{
			SF2 = 0,
			MPTK = 1
		}

		public static string[] idlist = new string[30]
		{
			"UNKN", "RIFF", "LIST", "sfbk", "INFO", "sdta", "pdta", "ifil", "isng", "INAM",
			"irom", "iver", "ICRD", "IENG", "IPRD", "ICOP", "ICMT", "ISFT", "snam", "smpl",
			"phdr", "pbag", "pmod", "pgen", "inst", "ibag", "imod", "igen", "shdr", "sm24"
		};

		public const int SFPHDRSIZE = 38;

		public const int SFBAGSIZE = 4;

		public const int SFMODSIZE = 10;

		public const int SFGENSIZE = 4;

		public const int SFIHDRSIZE = 22;

		public const int SFSHDRSIZE = 46;

		public const int SF_SAMPLETYPE_MONO = 1;

		public const int SF_SAMPLETYPE_RIGHT = 2;

		public const int SF_SAMPLETYPE_LEFT = 4;

		public const int SF_SAMPLETYPE_LINKED = 8;

		public const int SF_SAMPLETYPE_ROM = 32768;

		public const int SF_SAMPMODES_LOOP = 1;

		public const int SF_SAMPMODES_UNROLL = 2;

		public const int SF_MIN_SAMPLERATE = 400;

		public const int SF_MAX_SAMPLERATE = 50000;

		public const int SF_MIN_SAMPLE_LENGTH = 32;

		public const int zero_size = 0;

		public static bool Verbose = false;

		public static string EscapeConvert(string name)
		{
			string text = name;
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char oldChar in invalidFileNameChars)
			{
				text = text.Replace(oldChar, '_');
			}
			text = text.Replace('#', 'd');
			text = text.Replace('.', '-');
			return text.Replace(' ', '-');
		}

		public static void Log(LogLevel level, string fmt, params object[] list)
		{
			Debug.Log(string.Format(fmt, list));
		}

		public static void DumpSFToFile(SFData sf, string filename)
		{
			using StreamWriter streamWriter = File.CreateText(filename);
			HiPreset[] preset = sf.preset;
			foreach (HiPreset hiPreset in preset)
			{
				if (hiPreset == null)
				{
					continue;
				}
				streamWriter.WriteLine("Preset itemid:{0} bank:{1} prenum:{2} '{3}'", hiPreset.ItemId, hiPreset.Bank, hiPreset.Num, hiPreset.Name);
				HiZone[] zone = hiPreset.Zone;
				foreach (HiZone hiZone in zone)
				{
					if (hiZone.Index < 0)
					{
						streamWriter.WriteLine("   PZone itemid:{0} index:{1} Global zone", hiZone.ItemId, hiZone.Index);
					}
					else if (hiZone.Index < sf.inst.Length)
					{
						streamWriter.WriteLine("   PZone itemid:{0} index:{1} instrument:'{2}'", hiZone.ItemId, hiZone.Index, sf.inst[hiZone.Index].Name);
					}
					else
					{
						streamWriter.WriteLine("   PZone itemid:{0} index:{1} *** index not in instrument range ***", hiZone.ItemId, hiZone.Index);
					}
					if (hiZone.gens != null)
					{
						HiGen[] gens = hiZone.gens;
						foreach (HiGen hiGen in gens)
						{
							if (hiGen.Amount != null)
							{
								streamWriter.WriteLine("      Gen Id:{0,-20} lo:{1:000} hi:{2:000} sword:{3}", hiGen.type, hiGen.Amount.Lo, hiGen.Amount.Hi, hiGen.Amount.Sword);
							}
							else
							{
								streamWriter.WriteLine("      Gen Id:{0,-20} amount is null", hiGen.type);
							}
						}
					}
					if (hiZone.mods != null)
					{
						HiMod[] mods = hiZone.mods;
						foreach (HiMod hiMod in mods)
						{
							streamWriter.WriteLine("      Mod amount:{0} {1} {2} {3} {4} ", hiMod.SfSrc, hiMod.Dest, hiMod.SfAmtSrc, hiMod.SfTrans, hiMod.Amount);
						}
					}
				}
			}
			streamWriter.WriteLine("------------- Instrument -------------");
			HiInstrument[] inst = sf.inst;
			foreach (HiInstrument hiInstrument in inst)
			{
				streamWriter.WriteLine("Instru itemid:{0} '{1}'", hiInstrument.ItemId, hiInstrument.Name);
				HiZone[] zone = hiInstrument.Zone;
				foreach (HiZone hiZone2 in zone)
				{
					if (hiZone2.Index < 0)
					{
						streamWriter.WriteLine("   IZone itemid:{0} index:{1} Global zone", hiZone2.ItemId, hiZone2.Index);
					}
					else if (hiZone2.Index < sf.Samples.Length)
					{
						streamWriter.WriteLine("   IZone itemid:{0} index:{1} sample:'{2}'", hiZone2.ItemId, hiZone2.Index, sf.Samples[hiZone2.Index].Name);
					}
					else
					{
						streamWriter.WriteLine("   IZone itemid:{0} index:{1} *** index not in sample range ***", hiZone2.ItemId, hiZone2.Index);
					}
					if (hiZone2.gens == null)
					{
						continue;
					}
					if (hiZone2.gens != null)
					{
						HiGen[] gens = hiZone2.gens;
						foreach (HiGen hiGen2 in gens)
						{
							if (hiGen2.Amount != null)
							{
								streamWriter.WriteLine("      Gen Id:{0,-20} lo:{1:000} hi:{2:000} sword:{3}", hiGen2.type, hiGen2.Amount.Lo, hiGen2.Amount.Hi, hiGen2.Amount.Sword);
							}
							else
							{
								streamWriter.WriteLine("      Gen Id:{0,-20} amount is null", hiGen2.type);
							}
						}
					}
					if (hiZone2.mods != null)
					{
						HiMod[] mods = hiZone2.mods;
						foreach (HiMod hiMod2 in mods)
						{
							streamWriter.WriteLine("      Mod amount:{0} {1} {2} {3} {4} ", hiMod2.SfSrc, hiMod2.Dest, hiMod2.SfAmtSrc, hiMod2.SfTrans, hiMod2.Amount);
						}
					}
				}
			}
			streamWriter.WriteLine("------------- Sample -------------");
			HiSample[] samples = sf.Samples;
			foreach (HiSample hiSample in samples)
			{
				streamWriter.WriteLine("itemid:{0} '{1,-20}' start:{2} end:{3} loopstart:{4} loopend:{5} origpitch:{6} pitchadj:{7} samplerate:{8}", hiSample.ItemId, hiSample.Name, hiSample.Start, hiSample.End, hiSample.LoopStart, hiSample.LoopEnd, hiSample.OrigPitch, hiSample.PitchAdj, hiSample.SampleRate);
			}
		}

		public static void Sort(SFData sfdata)
		{
			Array.Sort(sfdata.preset, (HiPreset sp1, HiPreset sp2) => (sp1.Bank * 256 + sp1.Num).CompareTo(sp2.Bank * 256 + sp2.Num));
		}
	}
}
