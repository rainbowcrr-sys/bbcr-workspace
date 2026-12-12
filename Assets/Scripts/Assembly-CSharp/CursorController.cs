using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CursorController : MonoBehaviour
{
	private static CursorController instance;

	[SerializeField]
	private AnalogInputData cursorAnalogData;

	[SerializeField]
	private AnalogInputData inGameAnalogData;

	public GraphicRaycaster graphicRaycaster;

	[SerializeField]
	private Image image;

	private MenuButton heldButton;

	private EventSystem eventSystem;

	private PointerEventData pointerEventData;

	public RectTransform rectTransform;

	public RectTransform cursorTransform;

	public Vector2 initPosition;

	public Vector2 position;

	public Vector2 minRange;

	public Vector2 maxRange;

	private Vector2 movementThisFrame;

	private Vector2 analogThisFrame;

	private Vector2 deltaThisFrame;

	private Vector3 localPosition;

	private List<RaycastResult> results = new List<RaycastResult>();

	private string clickId = "MouseSubmit";

	private float speedMultiplier;

	private int blinkFrames;

	private bool clickDisabled;

	private bool hidden;

	private bool inGameInput;

	private bool useRawPosition;

	private MenuButton _button;

	private Toggle _toggle;

	public static CursorController Instance => instance;

	public Vector3 LocalPosition => localPosition;

	public static Vector2 Movement => instance.movementThisFrame;

	public void Initialize()
	{
		if (Instance != null && Instance != this)
		{
			initPosition = Instance.position;
			Hide(Instance.hidden);
			Object.Destroy(Instance.gameObject);
		}
		instance = this;
		eventSystem = GetComponent<EventSystem>();
		position = initPosition;
		UpdatePosition();
	}

	private void Update()
	{
		if (Singleton<InputManager>.Instance.GetDigitalInput("MouseBoost", onDown: false))
		{
			speedMultiplier = 4f;
		}
		else
		{
			speedMultiplier = 1f;
		}
		if (!inGameInput)
		{
			Singleton<InputManager>.Instance.GetAnalogInput(cursorAnalogData, out analogThisFrame, out deltaThisFrame);
		}
		else
		{
			Singleton<InputManager>.Instance.GetAnalogInput(inGameAnalogData, out analogThisFrame, out deltaThisFrame);
		}
		position.x = Mathf.Clamp(position.x + deltaThisFrame.x * Singleton<PlayerFileManager>.Instance.mouseCursorSensitivity + analogThisFrame.x * Time.unscaledDeltaTime * Singleton<PlayerFileManager>.Instance.controllerCursorSensitivity * speedMultiplier, minRange.x, maxRange.x);
		position.y = Mathf.Clamp(position.y + deltaThisFrame.y * Singleton<PlayerFileManager>.Instance.mouseCursorSensitivity + analogThisFrame.y * Time.unscaledDeltaTime * Singleton<PlayerFileManager>.Instance.controllerCursorSensitivity * speedMultiplier, minRange.y, maxRange.y);
		movementThisFrame.x = deltaThisFrame.x * Singleton<PlayerFileManager>.Instance.mouseCursorSensitivity + analogThisFrame.x * Time.unscaledDeltaTime * Singleton<PlayerFileManager>.Instance.controllerCursorSensitivity * speedMultiplier;
		movementThisFrame.y = deltaThisFrame.y * Singleton<PlayerFileManager>.Instance.mouseCursorSensitivity + analogThisFrame.y * Time.unscaledDeltaTime * Singleton<PlayerFileManager>.Instance.controllerCursorSensitivity * speedMultiplier;
		UpdatePosition();
		if (!clickDisabled && !hidden)
		{
			pointerEventData = new PointerEventData(eventSystem);
			if (!useRawPosition)
			{
				pointerEventData.position = RectTransformUtility.WorldToScreenPoint(Singleton<GlobalCam>.Instance.Cam, cursorTransform.position);
			}
			else
			{
				pointerEventData.position = cursorTransform.position;
			}
			results.Clear();
			graphicRaycaster.Raycast(pointerEventData, results);
			for (int i = 0; i < results.Count && i < 1; i++)
			{
				if (!(results[i].gameObject.tag == "Button"))
				{
					continue;
				}
				_button = results[i].gameObject.GetComponent<MenuButton>();
				if (_button != null)
				{
					_button.Highlight();
					if (Singleton<InputManager>.Instance.GetDigitalInput(clickId, onDown: true))
					{
						_button.Press();
						heldButton = _button;
					}
				}
			}
			if (heldButton != null && !Singleton<InputManager>.Instance.GetDigitalInput(clickId, onDown: false))
			{
				heldButton.UnHold();
			}
		}
		if (blinkFrames > 0)
		{
			blinkFrames--;
			if (blinkFrames <= 0)
			{
				Hide(hide: false);
			}
		}
	}

	private void UpdatePosition()
	{
		localPosition.x = Mathf.RoundToInt(position.x);
		localPosition.y = Mathf.RoundToInt(position.y);
		cursorTransform.localPosition = localPosition;
	}

	public void Teleport(Vector2 pos)
	{
		position.x = pos.x;
		position.y = pos.y;
		localPosition.x = Mathf.RoundToInt(pos.x);
		localPosition.y = Mathf.RoundToInt(pos.y);
		cursorTransform.localPosition = localPosition;
	}

	public void DisableClick(bool val)
	{
		clickDisabled = val;
	}

	public void Hide(bool hide)
	{
		hidden = hide;
		cursorTransform.gameObject.SetActive(!hide);
	}

	public void Blink(int frames)
	{
		Hide(hide: true);
		blinkFrames = frames;
	}

	public void SetInputMode(bool inGame)
	{
		inGameInput = inGame;
		if (!inGame)
		{
			clickId = "MouseSubmit";
		}
		else
		{
			clickId = "Interact";
		}
	}

	public void SetPositionMode(bool raw)
	{
		useRawPosition = raw;
	}

	public void SetSprite(Sprite sprite)
	{
		image.sprite = sprite;
	}

	public void SetColor(Color color)
	{
		image.color = color;
	}
}
