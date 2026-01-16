using UnityEngine;

public class GameController : MonoBehaviour
{
    [Header("Lighting References")]
    [SerializeField] private Light directionalLight;

    [Header("Skybox Materials")]
    [SerializeField] private Material daySkybox;
    [SerializeField] private Material nightSkybox;

    [Header("Day Settings")]
    public float dayIntensity = 1f;
    public float dayFogDensity = 0.01f;
    public Color dayFogColor = new Color(0.5f, 0.5f, 0.5f);

    [Header("Night Settings")]
    public float nightIntensity = 0.05f;
    public float nightFogDensity = 0.05f;
    public Color nightFogColor = new Color(0.05f, 0.05f, 0.1f);

    private void Start()
    {
        RenderSettings.fog = true;
    }

    public void Day()
    {
        ApplyEnvironment(daySkybox, dayIntensity, dayFogDensity, dayFogColor);
    }

    public void Night()
    {
        ApplyEnvironment(nightSkybox, nightIntensity, nightFogDensity, nightFogColor);
    }

    private void ApplyEnvironment(Material skybox, float lightIntensity, float fogDensity, Color fogColor)
    {
        RenderSettings.skybox = skybox;

        if (directionalLight != null)
            directionalLight.intensity = lightIntensity;

        RenderSettings.fogDensity = fogDensity;
        RenderSettings.fogColor = fogColor;

        DynamicGI.UpdateEnvironment();
    }
}