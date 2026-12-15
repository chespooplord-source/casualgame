using Unity.VisualScripting.AssemblyQualifiedNameParser;
using UnityEngine;
using System.Collections;

public class FishSpawner : MonoBehaviour
{
    public GameObject CommonFishPrefab;
    public GameObject RareFishPrefab;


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

            Instantiate(CommonFishPrefab, spawnPosition, Quaternion.identity); // респавн рыб постоянный


            yield return new WaitForSeconds(Random.Range(0.005f, 1.5f)); // время ожидания между появлением рыб рандом
        }       //^\\
    }          // │ \\
}             //приостановка корутины