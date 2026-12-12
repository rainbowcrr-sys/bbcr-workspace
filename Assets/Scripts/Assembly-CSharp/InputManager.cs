using System;
using System.Collections;
using System.Collections.Generic;
using Rewired;
using Steamworks;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
	private Player reInput;

	private ControllerType[] typeOrder = new ControllerType[3]
	{
		ControllerType.Joystick,
		ControllerType.Mouse,
		ControllerType.Keyboard
	};

	private InputHandle_t[] inputHandle = new InputHandle_t[16];

	private InputHandle_t _currentInputHandle;

	private InputHandle_t lastUsedInputHandle;

	private DigitalInputData _digitalDictionaryResult;

	private InputAnalogActionHandle_t _analogDictionaryResult;

	private InputAnalogActionHandle_t _deltaDictionaryResult;

	private InputDigitalActionData_t _digitalActionData;

	private InputAnalogActionData_t _analogActionData;

	private Dictionary<string, DigitalInputData> steamDigitalInputs = new Dictionary<string, DigitalInputData>();

	private Dictionary<string, InputAnalogActionHandle_t> steamAnalogInputs = new Dictionary<string, InputAnalogActionHandle_t>();

	private EInputActionOrigin[] _steamInputOrigins = new EInputActionOrigin[8];

	private string currentActionSetId = "null";

	private IEnumerator rumbleStopper;

	private Vector2 _analogOut;

	private Vector2 _deltaOut;

	private float rumbleTime;

	private int steamControllerCount;

	private bool steamInputActive;

	private bool frameRan;

	private bool _digitalInputAlreadyActive;

	private bool analogInputExists;

	private bool absInputExists;

	private bool inputFrozen;

	private bool rumbleStopperRunning;

	private bool rewiredControllerAvailable;

	private bool frameStopped;

	private bool doubleRun;

	private string analogDebug;

	private string absoluteDebug;

	public InputHandle_t LastUsedInputHandle => lastUsedInputHandle;

	public bool SteamInputActive => steamInputActive;

	public bool RewiredControllerAvailable => rewiredControllerAvailable;

	protected override void AwakeFunction()
	{
		base.AwakeFunction();
		Debug.Log("Initializing input management.");
		try
		{
		if (SteamManager.Initialized)
		{
			SteamInput.Init(bExplicitlyCallRunFrame: true);
			SteamInput.RunFrame();
			steamControllerCount = SteamInput.GetConnectedControllers(inputHandle);
			if (steamControllerCount > 0)
			{
				steamInputActive = true;
				ActivateActionSet("Interface");
				FillSteamInputDictionary();
				Debug.Log("Steam Input was initialized.");
			}
			else
			{
				Debug.Log("Steam Input was not initialized because there are no Steam Input controllers present.");
			}
		}
		else
		{
			Debug.Log("Steam Input was not initialized because SteamManager was not initialized.");
		}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("Steam Input init skipped: " + ex.Message);
		}
		// 反编译导出的 Rewired 配置里只有 System(9999999) 与 Player1(1)，
		// 原版 GetPlayer(0) 在此会返回 null，导致每帧 GetDigitalInput 空引用。
		GetReInput();
	}

	// 反编译导出的 Rewired 配置只有 System(9999999) 与 Player1(1)，没有 id=0 玩家；
	// 且 Rewired 可能晚于本单例 Awake 才初始化，故惰性获取，避免一次取不到就永远 null。
	private Player GetReInput()
	{
		if (reInput != null)
		{
			return reInput;
		}
		try
		{
			reInput = ReInput.players.GetPlayer(0);
			if (reInput == null)
			{
				reInput = ReInput.players.GetPlayer(1);
			}
		}
		catch (Exception)
		{
			reInput = null;
		}
		return reInput;
	}

	private void Start()
	{
		CheckMouseMap();
	}

	public void CheckMouseMap()
	{
		Player player = GetReInput();
		if (player == null)
		{
			return;
		}
		List<ActionElementMap> results = new List<ActionElementMap>();
		if (player.controllers.maps.GetAxisMapsWithAction(ControllerType.Mouse, "CursorXDelta", skipDisabledMaps: false, results) <= 0 || player.controllers.maps.GetAxisMapsWithAction(ControllerType.Mouse, "CursorYDelta", skipDisabledMaps: false, results) <= 0 || player.controllers.maps.GetButtonMapsWithAction(ControllerType.Mouse, "MouseSubmit", skipDisabledMaps: false, results) <= 0 || player.controllers.maps.GetAxisMapsWithAction(ControllerType.Mouse, "CursorX", skipDisabledMaps: false, results) > 0 || player.controllers.maps.GetAxisMapsWithAction(ControllerType.Mouse, "CursorY", skipDisabledMaps: false, results) > 0 || player.controllers.maps.GetAxisMapsWithAction(ControllerType.Mouse, "CameraX", skipDisabledMaps: false, results) > 0 || player.controllers.maps.GetAxisMapsWithAction(ControllerType.Mouse, "CameraY", skipDisabledMaps: false, results) > 0)
		{
			Debug.LogWarning("Bad mouse map detected! Resetting mouse to default mappings.");
			player.controllers.maps.LoadDefaultMaps(ControllerType.Mouse);
		}
	}

	private void Update()
	{
		if (!rewiredControllerAvailable && ReInput.controllers.GetAnyButton())
		{
			rewiredControllerAvailable = true;
		}
		if (!frameRan)
		{
			RunFrame();
		}
	}

	private void RunFrame()
	{
		if (steamInputActive)
		{
			SteamInput.RunFrame();
			steamControllerCount = SteamInput.GetConnectedControllers(inputHandle);
			UpdateSteamInputHeldStatus();
			if (doubleRun)
			{
				UpdateSteamInputHeldStatus();
			}
			frameRan = true;
			doubleRun = false;
		}
	}

	private void UpdateSteamInputHeldStatus()
	{
		foreach (KeyValuePair<string, DigitalInputData> steamDigitalInput in steamDigitalInputs)
		{
			for (int i = 0; i < steamControllerCount; i++)
			{
				_currentInputHandle = inputHandle[i];
				_digitalActionData = SteamInput.GetDigitalActionData(_currentInputHandle, steamDigitalInput.Value.handle);
				if (_digitalActionData.bState > 0)
				{
					steamDigitalInput.Value.firstFrame[i] = !steamDigitalInput.Value.active[i];
					steamDigitalInput.Value.active[i] = true;
				}
				else
				{
					steamDigitalInput.Value.active[i] = false;
					steamDigitalInput.Value.firstFrame[i] = false;
				}
			}
		}
	}

	public bool GetDigitalInput(string id, bool onDown)
	{
		if (!inputFrozen && !frameStopped)
		{
			if (steamInputActive)
			{
				if (!frameRan)
				{
					RunFrame();
				}
				for (int i = 0; i < steamControllerCount; i++)
				{
					if (steamDigitalInputs.TryGetValue(id, out _digitalDictionaryResult))
					{
						if ((_digitalDictionaryResult.active[i] && !onDown) || _digitalDictionaryResult.firstFrame[i])
						{
							lastUsedInputHandle = inputHandle[i];
							return true;
						}
					}
					else
					{
						Debug.LogWarning("SteamInput handle for ID " + id + " was not found.");
					}
				}
			}
			Player player = GetReInput();
			if (player == null)
			{
				return false;
			}
			if (onDown)
			{
				return player.GetButtonDown(id);
			}
			return player.GetButton(id);
		}
		return false;
	}

	public bool AnyButton(bool onDown)
	{
		if (!inputFrozen && !frameStopped)
		{
			if (onDown)
			{
				return ReInput.controllers.GetAnyButtonDown();
			}
			return ReInput.controllers.GetAnyButton();
		}
		return false;
	}

	public void GetAnalogInput(AnalogInputData inputData, out Vector2 analog, out Vector2 delta)
	{
		GetAnalogInput(inputData, out analog, out delta, 1f);
	}

	public void GetAnalogInput(AnalogInputData inputData, out Vector2 analog, out Vector2 delta, float steamDeltaAdjustment)
	{
		_analogOut.x = 0f;
		_analogOut.y = 0f;
		_deltaOut.x = 0f;
		_deltaOut.y = 0f;
		if (!inputFrozen && !frameStopped)
		{
			if (steamInputActive)
			{
				if (!frameRan)
				{
					RunFrame();
				}
				analogInputExists = steamAnalogInputs.TryGetValue(inputData.steamAnalogId, out _analogDictionaryResult);
				absInputExists = steamAnalogInputs.TryGetValue(inputData.steamDeltaId, out _deltaDictionaryResult);
				if (analogInputExists || absInputExists)
				{
					for (int i = 0; i < steamControllerCount; i++)
					{
						_currentInputHandle = inputHandle[i];
						if (analogInputExists)
						{
							_analogActionData = SteamInput.GetAnalogActionData(_currentInputHandle, _analogDictionaryResult);
							_analogOut.x += _analogActionData.x;
							_analogOut.y += _analogActionData.y;
						}
						if (absInputExists)
						{
							_analogActionData = SteamInput.GetAnalogActionData(_currentInputHandle, _deltaDictionaryResult);
							_deltaOut.x += _analogActionData.x * steamDeltaAdjustment;
							_deltaOut.y += (0f - _analogActionData.y) * steamDeltaAdjustment;
						}
					}
				}
			}
			Player player = GetReInput();
			if (player != null)
			{
				if (inputData.xAnalogId.Length > 0)
				{
					_analogOut.x += player.GetAxis(inputData.xAnalogId);
					_analogOut.y += player.GetAxis(inputData.yAnalogId);
				}
				if (inputData.xDeltaId.Length > 0)
				{
					_deltaOut.x += player.GetAxis(inputData.xDeltaId);
					_deltaOut.y += player.GetAxis(inputData.yDeltaId);
				}
			}
			if (_analogOut.magnitude > 1f)
			{
				_analogOut.Normalize();
			}
		}
		analog = _analogOut;
		delta = _deltaOut;
	}

	public string GetInputButtonName(string id)
	{
		if (steamInputActive && steamDigitalInputs.TryGetValue(id, out _digitalDictionaryResult))
		{
			for (int i = 0; i < steamControllerCount; i++)
			{
				_currentInputHandle = inputHandle[i];
				if (SteamInput.GetDigitalActionOrigins(_currentInputHandle, SteamInput.GetActionSetHandle(currentActionSetId), _digitalDictionaryResult.handle, _steamInputOrigins) > 0)
				{
					return SteamInput.GetStringForActionOrigin(_steamInputOrigins[0]);
				}
			}
		}
		ControllerType[] array = typeOrder;
		foreach (ControllerType controllerType in array)
		{
			foreach (ActionElementMap item in GetReInput()?.controllers.maps.ButtonMapsWithAction(id, skipDisabledMaps: true))
			{
				if (item.controllerMap.controllerType == controllerType)
				{
					return item.elementIdentifierName;
				}
			}
		}
		Player player = GetReInput();
		if (player == null)
		{
			return string.Empty;
		}
		return player.controllers.maps.GetFirstElementMapWithAction(id, skipDisabledMaps: true).elementIdentifierName;
	}

	public void ActivateActionSet(string id)
	{
		currentActionSetId = id;
		if (steamInputActive)
		{
			for (int i = 0; i < steamControllerCount; i++)
			{
				_currentInputHandle = inputHandle[i];
				SteamInput.ActivateActionSet(_currentInputHandle, SteamInput.GetActionSetHandle(id));
			}
			RunFrame();
			doubleRun = true;
		}
	}

	public void FreezeInput(bool freeze)
	{
		inputFrozen = freeze;
	}

	public void StopFrame()
	{
		frameStopped = true;
	}

	public void Rumble(float speed, float duration, float leftStrength, float rightStrength)
	{
		if (!Singleton<PlayerFileManager>.Instance.rumble)
		{
			return;
		}
		if (steamInputActive)
		{
			for (int i = 0; i < steamControllerCount; i++)
			{
				_currentInputHandle = inputHandle[i];
				SteamInput.TriggerVibration(_currentInputHandle, (ushort)(Mathf.Clamp(speed * leftStrength, 0f, 1f) * 65535f), (ushort)(Mathf.Clamp(speed * rightStrength, 0f, 1f) * 65535f));
			}
			if (rumbleStopperRunning)
			{
				StopCoroutine(rumbleStopper);
			}
			rumbleTime = duration;
			rumbleStopperRunning = true;
			rumbleStopper = RumbleStopper();
			StartCoroutine(rumbleStopper);
		}
		else
		{
			Player player = GetReInput();
			if (player != null)
			{
				player.SetVibration(0, speed * leftStrength, duration);
				player.SetVibration(1, speed * rightStrength, duration);
			}
		}
	}

	public void Rumble(float speed, float duration)
	{
		Rumble(speed, duration, 1f, 1f);
	}

	public void Rumble(float speed, float duration, float signedAngle)
	{
		Rumble(speed, duration, Mathf.Clamp(Mathf.Sin((float)Math.PI / 180f * signedAngle) + 1f, 0f, 1f), Mathf.Clamp(0f - Mathf.Sin((float)Math.PI / 180f * signedAngle) + 1f, 0f, 1f));
	}

	private IEnumerator RumbleStopper()
	{
		while (rumbleTime > 0f)
		{
			rumbleTime -= Time.unscaledDeltaTime;
			yield return null;
		}
		if (steamInputActive)
		{
			for (int i = 0; i < steamControllerCount; i++)
			{
				_currentInputHandle = inputHandle[i];
				SteamInput.TriggerVibration(_currentInputHandle, 0, 0);
			}
		}
		rumbleStopperRunning = false;
	}

	public void SetColor(Color color)
	{
		if (steamInputActive)
		{
			for (int i = 0; i < steamControllerCount; i++)
			{
				_currentInputHandle = inputHandle[i];
				SteamInput.SetLEDColor(_currentInputHandle, (byte)(color.r * 255f), (byte)(color.g * 255f), (byte)(color.b * 255f), 0u);
			}
		}
	}

	public void ResetControlMaps()
	{
		Player player = GetReInput();
		if (player == null)
		{
			return;
		}
		player.controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
		player.controllers.maps.LoadDefaultMaps(ControllerType.Keyboard);
		player.controllers.maps.LoadDefaultMaps(ControllerType.Mouse);
	}

	private void LateUpdate()
	{
		frameRan = false;
		frameStopped = false;
	}

	private void FillSteamInputDictionary()
	{
		steamDigitalInputs.Add("Run", new DigitalInputData(SteamInput.GetDigitalActionHandle("Run")));
		steamDigitalInputs.Add("Interact", new DigitalInputData(SteamInput.GetDigitalActionHandle("Interact")));
		steamDigitalInputs.Add("LookBack", new DigitalInputData(SteamInput.GetDigitalActionHandle("LookBack")));
		steamDigitalInputs.Add("UseItem", new DigitalInputData(SteamInput.GetDigitalActionHandle("UseItem")));
		steamDigitalInputs.Add("ItemRight", new DigitalInputData(SteamInput.GetDigitalActionHandle("ItemRight")));
		steamDigitalInputs.Add("ItemLeft", new DigitalInputData(SteamInput.GetDigitalActionHandle("ItemLeft")));
		steamDigitalInputs.Add("Item1", new DigitalInputData(SteamInput.GetDigitalActionHandle("Item1")));
		steamDigitalInputs.Add("Item2", new DigitalInputData(SteamInput.GetDigitalActionHandle("Item2")));
		steamDigitalInputs.Add("Item3", new DigitalInputData(SteamInput.GetDigitalActionHandle("Item3")));
		steamDigitalInputs.Add("Pause", new DigitalInputData(SteamInput.GetDigitalActionHandle("Pause")));
		steamDigitalInputs.Add("MouseSubmit", new DigitalInputData(SteamInput.GetDigitalActionHandle("Click")));
		steamDigitalInputs.Add("MouseBoost", new DigitalInputData(SteamInput.GetDigitalActionHandle("MouseBoost")));
		steamAnalogInputs.Add("Movement", SteamInput.GetAnalogActionHandle("Movement"));
		steamAnalogInputs.Add("CameraAnalog", SteamInput.GetAnalogActionHandle("CameraAnalog"));
		steamAnalogInputs.Add("CameraDelta", SteamInput.GetAnalogActionHandle("CameraDelta"));
		steamAnalogInputs.Add("ItemAxis", SteamInput.GetAnalogActionHandle("ItemAxis"));
		steamAnalogInputs.Add("CursorAnalog", SteamInput.GetAnalogActionHandle("CursorAnalog"));
		steamAnalogInputs.Add("CursorDelta", SteamInput.GetAnalogActionHandle("CursorDelta"));
	}

	private void OnDestroy()
	{
		if (steamInputActive)
		{
			for (int i = 0; i < steamControllerCount; i++)
			{
				_currentInputHandle = inputHandle[i];
				SteamInput.TriggerVibration(_currentInputHandle, 0, 0);
			}
		}
	}
}
