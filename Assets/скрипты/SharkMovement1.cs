using JetBrains.Annotations;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

public class SharkMovement : MonoBehaviour
{
    public float speed = 3f; // назначаем рыбке скорость

    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime); // перемещаем рыбок влево
    }                                                  //^\\
}                                                     // │ \\
                                                     //чтобы скорость не зависела от фпс 