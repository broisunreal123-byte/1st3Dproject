using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEditor;
using Unity.VisualScripting;



public class CraftingSystem : MonoBehaviour
{
    public static CraftingSystem Instance { get; private set; }

    public GameObject craftingScreenUI;

    public GameObject toolScreenUI;

    public List<string> inventoryItemList = new List<string>();

    //Category Buttons
    private Button toolsBTN;

    //Craft Buttons
    private Button craftAxeBTN;

    //Requirement text
    private TMP_Text Axereq1, Axereq2;

    public bool isOpen;

    public BluePrint AxeBLP = new("Axe", 2, "Stone", 3, "Stick", 2);
    void Awake()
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

        toolsBTN = craftingScreenUI.transform.Find("ToolsButton").GetComponent<Button>();

        toolsBTN.onClick.AddListener(OpenToolsCategory);

        Axereq1 = toolScreenUI.transform.Find("Axe").transform.Find("req1").GetComponent<TMP_Text>();

        Axereq2 = toolScreenUI.transform.Find("Axe").transform.Find("req2").GetComponent<TMP_Text>();

        craftAxeBTN = toolScreenUI.transform.Find("Axe").Find("CraftAxe").GetComponent<Button>();

        craftAxeBTN.onClick.AddListener(() => CraftAnyItem(AxeBLP));

    }

    private void CraftAnyItem(BluePrint blp)
    {
        //add item into invetory

        InventorySystem.Instance.AddToInvetory(blp.Name);

        //deleting items based on requirements
        if (blp.reqNum == 1)
        {

            InventorySystem.Instance.RemoveItem(blp.R1, blp.R1num);

        }
        else if (blp.reqNum == 2)
        {

            InventorySystem.Instance.RemoveItem(blp.R1, blp.R1num);

            InventorySystem.Instance.RemoveItem(blp.R2, blp.R2num);

        }





        StartCoroutine(calculate());
    }

    public void OpenToolsCategory()
    {

        craftingScreenUI.SetActive(false);

        toolScreenUI.SetActive(true);

    }
    void Update()
    {
        

        if (Input.GetKeyDown(KeyCode.C) && !isOpen)
        {

            craftingScreenUI.SetActive(true);

            isOpen = true;

            Cursor.lockState = CursorLockMode.None;
            
            SelectionManager.Instance.DisableSelection();
            SelectionManager.Instance.GetComponent<SelectionManager>().enabled = false;


        }
        else if (Input.GetKeyDown(KeyCode.C) && isOpen)
        {
            craftingScreenUI.SetActive(false);

            toolScreenUI.SetActive(false);

            isOpen = false;

            Cursor.lockState = CursorLockMode.Locked;

            SelectionManager.Instance.EnableSelection();
            SelectionManager.Instance.GetComponent<SelectionManager>().enabled = true;

        }


    }

    // refreshing items
    public void RefreshNeededItems()
    {
        int stone_count = 0;

        int stick_count = 0;

        inventoryItemList = InventorySystem.Instance.itemList;

        foreach (string itemName in inventoryItemList)

        {
            switch (itemName)
            {
                case "Stone":

                    stone_count++;

                    break;
                case "Stick":

                    stick_count++;

                    break;
            }

            //------AXE------

            Axereq1.text = "-3 Stones [" + stone_count + "]";

            Axereq2.text = "-3 Sticks [" + stick_count + "]";

            if (stone_count >= 3 && stick_count >= 2 && !InventorySystem.Instance.CheckIfFull())
            {

                craftAxeBTN.gameObject.SetActive(true);

            }
            else
            {

                craftAxeBTN.gameObject.SetActive(false);

            }

        }
    }
    public IEnumerator calculate()
    {
        yield return 0; //so theres no delay
        InventorySystem.Instance.RecalculeList();
        RefreshNeededItems();
    }


}
