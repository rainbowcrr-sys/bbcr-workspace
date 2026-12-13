using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[ExecuteInEditMode]
[AddComponentMenu("Volumetric Audio/VA Audio Source")]
public class VA_AudioSource : MonoBehaviour
{
	public enum OccludeType
	{
		Raycast = 0,
		RaycastAll = 1
	}

	[Serializable]
	public class OccludeGroup
	{
		public LayerMask Layers;

		[Range(0f, 1f)]
		public float Volume;
	}

	[Tooltip("Should this sound have its position update?")]
	public bool Position = true;

	[Tooltip("The speed at which the sound position changes (0 = instant)")]
	public float PositionDampening;

	[Tooltip("The shapes you want the audio source to emit from")]
	public List<VA_Shape> Shapes;

	[Tooltip("The shapes you want the audio source to be excluded from")]
	public List<VA_VolumetricShape> ExcludedShapes;

	[Tooltip("Should this sound have its Spatial Blend update?")]
	public bool Blend;

	[Tooltip("The distance at which the sound becomes fuly mono")]
	public float BlendMinDistance;

	[Tooltip("The distance at which the sound becomes fuly stereo")]
	public float BlendMaxDistance = 5f;

	[Tooltip("The distribution of the mono to stereo ratio")]
	public AnimationCurve BlendCurve;

	[Tooltip("Should this sound have its volume update?")]
	public bool Volume = true;

	[Tooltip("The base volume of the audio source")]
	[Range(0f, 1f)]
	public float BaseVolume = 1f;

	[Tooltip("The zone this sound is associated with")]
	public VA_Zone Zone;

	[Tooltip("Should the volume fade based on distance?")]
	[FormerlySerializedAs("Volume")]
	public bool Fade;

	[Tooltip("The distance at which the sound fades to maximum volume")]
	[FormerlySerializedAs("VolumeMinDistance")]
	public float FadeMinDistance;

	[Tooltip("The distance at which the sound fades to minimum volume")]
	[FormerlySerializedAs("VolumeMaxDistance")]
	public float FadeMaxDistance = 5f;

	[Tooltip("The distribution of volume based on its scaled distance")]
	[FormerlySerializedAs("VolumeCurve")]
	public AnimationCurve FadeCurve;

	[Tooltip("Should this sound be blocked when behind other objects?")]
	public bool Occlude;

	[Tooltip("The raycast style against the occlusion groups")]
	public OccludeType OccludeMethod;

	[Tooltip("Check for VA_Material instances attached to the occlusion object")]
	public bool OccludeMaterial;

	[Tooltip("How quickly the sound fades in/out when behind an object")]
	[FormerlySerializedAs("OccludeSpeed")]
	public float OccludeDampening = 5f;

	[Tooltip("The amount of occlusion checks")]
	public List<OccludeGroup> OccludeGroups;

	public float OccludeAmount = 1f;

	[NonSerialized]
	private AudioSource audioSource;

