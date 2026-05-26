using UnityEngine;
using UnityEngine.UI;

public class Basket : MonoBehaviour
{
    [Header("Set Dynamically")]
    public Text scoreGT;

    // �? GameOver 用的最终分�?
    public static int finalScore;

    void Start()
    {
        SfxManager.EnsureInstance();
        finalScore = 0;

        GameObject scoreGO = GameObject.Find("ScoreCounter");
        if (scoreGO != null)
        {
            scoreGT = scoreGO.GetComponent<Text>();
        }

        if (scoreGT != null)
        {
            scoreGT.text = "得分: 0";
        }
    }

    void Update()
    {
        Vector3 mousePos2D = Input.mousePosition;
        mousePos2D.z = -Camera.main.transform.position.z;
        Vector3 mousePos3D = Camera.main.ScreenToWorldPoint(mousePos2D);

        Vector3 pos = transform.position;
        pos.x = mousePos3D.x;
        transform.position = pos;
    }

    private void HandleAppleHit(GameObject other)
    {
        if (other == null) return;

        // 优先按组件识别，避免 Tag 配置错误导致“接不住”
        bool isApple = other.GetComponent<Apple>() != null || other.CompareTag("Apple");
        if (isApple)
        {
            SfxManager.EnsureInstance().PlayCatchApple();
            Destroy(other);

            if (scoreGT != null)
            {
                int score = finalScore;
                score += 100;
                scoreGT.text = "得分: " + score;
                finalScore = score;

                if (score > HighScore.score)
                {
                    HighScore.score = score;
                }
            }
        }
    }

    private void OnCollisionEnter(Collision coll)
    {
        HandleAppleHit(coll.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        HandleAppleHit(other.gameObject);
    }
}