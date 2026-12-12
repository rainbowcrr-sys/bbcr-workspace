using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

public class ClassicErrorScreen : MonoBehaviour
{
	[SerializeField]
	private Material bgMat;

	[SerializeField]
	private TMP_Text errorTmp;

	[SerializeField]
	private TMP_FontAsset errorFontBase;

	[SerializeField]
	private TMP_FontAsset errorFontUsed;

	[SerializeField]
	private AudioSource errorSource;

	[SerializeField]
	private AudioClip errorMixIn;

	private bool glitchActive;

	private Vector2 tiling;

	private Vector2 offset;

	private float[] errorMixInData = new float[0];

	private float maxChunkThreshold;

	private float chunkThreshold;

	private float glitchPercent;

	private float nextGlitchTime;

	private int audPosition;

	private int mixInPosition;

	private bool tile;

	private bool tileFlicker;

	private bool colorGlitch;

	private bool chunkGlitch;

	private bool scramble;

	private void Awake()
	{
		bgMat.SetVector("_Tiling", Vector2.one);
		bgMat.SetVector("_Offset", Vector2.zero);
		bgMat.SetInt("_ColorGlitching", 0);
		errorSource.ignoreListenerPause = true;
	}

	public void Initialize(float time)
	{
		StartCoroutine(Timer(time));
	}

	private void NewGlitch()
	{
		bgMat.SetFloat("_ColorGlitchVal", UnityEngine.Random.Range(0f, 4096f));
		nextGlitchTime = UnityEngine.Random.Range(0.2f, 10f);
		bool flag = false;
		while ((!tile && !chunkGlitch && !scramble && !colorGlitch) || !flag)
		{
			tile = UnityEngine.Random.Range(0, 4) == 0;
			tileFlicker = UnityEngine.Random.Range(0, 8) != 0;
			colorGlitch = UnityEngine.Random.Range(0, 2) == 0;
			chunkGlitch = UnityEngine.Random.Range(0, 2) == 0;
			scramble = UnityEngine.Random.Range(0, 4) == 0;
			flag = true;
		}
		tiling.x = UnityEngine.Random.Range(-960f, 960f);
		tiling.y = UnityEngine.Random.Range(-720f, 720f);
		offset.x = UnityEngine.Random.Range(-960f, 960f);
		offset.y = UnityEngine.Random.Range(-720f, 720f);
		glitchPercent = UnityEngine.Random.Range(0.2f, 0.75f);
		chunkThreshold = UnityEngine.Random.Range(0f, 0.75f);
		maxChunkThreshold = UnityEngine.Random.Range(chunkThreshold, 1f);
		if (chunkGlitch || colorGlitch || scramble)
		{
			bgMat.SetInt("_ColorGlitching", 1);
			bgMat.SetFloat("_ColorGlitchPercent", glitchPercent);
		}
		else
		{
			bgMat.SetInt("_ColorGlitching", 0);
		}
		if (chunkGlitch)
		{
			bgMat.SetInt("_ChunkGlitch", 1);
			bgMat.SetFloat("_ChunkGlitchThreshold", chunkThreshold);
			bgMat.SetFloat("_ChunkGlitchFullThreshold", maxChunkThreshold);
		}
		else
		{
			bgMat.SetInt("_ChunkGlitch", 0);
		}
		if (scramble)
		{
			bgMat.SetInt("_ScrambleGlitch", 1);
		}
		else
		{
			bgMat.SetInt("_ScrambleGlitch", 0);
		}
		ScrambleFont();
	}

	private void Update()
	{
		if (!glitchActive)
		{
			return;
		}
		if (tile)
		{
			if (UnityEngine.Random.Range(0f, 1f) <= 0.05f && tileFlicker)
			{
				if (UnityEngine.Random.Range(0f, 1f) <= 0.9f)
				{
					bgMat.SetVector("_Tiling", tiling);
					bgMat.SetVector("_Offset", offset);
				}
				else
				{
					tiling.x = UnityEngine.Random.Range(-960f, 960f);
					tiling.y = UnityEngine.Random.Range(-720f, 720f);
				}
			}
		}
		else
		{
			bgMat.SetVector("_Tiling", Vector2.one);
			bgMat.SetVector("_Offset", Vector2.zero);
		}
		nextGlitchTime -= Time.unscaledDeltaTime;
		if (nextGlitchTime <= 0f)
		{
			NewGlitch();
		}
	}

	private void ScrambleFont()
	{
		for (int i = 0; i < errorFontBase.glyphTable.Count; i++)
		{
			GlyphMetrics metrics = errorFontBase.glyphTable[i].metrics;
			GlyphRect glyphRect = errorFontBase.glyphTable[i].glyphRect;
			metrics.height = UnityEngine.Random.Range(10, 40);
			metrics.width = UnityEngine.Random.Range(10, 40);
			metrics.horizontalAdvance = UnityEngine.Random.Range(10, 40);
			glyphRect.x = UnityEngine.Random.Range(0, 256);
			glyphRect.y = UnityEngine.Random.Range(0, 256);
			glyphRect.height = UnityEngine.Random.Range(0, 50);
			glyphRect.width = UnityEngine.Random.Range(0, 50);
			errorFontUsed.glyphTable[i].metrics = metrics;
			errorFontUsed.glyphTable[i].glyphRect = glyphRect;
		}
		errorTmp.font = errorFontUsed;
		errorTmp.ForceMeshUpdate();
	}

	private void OnAudioRead(float[] data)
	{
		System.Random random = new System.Random();
		int i = 0;
		while (i < data.Length)
		{
			for (; i < data.Length; i++)
			{
				if (random.NextDouble() > 0.6499999761581421)
				{
					data[i] = (float)Math.PI * 220f * (float)audPosition / 44100f % 1f;
				}
				else
				{
					if (mixInPosition >= errorMixInData.Length)
					{
						mixInPosition = 0;
					}
					data[i] = errorMixInData[mixInPosition] + (float)random.NextDouble() * 0.3f - 0.15f;
				}
				audPosition++;
				mixInPosition++;
			}
		}
	}

	private IEnumerator Timer(float time)
	{
		while (time > 0f)
		{
			time -= Time.unscaledDeltaTime;
			yield return null;
		}
		NewGlitch();
		if (tile)
		{
			bgMat.SetVector("_Tiling", tiling);
			bgMat.SetVector("_Offset", offset);
		}
		glitchActive = true;
		errorMixInData = new float[errorMixIn.samples];
		errorMixIn.GetData(errorMixInData, 0);
		yield return null;
		AudioClip clip = AudioClip.Create("ErrorGlitch", 441000, 1, 44100, stream: true, OnAudioRead);
		errorSource.clip = clip;
		errorSource.loop = true;
		errorSource.pitch = UnityEngine.Random.Range(0.01f, 1.5f);
		errorSource.Play();
	}
}
