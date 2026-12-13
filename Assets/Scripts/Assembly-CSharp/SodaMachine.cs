using System.Collections;
using UnityEngine;

public class SodaMachine : EnvironmentObject, IItemAcceptor
{
	[SerializeField]
	private WeightedItemObject[] potentialItems;

	[SerializeField]
	private ItemObject item;

	[SerializeField]
	private ItemObject requiredItem;

	[SerializeField]
	private MeshRenderer meshRenderer;

	private Material[] _materials = new Material[0];

	[SerializeField]
	private Material outOfStockMat;

	[SerializeField]
	private int usesLeft = 1;

	public void InsertItem(PlayerManager pm, EnvironmentController ec)
	{
		StartCoroutine(Delay(pm));
		usesLeft--;
		if (usesLeft <= 0 && meshRenderer != null)
		{
			_materials = meshRenderer.sharedMaterials;
			_materials[1] = outOfStockMat;
			meshRenderer.sharedMaterials = _materials;
		}
	}

	public bool ItemFits(Items checkItem)
	{
		if (requiredItem.itemType == checkItem)
		{
			return usesLeft > 0;
		}
		return false;
	}

	private IEnumerator Delay(PlayerManager pm)
	{
		yield return null;
		if (potentialItems.Length != 0)
		{
			ItemManager itm = pm.itm;
			WeightedSelection<ItemObject>[] items = potentialItems;
			itm.AddItem(WeightedSelection<ItemObject>.RandomSelection(items));
		}
		else
		{
			pm.itm.AddItem(item);
		}
	}
}
