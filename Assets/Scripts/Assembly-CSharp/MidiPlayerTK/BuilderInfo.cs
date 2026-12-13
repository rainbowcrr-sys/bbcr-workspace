using System;
using System.Collections.Generic;
using System.Linq;

namespace MidiPlayerTK
{
	public class BuilderInfo
	{
		private List<string> info1;

		private List<string> info2;

		private List<string> info3;

		public IEnumerable<string> Infos
		{
			get
			{
				try
				{
					return info1.Concat(info2).Concat(info3);
				}
				catch (Exception ex)
				{
					MidiPlayerGlobal.ErrorDetail(ex);
				}
				return new List<string>();
			}
		}

		public int Count
		{
			get
			{
				if (Infos != null)
				{
					return info1.Count + info2.Count + info3.Count;
				}
				return 0;
			}
		}

		public BuilderInfo()
		{
			Reset();
		}

		public void Reset()
		{
			info1 = new List<string>();
			info2 = new List<string>();
			info3 = new List<string>();
		}

		public string GetString()
		{
			string text = "";
			try
			{
				if (string.IsNullOrEmpty(text))
				{
					text = "";
					foreach (string info in Infos)
					{
						text = text + info + "\n";
					}
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return text;
		}

		public void Add(string line, int mode = 0)
		{
			try
			{
				switch (mode)
				{
				case 0:
					info1.Add(line);
					break;
				case 1:
					info2.Add(line);
					break;
				case 2:
					info3.Add(line);
					break;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}
	}
}
