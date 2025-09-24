using UnityEngine;

public class Apple : MonoBehaviour
{
    public float fallSpeed = 7f;

    private GameManager gm;
    private bool resolved = false;

    void Start()
    {
        gm = FindFirstObjectByType<GameManager>();
        var parent = gm != null ? gm.GetAppleContainer() : null;  
        if (parent) transform.SetParent(parent);
    }

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        if (!resolved && transform.position.y < -8f)
        {
            resolved = true;

            var col = GetComponent<Collider2D>(); 
            if (col) col.enabled = false;
            var rb = GetComponent<Rigidbody2D>();
            if (rb != null) rb.simulated = false;  
            enabled = false;

            Debug.Log($"[Apple] {gameObject.name} missed at y={transform.position.y:F2}, time={Time.time:F2}");
            
            if (gm) gm.AppleMissed();
            Destroy(gameObject, 0.1f); 
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (!resolved && other.CompareTag("Basket"))
        {
            resolved = true;


            var col = GetComponent<Collider2D>(); if (col) col.enabled = false;
            enabled = false;

            if (gm) gm.AppleCaught();
            Destroy(gameObject);          
        }
    }
}
