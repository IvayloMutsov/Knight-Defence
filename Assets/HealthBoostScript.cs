using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HealthBoostScript : MonoBehaviour
{
    public DamageBoostScript dmg;
    public BladeScript blade;
    public GameObject player;
    public GameObject heart;
    public Text health;
    public float damageReset = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        heart.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        ResetDamage(damageReset);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (blade.damage < 4)
            {
                blade.damage = 4;
            }
            heart.SetActive(false);
            dmg.damageReset += damageReset - 4.5f;
            health.text = (int.Parse(health.text) + 1).ToString();
        }
    }

    IEnumerator ResetDamage(float reset)
    {
        yield return new WaitForSeconds(reset);
        heart.SetActive(true);
    }
}
