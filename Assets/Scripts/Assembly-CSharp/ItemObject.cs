using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Custom Assets/Item Data Object", order = 2)]
public class ItemObject : ScriptableObject
{
	public Item item;

	public Items itemType;

	public Sprite itemSpriteSmall;

	public Sprite itemSpriteLarge;

	public string nameKey;

	public string descKey;

	public int cost = 25;

	public int price = 50;
}
