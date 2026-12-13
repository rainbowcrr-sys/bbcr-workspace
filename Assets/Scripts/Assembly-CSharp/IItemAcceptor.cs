public interface IItemAcceptor
{
	void InsertItem(PlayerManager player, EnvironmentController ec);

	bool ItemFits(Items item);
}
