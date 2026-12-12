using UnityEngine;
using UnityEngine.AI;

public class AgentTest : MonoBehaviour
{
	public NavMeshAgent agent;

	private void Start()
	{
		agent.Warp(new Vector3(-5f, 0f, 5f));
	}

	private void Update()
	{
		agent.SetDestination(new Vector3(5f, 5f, 5f));
	}
}
