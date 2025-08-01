using UnityEngine;
using System;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance;
    void Awake() => Instance = this;

    public void ShowInterstitial()
    {
        Debug.Log("🟠 Interstitial (stub)");
    }

    public void ShowRewarded(Action onSuccess)
    {
        Debug.Log("🟠 Rewarded (stub) – simulamos éxito inmediato");
        onSuccess?.Invoke();
    }
}
