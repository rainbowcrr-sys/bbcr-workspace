using UnityEngine;

[CreateAssetMenu(fileName = "LayerMask", menuName = "Custom Assets/Layer Mask", order = 13)]
public class LayerMaskObject : ScriptableObject
{
	public LayerMask mask;

	public bool Contains(int layer)
	{
		return ((int)mask & (1 << layer)) != 0;
	}
}
