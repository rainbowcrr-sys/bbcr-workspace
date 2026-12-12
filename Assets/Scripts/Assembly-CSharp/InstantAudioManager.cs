using UnityEngine;

public class InstantAudioManager : AudioManager
{
	[SerializeField]
	private SoundObject sound;

	private void Start()
	{
		QueueAudio(sound);
		SetLoop(val: true);
		Debug.LogWarning("INSTANTAUDIOMANAGER IS OBSOLETE! SWITCH TO NORMAL AUDIOMANAGER!");
	}
}
