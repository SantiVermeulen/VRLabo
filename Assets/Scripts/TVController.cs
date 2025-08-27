using UnityEngine;
using UnityEngine.Video;

public class TVController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private VideoPlayer player;
    [SerializeField] private Renderer screenRenderer;
    [SerializeField] private Material screenOffMaterial;
    [SerializeField] private Material screenOnMaterial;

    private bool isOn = false;

    private void Reset()
    {
        if (!player) player = GetComponent<VideoPlayer>();
    }

    private void Start()
    {
        SetState(false);
        if (player) player.isLooping = true;
    }

    public bool ToggleTV()
    {
        SetState(!isOn);
        return isOn;
    }

    public void SetState(bool on)
    {
        isOn = on;

        if (screenRenderer)
            screenRenderer.material = on ? screenOnMaterial : screenOffMaterial;

        if (!player) return;

        if (on)
        {
            if (player.targetTexture) player.targetTexture.Release(); // frisse start
            player.Play();
        }
        else
        {
            player.Stop();
            player.frame = 0;
        }
    }
}
