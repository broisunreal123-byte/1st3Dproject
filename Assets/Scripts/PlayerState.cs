using UnityEngine;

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

    public float MaxHealth => maxHealth;
    

    //---------PLAYER CALORIES----------


    [SerializeField] private float currentCalories;
    [SerializeField] private float maxCalories;

    public float CurrentCalories
    {
        get { return currentCalories; }
        set { currentCalories = Mathf.Clamp(value, 0f, 100f); }
    }

 
    public float MaxCalories => maxCalories;



    //---------PLAYER HYDRATION----------


    [SerializeField] private float currentHydration;
    [SerializeField] private float maxHydration;

    public float CurrentHydration
    {
        get { return currentHydration; }
        set { currentHydration = Mathf.Clamp(value, 0f, 100f); }
    }


    public float MaxHydration => maxHydration;
   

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
    }



    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.N))
        {
            currentHealth -= 10;
        }

    }
}
