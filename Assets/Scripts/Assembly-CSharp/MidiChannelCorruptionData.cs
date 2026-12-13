using System;
using System.Collections.Generic;

[Serializable]
public class MidiChannelCorruptionData
{
	public bool useSoundSwap;

	public List<MidiModData> mods;

	public int soundSwapVal;
}
