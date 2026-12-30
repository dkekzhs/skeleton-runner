using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Run with -executeMethod SkeletonCheck.Run in a QA copy under Assets/Editor.
[InitializeOnLoad]
public static class SkeletonCheck
{
    static int last, frames, death = -1, finalScore, expected;
    static SkeletonCheck() => EditorApplication.update += Tick;

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/GameScene.unity");
        SessionState.SetBool("SkeletonCheck", true);
        EditorApplication.isPlaying = true;
    }

    static void Tick()
    {
        if (!SessionState.GetBool("SkeletonCheck", false) || !Application.isPlaying ||
            last == Time.frameCount) return;
        last = Time.frameCount;
        Time.captureFramerate = 30;
        if (++frames > 180) { EditorApplication.Exit(2); return; }
        var game = GameManager.instance;
        if (!game) return;
        if (frames == 6)
        {
            foreach (var sprite in game.player.GetComponentsInChildren<SpriteRenderer>())
                if (sprite.enabled && sprite.sprite) expected++;
            var head = game.player.GetComponent<StorkController>().head;
            head.GetComponent<Rigidbody2D>().AddTorque(100, ForceMode2D.Impulse);
        }
        if (!game.getPlayerDead()) return;
        if (death < 0)
        {
            death = frames;
            finalScore = game.getScore();
            game.EndGame();
        }
        if (frames < death + 68) return;
        int pieces = 0;
        foreach (var part in game.gameObject.scene.GetRootGameObjects())
            if (part.GetComponent<Rigidbody2D>() && part.GetComponent<MeshFilter>()) pieces++;
        bool pass = pieces == expected && expected > 0 && !game.player.activeSelf &&
            game.getScore() == finalScore && game.getSpeed() == 0 &&
            Time.timeScale == 0 && GamePauseManager.instance.deadMneuPanel.activeSelf;
        Debug.Log($"SkeletonCheck pass={pass} pieces={pieces}/{expected} deathFrame={death}");
        EditorApplication.Exit(pass ? 0 : 1);
    }
}
