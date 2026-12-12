using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace MidiPlayerTK
{
	public class SFLoad
	{
		public SFData SfData;

		private BinaryReader fd;

		public SFLoad(string filename, SFFile.SfSource psource)
		{
			long length = new FileInfo(filename).Length;
			using Stream input = new FileStream(filename, FileMode.Open, FileAccess.Read);
			SfData = new SFData();
			SfData.Source = psource;
			using (fd = new BinaryReader(input))
			{
				LoadBody(length);
			}
		}

		public SFLoad(byte[] bytes, SFFile.SfSource psource)
		{
			using MemoryStream input = new MemoryStream(bytes);
			SfData = new SFData();
			SfData.Source = psource;
			using (fd = new BinaryReader(input))
			{
				LoadBody(bytes.Length);
			}
		}

		private SFChunk ReadChunk()
		{
			byte[] array = fd.ReadBytes(4);
			if (array.Length != 4)
			{
				throw new Exception("Couldn't read Chunk ID");
			}
			return new SFChunk
			{
				id = ByteEncoding.Instance.GetString(array, 0, array.Length),
				size = (int)fd.ReadUInt32()
			};
		}

		private string ReadId()
		{
			byte[] array = fd.ReadBytes(4);
			if (array.Length != 4)
			{
				throw new Exception("Couldn't read Chunk ID");
			}
			return ByteEncoding.Instance.GetString(array, 0, array.Length);
		}

		private string ReadStr()
		{
			byte[] array = fd.ReadBytes(20);
			if (array.Length != 20)
			{
				throw new Exception("Couldn't read 20 string");
			}
			return ByteEncoding.Instance.GetString(array, 0, array.Length);
		}

		private File_Chunk_ID ChunkId(string id)
		{
			for (int i = 0; i < SFFile.idlist.Length; i++)
			{
				if (SFFile.idlist[i] == id)
				{
					return (File_Chunk_ID)i;
				}
			}
			return File_Chunk_ID.UNKN_ID;
		}

		private SFData LoadBody(long size)
		{
			SFChunk sFChunk = ReadChunk();
			if (ChunkId(sFChunk.id) != File_Chunk_ID.RIFF_ID)
			{
				throw new Exception("Not a RIFF file");
			}
			string id = ReadId();
			if (ChunkId(id) != File_Chunk_ID.SFBK_ID)
			{
				throw new Exception("Not a sound font file");
			}
			if (sFChunk.size != size - 8)
			{
				throw new Exception("Sound font file size mismatch");
			}
			sFChunk = ReadListchunk();
			if (ChunkId(sFChunk.id) != File_Chunk_ID.INFO_ID)
			{
				throw new Exception("Invalid ID found when expecting INFO chunk");
			}
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "Load Info. Chunk Size:{0}", sFChunk.size);
			}
			ProcessInfo(sFChunk.size);
			sFChunk = ReadListchunk();
			if (ChunkId(sFChunk.id) != File_Chunk_ID.SDTA_ID)
			{
				throw new Exception("Invalid ID found when expecting SAMPLE chunk");
			}
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "Load sdta. Chunk Size:{0}", sFChunk.size);
			}
			ProcessSDta(sFChunk.size);
			sFChunk = ReadListchunk();
			if (ChunkId(sFChunk.id) != File_Chunk_ID.PDTA_ID)
			{
				throw new Exception("Invalid ID found when expecting HYDRA chunk");
			}
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "Load pdta. Chunk Size:{0}", sFChunk.size);
			}
			ProcessPDta(sFChunk.size);
			FixupPreset(SfData);
			FixupInstrument(SfData);
			FixupSample(SfData);
			return SfData;
		}

		private SFChunk ReadListchunk()
		{
			SFChunk sFChunk = ReadChunk();
			if (ChunkId(sFChunk.id) != File_Chunk_ID.LIST_ID)
			{
				throw new Exception("Invalid chunk id in level 0 parse");
			}
			sFChunk.id = ReadId();
			sFChunk.size -= 4;
			return sFChunk;
		}

		private void ProcessInfo(int size)
		{
			while (size > 0)
			{
				SFChunk sFChunk = ReadChunk();
				size -= 8;
				File_Chunk_ID file_Chunk_ID = ChunkId(sFChunk.id);
				if (file_Chunk_ID == File_Chunk_ID.IFIL_ID)
				{
					if (sFChunk.size != 4)
					{
						throw new Exception("Sound font version info chunk has invalid size");
					}
					SfData.version = new SFVersion();
					SfData.version.major = fd.ReadUInt16();
					SfData.version.minor = fd.ReadUInt16();
					if (SfData.version.major < 2)
					{
						throw new Exception($"Sound font version is {SfData.version.major}.{SfData.version.minor} which is not supported, convert to version 2.0x");
					}
					if (SfData.version.major > 2)
					{
						SFFile.Log(SFFile.LogLevel.Error, "Sound font version is {0}.{1} which is newer than what this version of Smurf was designed for (v2.0x)", SfData.version.major, SfData.version.minor);
					}
				}
				else if (file_Chunk_ID == File_Chunk_ID.IVER_ID)
				{
					if (sFChunk.size != 4)
					{
						throw new Exception("ROM version info chunk has invalid size");
					}
					SfData.romver = new SFVersion();
					SfData.romver.major = fd.ReadUInt16();
					SfData.romver.minor = fd.ReadUInt16();
				}
				else
				{
					if (file_Chunk_ID == File_Chunk_ID.UNKN_ID)
					{
						throw new Exception("Invalid chunk id in INFO chunk");
					}
					if ((file_Chunk_ID != File_Chunk_ID.ICMT_ID && sFChunk.size > 256) || sFChunk.size > 65536 || sFChunk.size % 2 != 0)
					{
						throw new Exception($"INFO sub chunk {sFChunk.id} has invalid chunk size of {sFChunk.size} bytes");
					}
					byte[] array = fd.ReadBytes(sFChunk.size);
					if (array.Length != sFChunk.size)
					{
						throw new Exception($"INFO Couldn't read Chunk ID {file_Chunk_ID} ");
					}
					if (SfData.info == null)
					{
						SfData.info = new List<SFInfo>();
					}
					SFInfo sFInfo = new SFInfo();
					sFInfo.id = file_Chunk_ID;
					sFInfo.Text = ByteEncoding.Instance.GetString(array, 0, array.Length);
					SfData.info.Add(sFInfo);
					if (SFFile.Verbose)
					{
						SFFile.Log(SFFile.LogLevel.Info, "   INFO {0} '{1}' Conv. bytes to string: {2} --> {3}", sFInfo.id, sFInfo.Text, array.Length, sFInfo.Text.Length);
					}
				}
				size -= sFChunk.size;
			}
			if (size < 0)
			{
				throw new Exception("INFO chunk size mismatch");
			}
		}

		private void ProcessSDta(int size)
		{
			if (size == 0)
			{
				return;
			}
			SFChunk sFChunk = ReadChunk();
			size -= 8;
			if (ChunkId(sFChunk.id) != File_Chunk_ID.SMPL_ID)
			{
				throw new Exception("Expected SMPL chunk found invalid id instead");
			}
			if (size - sFChunk.size < 0)
			{
				throw new Exception("SDTA chunk size mismatch");
			}
			SfData.samplepos = (uint)fd.BaseStream.Position;
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "Samplepos:{0} size:{1}", SfData.samplepos, sFChunk.size);
			}
			SfData.SampleData = fd.ReadBytes(sFChunk.size);
			if (size - sFChunk.size > 0)
			{
				size -= sFChunk.size;
				sFChunk = ReadChunk();
				size -= 8;
				if (ChunkId(sFChunk.id) != File_Chunk_ID.SM24_ID)
				{
					throw new Exception("Expected SM24 chunk found invalid id instead");
				}
				if (size - sFChunk.size != 0)
				{
					throw new Exception("SDTA chunk size mismatch");
				}
				fd.BaseStream.Seek(sFChunk.size, SeekOrigin.Current);
			}
		}

		private int HelperPDta(File_Chunk_ID expid, uint reclen, out SFChunk chunk, int size)
		{
			string arg = SFFile.idlist[(int)expid];
			chunk = ReadChunk();
			int num = size - 8;
			if (ChunkId(chunk.id) != expid)
			{
				throw new Exception($"Expected PDTA sub-chunk {arg} found invalid id instead");
			}
			if (chunk.size % reclen != 0L)
			{
				throw new Exception($"{arg} chunk size is not a multiple of {reclen} bytes");
			}
			int num2 = num - chunk.size;
			if (num2 < 0)
			{
				throw new Exception($"{arg} chunk size exceeds remaining PDTA chunk size");
			}
			return num2;
		}

		private void ProcessPDta(int size)
		{
			size = HelperPDta(File_Chunk_ID.PHDR_ID, 38u, out var chunk, size);
			LoadPHdr(chunk.size);
			size = HelperPDta(File_Chunk_ID.PBAG_ID, 4u, out chunk, size);
			LoadPBag(chunk.size);
			size = HelperPDta(File_Chunk_ID.PMOD_ID, 10u, out chunk, size);
			LoadPMod(chunk.size);
			size = HelperPDta(File_Chunk_ID.PGEN_ID, 4u, out chunk, size);
			LoadPGen(chunk.size);
			size = HelperPDta(File_Chunk_ID.IHDR_ID, 22u, out chunk, size);
			LoadIHdr(chunk.size);
			size = HelperPDta(File_Chunk_ID.IBAG_ID, 4u, out chunk, size);
			LoadIBag(chunk.size);
			size = HelperPDta(File_Chunk_ID.IMOD_ID, 10u, out chunk, size);
			LoadIMod(chunk.size);
			size = HelperPDta(File_Chunk_ID.IGEN_ID, 4u, out chunk, size);
			LoadIGen(chunk.size);
			size = HelperPDta(File_Chunk_ID.SHDR_ID, 46u, out chunk, size);
			LoadSHdr(chunk.size);
		}

		private void LoadPHdr(int size)
		{
			HiPreset hiPreset = null;
			ushort num = 0;
			if (size % 38 != 0 || size == 0)
			{
				throw new Exception("Preset header chunk size is invalid");
			}
			int num2 = size / 38 - 1;
			if (num2 == 0)
			{
				SFFile.Log(SFFile.LogLevel.Info, "File contains no presets");
				fd.BaseStream.Seek(38L, SeekOrigin.Current);
				return;
			}
			SfData.preset = new HiPreset[num2];
			ushort num3;
			int num4;
			for (int i = 0; i < num2; i++)
			{
				HiPreset hiPreset2 = new HiPreset();
				SfData.preset[i] = hiPreset2;
				hiPreset2.Name = ReadStr();
				hiPreset2.ItemId = i;
				hiPreset2.Num = fd.ReadUInt16();
				hiPreset2.Bank = fd.ReadUInt16();
				num3 = fd.ReadUInt16();
				hiPreset2.Libr = fd.ReadUInt32();
				hiPreset2.Genre = fd.ReadUInt32();
				hiPreset2.Morph = fd.ReadUInt32();
				if (hiPreset != null)
				{
					if (num3 < num)
					{
						throw new Exception("Preset header indices not monotonic");
					}
					num4 = num3 - num;
					if (num4 > 0)
					{
						hiPreset.Zone = new HiZone[num4];
					}
				}
				else if (num3 > 0)
				{
					SFFile.Log(SFFile.LogLevel.Warn, "{0} preset zones not referenced, discarding", num3);
				}
				hiPreset = hiPreset2;
				num = num3;
			}
			fd.BaseStream.Seek(24L, SeekOrigin.Current);
			num3 = fd.ReadUInt16();
			fd.BaseStream.Seek(12L, SeekOrigin.Current);
			if (num3 < num)
			{
				throw new Exception("Preset header indices not monotonic");
			}
			num4 = num3 - num;
			if (num4 > 0)
			{
				hiPreset.Zone = new HiZone[num4];
			}
		}

		private void LoadPBag(int size)
		{
			HiZone hiZone = null;
			ushort num = 0;
			ushort num2 = 0;
			if (size % 4 != 0 || size == 0)
			{
				throw new Exception("Preset bag chunk size is invalid");
			}
			HiPreset[] preset = SfData.preset;
			ushort num3;
			ushort num4;
			int num5;
			foreach (HiPreset hiPreset in preset)
			{
				for (int j = 0; j < hiPreset.Zone.Length; j++)
				{
					if ((size -= 4) < 0)
					{
						throw new Exception("Preset bag chunk size mismatch");
					}
					hiPreset.Zone[j] = new HiZone();
					hiPreset.Zone[j].ItemId = j;
					hiPreset.Zone[j].gens = null;
					hiPreset.Zone[j].mods = null;
					num3 = fd.ReadUInt16();
					num4 = fd.ReadUInt16();
					hiPreset.Zone[j].Index = -1;
					if (hiZone != null)
					{
						if (num3 < num)
						{
							throw new Exception("Preset bag generator indices not monotonic");
						}
						if (num4 < num2)
						{
							throw new Exception("Preset bag modulator indices not monotonic");
						}
						num5 = num3 - num;
						if (num5 > 0)
						{
							hiZone.gens = new HiGen[num5];
						}
						num5 = num4 - num2;
						if (num5 > 0)
						{
							hiZone.mods = new HiMod[num5];
						}
					}
					hiZone = hiPreset.Zone[j];
					num = num3;
					num2 = num4;
				}
			}
			size -= 4;
			if (size != 0)
			{
				throw new Exception("Preset bag chunk size mismatch");
			}
			num3 = fd.ReadUInt16();
			num4 = fd.ReadUInt16();
			if (hiZone == null)
			{
				if (num3 > 0)
				{
					throw new Exception("No preset generators and terminal index not 0");
				}
				if (num4 > 0)
				{
					throw new Exception("No preset modulators and terminal index not 0");
				}
				return;
			}
			if (num3 < num)
			{
				throw new Exception("Preset bag generator indices not monotonic");
			}
			if (num4 < num2)
			{
				throw new Exception("Preset bag modulator indices not monotonic");
			}
			num5 = num3 - num;
			if (num5 > 0)
			{
				hiZone.gens = new HiGen[num5];
			}
			num5 = num4 - num2;
			if (num5 > 0)
			{
				hiZone.mods = new HiMod[num5];
			}
		}

		private void LoadPMod(int size)
		{
			HiPreset[] preset = SfData.preset;
			foreach (HiPreset hiPreset in preset)
			{
				for (int j = 0; j < hiPreset.Zone.Length; j++)
				{
					if (hiPreset.Zone[j].mods == null)
					{
						continue;
					}
					for (int k = 0; k < hiPreset.Zone[j].mods.Length; k++)
					{
						if ((size -= 10) < 0)
						{
							throw new Exception("Preset modulator chunk size mismatch");
						}
						HiMod hiMod = new HiMod();
						hiPreset.Zone[j].mods[k] = hiMod;
						hiMod.SfSrc = fd.ReadUInt16();
						hiMod.Dest = (byte)fd.ReadUInt16();
						hiMod.Amount = fd.ReadInt16();
						hiMod.SfAmtSrc = fd.ReadUInt16();
						hiMod.SfTrans = fd.ReadUInt16();
						ProcessModulator(hiMod);
					}
				}
			}
			if (size != 0)
			{
				size -= 10;
				if (size != 0)
				{
					throw new Exception("Preset modulator chunk size mismatch");
				}
				fd.BaseStream.Seek(10L, SeekOrigin.Current);
			}
		}

		private void ProcessModulator(HiMod m)
		{
			m.Src1 = (byte)(m.SfSrc & 0x7F);
			m.Flags1 = 0;
			if ((m.SfSrc & 0x80) != 0)
			{
				m.Flags1 |= 16;
			}
			else
			{
				m.Flags1 |= 0;
			}
			if ((m.SfSrc & 0x100) != 0)
			{
				m.Flags1 |= 1;
			}
			else
			{
				m.Flags1 |= 0;
			}
			if ((m.SfSrc & 0x200) != 0)
			{
				m.Flags1 |= 2;
			}
			else
			{
				m.Flags1 |= 0;
			}
			int num = m.SfSrc >> 10;
			switch (num & 0x3F)
			{
			case 0:
				m.Flags1 |= 0;
				break;
			case 1:
				m.Flags1 |= 4;
				break;
			case 2:
				m.Flags1 |= 8;
				break;
			case 3:
				m.Flags1 |= 12;
				break;
			default:
				m.Amount = 0f;
				break;
			}
			m.Src2 = (byte)(m.SfAmtSrc & 0x7F);
			m.Flags2 = 0;
			if ((m.SfAmtSrc & 0x80) != 0)
			{
				m.Flags2 |= 16;
			}
			else
			{
				m.Flags2 |= 0;
			}
			if ((m.SfAmtSrc & 0x100) != 0)
			{
				m.Flags2 |= 1;
			}
			else
			{
				m.Flags2 |= 0;
			}
			if ((m.SfAmtSrc & 0x200) != 0)
			{
				m.Flags2 |= 2;
			}
			else
			{
				m.Flags2 |= 0;
			}
			num = m.SfAmtSrc >> 10;
			switch (num & 0x3F)
			{
			case 0:
				m.Flags2 |= 0;
				break;
			case 1:
				m.Flags2 |= 4;
				break;
			case 2:
				m.Flags2 |= 8;
				break;
			case 3:
				m.Flags2 |= 12;
				break;
			default:
				m.Amount = 0f;
				break;
			}
			if (m.SfTrans != 0)
			{
				m.Amount = 0f;
			}
			if ((m.Flags1 & 0x10) == 0 && m.Src1 != 0 && m.Src1 != 2 && m.Src1 != 3 && m.Src1 != 10 && m.Src1 != 13 && m.Src1 != 14 && m.Src1 != 16 && SFFile.Verbose)
			{
				Debug.LogFormat("Ignoring invalid controller, using non-CC source {0}.", m.Src1);
			}
		}

		private void LoadPGen(int size)
		{
			HiPreset[] preset = SfData.preset;
			foreach (HiPreset hiPreset in preset)
			{
				for (int j = 0; j < hiPreset.Zone.Length; j++)
				{
					if (hiPreset.Zone[j].gens == null)
					{
						continue;
					}
					for (int k = 0; k < hiPreset.Zone[j].gens.Length; k++)
					{
						if ((size -= 4) < 0)
						{
							throw new Exception("Preset generator chunk size mismatch");
						}
						HiGen hiGen = new HiGen();
						hiPreset.Zone[j].gens[k] = hiGen;
						fluid_gen_type type = (fluid_gen_type)fd.ReadUInt16();
						hiGen.type = type;
						hiGen.Amount = new HiGenAmount();
						hiGen.Amount.Sword = fd.ReadInt16();
					}
				}
			}
			if (size != 0)
			{
				size -= 4;
				if (size != 0)
				{
					throw new Exception("Preset generator chunk size mismatch");
				}
				fd.BaseStream.Seek(4L, SeekOrigin.Current);
			}
		}

		private void LoadIHdr(int size)
		{
			HiInstrument hiInstrument = null;
			HiInstrument hiInstrument2 = null;
			ushort num = 0;
			if (size % 22 != 0 || size == 0)
			{
				throw new Exception("Instrument header has invalid size");
			}
			size = size / 22 - 1;
			if (size == 0)
			{
				SFFile.Log(SFFile.LogLevel.Warn, "File contains no instruments");
				fd.BaseStream.Seek(22L, SeekOrigin.Current);
				return;
			}
			SfData.inst = new HiInstrument[size];
			ushort num2;
			int num3;
			for (int i = 0; i < size; i++)
			{
				hiInstrument = new HiInstrument();
				SfData.inst[i] = hiInstrument;
				hiInstrument.Name = ReadStr();
				hiInstrument.ItemId = i;
				num2 = fd.ReadUInt16();
				if (hiInstrument2 != null)
				{
					if (num2 < num)
					{
						throw new Exception("Instrument header indices not monotonic");
					}
					num3 = num2 - num;
					if (num3 > 0)
					{
						hiInstrument2.Zone = new HiZone[num3];
					}
				}
				else if (num2 > 0)
				{
					SFFile.Log(SFFile.LogLevel.Error, "{0} instrument zones not referenced, discarding", num2);
				}
				num = num2;
				hiInstrument2 = hiInstrument;
			}
			fd.BaseStream.Seek(20L, SeekOrigin.Current);
			num2 = fd.ReadUInt16();
			if (num2 < num)
			{
				throw new Exception("Instrument header indices not monotonic");
			}
			num3 = num2 - num;
			if (num3 > 0)
			{
				hiInstrument2.Zone = new HiZone[num3];
			}
		}

		private void LoadIBag(int size)
		{
			HiZone hiZone = null;
			ushort num = 0;
			ushort num2 = 0;
			if (size % 4 != 0 || size == 0)
			{
				throw new Exception("Instrument bag chunk size is invalid");
			}
			ushort num3;
			ushort num4;
			int num5;
			for (int i = 0; i < SfData.inst.Length; i++)
			{
				for (int j = 0; j < SfData.inst[i].Zone.Length; j++)
				{
					if ((size -= 4) < 0)
					{
						throw new Exception("Instrument bag chunk size mismatch");
					}
					HiZone hiZone2 = new HiZone();
					SfData.inst[i].Zone[j] = hiZone2;
					hiZone2.ItemId = j;
					hiZone2.gens = null;
					hiZone2.mods = null;
					num3 = fd.ReadUInt16();
					num4 = fd.ReadUInt16();
					hiZone2.Index = -1;
					if (hiZone != null)
					{
						if (num3 < num)
						{
							throw new Exception("Instrument generator indices not monotonic");
						}
						if (num4 < num2)
						{
							throw new Exception("Instrument modulator indices not monotonic");
						}
						num5 = num3 - num;
						if (num5 > 0)
						{
							hiZone.gens = new HiGen[num5];
						}
						num5 = num4 - num2;
						if (num5 > 0)
						{
							hiZone.mods = new HiMod[num5];
						}
					}
					hiZone = hiZone2;
					num = num3;
					num2 = num4;
				}
			}
			size -= 4;
			if (size != 0)
			{
				throw new Exception("Instrument chunk size mismatch");
			}
			num3 = fd.ReadUInt16();
			num4 = fd.ReadUInt16();
			if (hiZone == null)
			{
				if (num3 > 0)
				{
					throw new Exception("No instrument generators and terminal index not 0");
				}
				if (num4 > 0)
				{
					throw new Exception("No instrument modulators and terminal index not 0");
				}
				return;
			}
			if (num3 < num)
			{
				throw new Exception("Instrument generator indices not monotonic");
			}
			if (num4 < num2)
			{
				throw new Exception("Instrument modulator indices not monotonic");
			}
			num5 = num3 - num;
			if (num5 > 0)
			{
				hiZone.gens = new HiGen[num5];
			}
			num5 = num4 - num2;
			if (num5 > 0)
			{
				hiZone.mods = new HiMod[num5];
			}
		}

		private void LoadIMod(int size)
		{
			for (int i = 0; i < SfData.inst.Length; i++)
			{
				HiInstrument hiInstrument = SfData.inst[i];
				for (int j = 0; j < hiInstrument.Zone.Length; j++)
				{
					HiZone hiZone = hiInstrument.Zone[j];
					if (hiZone == null || hiZone.mods == null)
					{
						continue;
					}
					for (int k = 0; k < hiZone.mods.Length; k++)
					{
						if ((size -= 10) < 0)
						{
							throw new Exception("Instrument modulator chunk size mismatch");
						}
						HiMod hiMod = new HiMod();
						hiZone.mods[k] = hiMod;
						hiMod.SfSrc = fd.ReadUInt16();
						hiMod.Dest = (byte)fd.ReadUInt16();
						hiMod.Amount = fd.ReadInt16();
						hiMod.SfAmtSrc = fd.ReadUInt16();
						hiMod.SfTrans = fd.ReadUInt16();
					}
				}
			}
			if (size != 0)
			{
				size -= 10;
				if (size != 0)
				{
					throw new Exception("Instrument modulator chunk size mismatch");
				}
				fd.BaseStream.Seek(10L, SeekOrigin.Current);
			}
		}

		private void LoadIGen(int size)
		{
			for (int i = 0; i < SfData.inst.Length; i++)
			{
				HiInstrument hiInstrument = SfData.inst[i];
				for (int j = 0; j < hiInstrument.Zone.Length; j++)
				{
					HiZone hiZone = hiInstrument.Zone[j];
					if (hiZone == null || hiZone.gens == null)
					{
						continue;
					}
					for (int k = 0; k < hiZone.gens.Length; k++)
					{
						if ((size -= 4) < 0)
						{
							throw new Exception("IGEN chunk size mismatch");
						}
						HiGen hiGen = new HiGen();
						hiZone.gens[k] = hiGen;
						hiGen.type = (fluid_gen_type)fd.ReadUInt16();
						hiGen.Amount = new HiGenAmount();
						hiGen.Amount.Uword = fd.ReadUInt16();
						if (hiGen.type == fluid_gen_type.GEN_SAMPLEID)
						{
							hiZone.Index = (short)hiGen.Amount.Uword;
						}
					}
				}
			}
			if (size != 0)
			{
				size -= 4;
				if (size != 0)
				{
					throw new Exception("IGEN chunk size mismatch");
				}
				fd.BaseStream.Seek(4L, SeekOrigin.Current);
			}
		}

		private void LoadSHdr(int size)
		{
			if (size % 46 != 0 || size == 0)
			{
				throw new Exception("Sample header has invalid size");
			}
			size = size / 46 - 1;
			if (size == 0)
			{
				SFFile.Log(SFFile.LogLevel.Error, "File contains no samples");
				fd.BaseStream.Seek(46L, SeekOrigin.Current);
				return;
			}
			SfData.Samples = new HiSample[size];
			for (int i = 0; i < size; i++)
			{
				HiSample hiSample = new HiSample();
				SfData.Samples[i] = hiSample;
				if (SfData.Source == SFFile.SfSource.MPTK)
				{
					hiSample.Name = SFFile.EscapeConvert(ReadStr());
				}
				else
				{
					hiSample.Name = ReadStr();
				}
				hiSample.ItemId = i;
				hiSample.Start = fd.ReadUInt32();
				hiSample.End = fd.ReadUInt32();
				hiSample.LoopStart = fd.ReadUInt32();
				hiSample.LoopEnd = fd.ReadUInt32();
				hiSample.SampleRate = fd.ReadUInt32();
				hiSample.OrigPitch = fd.ReadByte();
				hiSample.PitchAdj = fd.ReadSByte();
				fd.BaseStream.Seek(2L, SeekOrigin.Current);
				hiSample.SampleType = fd.ReadUInt16();
			}
			fd.BaseStream.Seek(46L, SeekOrigin.Current);
		}

		private void FixupPreset(SFData sf)
		{
			HiPreset[] preset = sf.preset;
			foreach (HiPreset hiPreset in preset)
			{
				HiZone[] zone = hiPreset.Zone;
				foreach (HiZone hiZone in zone)
				{
					bool flag = false;
					if (hiZone.gens != null)
					{
						HiGen[] gens = hiZone.gens;
						foreach (HiGen hiGen in gens)
						{
							if (hiGen == null)
							{
								continue;
							}
							switch (hiGen.type)
							{
							case fluid_gen_type.GEN_KEYRANGE:
								hiZone.KeyLo = hiGen.Amount.Lo;
								hiZone.KeyHi = hiGen.Amount.Hi;
								break;
							case fluid_gen_type.GEN_VELRANGE:
								hiZone.VelLo = hiGen.Amount.Lo;
								hiZone.VelHi = hiGen.Amount.Hi;
								break;
							case fluid_gen_type.GEN_INSTRUMENT:
								hiZone.Index = hiGen.Amount.Sword;
								flag = true;
								if (hiZone.Index >= 0 && (hiZone.Index >= sf.inst.Length || sf.inst[hiZone.Index] == null))
								{
									throw new Exception($"Invalid instrument reference - Bank:{hiPreset.Bank} Preset:{hiPreset.Num} ZoneId:{hiZone.ItemId} Index:{hiZone.Index}");
								}
								break;
							case fluid_gen_type.GEN_STARTADDROFS:
							case fluid_gen_type.GEN_ENDADDROFS:
							case fluid_gen_type.GEN_STARTLOOPADDROFS:
							case fluid_gen_type.GEN_ENDLOOPADDROFS:
							case fluid_gen_type.GEN_STARTADDRCOARSEOFS:
							case fluid_gen_type.GEN_ENDADDRCOARSEOFS:
							case fluid_gen_type.GEN_STARTLOOPADDRCOARSEOFS:
							case fluid_gen_type.GEN_KEYNUM:
							case fluid_gen_type.GEN_VELOCITY:
							case fluid_gen_type.GEN_ENDLOOPADDRCOARSEOFS:
							case fluid_gen_type.GEN_SAMPLEMODE:
							case fluid_gen_type.GEN_EXCLUSIVECLASS:
							case fluid_gen_type.GEN_OVERRIDEROOTKEY:
								SFFile.Log(SFFile.LogLevel.Warn, "Generator found at preset level not valid {0} {1} {2}", hiPreset.Name, hiZone.ItemId, hiGen.type);
								break;
							default:
								hiGen.Val = hiGen.Amount.Sword;
								break;
							}
						}
						if (!flag)
						{
							if (hiPreset.GlobalZone != null)
							{
								SFFile.Log(SFFile.LogLevel.Warn, "Preset already have a global zone - Preset:{0} ZoneId:{1} Index:{2}", hiPreset.Name, hiZone.ItemId, hiZone.Index);
							}
							hiPreset.GlobalZone = hiZone;
						}
					}
					if (hiZone.mods == null)
					{
						continue;
					}
					HiMod[] mods = hiZone.mods;
					foreach (HiMod hiMod in mods)
					{
						if (hiMod != null)
						{
							ProcessModulator(hiMod);
						}
					}
				}
			}
		}

		private void FixupInstrument(SFData sf)
		{
			HiInstrument[] inst = sf.inst;
			foreach (HiInstrument hiInstrument in inst)
			{
				HiZone[] zone = hiInstrument.Zone;
				foreach (HiZone hiZone in zone)
				{
					bool flag = false;
					if (hiZone.gens != null)
					{
						HiGen[] gens = hiZone.gens;
						foreach (HiGen hiGen in gens)
						{
							if (hiGen == null)
							{
								continue;
							}
							switch (hiGen.type)
							{
							case fluid_gen_type.GEN_KEYRANGE:
								hiZone.KeyLo = hiGen.Amount.Lo;
								hiZone.KeyHi = hiGen.Amount.Hi;
								break;
							case fluid_gen_type.GEN_VELRANGE:
								hiZone.VelLo = hiGen.Amount.Lo;
								hiZone.VelHi = hiGen.Amount.Hi;
								break;
							case fluid_gen_type.GEN_SAMPLEID:
								hiZone.Index = hiGen.Amount.Sword;
								flag = true;
								if ((hiZone.Index < 0 || hiZone.Index >= sf.Samples.Length || sf.Samples[hiZone.Index] == null) && SFFile.Verbose)
								{
									Debug.LogFormat("Invalid sample reference - Instrument:{0} ZoneId:{1} Index:{2} {3}", hiInstrument.Name, hiZone.ItemId, hiZone.Index, hiGen.type);
								}
								break;
							case fluid_gen_type.GEN_STARTLOOPADDRCOARSEOFS:
								if (hiGen.Amount.Sword != 0)
								{
									if (hiZone.Index < 0 || hiZone.Index >= sf.Samples.Length || sf.Samples[hiZone.Index] == null)
									{
										if (SFFile.Verbose)
										{
											Debug.LogFormat("Instrument:{0} zone:{1} {2} {3} *** errror, wave not defined", hiInstrument.Name, hiZone.Index, hiGen.type, hiGen.Amount.Sword);
										}
									}
									else
									{
										sf.Samples[hiZone.Index].Correctedcoarseloopstart = hiGen.Amount.Sword;
									}
								}
								hiGen.Val = hiGen.Amount.Sword;
								break;
							case fluid_gen_type.GEN_STARTLOOPADDROFS:
								if (hiGen.Amount.Sword != 0)
								{
									try
									{
										if (hiZone.Index < 0 || hiZone.Index >= sf.Samples.Length || sf.Samples[hiZone.Index] == null)
										{
											if (SFFile.Verbose)
											{
												Debug.LogFormat("Instrument:{0} zone:{1} {2} {3} *** errror, wave not defined", hiInstrument.Name, hiZone.Index, hiGen.type, hiGen.Amount.Sword);
											}
										}
										else
										{
											sf.Samples[hiZone.Index].Correctedloopstart = hiGen.Amount.Sword;
										}
									}
									catch (Exception)
									{
										throw;
									}
								}
								hiGen.Val = hiGen.Amount.Sword;
								break;
							case fluid_gen_type.GEN_ENDLOOPADDRCOARSEOFS:
								if (hiGen.Amount.Sword != 0)
								{
									if (hiZone.Index < 0 || hiZone.Index >= sf.Samples.Length || sf.Samples[hiZone.Index] == null)
									{
										if (SFFile.Verbose)
										{
											Debug.LogFormat("Instrument:{0} zone:{1} {2} {3} *** errror, wave not defined", hiInstrument.Name, hiZone.Index, hiGen.type, hiGen.Amount.Sword);
										}
									}
									else
									{
										sf.Samples[hiZone.Index].Correctedcoarseloopend = hiGen.Amount.Sword;
									}
								}
								hiGen.Val = hiGen.Amount.Sword;
								break;
							case fluid_gen_type.GEN_ENDLOOPADDROFS:
								if (hiGen.Amount.Sword != 0)
								{
									if (hiZone.Index < 0 || hiZone.Index >= sf.Samples.Length || sf.Samples[hiZone.Index] == null)
									{
										if (SFFile.Verbose)
										{
											Debug.LogFormat("Instrument:{0} zone:{1} {2} {3} *** errror, wave not defined", hiInstrument.Name, hiZone.Index, hiGen.type, hiGen.Amount.Sword);
										}
									}
									else
									{
										sf.Samples[hiZone.Index].Correctedloopend = hiGen.Amount.Sword;
									}
								}
								hiGen.Val = hiGen.Amount.Sword;
								break;
							case fluid_gen_type.GEN_STARTADDROFS:
							case fluid_gen_type.GEN_ENDADDROFS:
							case fluid_gen_type.GEN_STARTADDRCOARSEOFS:
							case fluid_gen_type.GEN_ENDADDRCOARSEOFS:
								if (hiGen.Amount.Sword != 0 && (hiZone.Index < 0 || hiZone.Index >= sf.Samples.Length || sf.Samples[hiZone.Index] == null) && SFFile.Verbose)
								{
									Debug.LogFormat("Invalid sample reference - Instrument:{0} ZoneId:{1} Index:{2} {3}", hiInstrument.Name, hiZone.ItemId, hiZone.Index, hiGen.type);
								}
								hiGen.Val = hiGen.Amount.Sword;
								break;
							default:
								hiGen.Val = hiGen.Amount.Sword;
								break;
							}
						}
						if (!flag)
						{
							hiInstrument.GlobalZone = hiZone;
						}
					}
					if (hiZone.mods == null)
					{
						continue;
					}
					HiMod[] mods = hiZone.mods;
					foreach (HiMod hiMod in mods)
					{
						if (hiMod != null)
						{
							ProcessModulator(hiMod);
						}
					}
				}
			}
		}

		private void FixupSample(SFData sf)
		{
			HiSample[] samples = sf.Samples;
			foreach (HiSample hiSample in samples)
			{
				if ((hiSample.SampleType & 0x8000) != 0 || hiSample.Start > hiSample.End - 4)
				{
					SFFile.Log(SFFile.LogLevel.Error, "Sample '{0}' start/end file positions are invalid, disabling and will not be saved", hiSample.Name);
					hiSample.Start = (hiSample.End = (hiSample.LoopStart = (hiSample.LoopEnd = 0u)));
					break;
				}
				if (hiSample.LoopEnd > hiSample.End || hiSample.LoopStart >= hiSample.LoopEnd || hiSample.LoopStart <= hiSample.Start)
				{
					if (hiSample.End - hiSample.Start >= 20)
					{
						hiSample.LoopStart = hiSample.Start + 8;
						hiSample.LoopEnd = hiSample.End - 8;
					}
					else
					{
						hiSample.LoopStart = hiSample.Start + 1;
						hiSample.LoopEnd = hiSample.End - 1;
					}
				}
			}
		}
	}
}
