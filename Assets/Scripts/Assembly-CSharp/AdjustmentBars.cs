using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AdjustmentBars : MonoBehaviour
{
	public UnityEvent onValueChanged;

	[SerializeField]
	private Image[] bars = new Image[0];

	[SerializeField]
	private Sprite highlighted;

	[SerializeField]
	private Sprite unhighlighted;

	[SerializeField]
	private AnimationCurve valueCurve = new AnimationCurve();

	[SerializeField]
	private int decimals = 1;

	private int val;

	public float FloatVal => (float)Math.Round(valueCurve.Evaluate((float)val / (float)bars.Length), decimals);

	private void Awake()
	{
		UpdateBars();
	}

	public void Adjust(int dir)
	{
		val += dir;
		if (val > bars.Length)
		{
			val = bars.Length;
		}
		else if (val < 0)
		{
			val = 0;
		}
		UpdateBars();
		onValueChanged.Invoke();
	}

	public void SetVal(float setVal)
	{
		for (int i = 0; i <= bars.Length; i++)
		{
			val = i;
			if (FloatVal >= setVal)
			{
				break;
			}
		}
		UpdateBars();
	}

	private void UpdateBars()
	{
		for (int i = 0; i < bars.Length; i++)
		{
			if (i < val)
			{
				bars[i].sprite = highlighted;
			}
			else
			{
				bars[i].sprite = unhighlighted;
			}
		}
	}
}
