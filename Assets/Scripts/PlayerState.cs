using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class PlayerState : MonoBehaviour
{
    public static PlayerState Instance { get; set; }

    //---------PLAYER HEALTH --------

    [SerializeField] private float currentHealth;
    [SerializeField] private float maxHealth = 100f;

    public float CurrentHealth
    {
        get { return currentHealth; }
        set { currentHealth = Mathf.Clamp(value, 0f, 100f); }
    }

    public float MaxHealth
    {
        get { return maxHealth; }
        set { maxHealth = Mathf.Clamp(value, 0f, 100f); }
    }

    
    

    //---------PLAYER CALORIES----------


    [SerializeField] private float currentCalories;
    [SerializeField] private float maxCalories;

    public float CurrentCalories
    {
        get { return currentCalories; }
        set { currentCalories = Mathf.Clamp(value, 0f, 2000f); }
    }
    public float MaxCalories
    {
        get { return maxCalories; }
        set { maxCalories = Mathf.Clamp(value, 0f, 2000f); }
    }

 
   



    //---------PLAYER HYDRATION----------


    [SerializeField] private float currentHydration;
    [SerializeField] private float maxHydration;

    public float CurrentHydration
    {
        get { return currentHydration; }
        set { currentHydration = Mathf.Clamp(value, 0f, 100f); }
    }

    public float MaxHydration
    {
        get { return maxHydration; }
        set { maxHydration = Mathf.Clamp(value, 0f, 100f); }
    }





    //-----------DISTANCE VALUE--------------

    private Vector3 lastPosition;

    private float distanceTravelled;

    [SerializeField] private GameObject playerPosition;
   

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
        currentHealth = maxHealth;

        currentCalories = maxCalories;

        currentHydration = maxHydration;

        StartCoroutine(DecreaseHydration());
    }

    IEnumerator DecreaseHydration()
    {
        while (true)
        {

            currentHydration -= 0.2f;

             yield return new WaitForSeconds(2f);

        }
    }



    // Update is called once per frame
    void Update()
    {

        distanceTravelled += Vector3.Distance(playerPosition.transform.position, lastPosition);

        lastPosition = playerPosition.transform.position;

        if (distanceTravelled >= 5f)
        {
            distanceTravelled = 0f;

            currentCalories -= 1f;
        }
        if (Input.GetKeyDown(KeyCode.N))
        {
            currentHealth -= 10f;
        }

    }
}
