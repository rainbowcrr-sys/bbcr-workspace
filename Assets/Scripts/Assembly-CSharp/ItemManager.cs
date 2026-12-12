using UnityEngine;

public class ItemManager : MonoBehaviour
{
	public PlayerManager pm;

	public ItemObject[] items = new ItemObject[6];

	public ItemObject nothing;

	public AnalogInputData itemAnalogData;

	private Vector2 _absoluteVector;

	private Vector2 _deltaVector;

	private float scrollVal;

	public int selectedItem;

	public int maxItem;

	public bool unlimited;

	public bool disabled;

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
		for (int i = 0; i < items.Length; i++)
		{
			if (items[i] == null)
			{
				items[i] = nothing;
			}
		}
		UpdateSelect();
	}

	private void Update()
	{
		if (Time.timeScale != 0f)
		{
			Singleton<InputManager>.Instance.GetAnalogInput(itemAnalogData, out _absoluteVector, out _deltaVector, 0.05f);
			if (Mathf.Sign(scrollVal) != Mathf.Sign(_deltaVector.x))
			{
				scrollVal = 0f;
			}
			scrollVal += _deltaVector.x;
			if (scrollVal > 0.25f || Singleton<InputManager>.Instance.GetDigitalInput("ItemRight", onDown: true))
			{
				IncreaseItemSelection();
				scrollVal = 0f;
			}
			else if (scrollVal < -0.25f || Singleton<InputManager>.Instance.GetDigitalInput("ItemLeft", onDown: true))
			{
				DecreaseItemSelection();
				scrollVal = 0f;
			}
			if (Singleton<InputManager>.Instance.GetDigitalInput("UseItem", onDown: true) && !Singleton<PlayerFileManager>.Instance.authenticMode && !disabled)
			{
				UseItem();
			}
			if (Singleton<InputManager>.Instance.GetDigitalInput("Item1", onDown: true))
			{
				selectedItem = 0;
				UpdateSelect();
			}
			else if (Singleton<InputManager>.Instance.GetDigitalInput("Item2", onDown: true))
			{
				selectedItem = 1;
				UpdateSelect();
			}
			else if (Singleton<InputManager>.Instance.GetDigitalInput("Item3", onDown: true))
			{
				selectedItem = 2;
				UpdateSelect();
			}
		}
	}

	public void IncreaseItemSelection()
	{
		selectedItem++;
		if (selectedItem > maxItem)
		{
			selectedItem = 0;
		}
		UpdateSelect();
	}

	private void DecreaseItemSelection()
	{
		selectedItem--;
		if (selectedItem < 0)
		{
			selectedItem = maxItem;
		}
		UpdateSelect();
	}

	private void UpdateSelect()
	{
		Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).SetItemSelect(selectedItem, items[selectedItem].nameKey);
	}

	public void UpdateItems()
	{
		for (int i = 0; i <= maxItem; i++)
		{
			Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).UpdateItemIcon(i, items[i].itemSpriteSmall);
		}
	}

	public void AddItem(ItemObject item, Pickup pickup)
	{
		if (InventoryFull())
		{
			pickup.AssignItem(items[selectedItem]);
		}
		AddItem(item);
	}

	public void AddItem(ItemObject item)
	{
		int num = 0;
		if (items[selectedItem].itemType == Items.None)
		{
			items[selectedItem] = item;
			num = selectedItem;
		}
		else
		{
			bool flag = false;
			for (int i = 0; i <= maxItem; i++)
			{
				if (items[i].itemType == Items.None)
				{
					items[i] = item;
					flag = true;
					num = i;
					break;
				}
			}
			if (!flag)
			{
				items[selectedItem] = item;
				num = selectedItem;
			}
		}
		Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).UpdateItemIcon(num, items[num].itemSpriteSmall);
		UpdateSelect();
	}

	public void SetItem(ItemObject item, int slot)
	{
		items[slot] = item;
		Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).UpdateItemIcon(slot, items[slot].itemSpriteSmall);
		UpdateSelect();
	}

	public void UseItem()
	{
		if (Object.Instantiate(items[selectedItem].item).Use(pm) && !unlimited)
		{
			RemoveItem(selectedItem);
			NullNPC.timeSinceExcitingThing = 0f;
		}
	}

	public void RemoveItem(int val)
	{
		items[val] = nothing;
		Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).UpdateItemIcon(val, nothing.itemSpriteSmall);
		UpdateSelect();
	}

	public void ClearItems()
	{
		for (int i = 0; i < items.Length; i++)
		{
			items[i] = nothing;
			Singleton<CoreGameManager>.Instance.GetHud(pm.playerNumber).UpdateItemIcon(i, nothing.itemSpriteSmall);
		}
		UpdateSelect();
	}

	public void RemoveRandomItem()
	{
		if (HasItem())
		{
			int num = Random.Range(0, maxItem + 1);
			while (items[num] == nothing)
			{
				num = Random.Range(0, maxItem + 1);
			}
			RemoveItem(num);
		}
	}

	public bool HasItem()
	{
		ItemObject[] array = items;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != nothing)
			{
				return true;
			}
		}
		return false;
	}

	public bool Has(Items desiredItem)
	{
		for (int i = 0; i <= maxItem; i++)
		{
			if (items[i].itemType == desiredItem)
			{
				return true;
			}
		}
		return false;
	}

	public bool InventoryFull()
	{
		for (int i = 0; i <= maxItem; i++)
		{
			if (items[i].itemType == Items.None)
			{
				return false;
			}
		}
		return true;
	}

	public void Remove(Items itemToRemove)
	{
		for (int i = 0; i <= maxItem; i++)
		{
			if (items[i].itemType == itemToRemove)
			{
				RemoveItem(i);
				break;
			}
		}
	}
}
