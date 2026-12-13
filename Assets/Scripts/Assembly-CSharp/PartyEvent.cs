using System;
using System.Collections;
using UnityEngine;

public class PartyEvent : RandomEvent
{
	private RoomController office;

	[SerializeField]
	private Pickup pickupPre;

	private Pickup currentPickup;

	[SerializeField]
	private WeightedItemObject[] potentialItems;

	[SerializeField]
	private ItemObject currentItem;

	[SerializeField]
	private VA_AudioSource partyAudioPre;

	private VA_AudioSource partyAudio;

	[SerializeField]
	private Balloon[] balloon = new Balloon[0];

	public int balloonCount = 5;

	[SerializeField]
	private SoundObject musParty;

	public override void Initialize(EnvironmentController controller, System.Random rng)
	{
		base.Initialize(controller, rng);
		WeightedSelection<ItemObject>[] items = potentialItems;
		currentItem = WeightedSelection<ItemObject>.ControlledRandomSelection(items, rng);
	}

	public override void Begin()
	{
		base.Begin();
		office = ec.offices[crng.Next(0, ec.offices.Count)];
		VA_Box vA_Box = office.functionObject.AddComponent<VA_Box>();
		vA_Box.BoxCollider = office.functionObject.GetComponent<BoxCollider>();
		partyAudio = UnityEngine.Object.Instantiate(partyAudioPre, office.transform);
		partyAudio.Shapes.Add(vA_Box);
		AudioManager component = partyAudio.GetComponent<AudioManager>();
		component.QueueAudio(musParty);
		component.SetLoop(val: true);
		foreach (NPC npc in ec.Npcs)
		{
			if (npc.Navigator.enabled && !npc.Aggroed)
			{
				npc.controlOverride = true;
				npc.Navigator.FindPath(npc.transform.position, office.TileAtIndex(crng.Next(0, office.TileCount)).transform.position);
			}
		}
		currentPickup = UnityEngine.Object.Instantiate(pickupPre);
		if (currentItem != null)
		{
			currentPickup.item = currentItem;
		}
		else
		{
			Pickup pickup = currentPickup;
			WeightedSelection<ItemObject>[] items = potentialItems;
			pickup.item = WeightedSelection<ItemObject>.ControlledRandomSelection(items, new System.Random());
		}
		currentPickup.transform.position = ec.RealRoomMid(office);
		currentPickup.transform.position += Vector3.up * 5f;
		for (int i = 0; i < balloonCount; i++)
		{
			UnityEngine.Object.Instantiate(balloon[UnityEngine.Random.Range(0, balloon.Length)]).Initialize(office);
		}
		StartCoroutine(PlayerLooker());
	}

	public override void End()
	{
		base.End();
		foreach (NPC npc in ec.Npcs)
		{
			if (npc.Navigator.enabled)
			{
				npc.controlOverride = false;
			}
		}
		UnityEngine.Object.Destroy(currentPickup.gameObject);
		UnityEngine.Object.Destroy(partyAudio.gameObject);
	}

	private IEnumerator PlayerLooker()
	{
		while (active)
		{
			foreach (NPC npc in ec.Npcs)
			{
				if (npc.Aggroed)
				{
					npc.controlOverride = false;
				}
			}
			yield return null;
		}
	}
}
