using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;
using TMPro;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class TutorialBattle : MonoBehaviour
{
    public EnemyHealth enemyHealth;
    public Health PlayerHealth;
    public bool turn;
    public string moveName;
    public Health health;
    private float damage;
    public GameObject slash;
    public GameObject fireball;
    public GameObject failedfireball;
    public SpriteShapeRenderer SpriteShapeRenderer;
    public float speed =  5f;
    public GameObject Enemy;
    public PlayerMovement Scene;
    public Image fireballBar;
    public GameObject emptyfireballBar;
    public TutorialFireballMinigame fireballMinigame;
    public TutorialSlashMinigame slashMinigame;
    public GameObject emptySlashBar;
    public Image slashBar;
    public Image slashHitBar;
    public bool burn;
    public Button Attack1;
    public Button Attack2;
    public Button Attack4;
   // public TextMeshProUGUI EnemyMissed;
    public TextMeshProUGUI GodText;

    public GameObject canvas;
    public GameObject tutorialBackground;
    public List<GameObject> tutorialBlocks;
    public int tutorialCounter;
    public TextMeshProUGUI tutorialText;
        

    // Start is called before the first frame update
    void Start()
    {
     //   EnemyMissed.enabled = false;
        slashMinigame.slashMinigame = false;
        fireballMinigame.minigame = false;
        slash.SetActive(false);
        fireball.SetActive(false);
        failedfireball.SetActive(false);
        fireballBar.GetComponent<Image>().enabled = false;
        emptyfireballBar.GetComponent<Image>().enabled = false;
        Scene.EXPbar.fillAmount = PlayerPrefs.GetFloat("EXPBarFill");
        failedfireball.GetComponent<SpriteRenderer>().enabled = false;
        moveName = "nothing";
        turn = true;
        burn = false;
        GodText.enabled = false;
        tutorialText.enabled = true;
        tutorialText.transform.localPosition = Vector3.zero;
        tutorialText.transform.SetAsLastSibling();
        Attack1.interactable = false;
        Attack2.interactable = false;
        Attack4.interactable = false;
        

       
    }




    // Update is called once per frame
    void Update()
    {


        //if (Input.GetKeyDown(KeyCode.E) && tutorialCounter == tutorialBlocks.Count)
        //{
        //    tutorialBlocks[tutorialCounter - 1].transform.SetParent(canvas.transform, true);
        //    tutorialBlocks[tutorialCounter - 2].transform.SetParent(null);
        //}
        //else if (Input.GetKeyDown(KeyCode.E) && tutorialCounter < tutorialBlocks.Count)
        //{
        //    if (tutorialCounter - 1 >= 1)
        //    {
        //        tutorialBlocks[tutorialCounter - 1].transform.SetParent(canvas.transform, true);
        //        tutorialBlocks[tutorialCounter - 2].transform.SetParent(null);
        //    }
        //    else
        //    {
        //        tutorialBlocks[tutorialCounter - 1].transform.SetParent(tutorialBackground.transform, true);
        //    }

           
        //}

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (tutorialCounter == 0)
            {
                tutorialText.text = "This is you, the player";
                tutorialText.transform.localPosition = new Vector3(-245, -10, 0);
                tutorialBlocks[0].transform.SetParent(tutorialBackground.transform, true);
                tutorialBackground.transform.SetAsLastSibling();
                tutorialText.transform.SetAsLastSibling();
            }
            else if (tutorialCounter == 1)
            {
                tutorialText.text = "This is your health bar";
                tutorialText.transform.localPosition = new Vector3(-30, 190, 0);
                tutorialBlocks[0].transform.SetParent(canvas.transform, true);
                tutorialBlocks[1].transform.SetParent(tutorialBackground.transform, true);
                tutorialBackground.transform.SetAsLastSibling();
                tutorialText.transform.SetAsLastSibling();
            }
            else if (tutorialCounter == 2)
            {
                tutorialText.text = "This is the enemy you are fighting";
                tutorialText.transform.localPosition = new Vector3(245, 136, 0);
                tutorialBlocks[1].transform.SetParent(canvas.transform, true);
                tutorialBlocks[2].transform.SetParent(tutorialBackground.transform, true);
                tutorialBackground.transform.SetAsLastSibling();
                tutorialText.transform.SetAsLastSibling();
            }
            else if (tutorialCounter == 3)
            {
                tutorialText.text = "And this is the enemy's health";
                tutorialText.transform.localPosition = new Vector3(180, 194, 0);
                tutorialBlocks[2].transform.SetParent(canvas.transform, true);
                tutorialBlocks[3].transform.SetParent(tutorialBackground.transform, true);
                tutorialBackground.transform.SetAsLastSibling();
                tutorialText.transform.SetAsLastSibling();
            }
            else if (tutorialCounter == 4)
            {
                tutorialText.text = "This is your slashing move";
                tutorialText.transform.localPosition = new Vector3(100, -50, 0);
                tutorialBlocks[3].transform.SetParent(canvas.transform, true);
                tutorialBlocks[4].transform.SetParent(tutorialBackground.transform, true);
                tutorialBackground.transform.SetAsLastSibling();
                tutorialText.transform.SetAsLastSibling();
            }
            else if (tutorialCounter == 5)
            {
                tutorialText.text = "This is fireball, but can be changed";
                tutorialText.transform.localPosition = new Vector3(280, -175, 0);
                tutorialBlocks[4].transform.SetParent(canvas.transform, true);
                tutorialBlocks[5].transform.SetParent(tutorialBackground.transform, true);
                tutorialBackground.transform.SetAsLastSibling();
                tutorialText.transform.SetAsLastSibling();

            }
            else if (tutorialCounter == 6)
            {
                tutorialText.text = "This is your run move";
                tutorialText.transform.localPosition = new Vector3(320, 25, 0);
                tutorialBlocks[5].transform.SetParent(canvas.transform, true);
                tutorialBlocks[6].transform.SetParent(tutorialBackground.transform, true);
                tutorialBackground.transform.SetAsLastSibling();
                tutorialText.transform.SetAsLastSibling();

            }
            else if (tutorialCounter == 7)
            {
                tutorialText.text = "This is your action bar, where you power up moves";
                tutorialText.transform.localPosition = new Vector3(0, 60, 0);
                tutorialBlocks[6].transform.SetParent(canvas.transform, true);
                tutorialBlocks[7].transform.SetParent(tutorialBackground.transform, true);
                tutorialBackground.transform.SetAsLastSibling();
                tutorialText.transform.SetAsLastSibling();

            }
            else if (tutorialCounter == 8)
            {
                tutorialText.text = "Finally, this is your EXP bar, which isn't important in battle";
                tutorialText.transform.localPosition = new Vector3(0, 110, 0);
                tutorialBlocks[7].transform.SetParent(canvas.transform, true);
                tutorialBlocks[8].transform.SetParent(tutorialBackground.transform, true);
                tutorialBackground.transform.SetAsLastSibling();
                tutorialText.transform.SetAsLastSibling();

            }
            else if (tutorialCounter == 9)
            {
                tutorialText.text = "That's about it. Now test it in battle.";
                tutorialText.transform.localPosition = new Vector3(0,0,0);
                tutorialBlocks[8].transform.SetParent(canvas.transform, true);
                tutorialBackground.SetActive(false);
                fireballBar.GetComponent<Image>().enabled = false;
                emptyfireballBar.GetComponent<Image>().enabled = false;
                slashBar.GetComponent<Image>().enabled = false;
                emptySlashBar.GetComponent<Image>().enabled = false;
                slashHitBar.GetComponent<Image>().enabled = false;
            }
            else if (tutorialCounter == 10)
            {
                tutorialText.text = "Instead of pressing E, just follow my instructions. Press the slash button.";
                Attack1.interactable = true;
            }
                tutorialCounter++;
        }

       
    }

    public void ShowText(string text, float timeShown)
    {
        GodText.enabled = true;
        GodText.text = text;

        Invoke("DestroyText", timeShown);
    }

    void DestroyText()
    {
        GodText.enabled = false;
    }

    void SlashVisuals()
    {
        slash.GetComponent<SpriteShapeRenderer>().enabled = false;
    }

    void FireballVisuals()
    {
        fireball.GetComponent<SpriteRenderer>().enabled = false;
    }

    public void FirstEnemyTurn()
    {
        tutorialText.text = "Now it's the enemy's turn. They will have a base 10% to miss and a 10% chance to hit a crit.";
        Invoke("FirstEnemyMove", 4.5f);
    }
    public void EnemyTurn()
    {
        tutorialText.text = "You burned the enemy, dealing a bit of damage each turn.";
        if (burn == true)
       {
            enemyHealth.EnemyCurrentHealth -= 0.125f;
       }
        Invoke("EnemyMove", 3f);
    }

    public void EnemyMove()
    {
        tutorialText.text = "That was quite a bit of damage. To end the battle, click run.";
        PlayerHealth.TakeDamage(enemyHealth.damage);
        Attack4.interactable = true;
        PlayerTurn();
        turn = true;
    }
    public void FirstEnemyMove()
    {
            Debug.Log("Enemy Missed");
        tutorialText.text = "The enemy missed! Back to your turn.";
        Invoke("UseFireball", 3.5f);
    
    }

    public void UseFireball()
    {
        tutorialText.text = "Now use fireball";
        Attack2.interactable = true;
        Invoke("PlayerTurn", 2.5f);
        turn = true;
    }

    public void MoveSelected()
    {
        if (moveName == "slash")
        {
            Attack1.interactable = false;
            Invoke("SlashMinigameSetup", 0.5f);
        }
        else if (moveName == "fireball")
        {
            Attack2.interactable = false;
            Invoke("FireballMinigameSetup", 0.5f);

       
        }
        else if (moveName == "unique")
        {
            EnemyTurn();
        }
        else if (moveName == "run")
        {
                tutorialText.enabled = false;
                ShowText("You Ran Away!", 1f);
                Debug.Log("You got away");
                Invoke("RanAwayVisuals", 1);
       
                
            

   
        }

    }



    public void PlayerTurn()
    {
        Debug.Log("Your Turn");
 
    }

    public void SlashMove()
    {
      
            Debug.Log("slash");
            moveName = "slash";
            MoveSelected();
            turn = false;
        
        
        
        
    }

    public void FireballMove()
    {
 
            Debug.Log("fireball");
            moveName = "fireball";
            MoveSelected();
            turn = false;
          
            
     


        
    }

    //public void UniqueMove()
    //{
    //    if (turn == true)
    //    {
    //        Debug.Log("unique");
    //        moveName = "unique";
    //        MoveSelected();
    //        turn = false;
    //    }
    //    else
    //    {
    //        Debug.Log("Not Your Turn!");
    //    }
    //}

    public void RunMove(int Run)
    {
 
            Debug.Log("run");
            moveName = "run";
            MoveSelected();
            turn = false;
            

 

    


        
 



    }

    public void FailedFireballVisuals()
    {
        failedfireball.GetComponent<SpriteRenderer>().enabled = false;
    }

    IEnumerator DoDamage(int hitAmount)
    {
        for (int i = 0; i < hitAmount; i++)
        {
            enemyHealth.EnemyCurrentHealth -= 0.05f;
            yield return new WaitForSeconds(0.0075f);
        }
    }

 


    void RanAwayVisuals()
    {
        SceneManager.LoadScene("MainMenu");
    }

    void FireballMinigameSetup()
    {
        tutorialText.text = "Watch the action bar and be ready to mash the spacebar.";
    
        Invoke("FireballMinigameStart", 4f);
        
        



    }

    void SlashMinigameSetup()
    {
        tutorialText.text = "Watch the action bar, and hold space until it fills up to the green box.";
        Invoke("SlashMinigameStart", 4f);
    }

    void SlashMinigameStart()
    {
        slashBar.enabled = true;
        slashBar.fillAmount = 0f;
        slashHitBar.GetComponent<Image>().enabled = true;
        emptySlashBar.GetComponent<Image>().enabled = true;
        slashMinigame.slashMinigame = true;
    }

    public void SlashMinigameWin()
    {
        int critChance = Random.Range(0, 10);
 
        slash.transform.position = new Vector3 (3.88f, -0.88f, 0f);
        slash.GetComponent<SpriteShapeRenderer>().enabled = true;
        Invoke("SlashVisuals", 1);
        StartCoroutine("DoDamage", 10);

        tutorialText.enabled = true;
        tutorialText.text = "Slash is a solid move, dealing 0.5 damage and a 10% to hit for 0.75 instead.";
        Invoke("FirstEnemyTurn", 4.5f);
    }

    public void SlashMinigameLost()
    {
        tutorialText.enabled = false;
        ShowText("You Missed! Try again.", 2f);
        slash.transform.position = new Vector3(-3.5f, -2f, 0f);
        slash.GetComponent<SpriteShapeRenderer>().enabled = true;
        Invoke("SlashVisuals", 1);
        SlashMove();
    }

    void FireballMinigameStart()
    {
        fireballBar.enabled = true;
        fireballBar.fillAmount = 0.3f;
        emptyfireballBar.GetComponent<Image>().enabled = true;
        fireballMinigame.minigame = true;
        
    }

    public void ActivateEnemyTurn()
    {
        EnemyTurn();
    }

    public void FireballMinigameDone()
    {

        burn = true;
           
        fireball.GetComponent<SpriteRenderer>().enabled = true;
        Invoke("FireballVisuals", 1);
        StartCoroutine("DoDamage", 20);
        tutorialText.text = "Fireball has a chance to damage yourself instead, but you deal 1 damage if you hit.";



        Invoke("EnemyTurn", 4f);
    }


}
