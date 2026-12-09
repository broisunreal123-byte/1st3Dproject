using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Unity.VisualStudio.Editor;
using Mono.Cecil;
using NUnit.Framework;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{

    public static InventorySystem Instance { get; set; }

    public GameObject ItemInfoUI;

    public GameObject inventoryScreenUI;

    public List<GameObject> slotList = new List<GameObject>();

    public List<string> itemList = new List<string>();

    private GameObject itemToAdd;

    private GameObject whatSlotToEquip;

    public bool isOpen;

   

    //public bool isFull;




    private void Awake()
    {
        if (Instance != null && Instance != this)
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
        isOpen = false;
        PopulateSlotList();
         
    }

    private void PopulateSlotList()
    {
        foreach (Transform child in inventoryScreenUI.transform)
        {
            if (child.CompareTag("Slot"))
            {
                slotList.Add(child.gameObject);
            }
        }
    }

    void Update()
    {
        
        RecalculeList();

        if (Input.GetKeyDown(KeyCode.I) && !isOpen)
        {

            Debug.Log("i is pressed");
            inventoryScreenUI.SetActive(true);
            ItemInfoUI.SetActive(false);
            isOpen = true;
            Cursor.lockState = CursorLockMode.None;
            SelectionManager.Instance.DisableSelection();
            SelectionManager.Instance.GetComponent<SelectionManager>().enabled = false;
            

        }
        else if (Input.GetKeyDown(KeyCode.I) && isOpen)
        {
            inventoryScreenUI.SetActive(false);
            isOpen = false;
            Cursor.lockState = CursorLockMode.Locked;
            SelectionManager.Instance.EnableSelection();
            SelectionManager.Instance.GetComponent<SelectionManager>().enabled = true;
            
        }

    }

    public void AddToInvetory(String name)
    {

        whatSlotToEquip = FindNextEmptySlot();

        itemToAdd = Instantiate
        (Resources.Load<GameObject>(name), whatSlotToEquip.transform.position, whatSlotToEquip.transform.rotation);

        itemToAdd.transform.SetParent(whatSlotToEquip.transform);

        itemList.Add(name);

        RecalculeList();
        CraftingSystem.Instance.RefreshNeededItems();

        

    }

    private GameObject FindNextEmptySlot()
    {
        foreach (GameObject slot in slotList)
        {
            if (slot.transform.childCount == 0)
            {
                return slot;
            }
        }
        return new GameObject();
        
    }

    public bool CheckIfFull()
    {
        int count = 0;
        foreach (GameObject slot in slotList)
        {
            if (slot.transform.childCount > 0)
            {
                count++;
            }
        }
        if (count >= 14)
        {
            return true;
        }
        else
        {
            return false;
        }

    }

    public void RemoveItem(string nameToRemove, int amountToRemove)
    {
        
        int counter = amountToRemove;

        for  (var i = slotList.Count - 1;i>=0;i--)
        {
            
            if(slotList[i].transform.childCount > 0)
            {

                if (slotList[i].transform.GetChild(0).name == nameToRemove + ("(Clone)") && counter != 0)
                {

                    Destroy(slotList[i].transform.GetChild(0).gameObject);

                    counter -=1;

                }
            }
        }

        RecalculeList();

        CraftingSystem.Instance.RefreshNeededItems();
        
    }
    public void RecalculeList()
    {
        itemList.Clear();
        foreach(GameObject slot in slotList)
        {
            if (slot.transform.childCount > 0)
            {
                string name = slot.transform.GetChild(0).name; //name(Clone)
                string str1 = name;
                string str2 = "(Clone)";
                string result = name.Replace(str2,"");
                itemList.Add(result);
            }
        }
    }
}