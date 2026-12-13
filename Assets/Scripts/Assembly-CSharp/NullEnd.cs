using System.Collections;
using MidiPlayerTK;
using UnityEngine;
using UnityEngine.UI;

public class NullEnd : MonoBehaviour
{
	[SerializeField]
	private Image face;

	[SerializeField]
	private Image pic;

	[SerializeField]
	private Image person;

	[SerializeField]
	private Image error;

	[SerializeField]
	private Sprite empty;

	[SerializeField]
	private Material nullMat;

	[SerializeField]
	private Material picMat;

	[SerializeField]
	private AudioSource[] dirSource = new AudioSource[3];

	[SerializeField]
	private AudioSource audSource;

	private IEnumerator[] dirSourceStopper = new IEnumerator[3];

	private float stage0time;

	private float stage1Time;

	private float timeSinceStart;

	private float timeSinceLastSpoop;

	private int stage;

	private bool[] sourceFree = new bool[3];

	private void Start()
	{
		stage0time = Random.Range(15f, 30f);
		stage1Time = Random.Range(1f, 7f);
		audSource.ignoreListenerPause = true;
		for (int i = 0; i < dirSource.Length; i++)
		{
			dirSource[i].ignoreListenerPause = true;
			sourceFree[i] = true;
		}
		picMat.SetInt("_ColorGlitching", 1);
		picMat.SetInt("_AlphaGlitch", 1);
		picMat.SetFloat("_ColorGlitchVal", Random.Range(0f, 4096f));
		picMat.SetFloat("_ColorGlitchPercent", 0.5f);
		picMat.SetInt("_ChunkGlitch", 1);
		picMat.SetFloat("_ChunkGlitchThreshold", 0.4f);
		picMat.SetFloat("_ChunkGlitchFullThreshold", 1f);
	}

	private void Update()
	{
		timeSinceStart += Time.unscaledDeltaTime;
		timeSinceLastSpoop += Time.unscaledDeltaTime;
		if (stage == 0)
		{
			error.gameObject.SetActive(Random.Range(0, 3) == 0);
			if (audSource.isPlaying)
			{
				pic.gameObject.SetActive(Random.Range(0, 3) == 0);
			}
			if (timeSinceLastSpoop >= 0.25f)
			{
				if (Random.Range(0f, 1f) > 0.75f)
				{
					int num = Random.Range(0, 4);
					int num2 = Random.Range(0, 3);
					if (!sourceFree[num2])
					{
						StopCoroutine(dirSourceStopper[num2]);
						dirSource[num2].Stop();
					}
					SoundObject soundObject = AudioManager.audioMemory[Random.Range(0, AudioManager.audioMemory.Length)];
					int num3 = 0;
					if (soundObject != null)
					{
						Random.Range(0, soundObject.soundClip.samples);
					}
					switch (num)
					{
					case 0:
					{
						MPTKEvent midiEvent = new MPTKEvent
						{
							Command = MPTKCommand.NoteOn,
							Value = Random.Range(0, 128),
							Channel = Random.Range(0, 8),
							Duration = Random.Range(1000, 5000),
							Velocity = Random.Range(0, 128)
						};
						Singleton<MusicManager>.Instance.MidiSynth.MPTK_PlayDirectEvent(midiEvent);
						timeSinceLastSpoop = 0f;
						break;
					}
					case 1:
						if (soundObject != null)
						{
							dirSource[num2].clip = soundObject.soundClip;
							dirSource[num2].pitch = Random.Range(-2f, 2f);
							dirSource[num2].volume = Random.Range(0f, soundObject.volumeMultiplier);
							dirSource[num2].timeSamples = num3;
							dirSource[num2].Play();
							dirSourceStopper[num2] = DirSourceStopper(num2, Random.Range(0.02f, 0.2f), loop: false, num3, 0);
							sourceFree[num2] = false;
							StartCoroutine(dirSourceStopper[num2]);
						}
						break;
					case 2:
						if (soundObject != null)
						{
							dirSource[num2].clip = soundObject.soundClip;
							dirSource[num2].pitch = Random.Range(-2f, 2f);
							dirSource[num2].volume = Random.Range(0f, soundObject.volumeMultiplier);
							dirSource[num2].timeSamples = num3;
							dirSource[num2].Play();
							dirSourceStopper[num2] = DirSourceStopper(num2, Random.Range(0.02f, 0.2f), loop: true, num3, 0);
							sourceFree[num2] = false;
							StartCoroutine(dirSourceStopper[num2]);
						}
						break;
					case 3:
						if (soundObject != null)
						{
							dirSource[num2].clip = soundObject.soundClip;
							dirSource[num2].pitch = Random.Range(-2f, 2f);
							dirSource[num2].volume = Random.Range(0f, soundObject.volumeMultiplier);
							dirSource[num2].timeSamples = num3;
							dirSource[num2].Play();
							dirSourceStopper[num2] = DirSourceStopper(num2, Random.Range(0.02f, 0.2f), loop: true, num3, Random.Range(0, 1024));
							sourceFree[num2] = false;
							StartCoroutine(dirSourceStopper[num2]);
						}
						break;
					}
				}
				else
				{
					timeSinceLastSpoop -= 0.1f;
				}
			}
		}
		if (timeSinceStart >= stage0time && !audSource.isPlaying && stage == 0)
		{
			audSource.Play();
		}
		if (audSource.time >= stage1Time && stage < 1)
		{
			for (int i = 0; i < dirSource.Length; i++)
			{
				dirSource[i].Stop();
				if (!sourceFree[i])
				{
					StopCoroutine(dirSourceStopper[i]);
				}
			}
			pic.gameObject.SetActive(value: true);
			pic.color = Color.white;
			error.gameObject.SetActive(value: false);
			picMat.SetInt("_AlphaGlitch", 0);
			stage = 1;
		}
		else if (audSource.time >= 16f && stage < 2)
		{
			stage = 2;
			person.gameObject.SetActive(value: true);
			pic.sprite = empty;
			Singleton<PlayerFileManager>.Instance.flags[5] = true;
			Singleton<PlayerFileManager>.Instance.Save();
		}
		else if (audSource.time >= 24f && stage < 3)
		{
			stage = 3;
			person.gameObject.SetActive(value: false);
			if (Random.Range(0, 16) == 0)
			{
				face.gameObject.SetActive(value: true);
			}
		}
		else if (audSource.time >= 27f && stage < 4)
		{
			StartCoroutine(Disappear());
			stage = 4;
		}
		nullMat.SetFloat("_ShiftSeed", Random.Range(0, 4096));
		if (audSource.time < 17f)
		{
			nullMat.SetFloat("_ShiftIntensity", 0f);
		}
		else
		{
			nullMat.SetFloat("_ShiftIntensity", Mathf.Pow((audSource.time - 17f) / 8f, 2f));
		}
		if (stage > 0)
		{
			if (Random.Range(0f, 1f) <= 0.01f && stage < 4)
			{
				picMat.SetInt("_ColorGlitching", 1);
			}
			else if (stage < 4)
			{
				picMat.SetInt("_ColorGlitching", 0);
				picMat.SetFloat("_ColorGlitchVal", Random.Range(0f, 4096f));
			}
		}
		if (stage > 0 && !audSource.isPlaying)
		{
			Application.Quit();
		}
	}

