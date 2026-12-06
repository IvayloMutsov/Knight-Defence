using System.Collections;
using UnityEngine;

public class DamageBoostScript : MonoBehaviour
{
    public BladeScript blade;
    public GameObject player;
    public GameObject pepper;
    public GameObject fire;
    public float damageReset = 3f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fire.SetActive(false);
        pepper.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        ResetDamage(damageReset - 2f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            blade.damage = 5;
            pepper.SetActive(false);
            fire.SetActive(true);
        }
    }

    IEnumerator ResetDamage(float reset)
    {
        yield return new WaitForSeconds(reset);
        blade.damage = 3;
        pepper.SetActive(true);
        fire.SetActive(false);
    }
}