	private static Keyframe[] defaultBlendCurveKeys = new Keyframe[2]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	};

	private static Keyframe[] defaultVolumeCurveKeys = new Keyframe[2]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 0f)
	};

	public bool HasVolumetricShape
	{
		get
		{
			for (int num = Shapes.Count - 1; num >= 0; num--)
			{
				VA_Shape vA_Shape = Shapes[num];
				if (vA_Shape != null)
				{
					VA_Sphere vA_Sphere = vA_Shape as VA_Sphere;
					if (vA_Sphere != null && !vA_Sphere.IsHollow)
					{
						return true;
					}
					VA_Box vA_Box = vA_Shape as VA_Box;
					if (vA_Box != null && !vA_Box.IsHollow)
					{
						return true;
					}
					VA_Capsule vA_Capsule = vA_Shape as VA_Capsule;
					if (vA_Capsule != null && !vA_Capsule.IsHollow)
					{
						return true;
					}
					VA_Mesh vA_Mesh = vA_Shape as VA_Mesh;
					if (vA_Mesh != null && !vA_Mesh.IsHollow)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	protected virtual void Start()
	{
		if (BlendCurve == null)
		{
			BlendCurve = new AnimationCurve(defaultBlendCurveKeys);
		}
		if (FadeCurve == null)
		{
			FadeCurve = new AnimationCurve(defaultVolumeCurveKeys);
		}
	}

	protected virtual void LateUpdate()
	{
		Vector3 position = default;
		if (!VA_Helper.GetListenerPosition(ref position))
		{
			return;
		}
		if (Position)
		{
			float num = float.PositiveInfinity;
			VA_Shape vA_Shape = null;
			Vector3 vector = default;
			if (Shapes != null)
			{
				for (int num2 = Shapes.Count - 1; num2 >= 0; num2--)
				{
					VA_Shape vA_Shape2 = Shapes[num2];
					if (VA_Helper.Enabled(vA_Shape2) && vA_Shape2.FinalPointSet && vA_Shape2.FinalPointDistance < num)
					{
						num = vA_Shape2.FinalPointDistance;
						vector = vA_Shape2.FinalPoint;
						vA_Shape = vA_Shape2;
					}
				}
			}
			if (ExcludedShapes != null)
			{
				for (int num3 = ExcludedShapes.Count - 1; num3 >= 0; num3--)
				{
					VA_VolumetricShape vA_VolumetricShape = ExcludedShapes[num3];
					if (VA_Helper.Enabled(vA_VolumetricShape) && !vA_VolumetricShape.IsHollow && vA_VolumetricShape.InnerPointInside && vA_VolumetricShape.OuterPointSet && vA_VolumetricShape.OuterPointDistance > num)
					{
						num = vA_VolumetricShape.OuterPointDistance;
						vector = vA_VolumetricShape.OuterPoint;
						vA_Shape = vA_VolumetricShape;
						break;
					}
				}
			}
			if (vA_Shape != null)
			{
				if (PositionDampening <= 0f)
				{
					base.transform.position = vector;
				}
				else
				{
					base.transform.position = VA_Helper.Dampen3(base.transform.position, vector, PositionDampening, Time.deltaTime);
				}
			}
			else
			{
				vector = base.transform.position;
				num = Vector3.Distance(vector, position);
			}
		}
		if (Blend)
		{
			float value = Vector3.Distance(base.transform.position, position);
			float time = Mathf.InverseLerp(BlendMinDistance, BlendMaxDistance, value);
			SetPanLevel(BlendCurve.Evaluate(time));
		}
		if (!Volume)
		{
			return;
		}
		float num4 = BaseVolume;
		if (Zone != null)
		{
			num4 *= Zone.Volume;
		}
		if (Fade)
		{
			float value2 = Vector3.Distance(base.transform.position, position);
			float time2 = Mathf.InverseLerp(FadeMinDistance, FadeMaxDistance, value2);
			num4 *= FadeCurve.Evaluate(time2);
		}
		if (Occlude)
		{
			Vector3 direction = position - base.transform.position;
			float num5 = 1f;
			if (OccludeGroups != null)
			{
				for (int num6 = OccludeGroups.Count - 1; num6 >= 0; num6--)
				{
					OccludeGroup occludeGroup = OccludeGroups[num6];
					switch (OccludeMethod)
					{
					case OccludeType.Raycast:
					{
						RaycastHit hitInfo = default;
						if (Physics.Raycast(base.transform.position, direction, out hitInfo, direction.magnitude, occludeGroup.Layers))
						{
							num5 *= GetOcclusionVolume(occludeGroup, hitInfo);
						}
						break;
					}
					case OccludeType.RaycastAll:
					{
						RaycastHit[] array = Physics.RaycastAll(base.transform.position, direction, direction.magnitude, occludeGroup.Layers);
						for (int num7 = array.Length - 1; num7 >= 0; num7--)
						{
							num5 *= GetOcclusionVolume(occludeGroup, array[num7]);
						}
						break;
					}
					}
				}
			}
			OccludeAmount = VA_Helper.Dampen(OccludeAmount, num5, OccludeDampening, Time.deltaTime, 0.1f);
			num4 *= OccludeAmount;
		}
		SetVolume(num4);
	}

	private float GetOcclusionVolume(OccludeGroup group, RaycastHit hit)
	{
		if (OccludeMaterial)
		{
			VA_Material componentInParent = hit.collider.GetComponentInParent<VA_Material>();
			if (componentInParent != null)
			{
				return componentInParent.OcclusionVolume;
			}
		}
		return group.Volume;
	}

	protected virtual void SetPanLevel(float newPanLevel)
	{
		if (audioSource == null)
		{
			audioSource = GetComponent<AudioSource>();
		}
		if (audioSource != null)
		{
			audioSource.spatialBlend = newPanLevel;
		}
	}

	protected virtual void SetVolume(float newVolume)
	{
		if (audioSource == null)
		{
			audioSource = GetComponent<AudioSource>();
		}
		if (audioSource != null)
		{
			audioSource.volume = newVolume;
		}
	}
}
