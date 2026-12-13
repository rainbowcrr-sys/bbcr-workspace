using System;
using System.Collections.Generic;

namespace MidiPlayerTK
{
	public class DicAudioWave
	{
		private static Dictionary<string, HiSample> dicWave;

		public static void Init()
		{
			dicWave = new Dictionary<string, HiSample>();
		}

		public static void Add(HiSample smpl)
		{
			try
			{
				if (!dicWave.TryGetValue(smpl.Name, out var _))
				{
					dicWave.Add(smpl.Name, smpl);
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public static bool Exist(string name)
		{
			try
			{
				HiSample value;
				return dicWave.TryGetValue(name, out value);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return false;
		}

		public static HiSample Get(string name)
		{
			try
			{
				dicWave.TryGetValue(name, out var value);
				return value;
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return null;
		}

		public static HiSample GetWave(string name)
		{
			try
			{
				dicWave.TryGetValue(name, out var value);
				return value;
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return null;
		}
	}
}
