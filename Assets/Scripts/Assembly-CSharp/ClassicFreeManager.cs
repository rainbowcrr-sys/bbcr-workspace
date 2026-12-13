using System.Collections.Generic;
using UnityEngine;

public class ClassicFreeManager : ClassicBaseManager
{
	[SerializeField]
	private MirrorMode mirrorMode;

	[SerializeField]
	private float lanternStrength = 6f;

	[SerializeField]
	private Color lanternColor = Color.white;

	[SerializeField]
	private LanternMode lanternMode;

	[SerializeField]
	private Ambience ambience;

	[SerializeField]
	private Sprite presentSprite;

	[SerializeField]
	private bool partyStyle;

	public override void Initialize()
	{
		base.Initialize();
		if (ec.GetBaldi() != null)
		{
			ec.GetBaldi().Despawn();
		}
		if (Singleton<CoreGameManager>.Instance.lightsOut)
		{
			lanternMode.Initialize(ec);
			lanternMode.AddSource(Singleton<CoreGameManager>.Instance.GetPlayer(0).transform, lanternStrength, lanternColor);
		}
		if (Singleton<CoreGameManager>.Instance.mirrorMode)
		{
			mirrorMode.Initialize();
		}
		ambience.Initialize(ec);
		foreach (ClassicSwingDoor allClassicDoor in ClassicSwingDoor.allClassicDoors)
		{
			allClassicDoor.Unlock();
		}
		if (!partyStyle)
		{
			return;
		}
		List<Vector3> list = new List<Vector3>();
		List<Transform> list2 = new List<Transform>();
		foreach (Pickup item in ec.items)
		{
			item.itemSprite.sprite = presentSprite;
			list2.Add(item.transform);
			list.Add(item.transform.position);
		}
		while (list.Count > 0 && list2.Count > 0)
		{
			int index = Random.Range(0, list2.Count);
			int index2 = Random.Range(0, list.Count);
			list2[index].position = list[index2];
			list2.RemoveAt(index);
			list.RemoveAt(index2);
		}
	}

	public override void CollectNotebook(Notebook notebook)
	{
		base.CollectNotebook(notebook);
		if (ec.GetBaldi() != null)
		{
			ec.GetBaldi().Despawn();
		}
	}

	protected override void AllNotebooks()
	{
		Singleton<MusicManager>.Instance.PlayMidi("Level_1_End", loop: true);
		Singleton<MusicManager>.Instance.SetSpeed(0.6f);
		Singleton<MusicManager>.Instance.SetTranspose(-6);
	}
}
