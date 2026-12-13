using UnityEngine;
using UnityEngine.UI;

public class AuthenticScreenManager : MonoBehaviour
{
	[SerializeField]
	private Image leverImage;

	[SerializeField]
	private Sprite leverOffSprite;

	[SerializeField]
	private Sprite leverOnSprite;

	private bool leverOn;

	public bool LeverOn => leverOn;

	public void ToggleLever()
	{
		leverOn = !leverOn;
		if (leverOn)
		{
			leverImage.sprite = leverOnSprite;
		}
		else
		{
			leverImage.sprite = leverOffSprite;
		}
	}

	public void UseItem(int item)
	{
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.selectedItem = item;
		Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.UseItem();
	}
}
