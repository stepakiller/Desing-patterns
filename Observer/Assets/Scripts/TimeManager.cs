using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    [SerializeField] float dayDurationInSeconds = 24f;
    List<IGameTime> _observers = new List<IGameTime>();
    float _currentTime;
    public void RegisterObserver(IGameTime observer)
    {
        if (!_observers.Contains(observer)) _observers.Add(observer);
    }

    public void RemoveObserver(IGameTime observer)
    {
        if (_observers.Contains(observer)) _observers.Remove(observer);
    }

    void Update()
    {
        _currentTime += Time.deltaTime;
        _currentTime %= dayDurationInSeconds;
        float timeProgress = _currentTime / dayDurationInSeconds;
        NotifyObservers(timeProgress);
    }

    void NotifyObservers(float timeProgress)
    {
        for (int i = 0; i < _observers.Count; i++) _observers[i].OnTimeUpdated(timeProgress);
    }
}