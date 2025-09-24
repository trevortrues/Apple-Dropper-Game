using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class Basket : MonoBehaviour
{
    public float moveSpeed = 16f;      
    public float leftBound = -8f;
    public float rightBound = 8f;


    Camera cam;
    Rigidbody2D rb;

    float targetX;
    bool shouldMove;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;    
        rb.gravityScale = 0f;                     
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionY;

        var col = GetComponent<BoxCollider2D>();
        col.isTrigger = false;             

        cam = Camera.main;
    }


    void Start()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null)
        {
            gm.RegisterBasket(gameObject);
        }
    }

    void Update()
    {
        shouldMove = false;
        if (cam == null || Mouse.current == null) return;

        var sp = Mouse.current.position.ReadValue();
        float z = cam.WorldToScreenPoint(transform.position).z;
        var wp = cam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, z));

        if (IsClosestBasketToMouse(wp.x))
        {
            targetX = Mathf.Clamp(wp.x, leftBound, rightBound);
            shouldMove = true;
        }
    }

    void FixedUpdate()
    {
        if (!shouldMove) return;

        float maxStep = moveSpeed * Time.fixedDeltaTime;
        float newX = Mathf.MoveTowards(rb.position.x, targetX, maxStep);
        rb.MovePosition(new Vector2(newX, rb.position.y));
    }


    bool IsClosestBasketToMouse(float mouseX)
    {
        float myDistance = Mathf.Abs(mouseX - transform.position.x);
        
        GameObject[] allBaskets = GameObject.FindGameObjectsWithTag("Basket");
        foreach (GameObject other in allBaskets)
        {
            if (other == gameObject) continue;
            
            float otherDistance = Mathf.Abs(mouseX - other.transform.position.x);
            
            if (otherDistance < myDistance - 0.1f)
            {
                return false;
            }
        }
        
        return true;
    }
}
