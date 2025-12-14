using UnityEngine;

public class GameManagerScript : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 60;
    }
}
