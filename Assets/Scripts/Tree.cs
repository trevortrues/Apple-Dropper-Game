using System.Collections;
using UnityEngine;

public class Tree : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float moveRange = 7f;

    public float appleDropInterval = 1.5f;

    public GameObject applePrefab;

    public Transform appleSpawnPoint;

    private GameManager gm;
    private Transform appleParent;

    private float startX;
    private int dir = 1;

    private Coroutine spawnCo;
    private WaitForSeconds wait;

    void Awake()
    {
        startX = transform.position.x;
    }

    void Start()
    {
        gm = FindAnyObjectByType<GameManager>();
        appleParent = gm != null ? gm.GetAppleContainer() : null;

        appleDropInterval = Mathf.Max(0.05f, appleDropInterval);
        wait = new WaitForSeconds(appleDropInterval);

        if (applePrefab == null)
            Debug.LogError("[Tree] applePrefab is not assigned — apples won't drop.");

        if (spawnCo == null) spawnCo = StartCoroutine(SpawnLoop());
    }

    void OnEnable()
    {
        if (spawnCo == null) spawnCo = StartCoroutine(SpawnLoop());
    }

    void OnDisable()
    {
        if (spawnCo != null) { StopCoroutine(spawnCo); spawnCo = null; }
    }

    void Update()
    {
        transform.Translate(Vector3.right * dir * moveSpeed * Time.deltaTime);
        float x = transform.position.x;
        if (x >= startX + moveRange && dir == 1) dir = -1;
        else if (x <= startX - moveRange && dir == -1) dir = 1;
    }

    IEnumerator SpawnLoop()
    {
        yield return wait;

        while (true)
        {
            bool active = (gm == null || gm.IsGameActive());
            if (active && applePrefab != null)
                SpawnOneApple();

            yield return wait;
        }
    }

    void SpawnOneApple()
    {
        Vector3 pos = (appleSpawnPoint != null ? appleSpawnPoint.position
                                               : transform.position + Vector3.down * -2f);

        GameObject apple = Instantiate(applePrefab, pos, Quaternion.identity, appleParent);
        if (!apple.activeSelf) apple.SetActive(true);
    }

    public void ApplyNewInterval(float newInterval)
    {
        appleDropInterval = Mathf.Max(0.05f, newInterval);
        wait = new WaitForSeconds(appleDropInterval);
        if (spawnCo != null) { StopCoroutine(spawnCo); spawnCo = StartCoroutine(SpawnLoop()); }
    }
}