	private IEnumerator Disappear()
	{
		yield return null;
		picMat.SetInt("_ColorGlitching", 1);
		picMat.SetFloat("_ColorGlitchPercent", 0f);
		picMat.SetFloat("_ChunkGlitchThreshold", 1f);
		picMat.SetFloat("_ChunkGlitchFullThreshold", 1f);
		picMat.SetInt("_AlphaGlitch", 1);
		yield return null;
		float threshold = 1f;
		while (threshold > 0f)
		{
			threshold -= 0.2f * threshold;
			if (threshold < 0.1f)
			{
				threshold = 0f;
			}
			picMat.SetFloat("_ChunkGlitchThreshold", threshold);
			float time = 0f;
			while (time < 1f)
			{
				time += Time.unscaledDeltaTime * 4f;
				picMat.SetFloat("_ColorGlitchPercent", time);
				yield return null;
			}
			picMat.SetFloat("_ChunkGlitchFullThreshold", threshold);
			picMat.SetFloat("_ColorGlitchPercent", 0f);
			time = Random.Range(0f, 0.5f);
			while (time > 0f)
			{
				time -= Time.unscaledDeltaTime;
				yield return null;
			}
		}
	}

	private IEnumerator DirSourceStopper(int source, float time, bool loop, int startSample, int sampleOffset)
	{
		yield return null;
		bool flag = false;
		while (loop || !flag)
		{
			float timeLeft = time;
			while (timeLeft > 0f)
			{
				timeLeft -= Time.unscaledDeltaTime;
				yield return null;
			}
			flag = true;
			startSample = Mathf.Min(startSample + sampleOffset, dirSource[source].clip.samples - 1);
			if (loop)
			{
				dirSource[source].timeSamples = startSample;
			}
		}
		sourceFree[source] = true;
		dirSource[source].Stop();
	}
}
