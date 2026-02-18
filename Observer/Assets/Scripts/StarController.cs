using UnityEngine;

public class StarController : MonoBehaviour, IGameTime
{
    [SerializeField] float fadeOutStart = 0.1f;
    [SerializeField] float fadeOutEnd = 0.25f;
    [SerializeField] float fadeInStart = 0.75f;
    [SerializeField] float fadeInEnd = 1f;
    SpriteRenderer _spriteRenderer;
    TimeManager _timeManager;

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _timeManager = FindFirstObjectByType<TimeManager>();
    }

    void OnEnable() => _timeManager?.RegisterObserver(this);
    void OnDisable() => _timeManager?.RemoveObserver(this);

    public void OnTimeUpdated(float time01)
    {
        float alpha = 1f;
        if (time01 < fadeOutStart || time01 > fadeInEnd)
        {
            alpha = 1f;
        }
        else if (time01 >= fadeOutEnd && time01 <= fadeInStart)
        {
            alpha = 0f;
        }
        else if (time01 >= fadeOutStart && time01 < fadeOutEnd)
        {
            float t = Mathf.InverseLerp(fadeOutStart, fadeOutEnd, time01);
            alpha = Mathf.Lerp(1f, 0f, t);
        }
        else if (time01 > fadeInStart && time01 <= fadeInEnd)
        {
            float t = Mathf.InverseLerp(fadeInStart, fadeInEnd, time01);
            alpha = Mathf.Lerp(0f, 1f, t);
        }
        Color color = _spriteRenderer.color;
        color.a = alpha;
        _spriteRenderer.color = color;
    }
}