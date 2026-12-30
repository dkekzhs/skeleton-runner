using TMPro;
using UnityEngine;
using UnityEngine.U2D.Animation;
using UnityEngine.UI; // UI 요소를 사용하기 위해 필요
using System.Collections;
using System;
using System.Linq;
public class GameManager : MonoBehaviour
{
    public static GameManager instance; // 싱글톤 패턴을 사용하여 어디서든 접근 가능하게 함
    private float speed;
    public TextMeshProUGUI scoreText; // 스코어를 표시할 텍스트 UI
    private float score; // 현재 스코어
    public GameObject player; // 캐릭터의 최상위 오브젝트를 참조
    private Boolean playerDead;

    void Awake()
    {
        // 싱글톤 패턴 구현
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject); // 이미 인스턴스가 존재하면 중복 생성 방지
        }
    }

    void Start()
    {
        Time.timeScale = 1f;
        score = 0;
        UpdateScoreText(); // 처음 실행 시 스코어 텍스트 업데이트

    }

    void Update()
    {
        if (playerDead || Time.deltaTime == 0f) return;
        int previous = (int)score;
        score += Time.deltaTime * (1f + 0.4f * (previous / 10));
        if ((int)score != previous) UpdateScoreText();

    }

    void UpdateScoreText()
    {
        // 정수형으로 변환하여 텍스트에 표시
        scoreText.text = "Score : " + (int)score  + " M";
    }

    public void EndGame()
    {

        if (playerDead) return;
        playerDead = true;
        speed = 0f;
        StartCoroutine(HandleGameOver());
    }

    private IEnumerator HandleGameOver()
    {
        DeadPlayer(); // 플레이어 사망 처리
        GamePauseManager.instance.menuBtnDisable();
        LeaderBoardManager.instance.SubmitScore((int)score);
        AudioEffectManager.Instance.AudioClipPlay(0);

        yield return new WaitForSeconds(2f);

        GamePauseManager.instance.DeadPlayer();




        Debug.Log("Game Over");
        Time.timeScale = 0; // 게임 시간을 멈춤
    }

    public string getName()
    {
        if (!PlayerPrefs.HasKey("nickname"))
        {
            PlayerPrefs.SetString("name", initName());
        }
        return PlayerPrefs.GetString("nickname");
    }

    public string initName()
    {
        return "run" + UnityEngine.Random.Range(0, 210000000);
    }

    public void setSpeed(float speed)
    {
        this.speed = speed;
    }
    public float getSpeed()
    {
        return this.speed;
    }

    public Boolean getPlayerDead()
    {
        return this.playerDead;
    }


    public int getScore()
    {
        return (int)this.score;
    }

    private readonly System.Collections.Generic.List<Mesh> pieces = new System.Collections.Generic.List<Mesh>();

    private void DeadPlayer()
    {
        // Snapshot the last rendered pose before the animator or skin resets.
        foreach (var source in player.GetComponentsInChildren<SpriteRenderer>())
        {
            if (!source.enabled || !source.sprite) continue;
            var skin = source.GetComponent<SpriteSkin>();
            var sprite = source.sprite;
            var vertices = skin && skin.HasCurrentDeformedVertices()
                ? skin.GetDeformedVertexPositionData().ToArray()
                : Array.ConvertAll(sprite.vertices, v => (Vector3)v);
            for (int i = 0; i < vertices.Length; i++)
                vertices[i] = source.transform.TransformPoint(vertices[i]);

            var bounds = new Bounds(vertices[0], Vector3.zero);
            foreach (var vertex in vertices) bounds.Encapsulate(vertex);
            for (int i = 0; i < vertices.Length; i++) vertices[i] -= bounds.center;

            var part = new GameObject(source.name) { layer = source.gameObject.layer };
            part.transform.position = bounds.center;
            var mesh = new Mesh
            {
                vertices = vertices,
                uv = sprite.uv,
                triangles = Array.ConvertAll(sprite.triangles, index => (int)index)
            };
            pieces.Add(mesh);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            var visual = part.AddComponent<MeshRenderer>();
            visual.sharedMaterial = source.sharedMaterial;
            visual.sortingLayerID = source.sortingLayerID;
            visual.sortingOrder = source.sortingOrder;
            var properties = new MaterialPropertyBlock();
            properties.SetTexture("_MainTex", sprite.texture);
            visual.SetPropertyBlock(properties);
            part.AddComponent<BoxCollider2D>().size = (Vector2)bounds.size * 0.7f;
            var body = part.AddComponent<Rigidbody2D>();
            body.AddForce(new Vector2(UnityEngine.Random.Range(-2f, 2f),
                UnityEngine.Random.Range(1f, 3f)), ForceMode2D.Impulse);
            body.angularVelocity = UnityEngine.Random.Range(-220f, 220f);
        }
        player.SetActive(false);
    }

    private void OnDestroy()
    {
        foreach (var mesh in pieces) Destroy(mesh);
    }
}
