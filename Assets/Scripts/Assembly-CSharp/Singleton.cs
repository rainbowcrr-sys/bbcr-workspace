using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T m_Instance;

	[SerializeField]
	private bool destroyOnLoad;

	public static T Instance => m_Instance;

	private void Awake()
	{
		if (m_Instance == null)
		{
			m_Instance = (T)Object.FindObjectOfType(typeof(T));
			if (!destroyOnLoad)
			{
				Object.DontDestroyOnLoad(base.gameObject);
			}
		}
		else if (m_Instance != this)
		{
			Object.Destroy(base.gameObject);
		}
		AwakeFunction();
	}

	protected virtual void AwakeFunction()
	{
	}
}
