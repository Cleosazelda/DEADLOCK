using UnityEngine;

public class DayNightManager : MonoBehaviour
{
    [Header("Sun (Directional Light)")]
    [Tooltip("Drag Directional Light (Sun) ke sini")]
    public Light sun;

    [Header("Skybox Materials")]
    [Tooltip("Material skybox untuk siang")]
    public Material daySkybox;

    [Tooltip("Material skybox untuk malam")]
    public Material nightSkybox;

    [Header("Lighting Settings")]
    [Tooltip("Warna ambient saat siang")]
    public Color dayAmbientColor = Color.white;

    [Tooltip("Warna ambient saat malam")]
    public Color nightAmbientColor = new Color(0.05f, 0.05f, 0.2f);

    [Header("Sun Intensity")]
    [Tooltip("Intensitas cahaya matahari saat siang")]
    public float dayIntensity = 1.2f;

    [Tooltip("Intensitas cahaya saat malam")]
    public float nightIntensity = 0.2f;

    [Header("Night Lights (Optional)")]
    [Tooltip("Lampu yang akan menyala saat malam")]
    public Light[] nightLights;

    public bool isDay = true;

    void Start()
    {
        // Set kondisi awal sebagai siang
        SetDay();
    }

    void Update()
    {
        // Tekan F7 untuk mengganti siang dan malam
        if (Input.GetKeyDown(KeyCode.N))
        {
            if (isDay)
                SetNight();
            else
                SetDay();
        }
    }

    void SetDay()
    {
        isDay = true;

        // Atur rotasi dan intensitas matahari
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            sun.intensity = dayIntensity;
            sun.color = Color.white;
            sun.enabled = true;
        }

        // Ganti skybox ke siang
        if (daySkybox != null)
        {
            RenderSettings.skybox = daySkybox;
        }

        // Atur ambient lighting
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = dayAmbientColor;

        // Matikan lampu malam
        foreach (Light light in nightLights)
        {
            if (light != null)
                light.enabled = false;
        }

        // Update Global Illumination
        DynamicGI.UpdateEnvironment();

        Debug.Log("Mode Siang Aktif");
    }

    void SetNight()
    {
        isDay = false;

        // Atur rotasi dan intensitas matahari untuk malam
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(-30f, -30f, 0f);
            sun.intensity = nightIntensity;
            sun.color = new Color(0.6f, 0.6f, 0.8f);
        }

        // Ganti skybox ke malam
        if (nightSkybox != null)
        {
            RenderSettings.skybox = nightSkybox;
        }

        // Atur ambient lighting untuk suasana malam
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = nightAmbientColor;

        // Nyalakan lampu malam dan ubah warnanya menjadi putih
        foreach (Light light in nightLights)
        {
            if (light != null)
            {
                light.enabled = true;
                light.color = Color.white;
            }
        }

        // Update Global Illumination
        DynamicGI.UpdateEnvironment();

        Debug.Log("Mode Malam Aktif");
    }
}