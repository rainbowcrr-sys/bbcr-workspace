using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MPTKFootPrint : MonoBehaviour
	{
		public class FootPrint
		{
			public string Name;

			public ulong Ident;

			public List<MPTKEvent> Notes;

			public float ScoreTempo;

			public int NoteCount
			{
				get
				{
					if (Notes == null)
					{
						return 0;
					}
					return Notes.Count;
				}
			}

			public FootPrint()
			{
				Name = "";
				Ident = 0uL;
				Notes = new List<MPTKEvent>();
			}

			public override string ToString()
			{
				string text = ((Name == null) ? "" : ((Name.Length <= 15) ? Name : Name.Substring(0, 15)));
				string text2 = $"{text.PadRight(15, ' ')} FootPrint:{Ident:X16} Score:{ScoreTempo:F2}";
				foreach (MPTKEvent note in Notes)
				{
					text2 += $" {note.Value}/{note.Duration}";
				}
				return text2;
			}
		}

		public List<FootPrint> MPTK_MidiLib;

		public bool Verbose;

		private int firstNote;

		private int lastNote;

		private uint shiftLeft;

		private ulong masque;

		private int countNote;

		private uint maxNote;

		private MidiFileLoader midiFileLoader;

		public int SettingFirstNote
		{
			get
			{
				return firstNote;
			}
			set
			{
				firstNote = Mathf.Clamp(value, 0, 127);
				Configuration();
			}
		}

		public int SettingLastNote
		{
			get
			{
				return lastNote;
			}
			set
			{
				lastNote = Mathf.Clamp(value, 0, 127);
			}
		}

		public uint SettingShiftLeft
		{
			get
			{
				return shiftLeft;
			}
			set
			{
				shiftLeft = (uint)Mathf.Clamp(value, 1f, 8f);
				Configuration();
			}
		}

		public int SettingCountNote
		{
			get
			{
				return countNote;
			}
			set
			{
				countNote = value;
				Configuration();
			}
		}

		public void Configuration()
		{
			if (SettingShiftLeft != 0)
			{
				maxNote = 64 / SettingShiftLeft;
				masque = (ulong)Mathf.Pow(2f, SettingShiftLeft) - 1;
				if (Verbose)
				{
					Debug.Log($"Configuration {maxNote} {masque:X16}");
				}
				if (SettingCountNote > maxNote)
				{
					Debug.LogWarning($"MPTKFootPrint length [{SettingCountNote}] too high, possible overriding. Max note: {maxNote}");
				}
			}
		}

		private void Awake()
		{
			if (MidiPlayerGlobal.Instance == null)
			{
				base.gameObject.AddComponent<MidiPlayerGlobal>();
			}
			midiFileLoader = base.gameObject.AddComponent<MidiFileLoader>();
			MPTK_Clear();
			SettingFirstNote = 0;
			SettingLastNote = 127;
			SettingShiftLeft = 8u;
			SettingCountNote = 8;
			Verbose = false;
			Configuration();
		}

		public void MPTK_Clear()
		{
			MPTK_MidiLib = new List<FootPrint>();
		}

		public void MPTK_AddOne(string name)
		{
			midiFileLoader.MPTK_MidiName = name;
			if (midiFileLoader.MPTK_Load())
			{
				List<MPTKEvent> sequence = midiFileLoader.MPTK_ReadMidiEvents(0L);
				FootPrint footPrint = MPTK_Encode(sequence);
				footPrint.Name = name;
				MPTK_MidiLib.Add(footPrint);
				if (Verbose)
				{
					Debug.Log("Add MIDI " + footPrint.ToString());
				}
			}
			else
			{
				Debug.Log("MPTKFootPrint Add - Error when loading " + name);
			}
		}

		public void MPTK_AddMultiple(string filter = null)
		{
			if (MidiPlayerGlobal.CurrentMidiSet != null)
			{
				string value = filter.ToLower();
				foreach (string midiFile in MidiPlayerGlobal.CurrentMidiSet.MidiFiles)
				{
					if (filter == null || midiFile.ToLower().Contains(value))
					{
						MPTK_AddOne(midiFile);
					}
				}
			}
			MPTK_MidiLib = MPTK_MidiLib.OrderBy((FootPrint o) => o.Ident).ToList();
		}

		public List<FootPrint> MPTK_Search(List<MPTKEvent> sequence, int countnote = -1, float tempoScore = -1f)
		{
			FootPrint footPrint = MPTK_Encode(sequence);
			ulong num = ulong.MaxValue;
			if (countnote == -1)
			{
				uint num2 = (uint)(SettingCountNote - sequence.Count);
				int num3 = (int)(SettingShiftLeft * num2);
				num = ~((ulong)Mathf.Pow(2f, num3) - 1);
			}
			List<FootPrint> list = new List<FootPrint>();
			foreach (FootPrint item in MPTK_MidiLib)
			{
				if ((item.Ident & num) != footPrint.Ident)
				{
					continue;
				}
				float num4 = 0f;
				for (int i = 0; i < footPrint.Notes.Count; i++)
				{
					float num5 = (float)footPrint.Notes[i].Duration / (float)item.Notes[i].Duration;
					if (num5 > 1f)
					{
						num5 = 1f / num5;
					}
					num4 += num5;
				}
				num4 = (item.ScoreTempo = num4 / (float)footPrint.Notes.Count);
				if (tempoScore <= 0f || tempoScore >= num4)
				{
					list.Add(item);
				}
			}
			return list;
		}

		private List<int> Decode(ulong footprint, int countNote)
		{
			List<int> list = new List<int>(countNote);
			for (int i = 0; i < countNote; i++)
			{
				int num = (int)(footprint & masque) + SettingFirstNote;
				Debug.Log($"Decode {i} {num} {footprint}");
				list.Add(num);
			}
			return list;
		}

		public FootPrint MPTK_Encode(List<MPTKEvent> sequence)
		{
			FootPrint footPrint = new FootPrint();
			if (sequence != null)
			{
				foreach (MPTKEvent item in sequence)
				{
					if (item.Command != MPTKCommand.NoteOn)
					{
						continue;
					}
					if (item.Value >= SettingFirstNote && item.Value <= SettingLastNote)
					{
						footPrint.Ident <<= (int)SettingShiftLeft;
						footPrint.Ident |= (ulong)((long)item.Value - (long)SettingFirstNote);
						footPrint.Notes.Add(item);
						if (footPrint.Notes.Count >= SettingCountNote)
						{
							if (Verbose)
							{
								Debug.Log($"FootPrint is calculated with a maximum of {SettingCountNote} notes");
							}
							break;
						}
					}
					else if (Verbose)
					{
						Debug.Log($"FootPrint note must be in the range [{SettingFirstNote} , {SettingLastNote}]");
					}
				}
				if (footPrint.Notes.Count < SettingCountNote)
				{
					footPrint.Ident <<= (int)SettingShiftLeft * (SettingCountNote - footPrint.Notes.Count);
				}
				if (Verbose)
				{
					Debug.Log(ToString());
				}
			}
			return footPrint;
		}
	}
}
