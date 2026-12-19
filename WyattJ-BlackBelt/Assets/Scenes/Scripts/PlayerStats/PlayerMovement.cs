using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    public Inventory inventory;
    public Health healing;
    public Image EXPbar;
    public string currentScene;
    public TextMeshProUGUI gold;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(PlayerPrefs.GetInt("gold"));
        gold.text = "Gold:" + PlayerPrefs.GetInt("gold");
        if (currentScene == "Courtyard")
        {
            PlayerPrefs.SetString("CurrentCheckpoint", "Courtyard");
        }
        else if (currentScene == "Pantry")
        {
            PlayerPrefs.SetString("CurrentCheckpoint", "Pantry");
        }
        else if (currentScene == "Armoury")
        {
            PlayerPrefs.SetString("CurrentCheckpoint", "Armoury");
        }
        else if (currentScene == "Dungeon")
        {
            PlayerPrefs.SetString("CurrentCheckpoint", "Dungeon");
        }
        else
        {
            PlayerPrefs.SetString("CurrentCheckpoint", PlayerPrefs.GetString("CurrentCheckpoint"));
        }
            EXPbar.fillAmount = PlayerPrefs.GetFloat("EXPBarFill");
        PlayerPrefs.SetString("CurrentScene", SceneManager.GetActiveScene().name);
        transform.position = new Vector3(PlayerPrefs.GetFloat("Xpos"), PlayerPrefs.GetFloat("Ypos"), 0);
    }

    // Update is called once per frame
    void Update()
    {

        PlayerPrefs.SetFloat("Xpos", transform.position.x);
        PlayerPrefs.SetFloat("Ypos", transform.position.y);
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");
        Vector3 moveDirection = new Vector2(moveX, moveY).normalized;
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Door")
        {
            Debug.Log("NextScene");
            currentScene = collision.gameObject.GetComponent<NextRoom>().nextRoomName;
            transform.position = collision.gameObject.GetComponent<NextRoom>().SpawnFromRoom.transform.position;
            SceneManager.LoadScene(currentScene);
        }
        else if (collision.gameObject.tag == "item")
        {
            inventory.AddItem(collision.gameObject.GetComponent<ItemInfo>().itemData);
            Destroy(collision.gameObject);
            Debug.Log("Pick up");
        }
        else if (collision.gameObject.tag == "HealingStation")
        {           
            healing.Heal(299999999999999999999999999999999999999.99999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999999f);
            Destroy(collision.gameObject);
            if (currentScene == "Pantry")
            {
                PlayerPrefs.SetInt("PantryHealingStation", 0);
            }
            else if (currentScene == "Armoury")
            {
                PlayerPrefs.SetInt("ArmouryHealingStation", 0);
            }
            else if (currentScene == "DungeonHealingStation") 
            {
                PlayerPrefs.SetInt("DungeonHealingStation", 0);
            }
        }
        
    }
}

