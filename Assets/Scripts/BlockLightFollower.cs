using UnityEngine;

public class BlockLightFollower : MonoBehaviour
{
    public Transform block;
    public Vector3 offset = new Vector3(0f, 3f, 0f);

    void LateUpdate()
    {
        if (!block) return;

        // Işık blok üstünde dursun ama görünmesin
        transform.position = block.position + offset;
    }
}