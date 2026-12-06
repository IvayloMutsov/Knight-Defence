using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class HealthScript : MonoBehaviour
{
    Text lifeScore;
    GameObject body;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lifeScore = GameObject.Find("LifeScore").GetComponent<Text>();
        body = GameObject.Find("Body");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "enemy")
        {
            int takeDamage = int.Parse(lifeScore.text) - 1;
            lifeScore.text = takeDamage.ToString();
            if (int.Parse(lifeScore.text) < 0)
            {
                lifeScore.text = "0";
            }
        }
    }
}
