using UnityEngine;

public class Pickup : MonoBehaviour, IClickable<int>
{
	public ItemObject item;

	public SpriteRenderer itemSprite;

	public MapIcon iconPre;

	public MapIcon icon;

	private bool survivePickup;

	public void Start()
	{
		itemSprite.sprite = item.itemSpriteLarge;
		base.transform.name = "Item_" + item.itemType;
	}

	public void Clicked(int player)
	{
		survivePickup = false;
		Singleton<CoreGameManager>.Instance.GetPlayer(player).itm.AddItem(item, this);
		if (!survivePickup)
		{
			base.gameObject.SetActive(value: false);
			if (icon != null)
			{
				icon.sprite.enabled = false;
			}
		}
		survivePickup = false;
	}

	public void AssignItem(ItemObject item)
	{
		survivePickup = true;
		this.item = item;
		itemSprite.sprite = item.itemSpriteLarge;
		base.transform.name = "Item_" + item.itemType;
	}
}
