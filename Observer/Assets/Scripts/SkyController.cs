using UnityEngine;

public class SkyController : MonoBehaviour, IGameTime
{
    public Color nightColor = new Color(0.1f, 0.1f, 0.3f);
    public Color morningColor = new Color(0.6f, 0.4f, 0.2f);
    public Color dayColor = new Color(0.5f, 0.7f, 1.0f);
    public Color eveningColor = new Color(0.7f, 0.4f, 0.4f);
    Camera _cam;
    TimeManager _timeManager;

    void Awake()
    {
        _cam = GetComponent<Camera>();
        _timeManager = FindFirstObjectByType<TimeManager>();
    }

    void OnEnable() => _timeManager?.RegisterObserver(this);
    void OnDisable() => _timeManager?.RemoveObserver(this);

    public void OnTimeUpdated(float time01)
    {
        Color targetColor;
        
        if (time01 < 0.25f)
        {
            float t = time01 / 0.25f; 
            targetColor = Color.Lerp(nightColor, morningColor, t);
        }
        else if (time01 < 0.5f)
        {
            float t = (time01 - 0.25f) / 0.25f;
            targetColor = Color.Lerp(morningColor, dayColor, t);
        }
        else if (time01 < 0.75f)
        {
            float t = (time01 - 0.5f) / 0.25f;
            targetColor = Color.Lerp(dayColor, eveningColor, t);
        }
        else
        {
            float t = (time01 - 0.75f) / 0.25f;
            targetColor = Color.Lerp(eveningColor, nightColor, t);
        }
        _cam.backgroundColor = targetColor;
    }
}