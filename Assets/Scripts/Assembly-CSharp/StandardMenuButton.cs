using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class StandardMenuButton : MenuButton
{
	public UnityEvent OnHighlight;

	public UnityEvent OffHighlight;

	public UnityEvent OnRelease;

	public Image image;

	public bool swapOnHigh;

	public bool swapOnHold;

	public bool animateOnHigh;

	public bool eventOnHigh;

	public bool underlineOnHigh;

	public bool unhighlightOnEnable;

	public bool transitionOnPress;

	public Sprite unhighlightedSprite;

	public Sprite highlightedSprite;

	public Sprite heldSprite;

	public UiTransition transitionType;

	public float transitionTime;

	public TMP_Text text;

	public Animator animator;

	public string highlightAnimation;

	public string unHighlightAnimation;

	private bool highlighted;

	private bool wasHighlighted;

	private bool held;

	private void Update()
	{
		if (!highlighted && wasHighlighted)
		{
			wasHighlighted = false;
			UnHighilight();
		}
		highlighted = false;
	}

	public override void Press()
	{
		if (transitionOnPress)
		{
			Singleton<GlobalCam>.Instance.Transition(transitionType, transitionTime);
		}
		held = true;
		if (swapOnHold)
		{
			image.sprite = heldSprite;
		}
		base.Press();
	}

	private void UnHighilight()
	{
		if (swapOnHigh && (!held || !swapOnHold))
		{
			image.sprite = unhighlightedSprite;
		}
		if (eventOnHigh)
		{
			OffHighlight.Invoke();
		}
		if (underlineOnHigh)
		{
			text.fontStyle = FontStyles.Normal;
		}
		if (animateOnHigh)
		{
			if (unHighlightAnimation == "")
			{
				animator.Play(highlightAnimation, -1, 0f);
				animator.speed = 0f;
			}
			else
			{
				animator.Play(unHighlightAnimation, -1, 0f);
				animator.speed = 1f;
			}
		}
	}

	public override void UnHold()
	{
		held = false;
		OnRelease.Invoke();
		if (swapOnHold)
		{
			if (highlighted && swapOnHigh)
			{
				image.sprite = highlightedSprite;
			}
			else
			{
				image.sprite = unhighlightedSprite;
			}
		}
	}

	private void OnEnable()
	{
		if (unhighlightOnEnable)
		{
			UnHighilight();
		}
	}

	private void OnDisable()
	{
		UnHighilight();
		wasHighlighted = false;
		highlighted = false;
	}

	public override void Highlight()
	{
		base.Highlight();
		if (!wasHighlighted)
		{
			if (swapOnHigh && (!held || !swapOnHold))
			{
				image.sprite = highlightedSprite;
			}
			if (eventOnHigh)
			{
				OnHighlight.Invoke();
			}
			if (underlineOnHigh)
			{
				text.fontStyle = FontStyles.Underline;
			}
			if (animateOnHigh)
			{
				animator.Play(highlightAnimation, -1, 0f);
				animator.speed = 1f;
			}
		}
		wasHighlighted = true;
		highlighted = true;
	}
}
