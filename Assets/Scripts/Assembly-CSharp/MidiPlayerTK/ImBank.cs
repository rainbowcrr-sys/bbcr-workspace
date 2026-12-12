using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace MidiPlayerTK
{
	public class ImBank
	{
		public int BankNumber;

		public HiPreset[] defpresets;

		[XmlIgnore]
		public string Description = "DEPRECATED";

		[XmlIgnore]
		public int PatchCount;

		public List<string> GetDescription()
		{
			List<string> list = new List<string>();
			try
			{
				if (defpresets != null)
				{
					HiPreset[] array = defpresets;
					foreach (HiPreset hiPreset in array)
					{
						if (hiPreset != null)
						{
							list.Add($"[{hiPreset.Num:000}] {hiPreset.Name}");
						}
					}
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return list;
		}
	}
}
