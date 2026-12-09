using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SelectionManager : MonoBehaviour
{

    public GameObject interaction_Info_UI;
    private TextMeshProUGUI interaction_text;

    public Image crossHair;

    public Image handIcon;


    public static SelectionManager Instance { get; set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        interaction_text = interaction_Info_UI.GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        //Interacting objects
        if (Physics.Raycast(ray, out hit, 10f))
        {
            var interactable = hit.transform.GetComponent<InteractableObject>();

            if (interactable)
            {

                crossHair.enabled = false;

                handIcon.enabled = true;

                interaction_text.text = interactable.GetItemName();

                interaction_Info_UI.SetActive(true);

                if (Input.GetKeyDown(KeyCode.Mouse0))
                {
                    if (!InventorySystem.Instance.CheckIfFull() && !InventorySystem.Instance.isOpen)
                    {
                        
                        InventorySystem.Instance.AddToInvetory(interactable.GetItemName());

                        Destroy(interactable.gameObject);

                        handIcon.enabled = false;

                        crossHair.enabled = true;

                    }
                    else
                    {
                        Debug.Log("Full fat ass!");
                    }
                }
            }
            else
            {
                interaction_Info_UI.SetActive(false);

                crossHair.enabled = true;

                handIcon.enabled = false;
                 
            }

        }
        else
        {
            interaction_Info_UI.SetActive(false);
        }
    }

    public void DisableSelection()
    {
        handIcon.enabled = false;

        crossHair.enabled = false;

        interaction_Info_UI.SetActive(false);
    }

    public void EnableSelection()
    {
        handIcon.enabled = true;

        crossHair.enabled = true;

        interaction_Info_UI.SetActive(true);

    }
}