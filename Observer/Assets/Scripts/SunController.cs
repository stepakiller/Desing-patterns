using UnityEngine;

public class SunController : MonoBehaviour, IGameTime
{
    public Transform posNightStart;
    public Transform posZenith;
    public Transform posNightEnd;
    TimeManager _timeManager;
    void Awake() => _timeManager = FindFirstObjectByType<TimeManager>();

    void OnEnable() => _timeManager?.RegisterObserver(this);
    void OnDisable() => _timeManager?.RemoveObserver(this);

    public void OnTimeUpdated(float time01)
    {
        Vector3 targetPos;
        if (time01 >= 0.25f && time01 <= 0.75f)
        {
            float dayT = (time01 - 0.25f) / 0.5f;
            if (dayT < 0.5f)
            {
                float riseT = dayT / 0.5f;
                targetPos = Vector3.Lerp(posNightStart.position, posZenith.position, riseT);
            }
            else
            {
                float setT = (dayT - 0.5f) / 0.5f;
                targetPos = Vector3.Lerp(posZenith.position, posNightEnd.position, setT);
            }
        }
        else
        {
            float relativeNightTime;
            if (time01 > 0.75f) relativeNightTime = time01 - 0.75f;
            else relativeNightTime = time01 + 0.25f; 
            float nightT = relativeNightTime / 0.5f;
            targetPos = Vector3.Lerp(posNightEnd.position, posNightStart.position, nightT);
            targetPos.y -= 3.0f * Mathf.Sin(nightT * Mathf.PI); 
        }

        transform.position = targetPos;
    }
}