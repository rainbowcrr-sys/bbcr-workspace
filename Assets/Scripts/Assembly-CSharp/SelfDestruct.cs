using UnityEngine;

public class SelfDestruct : MonoBehaviour
{
	public void Boom()
	{
		Object.Destroy(base.gameObject);
	}
}
