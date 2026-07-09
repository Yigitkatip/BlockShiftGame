using System.Collections;
using UnityEngine;

public class BreakableTile : MonoBehaviour
{
    [Header("Visual (optional)")]
    [SerializeField] private Transform visual;

    [Header("FX (optional)")]
    [SerializeField] private ParticleSystem breakFX;
    [SerializeField] private AudioSource breakAudio;

    [Header("Stick To Block")]
    [Tooltip("İlk an: tile block'a yapışık kalsın (block ile beraber düşsün).")]
    [SerializeField] private float stickToBlockTime = 0.18f;

    [Tooltip("Yapışıkken birlikte aşağı inme mesafesi (görsel).")]
    [SerializeField] private float stickDropDistance = 0.18f;

    [Tooltip("Block'a yapışık kalırken tile'ı block'un altına biraz it (içine girmesin).")]
    [SerializeField] private float extraSeparationDown = 0.08f;

    [Header("Release Flight")]
    [SerializeField] private float releaseUpKick = 0.25f;
    [SerializeField] private float releaseSideKick = 0.30f;
    [SerializeField] private float extraDownForce = 2.2f;
    [SerializeField] private float randomSpin = 110f;
    [SerializeField] private float destroyAfter = 2.0f;

    [Header("Shake")]
    [SerializeField] private float preShakeDuration = 0.08f;
    [SerializeField] private float shakeAngle = 10f;
    [SerializeField] private float shakeSpeed = 45f;

    private bool broken;

    public void BreakNow()
    {
        if (broken) return;
        broken = true;

        // Gameplay açısından artık solid olmasın
        foreach (var col in GetComponentsInChildren<Collider>(true))
            col.enabled = false;

        StartCoroutine(BreakRoutine());
    }

    private IEnumerator BreakRoutine()
    {
        if (visual == null) visual = transform;

        if (breakAudio != null) breakAudio.Play();
        if (breakFX != null) breakFX.Play();

        // Block'u bul
        var bc = FindFirstObjectByType<BlockController>();
        Transform blockT = (bc != null) ? bc.transform : null;

        // 1) mini shake (tile üzerinde)
        Quaternion startRot = visual.rotation;
        float t = 0f;
        while (t < preShakeDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / Mathf.Max(0.0001f, preShakeDuration));
            float ang = Mathf.Sin(Time.time * shakeSpeed) * shakeAngle * (1f - k);
            visual.rotation = startRot * Quaternion.Euler(0f, ang, 0f);
            yield return null;
        }
        visual.rotation = startRot;

        // 2) STICK: tile görselini block’a “yapıştır”
        // (block hızlı düşse bile tile block ile birlikte gelir -> iç içe girmez)
        Vector3 worldStart = visual.position;

        Vector3 offsetToBlock = Vector3.zero;
        if (blockT != null)
            offsetToBlock = worldStart - blockT.position;

        // Her frame block'u takip edip, ayrıca biraz aşağı ayıracağız
        float stickDur = Mathf.Max(0.0001f, stickToBlockTime);
        t = 0f;

        while (t < stickDur)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / stickDur);

            // easeOut
            float e = 1f - Mathf.Pow(1f - k, 2f);

            Vector3 basePos = (blockT != null) ? (blockT.position + offsetToBlock) : worldStart;

            // Yapışıkken birlikte aşağı “çek”
            Vector3 down = Vector3.down * (e * stickDropDistance + extraSeparationDown);

            visual.position = basePos + down;

            yield return null;
        }

        // 3) RELEASE: kopar + uçuş + düşüş
        Transform falling = visual;
        falling.SetParent(null, true);

        var rb = falling.gameObject.GetComponent<Rigidbody>();
        if (rb == null) rb = falling.gameObject.AddComponent<Rigidbody>();
        rb.useGravity = true;
        rb.isKinematic = false;

        // collider yoksa ekle (sadece görsel)
        if (falling.gameObject.GetComponent<Collider>() == null)
        {
            var bx = falling.gameObject.AddComponent<BoxCollider>();
            bx.size = Vector3.one;
        }

        // Yan tekme yönü: block'tan dışarı doğru (yoksa random)
        Vector3 sideDir = Random.onUnitSphere;
        sideDir.y = 0f;
        if (sideDir.sqrMagnitude < 0.0001f) sideDir = Vector3.right;
        sideDir.Normalize();

        if (blockT != null)
        {
            Vector3 away = (falling.position - blockT.position);
            away.y = 0f;
            if (away.sqrMagnitude > 0.0001f) sideDir = away.normalized;
        }

        Vector3 kick =
            Vector3.up * releaseUpKick +
            sideDir * releaseSideKick +
            Vector3.down * extraDownForce;

        rb.AddForce(kick, ForceMode.VelocityChange);
        rb.AddTorque(Random.onUnitSphere * randomSpin, ForceMode.VelocityChange);

        // Asıl tile objesini sil (grid zaten empty)
        Destroy(gameObject);
        Destroy(falling.gameObject, destroyAfter);
    }
}





