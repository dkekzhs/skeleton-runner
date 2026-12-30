using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AdManager : MonoBehaviour
{
    private InterstitialAd _ad;
    private int _nextScene = -1;

    private void Start()
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR && !DEVELOPMENT_BUILD
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(_ =>
        {
            if (!this) return;
#if UNITY_ANDROID
            const string id = "ca-app-pub-2900982499007975/3986401600";
#else
            const string id = "ca-app-pub-2900982499007975/2477846990";
#endif
            InterstitialAd.Load(id, new AdRequest(), (ad, error) =>
            {
                if (!this || error != null || ad == null)
                {
                    ad?.Destroy();
                    return;
                }
                _ad = ad;
                ad.OnAdFullScreenContentClosed += ContinueToGame;
                ad.OnAdFullScreenContentFailed += failure => ContinueToGame();
            });
        });
#endif
    }

    public void OnPlayButtonClicked(int scene)
    {
        if (_nextScene >= 0) return;
        _nextScene = scene;
        if (_ad != null && _ad.CanShowAd() && Random.Range(0, 100) < 2)
            _ad.Show();
        else
            ContinueToGame();
    }

    private void ContinueToGame()
    {
        if (!this || _nextScene < 0) return;
        int scene = _nextScene;
        _nextScene = -1;
        SceneManager.LoadScene(scene);
    }

    private void OnDestroy() => _ad?.Destroy();
}
