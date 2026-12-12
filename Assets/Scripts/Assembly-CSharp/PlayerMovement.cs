using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
	public PlayerManager pm;

	public CharacterController cc;

	public ActivityModifier am;

	public AnalogInputData movementAnalogData;

	public AnalogInputData cameraAnalogData;

	private Vector3 _position;

	private Vector3 _addend;

	private Vector3 _rotation;

	private Vector3 previousPosition;

	private Vector3 _moveX;

	private Vector3 _moveZ;

	private Vector2 _absoluteVector;

	private Vector2 _deltaVector;

	public float walkSpeed;

	public float runSpeed;

	public float stamina;

	public float staminaDrop;

	public float staminaRise;

	public float staminaMax;

	public float height;

	public float realVelocity;

	public float frameVelocity;

	private float sensitivity;

	public bool addendImmune;

	private bool running;

	public float RealVelocity => realVelocity;

	private void Start()
	{
		stamina = staminaMax;
	}

	private void Update()
	{
		realVelocity = (base.transform.position - previousPosition).magnitude / Time.deltaTime;
		frameVelocity = (base.transform.position - previousPosition).magnitude;
		previousPosition = base.transform.position;
		if (!Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			running = Singleton<InputManager>.Instance.GetDigitalInput("Run", onDown: false);
		}
		else
		{
			running = Singleton<CoreGameManager>.Instance.authenticScreen.LeverOn;
		}
		MouseMove();
		PlayerMove();
	}

	private void MouseMove()
	{
		Quaternion rotation = base.transform.rotation;
		float num = 0f;
		int num2 = 1;
		if (pm.reversed)
		{
			num2 = -1;
		}
		if (!Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			Singleton<InputManager>.Instance.GetAnalogInput(cameraAnalogData, out _absoluteVector, out _deltaVector, 0.1f);
		}
		else
		{
			Singleton<InputManager>.Instance.GetAnalogInput(movementAnalogData, out _absoluteVector, out _deltaVector, 0.1f);
			_deltaVector.x = 0f;
			_deltaVector.y = 0f;
		}
		num = _deltaVector.x * (float)num2 * Singleton<PlayerFileManager>.Instance.mouseCameraSensitivity + _absoluteVector.x * Time.deltaTime * Singleton<PlayerFileManager>.Instance.controllerCameraSensitivity * (float)num2;
		_rotation = Vector3.zero;
		_rotation.y = num * Time.timeScale * pm.PlayerTimeScale;
		rotation.eulerAngles += _rotation;
		base.transform.rotation = rotation;
	}

	private void PlayerMove()
	{
		_position = base.transform.position;
		_position.y = height;
		base.transform.position = _position;
		float num = walkSpeed;
		if ((stamina > 0f) & running)
		{
			num = runSpeed;
		}
		int num2 = 1;
		if (pm.reversed)
		{
			num2 = -1;
		}
		if (!pm.hidden)
		{
			Singleton<InputManager>.Instance.GetAnalogInput(movementAnalogData, out _absoluteVector, out _deltaVector);
			_moveX = base.transform.right * _absoluteVector.x * num2;
			_moveZ = base.transform.forward * _absoluteVector.y;
			if (Singleton<PlayerFileManager>.Instance.authenticMode)
			{
				_moveX = Vector3.zero;
			}
		}
		else
		{
			_moveX = Vector3.zero;
			_moveZ = Vector3.zero;
		}
		if (Singleton<PlayerFileManager>.Instance.analogMovement & (num == walkSpeed))
		{
			sensitivity = Mathf.Clamp((_moveX + _moveZ).magnitude, 0f, 1f);
		}
		else
		{
			sensitivity = 1f;
		}
		if (!addendImmune && !pm.hidden)
		{
			_addend = am.Addend;
		}
		else
		{
			_addend = Vector3.zero;
		}
		cc.Move((_moveX + _moveZ).normalized * num * sensitivity * am.Multiplier * Time.deltaTime * pm.PlayerTimeScale + _addend);
		StaminaUpdate(((_moveX + _moveZ).normalized * num * sensitivity).magnitude);
	}

	public void StaminaUpdate(float unmodifiedSpeed)
	{
		if (unmodifiedSpeed > cc.minMoveDistance && cc.velocity.magnitude > 0f)
		{
			if (running)
			{
				stamina = Mathf.Max(stamina - staminaDrop * Time.deltaTime * pm.PlayerTimeScale, 0f);
				if (stamina > 0f)
				{
					pm.RuleBreak("Running", 0.1f);
				}
			}
		}
		else if (stamina < staminaMax)
		{
			stamina += staminaRise * Time.deltaTime * pm.PlayerTimeScale;
			if (stamina > staminaMax)
			{
				stamina = staminaMax;
			}
		}
		Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).SetStaminaBar(stamina / staminaMax);
	}

	public void AddStamina(float value, bool limited)
	{
		if (limited)
		{
			if (stamina + value > staminaMax)
			{
				stamina += Mathf.Max(0f, staminaMax - stamina);
			}
			else
			{
				stamina += value;
			}
		}
		else
		{
			stamina += value;
		}
	}
}
