using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MidiSet
	{
		public List<SoundFontInfo> SoundFonts;

		public int IndexSelectedSF;

		public List<string> MidiFiles;

		public SoundFontInfo ActiveSounFontInfo
		{
			get
			{
				if (IndexSelectedSF >= 0 && IndexSelectedSF < SoundFonts.Count)
				{
					return SoundFonts[IndexSelectedSF];
				}
				return null;
			}
		}

		public MidiSet()
		{
			SoundFonts = new List<SoundFontInfo>();
		}

		public void AddSoundFont(ImSoundFont imsf)
		{
			SoundFontInfo soundFontInfo = new SoundFontInfo();
			soundFontInfo.Name = imsf.SoundFontName;
			SoundFonts.Add(soundFontInfo);
		}

		public int LastIndexSoundFont()
		{
			return SoundFonts.Count - 1;
		}

		public void SetActiveSoundFont(int index)
		{
			try
			{
				if (index > -1 && index < SoundFonts.Count)
				{
					IndexSelectedSF = index;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void Save()
		{
			try
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(MidiSet));
				using FileStream stream = new FileStream(Application.dataPath + "/" + MidiPlayerGlobal.PathToMidiSet, FileMode.Create);
				xmlSerializer.Serialize(stream, this);
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public static MidiSet Load(string path)
		{
			MidiSet result = null;
			try
			{
				if (File.Exists(path))
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(MidiSet));
					using FileStream stream = new FileStream(path, FileMode.Open);
					result = xmlSerializer.Deserialize(stream) as MidiSet;
				}
				else
				{
					result = new MidiSet();
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return result;
		}

		public static MidiSet LoadRsc(string data)
		{
			MidiSet result = null;
			try
			{
				if (!string.IsNullOrEmpty(data))
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(MidiSet));
					using TextReader textReader = new StringReader(data);
					result = xmlSerializer.Deserialize(textReader) as MidiSet;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
			return result;
		}
	}
}
