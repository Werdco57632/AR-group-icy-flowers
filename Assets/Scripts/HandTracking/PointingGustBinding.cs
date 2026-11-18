using IcyFlowers.Gestures;
using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(UpwardGust))]
public sealed class PointingGustBinding : MonoBehaviour
{
    [SerializeField] HandGestures gestures;
    UpwardGust gust;
    HandGestures subscribed;

    public void Configure(HandGestures source)
    {
        Unsubscribe();
        gestures = source;
        if (isActiveAndEnabled) Subscribe();
    }
    void OnEnable() { Subscribe(); }
    void Start() { if (subscribed == null) Subscribe(); }
    void Subscribe()
    {
        if (gust == null) gust = GetComponent<UpwardGust>();
        if (gestures == null) gestures = FindFirstObjectByType<HandGestures>();
        if (subscribed != null || gestures == null) return;
        subscribed = gestures;
        subscribed.OnPointingUp.AddListener(gust.ActivateGust);
    }
    void Unsubscribe()
    {
        if (subscribed != null) subscribed.OnPointingUp.RemoveListener(gust.ActivateGust);
        subscribed = null;
    }
    void OnDisable() { Unsubscribe(); }
    void OnDestroy() { Unsubscribe(); }
}
