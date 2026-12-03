using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    private Slider slider;

    public TMP_Text healthCounter;

    public GameObject playerState;

    private float currentHealth, maxHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        slider = GetComponent<Slider>();

    }

    // Update is called once per frame
    void Update()
    {
        currentHealth = playerState.GetComponent<PlayerState>().CurrentHealth;
        maxHealth = playerState.GetComponent<PlayerState>().MaxHealth;

        float fillValue = currentHealth / maxHealth; //0 - 1

        slider.value = fillValue;

        healthCounter.text = currentHealth + "/" + maxHealth;

    }
}
