using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppleTree : MonoBehaviour
{
    [Header("Set in Inspector")]
    public GameObject applePrefab;
    public float speed = 1f;
    public float leftAndRightEdge = 10f;
    public float chanceToChangeDirections = 0.1f;
    public float secondsBetweenAppleDrops = 1f;

    private float direction = 1f;
    private float baseSpeedAbs;
    private float baseDropSeconds;

    // Start is called before the first frame update
    void Start()
    {
        baseSpeedAbs = Mathf.Max(0f, Mathf.Abs(speed));
        baseDropSeconds = Mathf.Max(0.05f, secondsBetweenAppleDrops);
        direction = speed < 0f ? -1f : 1f;
        Invoke(nameof(DropApple), 2f);
    }

    void DropApple()
    {
        int spawnCount = DifficultyConfig.GetAppleSpawnCountPerDrop();
        for (int i = 0; i < spawnCount; i++)
        {
            GameObject apple = Instantiate<GameObject>(applePrefab);
            apple.transform.position = transform.position;

            // ���ף���Ԥ����©����ײ��/Tag���ᵼ�������޷���ס
            EnsureApplePhysicsSetup(apple);
            ApplySpawnDirection(apple, i, spawnCount);
        }

        float dropInterval = baseDropSeconds / DifficultyConfig.GetAppleDropRateMultiplier();
        Invoke(nameof(DropApple), Mathf.Max(0.05f, dropInterval));
    }

    void ApplySpawnDirection(GameObject apple, int index, int totalCount)
    {
        if (apple == null || totalCount <= 1) return;

        Rigidbody rb = apple.GetComponent<Rigidbody>();
        if (rb == null) return;

        // 扇形对称散开：奇数时中间直落，偶数时两侧对称无中心点
        float center = (totalCount - 1) * 0.5f;
        float spreadStep = 2.2f;
        float horizontal = (index - center) * spreadStep;
        horizontal = Mathf.Clamp(horizontal, -5f, 5f);

        Vector3 velocity = rb.velocity;
        velocity.x = horizontal;
        rb.velocity = velocity;
    }

    void EnsureApplePhysicsSetup(GameObject apple)
    {
        if (apple == null) return;

        // û���κ� Collider ʱ����һ�� SphereCollider ��������ײ���ʹ��
        Collider appleCollider = apple.GetComponent<Collider>();
        if (appleCollider == null)
        {
            SphereCollider sphere = apple.AddComponent<SphereCollider>();
            sphere.radius = 0.5f;
        }

        // �������ǰ� Tag "Apple" �ж��Ƿ����ס
        if (!apple.CompareTag("Apple"))
        {
            apple.tag = "Apple";
        }
    }

    // Update is called once per frame
    void Update()
    {
        float moveSpeed = baseSpeedAbs * DifficultyConfig.GetTreeMoveSpeedMultiplier() * direction;
        transform.position += Vector3.right * moveSpeed * Time.deltaTime;

        if (transform.position.x < -leftAndRightEdge)
        {
            direction = 1f;
        }
        else if (transform.position.x > leftAndRightEdge)
        {
            direction = -1f;
        }

    }
    void FixedUpdate()
    {
        if (Random.value < chanceToChangeDirections)
        {
            direction *= -1f;
        }
    }
}