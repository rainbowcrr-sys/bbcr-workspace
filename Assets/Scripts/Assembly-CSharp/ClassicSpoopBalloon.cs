using System.Collections;
using UnityEngine;

public class ClassicSpoopBalloon : MonoBehaviour
{
	public static int count;

	public ClassicPartyManager cpm;

	public AudioManager audMan;

	public AudioClip rawGlitch;

	public SpriteRenderer spriteRenderer;

	public Rigidbody rb;

	public Collider collision;

	private PlayerManager player;

	private Renderer _mesh;

	public float speed;

	public float life = 30f;

	private int countMultiplier;

	private bool coroutineStarted;

	private bool deathStarted;

	private void Start()
	{
		player = Singleton<CoreGameManager>.Instance.GetPlayer(0);
		count++;
		if (Random.Range(0, 32) == 0)
		{
			countMultiplier = 1;
		}
		if (count > 32)
		{
			rb.AddForce(Vector3.up * count * Random.Range(-25, 25));
		}
		Physics.IgnoreCollision(collision, Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.cc, ignore: true);
	}

	private void Update()
	{
		rb.AddForce((player.transform.position - base.transform.position).normalized * speed * Time.timeScale);
		speed += Time.deltaTime * (0.1f * (float)count);
		life -= Time.deltaTime;
		if (life <= 0f)
		{
			Die();
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!collision.gameObject.CompareTag("Player") && !collision.gameObject.CompareTag("NPC"))
		{
			collision.gameObject.SetActive(value: false);
			_mesh = collision.transform.parent.GetComponent<Renderer>();
			if (_mesh != null)
			{
				_mesh.gameObject.SetActive(value: false);
			}
			cpm.ObjectDestroyed(1);
			Die();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag("Player"))
		{
			cpm.Corrupt(0.02f);
			Die();
		}
	}

	private void Die()
	{
		if (!deathStarted)
		{
			deathStarted = true;
			audMan.FlushQueue(endCurrent: true);
			audMan.audioDevice.volume = Singleton<PlayerFileManager>.Instance.volume[1] * 0.5f;
			audMan.audioDevice.clip = rawGlitch;
			audMan.audioDevice.timeSamples = Random.Range(0, rawGlitch.samples);
			audMan.audioDevice.Play();
			spriteRenderer.enabled = false;
			if (!coroutineStarted)
			{
				coroutineStarted = true;
				StartCoroutine(DestroyWait());
			}
		}
	}

	private IEnumerator DestroyWait()
	{
		float time = 1f;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		Object.Destroy(base.gameObject);
	}

	private void OnDestroy()
	{
		count--;
	}
}
