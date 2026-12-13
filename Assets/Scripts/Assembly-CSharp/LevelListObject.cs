using UnityEngine;

[CreateAssetMenu(fileName = "Level List", menuName = "Custom Assets/Level List Object", order = 11)]
public class LevelListObject : ScriptableObject
{
	public SceneObject[] scenes = new SceneObject[256];
}
