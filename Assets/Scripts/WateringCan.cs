using UnityEngine;

public class WateringCan : MonoBehaviour
{
    [SerializeField] private ParticleSystem waterParticles;
    [SerializeField] private float pourAngle = 60f;

    private bool isPouring = false;

    void Update()
    {
        float angle = Vector3.Angle(transform.up, Vector3.up);

        if (angle > pourAngle && !isPouring)
        {
            StartPour();
        }
        else if (angle <= pourAngle && isPouring)
        {
            StopPour();
        }
    }

    void StartPour()
    {
        isPouring = true;
        if (waterParticles != null && !waterParticles.isPlaying)
            waterParticles.Play();
    }

    void StopPour()
    {
        isPouring = false;
        if (waterParticles != null && waterParticles.isPlaying)
            waterParticles.Stop();
    }
}
