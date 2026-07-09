using UnityEngine;
using UnityEngine.Video;

public class VideoHardDebug : MonoBehaviour
{
    void Start()
    {
        var vp = GetComponent<VideoPlayer>();
        vp.errorReceived += (v, e) => Debug.LogError("VIDEO ERROR: " + e);
        vp.started += (v) => Debug.Log("VIDEO STARTED");
        vp.prepareCompleted += (v) =>
            Debug.Log($"VIDEO READY {v.width}x{v.height}");

        vp.Prepare();
        vp.Play();
    }
}
