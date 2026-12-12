using TMPro;
using UnityEngine;

public class TooltipController : MonoBehaviour
{
	[SerializeField]
	private TMP_Text tooltipTmp;

	[SerializeField]
	private RectTransform tooltipRect;

	[SerializeField]
	private RectTransform tooltipBgRect;

	private Vector3 _localPosition;

	private Vector2 _sizeDelta;

	[SerializeField]
	private float xMin;

	[SerializeField]
	private float xMax;

	[SerializeField]
	private int xBuffer = 6;

	[SerializeField]
	private int yBuffer = 4;

	private int stayOnCount;

	private void Awake()
	{
		tooltipTmp.autoSizeTextContainer = true;
		UpdateTooltip("Tooltip");
		CloseTooltip();
	}

	private void Update()
	{
		_localPosition = CursorController.Instance.LocalPosition;
		_localPosition.x = Mathf.Clamp(_localPosition.x, xMin + tooltipBgRect.sizeDelta.x / 2f, xMax - tooltipBgRect.sizeDelta.x / 2f);
		_localPosition.y += tooltipTmp.rectTransform.sizeDelta.y / 2f + (float)yBuffer + 8f;
		tooltipRect.localPosition = _localPosition;
	}

	public void UpdateTooltip(string key)
	{
		stayOnCount++;
		ActualUpdateTooltip(key);
		ActualUpdateTooltip(key);
	}

	public void ActualUpdateTooltip(string key)
	{
		tooltipTmp.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(key);
		tooltipTmp.rectTransform.sizeDelta = tooltipTmp.GetPreferredValues();
		_sizeDelta = tooltipTmp.rectTransform.sizeDelta;
		_sizeDelta.x += xBuffer;
		_sizeDelta.y += yBuffer;
		tooltipBgRect.sizeDelta = _sizeDelta;
		tooltipTmp.gameObject.SetActive(value: true);
		tooltipBgRect.gameObject.SetActive(value: true);
	}

	public void CloseTooltip()
	{
		stayOnCount--;
		if (stayOnCount <= 0)
		{
			stayOnCount = 0;
			tooltipTmp.gameObject.SetActive(value: false);
			tooltipBgRect.gameObject.SetActive(value: false);
		}
	}
}
