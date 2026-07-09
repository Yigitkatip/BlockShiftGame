using UnityEngine;

public class GameStart : MonoBehaviour
{
    void Start()
    {
        // LevelLoader sahnede varsa otomatik başlat
        var loader = FindFirstObjectByType<LevelLoader>();
        if (loader != null)
        {
            // sende hangi fonksiyon varsa onu çağıracağız
            // şimdilik sadece log:
            Debug.Log("GameStart: LevelLoader bulundu -> oyun başlatılacak");
        }
        else
        {
            Debug.LogError("GameStart: LevelLoader bulunamadı!");
        }
    }
}
