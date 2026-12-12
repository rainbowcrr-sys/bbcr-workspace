using System.Collections.Generic;
using UnityEngine;

public class LanternMode : MonoBehaviour
{
	[SerializeField]
	private Cubemap skybox;

	private EnvironmentController ec;

	private List<LanternSource> sources = new List<LanternSource>();

	private Color _color;

	private Vector3 _position;

	private IntVector2 _updatePos;

	private float _distance;

	public void Initialize(EnvironmentController ec)
	{
		ec.lightingOverride = true;
		this.ec = ec;
		Shader.SetGlobalTexture("_Skybox", skybox);
		Singleton<CoreGameManager>.Instance.lanternMode = this;
	}

	public void AddSource(Transform trans, float strength, Color color)
	{
		LanternSource lanternSource = new LanternSource();
		lanternSource.transform = trans;
		lanternSource.strength = strength;
		lanternSource.color = color;
		sources.Add(lanternSource);
	}

	private void Update()
	{
		if (!(ec != null))
		{
			return;
		}
		for (int i = 0; i < ec.levelSize.x; i++)
		{
			for (int j = 0; j < ec.levelSize.z; j++)
			{
				_color = Color.black;
				_position.x = (float)i * 10f + 5f;
				_position.z = (float)j * 10f + 5f;
				_position.y = 5f;
				for (int k = 0; k < sources.Count; k++)
				{
					if (sources[k].transform != null)
					{
						_distance = Vector3.Distance(sources[k].transform.position, _position) / 10f;
						_color += sources[k].color * (1f - Mathf.Clamp(_distance / sources[k].strength, 0f, 1f)) * (Color.white - _color);
					}
					else
					{
						sources.RemoveAt(k);
						k--;
					}
				}
				_updatePos.x = i;
				_updatePos.z = j;
				Singleton<CoreGameManager>.Instance.UpdateLighting(_color, _updatePos);
			}
		}
	}
}
