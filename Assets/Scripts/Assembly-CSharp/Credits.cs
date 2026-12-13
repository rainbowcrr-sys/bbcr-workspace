using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

public class Credits : MonoBehaviour
{
	public GameObject previous;

	public List<GameObject> screens;

	[SerializeField]
	private TMP_Text glitchTmp;

	[SerializeField]
	private TMP_FontAsset errorFontBase;

	[SerializeField]
	private TMP_FontAsset errorFontUsed;

	public float timeBetweenFrames = 5f;

	private float time;

	private int i;

	private void OnEnable()
	{
		if (Singleton<PlayerFileManager>.Instance.bossSeen)
		{
			glitchTmp.font = errorFontBase;
		}
		else
		{
			glitchTmp.font = errorFontUsed;
			ScrambleFont();
		}
		Singleton<MusicManager>.Instance.PlayMidi("ClassicCredits", loop: false);
	}

	private void Update()
	{
		time += Time.deltaTime;
		if (time >= timeBetweenFrames)
		{
			Singleton<GlobalCam>.Instance.Transition(UiTransition.SwipeLeft, 0.25f);
			i++;
			time = 0f;
			screens[i - 1].SetActive(value: false);
			if (i < screens.Count)
			{
				screens[i].SetActive(value: true);
			}
			else
			{
				Close();
			}
		}
		ScrambleFont();
	}

	private void ScrambleFont()
	{
		for (int i = 0; i < errorFontBase.glyphTable.Count; i++)
		{
			GlyphMetrics metrics = errorFontBase.glyphTable[i].metrics;
			GlyphRect glyphRect = errorFontBase.glyphTable[i].glyphRect;
			metrics.height = Random.Range(10, 40);
			metrics.width = Random.Range(10, 40);
			metrics.horizontalAdvance = Random.Range(10, 40);
			glyphRect.x = Random.Range(0, 256);
			glyphRect.y = Random.Range(0, 256);
			glyphRect.height = Random.Range(0, 50);
			glyphRect.width = Random.Range(0, 50);
			errorFontUsed.glyphTable[i].metrics = metrics;
			errorFontUsed.glyphTable[i].glyphRect = glyphRect;
		}
		glitchTmp.ForceMeshUpdate();
	}

	private void Reset()
	{
		for (int i = 1; i < screens.Count; i++)
		{
			screens[i].SetActive(value: false);
		}
		screens[0].SetActive(value: true);
		this.i = 0;
		time = 0f;
	}

	public void Close()
	{
		Reset();
		base.gameObject.SetActive(value: false);
		previous.SetActive(value: true);
		Singleton<MusicManager>.Instance.StopMidi();
	}
}
