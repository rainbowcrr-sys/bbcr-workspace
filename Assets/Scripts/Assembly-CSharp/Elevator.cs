using UnityEngine;

public class Elevator : MonoBehaviour
{
	public Direction dir;

	[SerializeField]
	protected Door door;

	[SerializeField]
	protected TileGroup tileGroup;

	[SerializeField]
	protected ColliderGroup colliderGroup;

	[SerializeField]
	protected ColliderGroup insideCollider;

	[SerializeField]
	protected AudioManager audMan;

	[SerializeField]
	protected SoundObject audGateClose;

	[SerializeField]
	protected Animator animator;

	[SerializeField]
	protected MeshCollider gateCollider;

	[SerializeField]
	protected Vector3 spawnOffset = Vector3.zero;

	[SerializeField]
	protected bool lobbyBlocksNpcs = true;

	protected bool open = true;

	protected bool isSpawn;

	public TileGroup TileGroup => tileGroup;

	public ColliderGroup ColliderGroup => colliderGroup;

	public ColliderGroup InsideCollider => insideCollider;

	public Door Door => door;

	public bool IsOpen => open;

	public bool IsSpawn
	{
		get
		{
			return isSpawn;
		}
		set
		{
			isSpawn = value;
		}
	}

	public bool LobbyBlocksNpcs => lobbyBlocksNpcs;

	public Vector3 SpawnOffset()
	{
		return spawnOffset;
	}

	public void PrepareToClose()
	{
		gateCollider.enabled = true;
	}

	public void PrepareForExit()
	{
		gateCollider.enabled = false;
	}

	public virtual void Close()
	{
		open = false;
		gateCollider.enabled = true;
		animator.Play("Close");
		audMan.PlaySingle(audGateClose);
	}

	public virtual void Open()
	{
		open = true;
		gateCollider.enabled = false;
	}
}
