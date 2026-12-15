using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public string weaponKeyName;
    public float currentWeaponLevel;

    [SerializeField] public GameObject normal;
    [SerializeField] public GameObject rare;
    [SerializeField] public GameObject epic;
    [SerializeField] public GameObject legendary;
    
    private NewShopManager shopManager;
        
        
        
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shopManager = FindAnyObjectByType<NewShopManager>();
    }

    // Update is called once per frame
    void Update()
    {
        currentWeaponLevel = shopManager.weaponsDico[weaponKeyName];
        if(currentWeaponLevel <= 0)
        {
            currentWeaponLevel = 0;
        }
        else if(currentWeaponLevel >= 4)
        {
            currentWeaponLevel = 4;
        }
        
        normal.SetActive(currentWeaponLevel == 1);
        rare.SetActive(currentWeaponLevel == 2);
        epic.SetActive(currentWeaponLevel == 3);
        legendary.SetActive(currentWeaponLevel == 4);
        
    }
}
