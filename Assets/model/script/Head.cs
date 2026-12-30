using UnityEngine;

public class Head : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            GameManager.instance.EndGame();
    }
}
