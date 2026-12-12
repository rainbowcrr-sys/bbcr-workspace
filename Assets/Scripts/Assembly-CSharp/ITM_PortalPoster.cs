using UnityEngine;

public class ITM_PortalPoster : Item
{
	private RaycastHit hit;

	[SerializeField]
	private WindowObject windowObject;

	[SerializeField]
	private Material mask;

	[SerializeField]
	private Material overlay;

	[SerializeField]
	private SoundObject audYes;

	[SerializeField]
	private SoundObject audNo;

	public override bool Use(PlayerManager pm)
	{
		if (Physics.Raycast(pm.transform.position, Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.forward, out hit, pm.pc.reach, pm.pc.ClickLayers, QueryTriggerInteraction.Ignore))
		{
			if (hit.transform.CompareTag("Wall"))
			{
				TileController tileController = pm.ec.TileFromPos(IntVector2.GetGridPosition(hit.transform.position + hit.transform.forward * 5f));
				TileController tileController2 = pm.ec.TileFromPos(IntVector2.GetGridPosition(hit.transform.position + hit.transform.forward * -5f));
				if (pm.ec.ContainsCoordinates(IntVector2.GetGridPosition(hit.transform.position + hit.transform.forward * 5f)) && tileController != null && !tileController.containsObject && pm.ec.ContainsCoordinates(IntVector2.GetGridPosition(hit.transform.position + hit.transform.forward * -5f)) && tileController2 != null && !tileController2.containsObject)
				{
					pm.ec.BuildWindow(tileController2, Directions.DirFromVector3(hit.transform.forward, 5f), windowObject, keepContents: true, editorMode: false);
					Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audYes);
					return true;
				}
				Singleton<CoreGameManager>.Instance.audMan.PlaySingle(audNo);
				return false;
			}
			Object.Destroy(base.gameObject);
			return false;
		}
		Object.Destroy(base.gameObject);
		return false;
	}
}
