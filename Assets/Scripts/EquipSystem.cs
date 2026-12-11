using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

public class EquipSystem : MonoBehaviour
{
    public static EquipSystem Instance { get; set; }

    public GameObject quickSlotPanel;

    public List<GameObject> quickSlotList = new List<GameObject>();

    public List<string> itemList = new List<string>();

    void Awake()
    {
        if (Instance != this && Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        PopulateSlotList();
    }

    private void PopulateSlotList()
    {
        foreach (Transform child in quickSlotPanel.transform)
        {
            if (child.CompareTag("QuickSlot"))
            {
                quickSlotList.Add(child.gameObject);
            }
        }
    }

    public void AddToQuickSlot(GameObject itemToEquip)
    {

        //Find the next free slot
        GameObject availableSlot = FindNextEmptySlot();

        //Set transform of our object
        itemToEquip.transform.SetParent(availableSlot.transform, false);

        //Clean name
        String cleanName = itemToEquip.name.Replace("(Clone)", "");

        //Add item to the list
        itemList.Add(cleanName);

        InventorySystem.Instance.RecalculeList();
    }

    private GameObject FindNextEmptySlot()
    {
        foreach(GameObject slot in quickSlotList)
        {
            if (slot.transform.childCount == 0)
            {
                return slot;
            }
        }
        return null;
    }
    
    public bool CheckIfFull()
    {
        
        GameObject availableSlot = FindNextEmptySlot();

        if (availableSlot != null)
        {
            return false;
        } else
        {
            return true;
        }
    }
}
