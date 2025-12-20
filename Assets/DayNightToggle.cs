using UnityEngine;
using UnityEngine.InputSystem;   // new input system

public class DayNightToggle : MonoBehaviour
{
    [Header("Main light (sun)")]
    public Light sunLight;

    [Header("Skyboxes (optional)")]
    public Material daySkybox;
    public Material nightSkybox;

    [Header("Ambient light")]
    public Color dayAmbient = new Color(0.7f, 0.7f, 0.7f);
    public Color nightAmbient = new Color(0.05f, 0.05f, 0.1f);

    [Header("Day / Night settings")]
    public float dayIntensity = 1.1f;
    public float nightIntensity = 0.1f;

    [Tooltip("Start in day mode?")]
    public bool isDay = true;

    [Header("Keyboard Input")]
    [Tooltip("Input action that triggers day/night toggle (bind N here).")]
    public InputAction toggleAction;

    private void OnEnable()
    {
        if (toggleAction != null)
        {
            toggleAction.Enable();
            toggleAction.performed += OnTogglePerformed;
        }
    }

    private void OnDisable()
    {
        if (toggleAction != null)
        {
            toggleAction.performed -= OnTogglePerformed;
            toggleAction.Disable();
        }
    }

    private void Start()
    {
        ApplyState();
    }

    private void OnTogglePerformed(InputAction.CallbackContext ctx)
    {
        ToggleDayNight();
    }

    public void ToggleDayNight()
    {
        isDay = !isDay;
        ApplyState();
    }

    private void ApplyState()
    {
        if (!sunLight) return;

        if (isDay)
        {
            sunLight.intensity = dayIntensity;
            RenderSettings.ambientLight = dayAmbient;
            if (daySkybox) RenderSettings.skybox = daySkybox;
        }
        else
        {
            sunLight.intensity = nightIntensity;
            RenderSettings.ambientLight = nightAmbient;
            if (nightSkybox) RenderSettings.skybox = nightSkybox;
        }
    }
}
