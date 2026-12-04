using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System;

public class HydrationBar : MonoBehaviour
{
    private Slider slider;

    public TMP_Text hydrationCounter;

    public GameObject playerState;

    private float currentHydration, maxHydration;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        slider = GetComponent<Slider>();

    }

    void Start()
    {

        currentHydration = maxHydration;

    }

    

    // Update is called once per frame
    void Update()
    {
        float hydrationPercent = currentHydration / maxHydration * 100;
        currentHydration = playerState.GetComponent<PlayerState>().CurrentHydration;
        maxHydration = playerState.GetComponent<PlayerState>().MaxHydration;

        float fillValue = currentHydration / maxHydration; //0 - 1

        slider.value = fillValue;

        hydrationCounter.text = hydrationPercent + "%";

    }
}
