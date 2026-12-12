using UnityEngine;

[CreateAssetMenu(fileName = "WindowSet", menuName = "Custom Assets/Window Set", order = 5)]
public class WindowObject : ScriptableObject
{
	public Window windowPre;

	public Material mask;

	public Material[] overlay = new Material[2];

	public Material[] open = new Material[2];
}
