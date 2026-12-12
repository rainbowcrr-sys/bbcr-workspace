using UnityEngine;

public class PlayerClick : MonoBehaviour
{
	[SerializeField]
	private LayerMask clickLayers;

	public PlayerManager pm;

	public GameObject clickedThisFrame;

	private Vector3 _cursorPos;

	public float reach;

	public bool seesClickable;

	private Ray _ray;

	private RaycastHit hit;

	private IClickable<int> click;

	public LayerMask ClickLayers => clickLayers;

	private void Update()
	{
		clickedThisFrame = null;
		if (Singleton<PlayerFileManager>.Instance.authenticMode)
		{
			_cursorPos.x = CursorController.Instance.LocalPosition.x - 96f;
			_cursorPos.y = CursorController.Instance.LocalPosition.y + 360f - 72f;
			if (_cursorPos.x < 0f || _cursorPos.x > 288f || _cursorPos.y < 0f || _cursorPos.y > 216f)
			{
				return;
			}
			_ray = Singleton<CoreGameManager>.Instance.GetCamera(0).camCom.ScreenPointToRay(_cursorPos);
		}
		else
		{
			_ray.origin = base.transform.position;
			_ray.direction = Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.forward;
		}
		if (Physics.Raycast(_ray, out hit, reach, clickLayers))
		{
			click = hit.transform.GetComponent<IClickable<int>>();
			if (click != null)
			{
				if (!seesClickable)
				{
					Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).UpdateReticle(active: true);
				}
				seesClickable = true;
				if (Singleton<InputManager>.Instance.GetDigitalInput("Interact", onDown: true) & (Time.timeScale != 0f))
				{
					click.Clicked(pm.playerNumber);
					clickedThisFrame = (click as MonoBehaviour).gameObject;
				}
			}
			else
			{
				if (seesClickable)
				{
					Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).UpdateReticle(active: false);
				}
				seesClickable = false;
			}
		}
		else
		{
			if (seesClickable)
			{
				Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).UpdateReticle(active: false);
			}
			seesClickable = false;
		}
	}
}
