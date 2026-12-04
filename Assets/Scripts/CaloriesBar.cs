using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CaloriesBar : MonoBehaviour
{
    private Slider slider;

    public TMP_Text healthCounter;

    public GameObject playerState;

    private float currentCalories, maxCalories;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        slider = GetComponent<Slider>();

    }
   
    // Update is called once per frame
    void Update()
    {
        currentCalories = playerState.GetComponent<PlayerState>().CurrentCalories;
        maxCalories = playerState.GetComponent<PlayerState>().MaxCalories;

        float fillValue = currentCalories / maxCalories; //0 - 1

        slider.value = fillValue;

        healthCounter.text = currentCalories + "/" + maxCalories;

    }
}
