using System;
using System.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	public class DicAudioClip
	{
		private static Dictionary<string, AudioClip> dicSamples;

		public static void Init()
		{
			dicSamples = new Dictionary<string, AudioClip>();
		}

		public static void Add(string name, AudioClip clip)
		{
			try
			{
				if (!dicSamples.TryGetValue(name, out var _))
				{
					dicSamples.Add(name, clip);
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
				AudioClip value;
				return dicSamples.TryGetValue(name, out value);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return false;
		}

		public static AudioClip Get(string name)
		{
			try
			{
				dicSamples.TryGetValue(name, out var value);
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
