using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MPTKChordLib
	{
		public int Index;

		public string Name;

		public string Modifier3;

		public string Modifier7;

		public int Count;

		private int[] chord;

		private char[] position;

		private static List<MPTKChordLib> chords;

		public int this[int index]
		{
			get
			{
				try
				{
					if (chords == null)
					{
						Init();
					}
					if (chord == null)
					{
						chord = new int[Count];
						int num = 0;
						for (int i = 0; i < position.Length; i++)
						{
							if (position[i] == '1')
							{
								chord[num++] = i;
							}
						}
					}
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
				return chord[index];
			}
		}

		public static List<MPTKChordLib> Chords
		{
			get
			{
				if (chords == null)
				{
					Init();
				}
				return chords;
			}
		}

		public static int ChordCount
		{
			get
			{
				if (chords == null)
				{
					Init();
				}
				return chords.Count;
			}
		}

		private static void Init(bool log = false)
		{
			if (chords != null)
			{
				return;
			}
			chords = new List<MPTKChordLib>();
			TextAsset textAsset = Resources.Load<TextAsset>("GeneratorTemplate/ChordLib");
			string[] array = Encoding.UTF8.GetString(textAsset.bytes).Split('\r');
			if (array.Length >= 1)
			{
				for (int i = 1; i < array.Length; i++)
				{
					string[] array2 = array[i].Trim('\n').Split(';');
					if (array2.Length != 16)
					{
						continue;
					}
					MPTKChordLib mPTKChordLib = new MPTKChordLib();
					try
					{
						mPTKChordLib.Index = chords.Count;
						mPTKChordLib.Name = array2[0];
						mPTKChordLib.Modifier3 = array2[1];
						mPTKChordLib.Modifier7 = array2[2];
						mPTKChordLib.Count = Convert.ToInt32(array2[3]);
						mPTKChordLib.position = new char[12];
						for (int j = 0; j < 12; j++)
						{
							mPTKChordLib.position[j] = array2[j + 4][0];
						}
					}
					catch (Exception ex)
					{
						MidiPlayerGlobal.ErrorDetail(ex);
					}
					chords.Add(mPTKChordLib);
				}
			}
			if (log)
			{
				Debug.Log("Ranges loaded: " + chords.Count);
			}
		}
	}
}
