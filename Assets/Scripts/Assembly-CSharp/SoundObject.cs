using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "Sound", menuName = "Custom Assets/Sound Data Object", order = 1)]
public class SoundObject : ScriptableObject
{
	public AudioClip soundClip;

	public string soundKey;

	public SubtitleTimedKey[] additionalKeys = new SubtitleTimedKey[0];

	public SoundType soundType;

	public AudioMixerGroup mixerOverride;

	public float subDuration;

	public float volumeMultiplier = 1f;

	public Color color = Color.white;

	public bool lockSettings;

	public bool subtitle = true;

	public bool encrypted;

	public AudioClip testLanguageClip;

	public AudioClip frenchClip;

	public AudioClip japaneseClip;

	public bool hasAnimation;

	public bool addToMemory = true;
}
