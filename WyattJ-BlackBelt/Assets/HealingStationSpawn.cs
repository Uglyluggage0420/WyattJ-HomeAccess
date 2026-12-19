using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealingStationSpawn : MonoBehaviour
{
    public GameObject healingStation;
    public PlayerMovement PlayerMovement;
    // Start is called before the first frame update
    void Start()
    {
       if (PlayerPrefs.GetString("CurrentScene") == "Pantry")
        {
            if (PlayerPrefs.GetInt("PantryHealingStation") == 1)
            {
                Vector3 heal = new Vector3(6.18f, -3.03f, 0f);
                Instantiate(healingStation, heal, transform.rotation);
            }
            else if (PlayerPrefs.GetInt("PantryHealingStation") != 1)
            {
                Destroy(healingStation);
            }
        }
       else if (PlayerPrefs.GetString("CurrentScene") == "Armoury")
        {
            if (PlayerPrefs.GetInt("ArmouryHealingStation") == 1)
            {
                Vector3 heal = new Vector3();//position
                Instantiate(healingStation, heal, transform.rotation);
            }
            else if (PlayerPrefs.GetInt("ArmouryHealingStation") != 1)
            {
                Destroy(healingStation);
            }
        }
       else if (PlayerPrefs.GetString("CurrentScene") == "Dungeon")
        {
            if (PlayerPrefs.GetInt("DungeonHealingStation") == 1)
            {
                Vector3 heal = new Vector3();//position
                Instantiate(healingStation, heal, transform.rotation);
            }
            else if (PlayerPrefs.GetInt("DungeonHealingStation") != 1)
            {
                Destroy(healingStation);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
