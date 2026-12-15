using JetBrains.Annotations;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

public class FishMovement : MonoBehaviour
{
    public float speed = 5f; // назначаем рыбке скорость

    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime); // перемещаем рыбок влево
    }                                                  //^\\
}                                                     // │ \\
                                                     //чтобы скорость не зависела от фпс 