using UnityEngine;

public class VA_Material : MonoBehaviour
{
	[Tooltip("The volume multiplier when this material is blocking the VA_AudioSource")]
	[Range(0f, 1f)]
	public float OcclusionVolume = 0.1f;
}
