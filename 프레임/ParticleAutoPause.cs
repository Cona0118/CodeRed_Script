using UnityEngine;

public class ParticleAutoPause : MonoBehaviour
{
    public float stopDelay;
    public float minDelay = 15f;
    public float maxDelay = 25f;

    private ParticleSystem[] systems;

    void Start()
    {
        systems = GetComponentsInChildren<ParticleSystem>();

        StartCoroutine(StopAfterDelay());
    }

    System.Collections.IEnumerator StopAfterDelay()
    {
        stopDelay = Random.Range(minDelay, maxDelay);

        yield return new WaitForSeconds(stopDelay);

        if (systems != null)
        {
            foreach (var ps in systems)
            {
                if (ps != null)
                {
                    ps.Pause();
                }
            }
        }
    }
}
