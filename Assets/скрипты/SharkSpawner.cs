using Unity.VisualScripting.AssemblyQualifiedNameParser;
using UnityEngine;
using System.Collections;

public class SharkSpawner : MonoBehaviour
{
    public GameObject SharkPrefab;


    void Start()
    {
        StartCoroutine(SpawnFish());
    }

    IEnumerator SpawnFish()
    {
        while (true) //повтор действия
        {
            float randomY = Random.Range(-4f, -0.5f); //рандом спавн по игрику


            Vector3 spawnPosition = new Vector3(transform.position.x, randomY, transform.position.z); // задача нач позиции спавна рыб


            Instantiate(SharkPrefab, spawnPosition, Quaternion.identity); // респавн рыб постоянный

            yield return new WaitForSeconds(Random.Range(3f, 5f)); // время ожидания между появлением рыб рандом
        }        //^\\
    }           // │ \\
}              //приостановка корутины