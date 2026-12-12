using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Level Data", menuName = "Custom Assets/Level Data Object", order = 3)]
public class LevelObject : ScriptableObject
{
	public LevelObject[] previousLevels = new LevelObject[0];

	[Header("Initial Map Settings")]
	public IntVector2 minSize = new IntVector2(25, 25);

	public IntVector2 maxSize = new IntVector2(100, 100);

	public int minPlots = 5;

	public int maxPlots = 10;

	public int minPlotSize = 5;

	public int outerEdgeBuffer = 5;

	[Header("Hall settings")]
	public int minHallsToRemove = 2;

	public int maxHallsToRemove = 5;

	public int minSideHallsToRemove;

	public int maxSideHallsToRemove = 1;

	public int minReplacementHalls = 2;

	public int maxReplacementHalls = 5;

	public int bridgeTurnChance = 2;

	public int additionTurnChance = 5;

	public int maxHallAttempts = 3;

	public int deadEndBuffer = 6;

	public bool includeBuffers;

	public WeightedMaterial[] hallWallMats;

	public WeightedMaterial[] hallFloorMats;

	public WeightedMaterial[] hallCeilingMats;

	public WeightedTexture2D[] hallWallTexs;

	public WeightedTexture2D[] hallFloorTexs;

	public WeightedTexture2D[] hallCeilingTexs;

	public WeightedTransform[] hallLights;

	public int maxLightDistance = 8;

	public RandomHallBuilder[] standardHallBuilders;

	public int minSpecialBuilders = 2;

	public int maxSpecialBuilders = 5;

	public ObjectBuilder[] forcedSpecialHallBuilders = new ObjectBuilder[0];

	public WeightedObjectBuilder[] specialHallBuilders = new WeightedObjectBuilder[0];

	[Header("Room Settings")]
	public int minClassRooms = 5;

	public int maxClassRooms = 10;

	public int minFacultyRooms = 5;

	public int maxFacultyRooms = 10;

	public int minExtraRooms = 5;

	public int maxExtraRooms = 10;

	public int minOffices = 1;

	public int maxOffices = 1;

	public IntVector2 maxRoomSize;

	public IntVector2 minRoomSize;

	public float centerWeightMultiplier = 25f;

	public float perimeterBase = 4f;

	public float classDistanceWeightExponent = 1.5f;

	public int passThroughChance = 15;

	public WeightedMaterial[] classWallMats;

	public WeightedMaterial[] classFloorMats;

	public WeightedMaterial[] classCeilingMats;

	public WeightedMaterial[] facultyWallMats;

	public WeightedMaterial[] facultyFloorMats;

	public WeightedMaterial[] facultyCeilingMats;

	public WeightedTexture2D[] classWallTexs;

	public WeightedTexture2D[] classFloorTexs;

	public WeightedTexture2D[] classCeilingTexs;

	public WeightedTexture2D[] facultyWallTexs;

	public WeightedTexture2D[] facultyFloorTexs;

	public WeightedTexture2D[] facultyCeilingTexs;

	public WeightedTransform[] classLights;

	public WeightedTransform[] facultyLights;

	public WeightedTransform[] officeLights;

	public WeightedRoomBuilder[] classBuilders;

	public WeightedRoomBuilder[] facultyBuilders;

	public WeightedRoomBuilder[] officeBuilders;

	public StandardDoor classDoorPre;

	public StandardDoor FacultyDoorPre;

	public StandardDoor OfficeDoorPre;

	public StandardDoorMats standardDoorMat;

	public StandardDoorMats classDoorMat;

	public StandardDoorMats facultyDoorMat;

	public StandardDoorMats OfficeDoorMat;

	public StandardDoorMats suppliesDoorMat;

	public int minSpecialRooms = 1;

	public int maxSpecialRooms = 2;

	public WeightedSpecialRoomCreator[] specialRooms;

	public float windowChance = 0.5f;

	[Header("Global Settings")]
	public LightMode lightMode;

	[Range(0f, 100f)]
	public float standardLightChance = 10f;

	public int standardLightStrength = 10;

	public Color standardLightColor = Color.white;

	public Color standardDarkLevel = new Color(32f, 32f, 16f);

	public WeightedNPC[] potentialBaldis;

	public int additionalNPCs = 1;

	public List<WeightedNPC> potentialNPCs;

	public NPC[] forcedNpcs = new NPC[0];

	public float posterChance = 1f;

	public WeightedPosterObject[] posters;

	public WeightedPosterObject[] chalkBoards;

	public WeightedItemObject[] items;

	public int baseRoomItemValue = 25;

	public int minGuaranteedItemValue = 40;

	public int itemChance = 50;

	public int singleEntranceItemVal = 10;

	public int facultyItemVal = 25;

	public int noHallItemVal = 15;

	public int minEvents = 1;

	public int maxEvents = 3;

	public float initialEventGap = 60f;

	public float minEventGap = 60f;

	public float maxEventGap = 210f;

	public List<WeightedRandomEvent> randomEvents = new List<WeightedRandomEvent>();

	public bool fieldTrip;

	public List<WeightedItem> fieldTripItems = new List<WeightedItem>();

	public int exitCount = 1;

	public Elevator[] elevatorPre;

	public int roomBuffer = 3;

	public int hallBuffer = 2;

	public int edgeBuffer = 3;

	[Header("Store and Bonus Settings")]
	public int mapPrice = 250;

	public int totalShopItems = 4;

	public WeightedItemObject[] shopItems;

	public bool finalLevel;

	public float timeBonusLimit;

	public int timeBonusVal = 50;
}
