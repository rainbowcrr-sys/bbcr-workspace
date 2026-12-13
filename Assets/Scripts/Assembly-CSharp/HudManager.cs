using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudManager : MonoBehaviour
{
	[SerializeField]
	private Canvas canvas;

	[SerializeField]
	private CanvasScaler canvasScaler;

	[SerializeField]
	private RectTransform staminaNeedle;

	[SerializeField]
	private int staminaMinPos = 25;

	[SerializeField]
	private int staminaMaxPos = 158;

	[SerializeField]
	private int staminaOverPos = 166;

	[SerializeField]
	private RawImage[] itemBackgrounds;

	[SerializeField]
	private Image[] itemSprites;

	[SerializeField]
	private Image reticle;

	[SerializeField]
	private TMP_Text itemTitle;

	[SerializeField]
	private TMP_Text eventText;

	[SerializeField]
	private TMP_Text[] textBox;

	[SerializeField]
	private Sprite retOff;

	[SerializeField]
	private Sprite retOn;

	[SerializeField]
	private GameObject eventBackground;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private PointsAnimation pointsAnimator;

	private Vector3 _pos;

	public int hudNum;

	private int previousSelectedItem;

	private bool hidden;

	public PointsAnimation PointsAnimator => pointsAnimator;

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Update()
	{
		UpdateScaleFactor();
	}

	public void UpdateScaleFactor()
	{
		if (!Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			if ((float)Singleton<PlayerFileManager>.Instance.resolutionX / (float)Singleton<PlayerFileManager>.Instance.resolutionY >= 1.3333f)
			{
				canvasScaler.scaleFactor = Mathf.RoundToInt((float)Singleton<PlayerFileManager>.Instance.resolutionY / 360f);
			}
			else
			{
				canvasScaler.scaleFactor = Mathf.FloorToInt((float)Singleton<PlayerFileManager>.Instance.resolutionY / 480f);
			}
		}
	}

	public void SetStaminaBar(float val)
	{
		if (staminaNeedle != null)
		{
			_pos = staminaNeedle.anchoredPosition;
			if (val > 1f)
			{
				_pos.x = Mathf.RoundToInt((float)staminaMaxPos + Mathf.Min((float)(staminaOverPos - staminaMaxPos) * (val - 1f), staminaOverPos));
			}
			else
			{
				_pos.x = Mathf.RoundToInt((float)staminaMinPos + (float)(staminaMaxPos - staminaMinPos) * val);
			}
			staminaNeedle.anchoredPosition = _pos;
		}
	}

	public void SetItemSelect(int value, string key)
	{
		if (itemBackgrounds[value] != null)
		{
			itemBackgrounds[previousSelectedItem].color = Color.white;
			itemBackgrounds[value].color = Color.red;
			previousSelectedItem = value;
			if (itemTitle != null)
			{
				itemTitle.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(key);
			}
		}
	}

	public void UpdateItemIcon(int value, Sprite sprite)
	{
		if (itemSprites[value] != null)
		{
			itemSprites[value].sprite = sprite;
		}
	}

	public void UpdateReticle(bool active)
	{
		if (reticle != null)
		{
			if (active && reticle.sprite != retOn)
			{
				reticle.sprite = retOn;
			}
			else if (reticle.sprite != retOff)
			{
				reticle.sprite = retOff;
			}
		}
	}

	public void UpdateText(int textVal, string text)
	{
		if (textVal < textBox.Length)
		{
			textBox[textVal].text = text;
		}
	}

	public Canvas Canvas()
	{
		return canvas;
	}

	public void ShowEventText(string message, float time)
	{
		eventBackground.SetActive(value: true);
		eventText.text = message;
		StartCoroutine(EventTextTimer(time));
	}

	private IEnumerator EventTextTimer(float time)
	{
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		eventBackground.SetActive(value: false);
		eventText.text = "";
	}

	public void ActivateBaldicator(bool coming)
	{
		if (!hidden)
		{
			if (coming)
			{
				animator.Play("Baldicator_Look", -1, 0f);
			}
			else
			{
				animator.Play("Baldicator_Think", -1, 0f);
			}
		}
	}

	public void Hide(bool val)
	{
		hidden = val;
		canvas.enabled = !val;
	}
}
