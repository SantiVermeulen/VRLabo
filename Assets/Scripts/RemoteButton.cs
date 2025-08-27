using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RemoteButton : MonoBehaviour
{
    [SerializeField] private XRBaseInteractable interactable; 
    [SerializeField] private Light indicatorLight;           
    [SerializeField] private TVController tv;

    private void Reset()
    {
        if (!interactable) interactable = GetComponent<XRBaseInteractable>();
        if (!indicatorLight) indicatorLight = GetComponentInChildren<Light>(true);
        if (!tv) tv = FindFirstObjectByType<TVController>();
    }

    private void OnEnable()
    {
        if (!interactable) interactable = GetComponent<XRBaseInteractable>();
        interactable.activated.AddListener(OnActivated);
    }

    private void OnDisable()
    {
        interactable.activated.RemoveListener(OnActivated);
    }

    private void OnActivated(ActivateEventArgs _)
    {
        if (!tv) return;
        bool tvIsOn = tv.ToggleTV();

        if (indicatorLight)
            indicatorLight.enabled = tvIsOn;
    }
}
