using UnityEngine;

public class DebugMenu : MonoBehaviour
{
	private float initialSpeed;

	public void ToggleInvincible(MenuToggle toggle)
	{
		Singleton<CoreGameManager>.Instance.GetPlayer(0).invincible = toggle.Value;
	}

	public void ToggleNoClip(MenuToggle toggle)
	{
		if (toggle.Value)
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(0).gameObject.layer = 12;
		}
		else
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(0).gameObject.layer = 16;
		}
	}

	public void ToggleSuperSpeed(MenuToggle toggle)
	{
		if (toggle.Value)
		{
			initialSpeed = Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed;
			Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed = 100f;
		}
		else
		{
			Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.walkSpeed = initialSpeed;
		}
	}

	public void ToggleUnlimited(MenuToggle toggle)
	{
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.unlimited = toggle.Value;
	}

	public void AddItem(ItemObject item)
	{
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.AddItem(item);
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.IncreaseItemSelection();
	}
}
