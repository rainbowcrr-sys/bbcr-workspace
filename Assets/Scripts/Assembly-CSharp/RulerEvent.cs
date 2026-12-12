public class RulerEvent : RandomEvent
{
	public override void Begin()
	{
		base.Begin();
		foreach (NPC npc in ec.Npcs)
		{
			if (npc.Character == Character.Baldi)
			{
				npc.GetComponent<Baldi>().BreakRuler(broken: true);
			}
		}
	}

	public override void End()
	{
		base.End();
		foreach (NPC npc in ec.Npcs)
		{
			if (npc.Character == Character.Baldi)
			{
				npc.GetComponent<Baldi>().BreakRuler(broken: false);
			}
		}
	}
}
