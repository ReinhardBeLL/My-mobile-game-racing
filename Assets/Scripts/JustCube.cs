using System.Collections;
using UnityEngine;

public class JustCube : MonoBehaviour
{
    void Awake()
    {
        StartCoroutine(CorutineTest());
    }
    IEnumerator CorutineTest()
    {
        while(true)
        {
            Debug.Log("Привет");
            yield return new WaitForSeconds(2f);
        }
    }
}
