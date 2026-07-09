using UnityEngine;
using UnityEngine.Video;

public class VideoAutoPlay : MonoBehaviour
{
    void Start()
    {
        GetComponent<VideoPlayer>().Play();
    }
}
