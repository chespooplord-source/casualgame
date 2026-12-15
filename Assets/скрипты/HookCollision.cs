
using UnityEngine;
using UnityEngine.SceneManagement;
public class HookCollision : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Fish")) //если у чего то тег рыба
        {
            fishCounter.AddFish(); //вызываем метод addfish у счетчика рыб
            Destroy(other.gameObject); // а объект с тем тегом уничтожается
        }

        if (other.CompareTag("Shark")) // если у чего то тег акулы
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //активная сцена загружается заново
        }
    }

    public FishCounter fishCounter;
}