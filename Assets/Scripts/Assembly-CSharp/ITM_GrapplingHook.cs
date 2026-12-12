using System.Collections;
using UnityEngine;

public class ITM_GrapplingHook : Item
{
	private EnvironmentController ec;

	[SerializeField]
	private LineRenderer lineRenderer;

	[SerializeField]
	private Rigidbody rigidbody;

	[SerializeField]
	private MovementModifier moveMod;

	[SerializeField]
	private ItemObject[] allVersions = new ItemObject[5];

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private AudioSource motorAudio;

	[SerializeField]
	private SoundObject audLaunch;

	[SerializeField]
	private SoundObject audClang;

	[SerializeField]
	private SoundObject audSnap;

	[SerializeField]
	private Transform cracks;

	[SerializeField]
	private LayerMaskObject layerMask;

	private Vector3[] positions = new Vector3[2];

	[SerializeField]
	private float speed = 100f;

	[SerializeField]
	private float maxPressure = 100f;

	[SerializeField]
	private float initialForce = 20f;

	[SerializeField]
	private float forceIncrease = 5f;

	[SerializeField]
	private float stopDistance = 5f;

	public float force;

	public float pressure;

	public float initialDistance;

	public float time;

	public int uses;

	private bool locked;

	private bool snapped;

	public override bool Use(PlayerManager pm)
	{
		base.pm = pm;
		ec = pm.ec;
		if (!pm.hidden)
		{
			base.transform.position = pm.transform.position;
			base.transform.rotation = Singleton<CoreGameManager>.Instance.GetCamera(pm.playerNumber).transform.rotation;
			pm.Am.moveMods.Add(moveMod);
			audMan.PlaySingle(audLaunch);
			if (uses > 0)
			{
				pm.itm.SetItem(allVersions[uses - 1], pm.itm.selectedItem);
				return false;
			}
			return true;
		}
		Object.Destroy(base.gameObject);
		return false;
	}

	private void Update()
	{
		if (!locked)
		{
			rigidbody.velocity = base.transform.forward * speed * ec.EnvironmentTimeScale;
			time += Time.deltaTime * ec.EnvironmentTimeScale;
			if (time > 60f)
			{
				Object.Destroy(base.gameObject);
			}
		}
		else
		{
			if ((base.transform.position - pm.transform.position).magnitude <= stopDistance)
			{
				StartCoroutine(EndDelay());
			}
			moveMod.movementAddend = (base.transform.position - pm.transform.position).normalized * force;
			if (!snapped)
			{
				motorAudio.pitch = (force - initialForce) / 100f + 1f;
			}
			force += forceIncrease * Time.deltaTime;
			pressure = (base.transform.position - pm.transform.position).magnitude - (initialDistance - force);
			if (pressure > maxPressure && !snapped)
			{
				snapped = true;
				audMan.FlushQueue(endCurrent: true);
				audMan.QueueAudio(audSnap);
				motorAudio.Stop();
				lineRenderer.enabled = false;
				pm.Am.moveMods.Remove(moveMod);
				StartCoroutine(WaitForAudio());
			}
		}
		positions[0] = base.transform.position;
		positions[1] = pm.transform.position - Vector3.up * 1f;
		lineRenderer.SetPositions(positions);
	}

	private IEnumerator EndDelay()
	{
		float time = 0.25f;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		End();
	}

	private void End()
	{
		pm.Am.moveMods.Remove(moveMod);
		Object.Destroy(base.gameObject);
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (layerMask.Contains(collision.gameObject.layer) && !locked && collision.gameObject.tag != "Player" && collision.gameObject.tag != "NPC")
		{
			locked = true;
			force = initialForce;
			initialDistance = (base.transform.position - pm.transform.position).magnitude;
			rigidbody.velocity = Vector3.zero;
			audMan.PlaySingle(audClang);
			motorAudio.Play();
			cracks.rotation = Quaternion.LookRotation(collision.contacts[0].normal * -1f, Vector3.up);
			cracks.gameObject.SetActive(value: true);
		}
	}

	private IEnumerator WaitForAudio()
	{
		while (audMan.audioDevice.isPlaying)
		{
			yield return null;
		}
		End();
	}
}
