using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#elif UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

public class LeaderBoardManager : MonoBehaviour
{
    public static LeaderBoardManager instance;
#if UNITY_ANDROID && !UNITY_EDITOR
    private const string RankingId = "CgkIsuzTx4kfEAIQAQ";
#endif

    void Awake() => instance = this;

#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void SkeletonLogin(int show);
    [UnityEngine.Scripting.Preserve]
    public void GameCenterResult(string key)
    {
        if (NotificationManager.Instance)
            NotificationManager.Instance.ShowLocalizedNotification(key);
    }
    [DllImport("__Internal")] private static extern void SkeletonScore(int score);
#endif

    void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        PlayGamesPlatform.Instance.Authenticate(status => { });
#elif UNITY_IOS && !UNITY_EDITOR
        SkeletonLogin(0);
#endif
    }

    public void ShowSpecificLeaderboard()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        var games = PlayGamesPlatform.Instance;
        if (games.IsAuthenticated())
            games.ShowLeaderboardUI(RankingId);
        else
            games.ManuallyAuthenticate(status =>
            {
                if (!this) return;
                if (status == SignInStatus.Success)
                    games.ShowLeaderboardUI(RankingId);
                else
                    NotificationManager.Instance.ShowLocalizedNotification("LOGIN_FAIL");
            });
#elif UNITY_IOS && !UNITY_EDITOR
        SkeletonLogin(1);
#endif
    }

    public void SubmitScore(int finalScore)
    {
        if (finalScore <= 0) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        var games = PlayGamesPlatform.Instance;
        if (games.IsAuthenticated())
            games.ReportScore(finalScore, RankingId, success =>
            {
                if (this && NotificationManager.Instance)
                    NotificationManager.Instance.ShowLocalizedNotification(
                        success ? "ADD_SUCCESS_SCORE" : "ADD_FAIL_SCORE");
            });
#elif UNITY_IOS && !UNITY_EDITOR
        SkeletonScore(finalScore);
#endif
    }
}
