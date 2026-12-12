using UnityEngine;

[CreateAssetMenu(fileName = "Midi Corruption Object", menuName = "Custom Assets/Midi Corruption Object", order = 12)]
public class MidiCorruptionObject : ScriptableObject
{
	public MidiChannelCorruptionData[] corruptions = new MidiChannelCorruptionData[16];
}
