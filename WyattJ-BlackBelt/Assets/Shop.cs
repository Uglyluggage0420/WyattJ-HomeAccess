using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Shop : MonoBehaviour
{
    public TextMeshProUGUI levelCounter;
    // Start is called before the first frame update
    void Start()
    {
        levelCounter.text = "Level:" + PlayerPrefs.GetInt("PlayerLevel");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
