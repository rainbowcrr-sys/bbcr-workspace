using System.Collections;
using MidiPlayerTK;
using UnityEngine;

public class BaldiDance : MonoBehaviour
{
	private bool dancePose;

	[SerializeField]
	private AudioManager audMan;

	public AudioSource crashAudioSource;

	[SerializeField]
	private SoundObject[] audSong = new SoundObject[8];

	[SerializeField]
	private SpriteRenderer baldiSprite;

	[SerializeField]
	private Sprite[] danceSprites = new Sprite[2];

	private Vector3 _pos;

	private int currentLine;

	public bool glitching;

	private void OnEnable()
	{
		MusicManager.OnMidiEvent += MidiEvent;
	}

	private void OnDisable()
	{
		MusicManager.OnMidiEvent -= MidiEvent;
	}

	private void Update()
	{
		if (glitching)
		{
			_pos = base.transform.position;
			_pos.y = 1.83f;
			_pos.z = Random.Range(0f, 27.5f);
			base.transform.position = _pos;
		}
	}

	public void MidiEvent(MPTKEvent midiEvent)
	{
		if (midiEvent.Channel == 9 && midiEvent.Command == MPTKCommand.NoteOn)
		{
			SwapSprites();
		}
	}

	public void SwapSprites()
	{
		if (dancePose)
		{
			baldiSprite.sprite = danceSprites[0];
		}
		else
		{
			baldiSprite.sprite = danceSprites[1];
			audMan.PlaySingle(audSong[currentLine]);
			currentLine++;
			if (currentLine >= audSong.Length)
			{
				currentLine = 0;
			}
		}
		dancePose = !dancePose;
	}

	public void CrashSound()
	{
		audMan.audioDevice.Stop();
		crashAudioSource.clip = Singleton<LocalizationManager>.Instance.GetLocalizedAudioClip(audSong[Random.Range(0, audSong.Length)]);
		crashAudioSource.Play();
		float num = Random.Range(0f, crashAudioSource.clip.length);
		crashAudioSource.time = num;
		StartCoroutine(CrashSound(num));
	}

	private IEnumerator CrashSound(float sampleTime)
	{
		while (glitching)
		{
			crashAudioSource.time = sampleTime;
			yield return null;
		}
		crashAudioSource.Stop();
	}
}
