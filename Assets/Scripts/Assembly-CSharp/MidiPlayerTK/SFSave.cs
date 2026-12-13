using System.IO;

namespace MidiPlayerTK
{
	public class SFSave
	{
		public SFData SfData;

		private BinaryWriter fd;

		public SFSave(string fileName, SFData sf, SFFile.SfSource psource)
		{
			SfData = sf;
			SfData.Source = psource;
			using Stream output = new FileStream(fileName, FileMode.Create, FileAccess.Write);
			using (fd = new BinaryWriter(output))
			{
				SaveBody();
			}
		}

		private string ChnkIdStr(int id)
		{
			return SFFile.idlist[id];
		}

		private void WriteChunk(File_Chunk_ID id, uint size)
		{
			byte[] bytes = ByteEncoding.Instance.GetBytes(ChnkIdStr((int)id));
			fd.Write(bytes, 0, bytes.Length);
			fd.Write(size);
		}

		private void WriteId(File_Chunk_ID id)
		{
			byte[] bytes = ByteEncoding.Instance.GetBytes(ChnkIdStr((int)id));
			fd.Write(bytes, 0, bytes.Length);
		}

		private void WriteStr(string var)
		{
			byte[] bytes = ByteEncoding.Instance.GetBytes(var);
			fd.Write(bytes, 0, bytes.Length);
		}

		private void WriteStrSize(string var, int size)
		{
			byte[] bytes = ByteEncoding.Instance.GetBytes(var);
			fd.Write(bytes, 0, bytes.Length);
			for (int i = 0; i < size - bytes.Length; i++)
			{
				fd.Write((byte)0);
			}
		}

		private void WriteZero(int size)
		{
			for (int i = 0; i < size; i++)
			{
				fd.Write((byte)0);
			}
		}

		private void ChunkSize(int size)
		{
			fd.BaseStream.Seek(-(size - 4), SeekOrigin.Current);
			fd.Write((uint)(size - 8));
			fd.BaseStream.Seek(size - 8, SeekOrigin.Current);
		}

