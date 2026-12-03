using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HydrationBar : MonoBehaviour
{
    private Slider slider;

    public TMP_Text healthCounter;

    public GameObject playerState;

    private float currentHydration, maxHydration;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        slider = GetComponent<Slider>();

    }

    // Update is called once per frame
    void Update()
    {
        currentHydration = playerState.GetComponent<PlayerState>().CurrentHydration;
        maxHydration = playerState.GetComponent<PlayerState>().MaxHydration;

        float fillValue = currentHydration / maxHydration; //0 - 1

        slider.value = fillValue;

        healthCounter.text = currentHydration + "/" + maxHydration;

    }
}
