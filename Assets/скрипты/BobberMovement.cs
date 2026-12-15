using UnityEngine;

public class BobberMovement : MonoBehaviour
{
    void Update()
    {
        Vector3 mousePosition = Input.mousePosition; //поиск тек позиции мыши в пикселях

        mousePosition.z = -Camera.main.transform.position.z; //задаем z подготавливаем для перевода из пикс в игровой мир

        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition); //позиция мыши в игровом мире а не в пикселях

        transform.position = new Vector3(transform.position.x, worldPosition.y, transform.position.z); //перемещение поплавка в позицию мыши
    }
}