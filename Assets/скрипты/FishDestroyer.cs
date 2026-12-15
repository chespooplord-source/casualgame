using UnityEngine;

public class FishDestroyer : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, Random.Range(10f, 11f)); //уничтожение рыбок спустя время
    }
}