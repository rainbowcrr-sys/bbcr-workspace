using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SubtitleController : MonoBehaviour
{
	public RectTransform rectTransform;

	public SubtitleManager subMan;

	public AudioManager sourceAudMan;

	public SoundObject soundObject;

	public Transform soundTran;

	public Transform camTran;

	public TMP_Text text;

	public Image bg;

	public Color color;

	private Vector3 anchoredPos;

	private Vector3 localScale;

	public float duration;

	public float distance;

	public float radius;

	public float reverseVal;

	public string contents;

	public string currentKey;

	public bool loop;

	public bool hasPosition;

	private bool hidden;

	public void Initialize()
	{
		text.text = contents;
		text.color = color;
		if (hasPosition)
		{
			PositionSub();
		}
		else
		{
			PositionInQueue();
		}
		if (!loop)
		{
			StartCoroutine("Die");
		}
		if (!Singleton<PlayerFileManager>.Instance.subtitles)
		{
			Hide(hide: true);
		}
	}

	private void Update()
	{
		if (sourceAudMan == null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (hasPosition)
		{
			PositionSub();
		}
		else
		{
			PositionInQueue();
		}
		if ((AudioListener.pause && !sourceAudMan.ignoreListenerPause) || !Singleton<PlayerFileManager>.Instance.subtitles)
		{
			Hide(hide: true);
		}
		else
		{
			Hide(hide: false);
		}
	}

	private void Hide(bool hide)
	{
		if (hide && !hidden)
		{
			text.enabled = false;
			bg.enabled = false;
			hidden = true;
		}
		else if (!hide && hidden)
		{
			text.enabled = true;
			bg.enabled = true;
			hidden = false;
		}
	}

	private void PositionSub()
	{
		if (soundTran != null && camTran != null)
		{
			reverseVal = 1f;
			if (subMan.Reversed)
			{
				reverseVal = -1f;
			}
			float num = Mathf.Atan2(camTran.position.z - soundTran.position.z, camTran.position.x - soundTran.position.x) * 57.29578f + camTran.eulerAngles.y + 180f;
			anchoredPos.x = Mathf.Cos(num * ((float)Math.PI / 180f)) * radius * reverseVal;
			anchoredPos.y = Mathf.Sin(num * ((float)Math.PI / 180f)) * radius;
			anchoredPos.z = 0f;
			rectTransform.anchoredPosition = anchoredPos;
			float num2 = Mathf.Max(1f - Vector3.Distance(camTran.position, soundTran.position) / distance, 0f);
			localScale.x = num2;
			localScale.y = num2;
			localScale.z = 1f;
			rectTransform.localScale = localScale;
		}
	}

	private void PositionInQueue()
	{
		anchoredPos.x = 0f;
		anchoredPos.y = -100f;
		anchoredPos.z = 0f;
		rectTransform.anchoredPosition = anchoredPos;
		rectTransform.localScale = Vector3.one;
	}

	private IEnumerator Die()
	{
		while (duration > 0f && sourceAudMan != null)
		{
			if (sourceAudMan.useUnscaledPitch || sourceAudMan.ignoreListenerPause)
			{
				duration -= Time.unscaledDeltaTime;
			}
			else
			{
				duration -= Time.deltaTime;
			}
			for (int num = soundObject.additionalKeys.Length - 1; num >= 0; num--)
			{
				if (soundObject.subDuration - duration > soundObject.additionalKeys[num].time)
				{
					if (currentKey != soundObject.additionalKeys[num].key)
					{
						contents = Singleton<LocalizationManager>.Instance.GetLocalizedText(soundObject.additionalKeys[num].key, soundObject.additionalKeys[num].encrypted);
						currentKey = soundObject.additionalKeys[num].key;
						text.text = contents;
					}
					break;
				}
			}
			yield return null;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
