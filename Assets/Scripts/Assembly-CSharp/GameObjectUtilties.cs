using UnityEngine;

public class GameObjectUtilties
{
	public static string BuildPathFromGameObject(GameObject go, string path = "")
	{
		path = "/" + go.name + path;
		if (go.transform.parent != null)
		{
			path = BuildPathFromGameObject(go.transform.parent.gameObject, path);
		}
		return path;
	}

	public static string BuildPathFromObject(Object o, string path = "")
	{
		if (o is GameObject)
		{
			return BuildPathFromGameObject(o as GameObject, path);
		}
		if (o is Component)
		{
			return BuildPathFromGameObject((o as Component).gameObject, path) + "/" + o.GetType().Name;
		}
		Debug.LogWarning("ReferencedObject is not a GameObject nor a Component, so path cannot be built... will attempt to index by name and type instead");
		return o.name;
	}
}
