using System;

[Serializable]
public class MidiCorruptionData
{
	public MidiChannelCorruptionData[] corruptions = new MidiChannelCorruptionData[16];
}