		private void SaveBody()
		{
			int num = 0;
			int size = 0;
			WriteChunk(File_Chunk_ID.RIFF_ID, 0u);
			WriteId(File_Chunk_ID.SFBK_ID);
			num = 12;
			long position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.LIST_ID, 0u);
			WriteId(File_Chunk_ID.INFO_ID);
			size = SaveInfo(size);
			size += 12;
			num += size;
			ChunkSize(size);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "INFO_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size, num);
			}
			position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.LIST_ID, 0u);
			WriteId(File_Chunk_ID.SDTA_ID);
			size = SaveSDta(size);
			size += 12;
			num += size;
			ChunkSize(size);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "SDTA_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size, num);
			}
			position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.LIST_ID, 0u);
			WriteId(File_Chunk_ID.PDTA_ID);
			size = ProcessPDta(size);
			size += 12;
			num += size;
			ChunkSize(size);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "PDTA_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size, num);
			}
			num -= 8;
			fd.Seek(4, SeekOrigin.Begin);
			fd.Write((uint)num);
			fd.Flush();
		}

		private int SaveInfo(int size)
		{
			WriteChunk(File_Chunk_ID.IFIL_ID, 4u);
			fd.Write(SfData.version.major);
			fd.Write(SfData.version.minor);
			size = 12;
			foreach (SFInfo item in SfData.info)
			{
				long position = fd.BaseStream.Position;
				byte[] bytes = ByteEncoding.Instance.GetBytes(item.Text);
				int num = bytes.Length + 1;
				num += num % 2;
				WriteChunk(item.id, (uint)num);
				fd.Write(bytes, 0, bytes.Length);
				if (num > bytes.Length)
				{
					WriteZero(num - bytes.Length);
				}
				size += num + 8;
				if (SFFile.Verbose)
				{
					SFFile.Log(SFFile.LogLevel.Info, "   INFO {0} '{1}' Conv. string to bytes: {2} --> {3} size:{4} file pos advance:{5}", item.id, item.Text, item.Text.Length, bytes.Length, num + 8, fd.BaseStream.Position - position);
				}
			}
			return size;
		}

		private int SaveSDta(int size)
		{
			size = 0;
			WriteChunk(File_Chunk_ID.SMPL_ID, 0u);
			if (SfData.Source == SFFile.SfSource.SF2)
			{
				fd.Write(SfData.SampleData);
				size += SfData.SampleData.Length + 8;
				ChunkSize(size);
			}
			else
			{
				int samplepos = (int)fd.BaseStream.Position;
				size += 8;
				ChunkSize(size);
				SfData.samplepos = (uint)samplepos;
			}
			return size;
		}

		private int ProcessPDta(int size)
		{
			int size2 = 0;
			size = 0;
			long position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.PHDR_ID, 0u);
			size2 = SavePHdr(size2);
			size = (size2 += 8);
			ChunkSize(size2);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "PHDR_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size2, size);
			}
			position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.PBAG_ID, 0u);
			size2 = SavePBAG(size2);
			size += (size2 += 8);
			ChunkSize(size2);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "PBAG_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size2, size);
			}
			position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.PMOD_ID, 0u);
			size2 = SavePMod(size2);
			size += (size2 += 8);
			ChunkSize(size2);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "PMOD_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size2, size);
			}
			position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.PGEN_ID, 0u);
			size2 = SavePGen(size2);
			size += (size2 += 8);
			ChunkSize(size2);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "PGEN_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size2, size);
			}
			position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.IHDR_ID, 0u);
			size2 = SaveIHdr(size2);
			size += (size2 += 8);
			ChunkSize(size2);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "IHDR_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size2, size);
			}
			position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.IBAG_ID, 0u);
			size2 = SaveIBag(size2);
			size += (size2 += 8);
			ChunkSize(size2);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "IBAG_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size2, size);
			}
			position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.IMOD_ID, 0u);
			size2 = SaveIMod(size2);
			size += (size2 += 8);
			ChunkSize(size2);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "IMOD_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size2, size);
			}
			position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.IGEN_ID, 0u);
			size2 = SaveIGen(size2);
			size += (size2 += 8);
			ChunkSize(size2);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "IGEN_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size2, size);
			}
			position = fd.BaseStream.Position;
			WriteChunk(File_Chunk_ID.SHDR_ID, 0u);
			size2 = SaveSHdr(size2);
			size += (size2 += 8);
			ChunkSize(size2);
			if (SFFile.Verbose)
			{
				SFFile.Log(SFFile.LogLevel.Info, "SHDR_ID writed:{0} size:{1} total:{2}", fd.BaseStream.Position - position, size2, size);
			}
			return size;
		}

		private void zero_namestr(string name)
		{
			int length = name.Length;
			if (length < 21)
			{
				name += new string('\0', 21 - length);
			}
		}

		private int SavePHdr(int size)
		{
			ushort num = 0;
			size = 38;
			HiPreset[] preset = SfData.preset;
			foreach (HiPreset hiPreset in preset)
			{
				if (hiPreset != null)
				{
					WriteStrSize(hiPreset.Name, 20);
					fd.Write((ushort)hiPreset.Num);
					fd.Write((ushort)hiPreset.Bank);
					fd.Write(num);
					fd.Write(hiPreset.Libr);
					fd.Write(hiPreset.Genre);
					fd.Write(hiPreset.Morph);
					num += (ushort)hiPreset.Zone.Length;
					size += 38;
				}
			}
			WriteStrSize("EOP", 4);
			WriteZero(20);
			fd.Write(num);
			WriteZero(12);
			return size;
		}

		private int SavePBAG(int size)
		{
			ushort num = 0;
			ushort num2 = 0;
			size = 4;
			HiPreset[] preset = SfData.preset;
			foreach (HiPreset hiPreset in preset)
			{
				if (hiPreset == null)
				{
					continue;
				}
				HiZone[] zone = hiPreset.Zone;
				foreach (HiZone hiZone in zone)
				{
					fd.Write(num);
					fd.Write(num2);
					if (hiZone.gens != null)
					{
						num += (ushort)hiZone.gens.Length;
					}
					if (hiZone.mods != null)
					{
						num2 += (ushort)hiZone.mods.Length;
					}
					size += 4;
				}
			}
			fd.Write(num);
			fd.Write(num2);
			return size;
		}

		private int SavePMod(int size)
		{
			size = 10;
			HiPreset[] preset = SfData.preset;
			foreach (HiPreset hiPreset in preset)
			{
				if (hiPreset == null)
				{
					continue;
				}
				HiZone[] zone = hiPreset.Zone;
				foreach (HiZone hiZone in zone)
				{
					if (hiZone.mods != null)
					{
						HiMod[] mods = hiZone.mods;
						foreach (HiMod hiMod in mods)
						{
							fd.Write(hiMod.SfSrc);
							fd.Write((ushort)hiMod.Dest);
							fd.Write((short)hiMod.Amount);
							fd.Write(hiMod.SfAmtSrc);
							fd.Write(hiMod.SfTrans);
							size += 10;
						}
					}
				}
			}
			WriteZero(10);
			return size;
		}

		private int SavePGen(int size)
		{
			size = 4;
			HiPreset[] preset = SfData.preset;
			foreach (HiPreset hiPreset in preset)
			{
				if (hiPreset == null)
				{
					continue;
				}
				HiZone[] zone = hiPreset.Zone;
				foreach (HiZone hiZone in zone)
				{
					if (hiZone.gens == null)
					{
						continue;
					}
					HiGen[] gens = hiZone.gens;
					foreach (HiGen hiGen in gens)
					{
						fd.Write((ushort)hiGen.type);
						if (hiGen.type == fluid_gen_type.GEN_KEYRANGE || hiGen.type == fluid_gen_type.GEN_VELRANGE)
						{
							fd.Write((sbyte)hiGen.Amount.Lo);
							fd.Write((sbyte)hiGen.Amount.Hi);
						}
						else
						{
							fd.Write((ushort)hiGen.Amount.Sword);
						}
						size += 4;
					}
				}
			}
			uint value = 0u;
			fd.Write(value);
			return size;
		}

		private int SaveIHdr(int size)
		{
			ushort num = 0;
			size = 22;
			HiInstrument[] inst = SfData.inst;
			foreach (HiInstrument hiInstrument in inst)
			{
				zero_namestr(hiInstrument.Name);
				WriteStrSize(hiInstrument.Name, 20);
				fd.Write(num);
				if (hiInstrument.Zone != null)
				{
					num += (ushort)hiInstrument.Zone.Length;
				}
				size += 22;
			}
			WriteStrSize("EOI", 4);
			WriteZero(16);
			fd.Write(num);
			return size;
		}

		private int SaveIBag(int size)
		{
			ushort num = 0;
			ushort num2 = 0;
			size = 4;
			HiInstrument[] inst = SfData.inst;
			for (int i = 0; i < inst.Length; i++)
			{
				HiZone[] zone = inst[i].Zone;
				foreach (HiZone hiZone in zone)
				{
					fd.Write(num);
					fd.Write(num2);
					if (hiZone.gens != null)
					{
						num += (ushort)hiZone.gens.Length;
					}
					if (hiZone.mods != null)
					{
						num2 += (ushort)hiZone.mods.Length;
					}
					size += 4;
				}
			}
			fd.Write(num);
			fd.Write(num2);
			return size;
		}

		private int SaveIMod(int size)
		{
			size = 10;
			HiInstrument[] inst = SfData.inst;
			for (int i = 0; i < inst.Length; i++)
			{
				HiZone[] zone = inst[i].Zone;
				foreach (HiZone hiZone in zone)
				{
					if (hiZone.mods != null)
					{
						HiMod[] mods = hiZone.mods;
						foreach (HiMod hiMod in mods)
						{
							fd.Write(hiMod.SfSrc);
							fd.Write((ushort)hiMod.Dest);
							fd.Write((short)hiMod.Amount);
							fd.Write(hiMod.SfAmtSrc);
							fd.Write(hiMod.SfTrans);
							size += 10;
						}
					}
				}
			}
			WriteZero(10);
			return size;
		}

		private int SaveIGen(int size)
		{
			size = 4;
			HiInstrument[] inst = SfData.inst;
			for (int i = 0; i < inst.Length; i++)
			{
				HiZone[] zone = inst[i].Zone;
				foreach (HiZone hiZone in zone)
				{
					if (hiZone.gens == null)
					{
						continue;
					}
					HiGen[] gens = hiZone.gens;
					foreach (HiGen hiGen in gens)
					{
						fd.Write((ushort)hiGen.type);
						if (hiGen.Amount != null)
						{
							if (hiGen.type == fluid_gen_type.GEN_KEYRANGE || hiGen.type == fluid_gen_type.GEN_VELRANGE)
							{
								fd.Write((sbyte)hiGen.Amount.Lo);
								fd.Write((sbyte)hiGen.Amount.Hi);
							}
							else
							{
								fd.Write((ushort)hiGen.Amount.Sword);
							}
						}
						else
						{
							fd.Write((ushort)0);
						}
						size += 4;
					}
				}
			}
			uint value = 0u;
			fd.Write(value);
			return size;
		}

		private int SaveSHdr(int size)
		{
			ushort value = 0;
			size = 46;
			HiSample[] samples = SfData.Samples;
			foreach (HiSample hiSample in samples)
			{
				zero_namestr(hiSample.Name);
				WriteStrSize(hiSample.Name, 20);
				if (SfData.Source == SFFile.SfSource.MPTK)
				{
					fd.Write(0u);
					fd.Write(hiSample.End - hiSample.Start);
					fd.Write(hiSample.LoopStart - hiSample.Start);
					fd.Write(hiSample.LoopEnd - hiSample.Start);
				}
				else
				{
					fd.Write(hiSample.Start);
					fd.Write(hiSample.End);
					fd.Write(hiSample.LoopStart);
					fd.Write(hiSample.LoopEnd);
				}
				fd.Write(hiSample.SampleRate);
				fd.Write((sbyte)hiSample.OrigPitch);
				fd.Write((sbyte)hiSample.PitchAdj);
				fd.Write(value);
				fd.Write((ushort)hiSample.SampleType);
				size += 46;
			}
			WriteStrSize("EOS", 4);
			WriteZero(42);
			return size;
		}
	}
}
