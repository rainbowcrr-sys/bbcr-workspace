using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MPTKRangeLib
	{
		public int Index;

		public string Name;

		public string Short;

		public string Flag;

		public bool Main;

		public int Count;

		private int[] octave;

		private string[] position;

		private static List<MPTKRangeLib> scales;

		public int this[int index]
		{
			get
			{
				if (Count == 0)
				{
					return 0;
				}
				if (octave == null)
				{
					BuildOctave();
				}
				int result = 0;
				try
				{
					result = octave[index % Count] + index / Count * 12;
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
				return result;
			}
		}

		public static int RangeCount
		{
			get
			{
				if (scales == null)
				{
					Init();
				}
				return scales.Count;
			}
		}

		public static MPTKRangeLib Range(int index, bool log = false)
		{
			if (scales == null)
			{
				Init(log);
			}
			if (index < 0 && index >= scales.Count)
			{
				return null;
			}
			scales[index].BuildOctave(log);
			return scales[index];
		}

		public static MPTKRangeLib Range(MPTKRangeName index, bool log = false)
		{
			if (scales == null)
			{
				Init(log);
			}
			scales[(int)index].BuildOctave(log);
			return scales[(int)index];
		}

		private static void Init(bool log = false)
		{
			if (scales != null)
			{
				return;
			}
			scales = new List<MPTKRangeLib>();
			TextAsset textAsset = Resources.Load<TextAsset>("GeneratorTemplate/GammeDefinition");
			string[] array = Encoding.UTF8.GetString(textAsset.bytes).Split('\r');
			if (array.Length >= 1)
			{
				for (int i = 1; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(';');
					if (array2.Length < 15)
					{
						continue;
					}
					MPTKRangeLib mPTKRangeLib = new MPTKRangeLib();
					try
					{
						mPTKRangeLib.Index = scales.Count;
						mPTKRangeLib.Name = array2[0];
						if (mPTKRangeLib.Name[0] == '\n')
						{
							mPTKRangeLib.Name = mPTKRangeLib.Name.Remove(0, 1);
						}
						mPTKRangeLib.Short = array2[1];
						mPTKRangeLib.Flag = array2[2];
						mPTKRangeLib.Main = array2[3].ToUpper() == "X";
						mPTKRangeLib.Count = Convert.ToInt32(array2[4]);
						mPTKRangeLib.position = new string[12];
						for (int j = 5; j <= 16; j++)
						{
							mPTKRangeLib.position[j - 5] = array2[j];
						}
					}
					catch (Exception ex)
					{
						MidiPlayerGlobal.ErrorDetail(ex);
					}
					scales.Add(mPTKRangeLib);
				}
			}
			if (log)
			{
				Debug.Log("Ranges loaded: " + scales.Count);
			}
		}

		private void BuildOctave(bool log = false)
		{
			if (octave != null)
			{
				return;
			}
			try
			{
				octave = new int[Count];
				int num = 0;
				int num2 = 1;
				octave[0] = 0;
				num++;
				for (int i = 1; i < position.Length; i++)
				{
					if (position[i].Trim().Length == 0)
					{
						num2++;
						continue;
					}
					octave[num] = num2;
					num++;
					num2++;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			if (log)
			{
				string text = $"Range:{Flag} '{Name}'";
				int[] array = octave;
				foreach (int num3 in array)
				{
					text += $" [{num3} {HelperNoteLabel.LabelFromMidi(48 + num3)}]";
				}
				Debug.Log(text);
			}
		}
	}
}
