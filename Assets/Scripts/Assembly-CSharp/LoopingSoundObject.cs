using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "Music Object", menuName = "Custom Assets/Music Data Object", order = 8)]
public class LoopingSoundObject : ScriptableObject
{
	public AudioClip[] clips = new AudioClip[0];

	public AudioMixerGroup mixer;
}
