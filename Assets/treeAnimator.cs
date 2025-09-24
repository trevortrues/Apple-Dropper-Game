using UnityEngine;

[DisallowMultipleComponent]
public class TreeAnimate : MonoBehaviour
{
    public float frequency = 0.5f;
    [Range(0f, 0.5f)] public float amplitude = 0.15f;

    public bool keepVolume = true;
    public bool play = true;
    public bool respectAnimatorSpeed = false;

    Vector3 baseLocalScale;
    Vector3 baseLocalPos;
    float baseHeightLocal;    
    float phase;
    SpriteRenderer sr;
    Animator anim;

    void Awake()
    {
        var tr = transform;
        baseLocalScale = tr.localScale;
        baseLocalPos = tr.localPosition;

        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        float spriteHeightLocal = (sr && sr.sprite) ? sr.sprite.bounds.size.y : 1f;
        baseHeightLocal = spriteHeightLocal * baseLocalScale.y;

        phase = 0f;
    }

    void OnEnable()
    {
        baseLocalScale = transform.localScale;
        baseLocalPos = transform.localPosition;

        float spriteHeightLocal = (sr && sr.sprite) ? sr.sprite.bounds.size.y : 1f;
        baseHeightLocal = spriteHeightLocal * baseLocalScale.y;

        phase = 0f;
    }

    void Update()
    {
        if (!play) return;

        float speedFactor = (respectAnimatorSpeed && anim) ? Mathf.Max(0f, anim.speed) : 1f;
        phase += Mathf.Max(0f, frequency) * Time.deltaTime * speedFactor;

        float s = 1f + Mathf.Sin(phase * Mathf.PI * 2f) * amplitude;

        float y = baseLocalScale.y * s;
        float x = keepVolume ? baseLocalScale.x / Mathf.Max(0.0001f, s) : baseLocalScale.x;
        transform.localScale = new Vector3(x, y, baseLocalScale.z);

        float offsetLocalY = (baseHeightLocal * (s - 1f)) * 0.5f;
        var lp = transform.localPosition;
        lp.y = baseLocalPos.y + offsetLocalY;
        transform.localPosition = lp;
    }


    public void ResetPose()
    {
        transform.localScale = baseLocalScale;
        transform.localPosition = baseLocalPos;
        phase = 0f;
    }
}
