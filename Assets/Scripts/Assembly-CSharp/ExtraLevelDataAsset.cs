using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Extra Level Data Asset", menuName = "Custom Assets/Extra Level Data Asset", order = 7)]
public class ExtraLevelDataAsset : ScriptableObject
{
	public List<NPC> npcsToSpawn = new List<NPC>();

	public List<IntVector2> npcSpawnPoints;

	public List<WeightedNPC> potentialNpcs = new List<WeightedNPC>();

	public WeightedItemObject[] potentialItems = new WeightedItemObject[0];

	public int totalPotentialNpcsToSpawn = 1;

	public Color minLightColor = Color.black;

	public LightMode lightMode = LightMode.Cumulative;

	public float initialEventGap = 30f;

	public float minEventGap = 45f;

	public float maxEventGap = 180f;
}
