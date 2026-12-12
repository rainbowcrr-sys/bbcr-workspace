using System.Collections.Generic;
using UnityEngine;

public class ITM_BSODA : Item
{
	private EnvironmentController ec;

	[SerializeField]
	private CharacterController cc;

	[SerializeField]
	private MovementModifier moveMod;

	[SerializeField]
	private SoundObject sound;

	[SerializeField]
	private float speed;

	[SerializeField]
	private float time;

	private List<ActivityModifier> activityMods = new List<ActivityModifier>();

	public override bool Use(PlayerManager pm)
	{
		ec = pm.ec;
		base.transform.position = pm.transform.position;
		base.transform.rotation = Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.rotation;
		Singleton<CoreGameManager>.Instance.audMan.PlaySingle(sound);
		pm.RuleBreak("Drinking", 0.8f);
		return true;
	}

	private void Update()
	{
		moveMod.movementAddend = base.transform.forward * speed * ec.EnvironmentTimeScale;
		base.transform.position += base.transform.forward * speed * Time.deltaTime * ec.EnvironmentTimeScale;
		time -= Time.deltaTime * ec.EnvironmentTimeScale;
		if (!(time <= 0f))
		{
			return;
		}
		foreach (ActivityModifier activityMod in activityMods)
		{
			activityMod.moveMods.Remove(moveMod);
		}
		Object.Destroy(base.gameObject);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "NPC" && other.isTrigger)
		{
			ActivityModifier component = other.GetComponent<ActivityModifier>();
			component.moveMods.Add(moveMod);
			activityMods.Add(component);
			if (activityMods.Count >= 4)
			{
				Singleton<AchievementManager>.Instance.Set(Achievement.bsodaPro, status: true);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "NPC" && other.isTrigger)
		{
			ActivityModifier component = other.GetComponent<ActivityModifier>();
			component.moveMods.Remove(moveMod);
			activityMods.Remove(component);
		}
	}
}
