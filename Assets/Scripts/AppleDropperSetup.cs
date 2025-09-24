using UnityEngine;
using UnityEngine.UI;

public class AppleDropperSetup : MonoBehaviour
{
    public Sprite treeSprite;
    public Sprite appleSprite;
    public Sprite basketSprite;

    public bool autoSetup = true;

    void Start()
    {
        if (autoSetup) SetupGame();
    }

    public void SetupGame()
    {
        if (Camera.main == null)
        {
            var cameraObj = new GameObject("Main Camera");
            var cam = cameraObj.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.transform.position = new Vector3(0, 0, -10);
            cam.orthographic = true;
            cam.orthographicSize = 6;
        }

        var gmObj = FindObjectOfType<GameManager>()?.gameObject;
        if (!gmObj) gmObj = new GameObject("GameManager");
        var gm = gmObj.GetComponent<GameManager>() ?? gmObj.AddComponent<GameManager>();

        var container = GameObject.Find("AppleContainer");
        if (!container) container = new GameObject("AppleContainer");
        gm.appleContainer = container.transform;

        var applePrefab = CreateApplePrefab();
        gm.applePrefab = applePrefab;

        CreateBaskets(gm);
        var treeObj = FindObjectOfType<Tree>()?.gameObject;
        if (!treeObj) treeObj = CreateTree();
        var tree = treeObj.GetComponent<Tree>();
        tree.applePrefab = applePrefab;            
        CreateUI(gm);



    }

    GameObject CreateApplePrefab()
    {
        var applePrefab = new GameObject("ApplePrefab");

        var sr = applePrefab.AddComponent<SpriteRenderer>();
        if (appleSprite != null) sr.sprite = appleSprite; else sr.color = Color.red;

        var collider = applePrefab.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.3f;

        var rb = applePrefab.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic; 

        applePrefab.AddComponent<Apple>();
        applePrefab.tag = "Apple";

        applePrefab.SetActive(false);
        return applePrefab;
    }

    GameObject CreateTree()
    {
        var treeObj = new GameObject("Tree");
        treeObj.transform.position = new Vector3(0, 4, 0.1f);

        var sr = treeObj.AddComponent<SpriteRenderer>();
        if (treeSprite != null) sr.sprite = treeSprite;
        else { sr.color = Color.green; treeObj.transform.localScale = new Vector3(2, 1, 1); }

        var treeScript = treeObj.AddComponent<Tree>();

        var spawnPoint = new GameObject("AppleSpawnPoint");
        spawnPoint.transform.SetParent(treeObj.transform);
        spawnPoint.transform.localPosition = new Vector3(0, -0.5f, 0);
        treeScript.appleSpawnPoint = spawnPoint.transform;

        return treeObj;
    }

    void CreateBaskets(GameManager gm)
    {
        GameObject basket1 = GameObject.Find("Basket1");
        GameObject basket2 = GameObject.Find("Basket2");
        GameObject basket3 = GameObject.Find("Basket3");
        
        if (basket1 && basket2 && basket3)
        {
            Debug.Log("[AppleDropperSetup] Existing baskets found in scene");
            
            basket1.transform.position = new Vector3(-3f, -4f, -0.1f);
            basket2.transform.position = new Vector3(0f, -4f, -0.1f);
            basket3.transform.position = new Vector3(3f, -4f, -0.1f);
            
            if (gm)
            {
                gm.RegisterBasket(basket1);
                gm.RegisterBasket(basket2);
                gm.RegisterBasket(basket3);
            }
            return;
        }
        
        float[] basketPositions = { -3f, 0f, 3f };
        string[] basketNames = { "Basket1", "Basket2", "Basket3" };

        for (int i = 0; i < basketPositions.Length; i++)
        {
            var basketObj = new GameObject(basketNames[i]);
            basketObj.transform.position = new Vector3(basketPositions[i], -4f, -0.1f);
            basketObj.tag = "Basket";

            var sr = basketObj.AddComponent<SpriteRenderer>();
            if (basketSprite != null) sr.sprite = basketSprite;
            else { sr.color = Color.yellow; basketObj.transform.localScale = new Vector3(1.8f, 0.6f, 1); }

            var collider = basketObj.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(2.2f, 1.2f);
            collider.offset = new Vector2(0f, 0.2f);

            var rb = basketObj.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.useFullKinematicContacts = false;

            var basketScript = basketObj.AddComponent<Basket>();
            basketScript.leftBound = -8f;
            basketScript.rightBound = 8f;
            basketScript.moveSpeed = 16f;

            if (gm) gm.RegisterBasket(basketObj);
        }
    }

    void CreateUI(GameManager gm)
    {
        var cam = Camera.main;
        if (!cam)
        {
            Debug.LogError("No Main Camera found for UI.");
            return;
        }

        var canvasObj = GameObject.Find("Canvas");
        if (!canvasObj) canvasObj = new GameObject("Canvas");

        var canvas = canvasObj.GetComponent<Canvas>();
        if (!canvas) canvas = canvasObj.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 1f;          

        var scaler = canvasObj.GetComponent<CanvasScaler>();
        if (!scaler) scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f; 

        if (!canvasObj.GetComponent<GraphicRaycaster>()) canvasObj.AddComponent<GraphicRaycaster>();

        var scoreTextObj = GameObject.Find("ScoreText");
        if (!scoreTextObj)
        {
            scoreTextObj = new GameObject("ScoreText");
            scoreTextObj.transform.SetParent(canvas.transform, false);

            var txt = scoreTextObj.AddComponent<Text>();
            txt.text = "Score: 0\nBaskets: 3";
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.color = Color.white;
            txt.alignment = TextAnchor.UpperLeft;
            txt.raycastTarget = false;

            txt.resizeTextForBestFit = false;
            txt.fontSize = 28;

            var rt = scoreTextObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(20f, -20f); 
            rt.sizeDelta = new Vector2(260f, 70f);

            gm.scoreText = txt;
        }

        var gameOverObj = GameObject.Find("GameOverText");
        if (!gameOverObj)
        {
            gameOverObj = new GameObject("GameOverText");
            gameOverObj.transform.SetParent(canvas.transform, false);

            var txt = gameOverObj.AddComponent<Text>();
            txt.text = "Game Over!";
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.color = Color.red;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.raycastTarget = false;

            txt.resizeTextForBestFit = false;
            txt.fontSize = 64;

            var rt = gameOverObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.6f);
            rt.anchorMax = new Vector2(0.5f, 0.6f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(600f, 150f);

            gameOverObj.SetActive(false);
            gm.gameOverText = txt;
        }
    }



}
