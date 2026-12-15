using UnityEngine;
using TMPro;

public class FishCounter : MonoBehaviour

{
    public int FishCount = 0; //число на счету по умолчанию
    public TMP_Text counterText; 

    public void AddFish()
    {
        FishCount++; //+1
        counterText.text = "Рыбы: " + FishCount;
    }
}