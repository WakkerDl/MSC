using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Время суток")]
    public float dayDurationInMinutes = 35f;
    [Range(0f, 24f)]
    public float currentTime = 6.0f;

    [Header("Летний график солнца")]
    public float sunriseHour = 5.0f;
    public float sunsetHour = 21.0f;

    [Header("Ссылки на свет")]
    public Light sunLight;
    public float maxSunIntensity = 1.35f;

    [Header("Яркость ночи")]
    [Range(0.05f, 0.5f)]
    public float nightSkyExposure = 0.14f;
    [Range(0.05f, 0.5f)]
    public float nightAmbientIntensity = 0.25f;

    [Header("Цвета света и тумана")]
    public Gradient sunColor;
    public Gradient fogColor;

    [Header("Утренний туман")]
    public bool enableFog = true;
    public float dayFogDensity = 0f;
    public float morningFogDensity = 0.025f;

    void Awake()
    {
        SetupDefaultGradients();
        // Применяем правильный свет ДО того, как Terrain инициализирует деревья!
        ApplyTimeOfDay(currentTime);
    }

    void Start()
    {
        RenderSettings.fog = enableFog;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        ApplyTimeOfDay(currentTime);
        DynamicGI.UpdateEnvironment(); // Принудительно обновляем свет для деревьев на Terrain
    }

    void Update()
    {
        float hoursPerSecond = 24f / (dayDurationInMinutes * 60f);
        currentTime += hoursPerSecond * Time.deltaTime;
        if (currentTime >= 24f) currentTime -= 24f;

        ApplyTimeOfDay(currentTime);
        DynamicGI.UpdateEnvironment();
    }

    // Позволяет сразу видеть изменения при перетаскивании ползунка Current Time в редакторе!
    void OnValidate()
    {
        if (sunColor == null || sunColor.colorKeys.Length == 0) SetupDefaultGradients();
        ApplyTimeOfDay(currentTime);
    }

    // При выходе из Play Mode возвращаем светлый день, чтобы в редакторе ничего не залипало в ночи
    void OnDisable()
    {
        if (RenderSettings.skybox != null && RenderSettings.skybox.HasProperty("_Exposure"))
        {
            RenderSettings.skybox.SetFloat("_Exposure", 1.35f);
        }
        RenderSettings.ambientIntensity = 1.0f;
        RenderSettings.reflectionIntensity = 1.0f;
    }

    public void ApplyTimeOfDay(float hour)
    {
        float timePercent = hour / 24f;

        float sunAngle;
        if (hour >= sunriseHour && hour <= sunsetHour)
        {
            float dayProgress = Mathf.InverseLerp(sunriseHour, sunsetHour, hour);
            sunAngle = dayProgress * 180f;
        }
        else
        {
            float nightDuration = (24f - sunsetHour) + sunriseHour;
            float hoursSinceSunset = hour > sunsetHour ? (hour - sunsetHour) : (hour + 24f - sunsetHour);
            float nightProgress = hoursSinceSunset / nightDuration;
            sunAngle = 180f + (nightProgress * 180f);
        }

        float sunHeight = Mathf.Sin(sunAngle * Mathf.Deg2Rad);

        if (sunLight != null)
        {
            sunLight.transform.localRotation = Quaternion.Euler(sunAngle, 170f, 0f);
            sunLight.color = sunColor.Evaluate(timePercent);

            float dayFactor = Mathf.Clamp01(sunHeight * 3.5f + 0.12f);
            sunLight.intensity = maxSunIntensity * dayFactor;
        }

        float nightToDay = Mathf.Clamp01(sunHeight * 2.5f + 0.25f);

        if (RenderSettings.skybox != null && RenderSettings.skybox.HasProperty("_Exposure"))
        {
            RenderSettings.skybox.SetFloat("_Exposure", Mathf.Lerp(nightSkyExposure, 1.35f, nightToDay));
        }

        RenderSettings.ambientIntensity = Mathf.Lerp(nightAmbientIntensity, 0.8f, nightToDay);
        RenderSettings.reflectionIntensity = Mathf.Lerp(0.2f, 1.0f, nightToDay);

        RenderSettings.fogColor = fogColor.Evaluate(timePercent);

        if (enableFog)
        {
            float morningFactor = CalculateMorningFogFactor(hour);
            RenderSettings.fogDensity = Mathf.Lerp(dayFogDensity, morningFogDensity, morningFactor);
        }
    }

    private float CalculateMorningFogFactor(float hour)
    {
        if (hour < 6.0f || hour > 8.0f) return 0f;
        if (hour <= 7.0f) return Mathf.InverseLerp(6.0f, 7.0f, hour);
        return Mathf.InverseLerp(8.0f, 7.0f, hour);
    }

    [ContextMenu("Заполнить цвета по умолчанию")]
    public void SetupDefaultGradients()
    {
        sunColor = new Gradient();
        sunColor.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(new Color(0.08f, 0.12f, 0.25f), 0.15f),
                new GradientColorKey(new Color(1.0f, 0.62f, 0.42f), 0.21f),
                new GradientColorKey(new Color(1.0f, 1.0f, 0.83f), 0.35f),
                new GradientColorKey(new Color(1.0f, 1.0f, 0.83f), 0.78f),
                new GradientColorKey(new Color(1.0f, 0.50f, 0.30f), 0.875f),
                new GradientColorKey(new Color(0.08f, 0.12f, 0.25f), 0.94f)
            },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
        );

        fogColor = new Gradient();
        fogColor.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(new Color(0.05f, 0.07f, 0.14f), 0.15f),
                new GradientColorKey(new Color(0.68f, 0.71f, 0.75f), 0.27f),
                new GradientColorKey(new Color(0.75f, 0.82f, 0.88f), 0.38f),
                new GradientColorKey(new Color(0.75f, 0.82f, 0.88f), 0.78f),
                new GradientColorKey(new Color(0.65f, 0.48f, 0.42f), 0.875f),
                new GradientColorKey(new Color(0.05f, 0.07f, 0.14f), 0.94f)
            },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) }
        );
    }
}
