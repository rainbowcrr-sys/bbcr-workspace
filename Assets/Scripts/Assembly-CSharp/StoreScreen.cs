using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoreScreen : MonoBehaviour
{
	[SerializeField]
	private ItemObject defaultItem;

	[SerializeField]
	private Image[] forSaleImage = new Image[6];

	[SerializeField]
	private Image[] inventoryImage = new Image[12];

	[SerializeField]
	private Image draggedItemImage;

	[SerializeField]
	private ItemObject[] defaultItems = new ItemObject[0];

	private ItemObject[] itemForSale = new ItemObject[6];

	private ItemObject[] inventory = new ItemObject[12];

	[SerializeField]
	private TMP_Text[] itemPrice = new TMP_Text[6];

	[SerializeField]
	private TMP_Text mapPriceText;

	[SerializeField]
	private TMP_Text banPriceText;

	[SerializeField]
	private TMP_Text itemDescription;

	[SerializeField]
	private TMP_Text totalPoints;

	[SerializeField]
	private GameObject[] forSaleHotSpots = new GameObject[6];

	[SerializeField]
	private GameObject[] counterHotSpots = new GameObject[6];

	[SerializeField]
	private GameObject mapHotSpot;

	[SerializeField]
	private GameObject banHotSpot;

	[SerializeField]
	private GameObject exitConfirm;

	[SerializeField]
	private ElevatorScreen elevatorScreen;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audCough;

	[SerializeField]
	private SoundObject audJonIntro;

	[SerializeField]
	private SoundObject audExpelInfo;

	[SerializeField]
	private SoundObject audMapInfo;

	[SerializeField]
	private SoundObject[] audBuy = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audLeaveHappy = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audLeaveSad = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audMapFilled = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audExpel = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audUnafforable = new SoundObject[0];

	[SerializeField]
	private SoundObject[] audIntroP2;

	private float coughChanceDelay;

	private int ytps;

	private int pointsSpent;

	private int slotDragging;

	private int mapPrice;

	private int banPrice;

	private bool[] itemPurchased = new bool[8];

	private bool dragging;

	private bool purchaseMade;

	private void Start()
	{
		for (int i = 0; i < itemForSale.Length; i++)
		{
			if (i < defaultItems.Length)
			{
				forSaleImage[i].sprite = defaultItems[i].itemSpriteSmall;
				itemPrice[i].text = defaultItems[i].price.ToString();
				itemForSale[i] = defaultItems[i];
			}
			else if (Singleton<BaseGameManager>.Instance != null && i < Singleton<BaseGameManager>.Instance.levelObject.totalShopItems)
			{
				ItemObject[] array = itemForSale;
				int num = i;
				WeightedSelection<ItemObject>[] shopItems = Singleton<BaseGameManager>.Instance.levelObject.shopItems;
				array[num] = WeightedSelection<ItemObject>.RandomSelection(shopItems);
				forSaleImage[i].sprite = itemForSale[i].itemSpriteSmall;
				itemPrice[i].text = itemForSale[i].price.ToString();
			}
			else
			{
				forSaleImage[i].sprite = defaultItem.itemSpriteSmall;
				itemPrice[i].text = "";
				itemForSale[i] = defaultItem;
				forSaleHotSpots[i].SetActive(value: false);
			}
		}
		if (Singleton<CoreGameManager>.Instance == null || Singleton<CoreGameManager>.Instance.GetPlayer(0) == null)
		{
			for (int j = 0; j < inventory.Length; j++)
			{
				inventory[j] = defaultItem;
			}
		}
		else
		{
			for (int k = 0; k < inventory.Length; k++)
			{
				if (k < Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.items.Length)
				{
					inventory[k] = Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.items[k];
					inventoryImage[k].sprite = inventory[k].itemSpriteSmall;
				}
				else
				{
					inventory[k] = defaultItem;
				}
			}
		}
		if (Singleton<CoreGameManager>.Instance != null)
		{
			mapPrice = Singleton<BaseGameManager>.Instance.levelObject.mapPrice;
			mapPriceText.text = mapPrice.ToString();
			ytps = Singleton<CoreGameManager>.Instance.GetPoints(0);
			totalPoints.text = ytps.ToString();
		}
		else
		{
			mapPrice = 300;
			mapPriceText.text = mapPrice.ToString();
			ytps = 500;
			totalPoints.text = ytps.ToString();
		}
		audMan.QueueAudio(audJonIntro);
		audMan.QueueRandomAudio(audIntroP2);
		StandardDescription();
		audMan.audioDevice.ignoreListenerPause = true;
	}

	private void Update()
	{
		if (coughChanceDelay <= 0f)
		{
			if (Random.Range(0, 40000) == 0)
			{
				audMan.PlaySingle(audCough);
			}
			coughChanceDelay = 0.01666667f;
		}
		coughChanceDelay -= Time.unscaledDeltaTime;
		if (dragging)
		{
			draggedItemImage.transform.localPosition = CursorController.Instance.LocalPosition;
			InventoryDescription(slotDragging);
		}
	}

	public void UpdateDescription(int val)
	{
		if (dragging)
		{
			return;
		}
		if (val <= 5)
		{
			itemDescription.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(itemForSale[val].descKey);
			return;
		}
		switch (val)
		{
		case 6:
			itemDescription.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Desc_MapFill");
			if (!audMan.IsPlaying)
			{
				audMan.QueueAudio(audMapInfo);
			}
			break;
		case 7:
			itemDescription.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Desc_Suspend");
			break;
		}
	}

	public void InventoryDescription(int val)
	{
		if (!dragging)
		{
			itemDescription.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(inventory[val].descKey);
		}
	}

	public void StandardDescription()
	{
		if (!dragging)
		{
			itemDescription.text = Singleton<LocalizationManager>.Instance.GetLocalizedText("Desc_Store");
		}
	}

	public void BuyItem(int val)
	{
		if (val <= 5)
		{
			if (!itemPurchased[val] && ytps >= itemForSale[val].price)
			{
				itemPurchased[val] = true;
				ytps -= itemForSale[val].price;
				pointsSpent += itemForSale[val].price;
				totalPoints.text = ytps.ToString();
				forSaleImage[val].gameObject.SetActive(value: false);
				forSaleHotSpots[val].SetActive(value: false);
				itemPrice[val].text = "SOLD";
				itemPrice[val].color = Color.red;
				for (int i = 0; i < inventory.Length; i++)
				{
					if (i != 5 && inventory[i].itemType == Items.None)
					{
						inventory[i] = itemForSale[val];
						inventoryImage[i].sprite = inventory[i].itemSpriteSmall;
						if (i > 5)
						{
							counterHotSpots[i - 6].SetActive(value: true);
							inventoryImage[i].gameObject.SetActive(value: true);
						}
						break;
					}
				}
				purchaseMade = true;
				if (!audMan.QueuedUp)
				{
					audMan.QueueRandomAudio(audBuy);
				}
				StandardDescription();
			}
			else if (!audMan.QueuedUp)
			{
				audMan.QueueRandomAudio(audUnafforable);
			}
		}
		else
		{
			if (val != 6)
			{
				return;
			}
			if (!itemPurchased[val] && ytps >= mapPrice)
			{
				itemPurchased[val] = true;
				ytps -= mapPrice;
				pointsSpent += mapPrice;
				totalPoints.text = ytps.ToString();
				mapHotSpot.SetActive(value: false);
				mapPriceText.text = "SOLD";
				mapPriceText.color = Color.red;
				Singleton<BaseGameManager>.Instance.CompleteMapOnReady();
				purchaseMade = true;
				if (!audMan.QueuedUp)
				{
					audMan.QueueRandomAudio(audMapFilled);
				}
				StandardDescription();
			}
			else if (!audMan.QueuedUp)
			{
				audMan.QueueRandomAudio(audUnafforable);
			}
		}
	}

	public void ClickInventory(int val)
	{
		if (!dragging)
		{
			if (inventory[val].itemType != Items.None)
			{
				slotDragging = val;
				draggedItemImage.sprite = inventory[val].itemSpriteSmall;
				draggedItemImage.gameObject.SetActive(value: true);
				dragging = true;
				inventoryImage[val].sprite = defaultItem.itemSpriteSmall;
			}
		}
		else
		{
			ItemObject itemObject = inventory[slotDragging];
			inventory[slotDragging] = inventory[val];
			inventoryImage[slotDragging].sprite = inventory[val].itemSpriteSmall;
			inventory[val] = itemObject;
			inventoryImage[val].sprite = itemObject.itemSpriteSmall;
			draggedItemImage.gameObject.SetActive(value: false);
			dragging = false;
		}
	}

	public void TryExit()
	{
		bool flag = false;
		for (int i = 6; i < inventory.Length; i++)
		{
			if (inventory[i].itemType != Items.None)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			exitConfirm.SetActive(value: true);
		}
		else
		{
			Exit();
		}
	}

	public void Exit()
	{
		if (purchaseMade)
		{
			audMan.QueueRandomAudio(audLeaveHappy);
		}
		else
		{
			audMan.QueueRandomAudio(audLeaveSad);
		}
		if (Singleton<CoreGameManager>.Instance.GetPlayer(0) != null)
		{
			for (int i = 0; i < Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.items.Length; i++)
			{
				Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.items[i] = inventory[i];
			}
			Singleton<CoreGameManager>.Instance.GetPlayer(0).itm.UpdateItems();
			Singleton<CoreGameManager>.Instance.BackupPlayers();
			Singleton<CoreGameManager>.Instance.AddPoints(pointsSpent * -1, 0, playAnimation: false);
		}
		Object.Destroy(CursorController.Instance.gameObject);
		StartCoroutine(WaitForAudio());
	}

	private void CloseStore()
	{
		if (elevatorScreen != null)
		{
			Singleton<GlobalCam>.Instance.Transition(UiTransition.Dither, 0.01666667f);
			elevatorScreen.ExitShop();
			elevatorScreen.Canvas.gameObject.SetActive(value: true);
			base.gameObject.SetActive(value: false);
		}
	}

	private IEnumerator WaitForAudio()
	{
		yield return null;
		while (audMan.IsPlaying)
		{
			yield return null;
		}
		float delay = 0.5f;
		while (delay > 0f)
		{
			delay -= Time.unscaledDeltaTime;
			yield return null;
		}
		CloseStore();
	}
}
