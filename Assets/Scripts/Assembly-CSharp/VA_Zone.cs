using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Volumetric Audio/VA Zone")]
public class VA_Zone : MonoBehaviour
{
	[Tooltip("The radius of this zone")]
	public float Radius = 1f;

	[Tooltip("Should the ")]
	public bool DeactivateGameObjects;

	[Tooltip("The speed at which the volume changes")]
	public float VolumeDampening = 10f;

	public float Volume;

	[Tooltip("The audio sources this zone is associated with")]
	public List<VA_AudioSource> AudioSources;

	protected virtual void Update()
	{
		Vector3 position = default;
		if (!VA_Helper.GetListenerPosition(ref position))
		{
			return;
		}
		float target = 0f;
		if (Vector3.Distance(position, base.transform.position) <= Radius)
		{
			target = 1f;
		}
		Volume = VA_Helper.Dampen(Volume, target, VolumeDampening, Time.deltaTime, 0.1f);
		if (AudioSources == null)
		{
			return;
		}
		for (int num = AudioSources.Count - 1; num >= 0; num--)
		{
			VA_AudioSource vA_AudioSource = AudioSources[num];
			if (vA_AudioSource != null)
			{
				vA_AudioSource.Zone = this;
				if (Volume > 0f)
				{
					if (!vA_AudioSource.gameObject.activeSelf)
					{
						vA_AudioSource.gameObject.SetActive(value: true);
					}
					if (!vA_AudioSource.enabled)
					{
						vA_AudioSource.enabled = true;
					}
				}
				else if (DeactivateGameObjects)
				{
					if (vA_AudioSource.gameObject.activeSelf)
					{
						vA_AudioSource.gameObject.SetActive(value: false);
					}
				}
				else if (vA_AudioSource.enabled)
				{
					vA_AudioSource.enabled = false;
				}
			}
		}
	}
}
