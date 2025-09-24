using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class GameManager : MonoBehaviour
{
    public GameObject applePrefab;
    public Transform appleContainer;
    public List<GameObject> baskets = new List<GameObject>();
    public static GameManager Instance { get; private set; }

    public Text scoreText;
    public Text gameOverText;
    public Button restartButton;

    private int score = 0;
    private bool gameActive = true;

    int _lastMissFrame = -1;  
    private float lastMissTime = -1f;
    private float missedCooldown = 0.5f; 


    public void RegisterBasket(GameObject basket)
    {
        if (!basket) return;
        if (!baskets.Contains(basket))
        {
            baskets.Add(basket);
            Debug.Log($"[GameManager] Registered basket: {basket.name}. Total baskets: {baskets.Count}");
        }
        UpdateScoreText();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"[GM] Duplicate on {name}. Destroying this one.");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        baskets.Clear();
        Debug.Log("[GameManager] Starting fresh basket registration");

        if (!appleContainer)
        {
            var container = GameObject.Find("AppleContainer");
            if (container) appleContainer = container.transform;
        }

        if (!scoreText)
        {
            var scoreObj = GameObject.Find("ScoreText");
            if (scoreObj) scoreText = scoreObj.GetComponent<Text>();
        }

        if (gameOverText) gameOverText.gameObject.SetActive(false);
        if (restartButton) restartButton.gameObject.SetActive(false);

        GameObject basket1 = GameObject.Find("Basket1");
        GameObject basket2 = GameObject.Find("Basket2");
        GameObject basket3 = GameObject.Find("Basket3");

        if (basket1) { baskets.Add(basket1); Debug.Log($"[GameManager] Added Basket1. Count: {baskets.Count}"); }
        if (basket2) { baskets.Add(basket2); Debug.Log($"[GameManager] Added Basket2. Count: {baskets.Count}"); }
        if (basket3) { baskets.Add(basket3); Debug.Log($"[GameManager] Added Basket3. Count: {baskets.Count}"); }

        if (baskets.Count == 0)
        {
            Debug.Log("[GameManager] No named baskets found, searching by tag...");
            var basketObjects = GameObject.FindGameObjectsWithTag("Basket");
            foreach (var b in basketObjects)
            {
                if (!baskets.Contains(b))
                {
                    baskets.Add(b);
                    Debug.Log($"[GameManager] Found basket by tag: {b.name}");
                }
            }
        }

        Debug.Log($"[GameManager] Final basket count: {baskets.Count}");
        for (int i = 0; i < baskets.Count; i++)
        {
            if (baskets[i] != null)
                Debug.Log($"  Basket[{i}]: {baskets[i].name}");
        }

        UpdateScoreText();
    }

    public void AppleCaught()
    {
        if (!gameActive) return;
        score += 10;
        UpdateScoreText();
    }

    public void AppleMissed()
    {
        if (Time.frameCount == _lastMissFrame)
        {
            Debug.Log("[GM] Duplicate miss in same frame ignored");
            return;
        }
        
        if (Time.time - lastMissTime < missedCooldown)
        {
            Debug.Log($"[GM] Miss ignored - cooldown active. Time since last miss: {Time.time - lastMissTime:F2}s");
            return;
        }
        
        _lastMissFrame = Time.frameCount;
        lastMissTime = Time.time;

        Debug.Log($"[GameManager] AppleMissed called! Current basket count: {baskets.Count}");

        baskets.RemoveAll(b => b == null);

        if (baskets.Count == 0)
        {
            var found = GameObject.FindGameObjectsWithTag("Basket");
            foreach (var b in found) if (!baskets.Contains(b)) baskets.Add(b);
            Debug.Log($"[GameManager] Found and added {baskets.Count} baskets from scene");
        }

        if (baskets.Count > 0)
        {
            var basketToRemove = baskets[baskets.Count - 1];
            string basketName = basketToRemove ? basketToRemove.name : "null";
            baskets.RemoveAt(baskets.Count - 1);

            if (basketToRemove)
            {
                Debug.Log($"[GameManager] Destroying basket: {basketName} at time {Time.time:F2}");
                Destroy(basketToRemove);
            }

            if (baskets.Count == 0)
            {
                Debug.Log("[GameManager] No baskets left - Game Over!");
                GameOver();
            }
            else
            {
                Debug.Log($"[GameManager] Baskets remaining: {baskets.Count}");
                UpdateScoreText();
            }
        }
        else
        {
            Debug.Log("[GameManager] No baskets to remove - Game Over!");
            GameOver();
        }
    }

    void GameOver()
    {
        gameActive = false;
        if (gameOverText)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "Game Over!\nFinal Score: " + score;
        }
        if (restartButton) restartButton.gameObject.SetActive(true);
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public bool IsGameActive() => gameActive;

    public Transform GetAppleContainer() => appleContainer;

    void UpdateScoreText()
    {
        if (scoreText)
            scoreText.text = $"Score: {score}\nBaskets: {baskets.Count}";
    }
}
