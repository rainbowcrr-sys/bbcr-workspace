using UnityEngine;

public class PartyEndingTrigger : MonoBehaviour
{
	[SerializeField]
	private ClassicPartyManager cpm;

	private bool activated;

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && !activated)
		{
			activated = true;
			cpm.EndingTriggerEntered();
		}
	}
}
