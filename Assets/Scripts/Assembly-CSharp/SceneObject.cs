using UnityEngine;

[CreateAssetMenu(fileName = "SceneObject", menuName = "Custom Assets/Scene Object", order = 9)]
public class SceneObject : ScriptableObject
{
	public BaseGameManager manager;

	public LevelObject levelObject;

	public LevelAsset levelAsset;

	public ExtraLevelDataAsset extraAsset;

	public LevelDataContainer levelContainer;

	public Cubemap skybox;

	public Color skyboxColor = Color.white;

	public SceneObject nextLevel;

	public string levelTitle = "F0";

	public int levelNo;
}
