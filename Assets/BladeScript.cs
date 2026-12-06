using UnityEngine;

public class BladeScript : MonoBehaviour
{
    FlyingEyeScript eye;
    MushroomScript mushroom;
    SkeletonScript skeleton;
    GoblinScript goblin;
    FlyEyeReversedScript eye2;
    MushReversedScript mushroom2;
    SkeletonReversedScript skeleton2;
    GoblinReversedScript goblin2;
    GameObject gameObject1;
    public Collider2D blade;
    public int damage = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        eye = gameObject.GetComponent<FlyingEyeScript>();
        mushroom = gameObject.GetComponent<MushroomScript>();
        skeleton = gameObject.GetComponent<SkeletonScript>();
        goblin = gameObject.GetComponent<GoblinScript>();
        eye2 = gameObject.GetComponent<FlyEyeReversedScript>();
        skeleton2 = gameObject.GetComponent <SkeletonReversedScript>();
        mushroom2 = gameObject.GetComponent<MushReversedScript>();
        goblin2 = gameObject.GetComponent<GoblinReversedScript>();
    }

    // Update is called once per frame
    void Update()
    {
        OnTriggerEnter2D(blade);
    }

    void OnTriggerEnter2D(Collider2D collider2D){
        gameObject1 = collider2D.gameObject;
         if(collider2D.gameObject.tag == "enemy")
         {
            if (collider2D.gameObject.GetComponent<FlyingEyeScript>() != null)
            {
                eye = collider2D.gameObject.GetComponent<FlyingEyeScript>();
                eye.health -= damage;  // Deduct health

                // If health is 0 or below, destroy the enemy
                if (eye.health <= 0)
                {
                    Destroy(gameObject1);
                }
            }
            else if (collider2D.gameObject.GetComponent<MushroomScript>() != null)
            {
                mushroom = collider2D.gameObject.GetComponent<MushroomScript>();
                mushroom.health -= damage;  // Deduct health

                // If health is 0 or below, destroy the enemy
                if (mushroom.health <= 0)
                {
                    Destroy(gameObject1);
                }
            }
            else if (collider2D.gameObject.GetComponent<SkeletonScript>() != null)
            {
                skeleton = collider2D.gameObject.GetComponent<SkeletonScript>();
                skeleton.health -= damage;  // Deduct health

                // If health is 0 or below, destroy the enemy
                if (skeleton.health <= 0)
                {
                    Destroy(gameObject1);
                }
            }
            else if (collider2D.gameObject.GetComponent<GoblinScript>() != null)
            {
                goblin = collider2D.gameObject.GetComponent<GoblinScript>();
                goblin.health -= damage;  // Deduct health

                // If health is 0 or below, destroy the enemy
                if (goblin.health <= 0)
                {
                    Destroy(gameObject1);
                }
            }
            else if (collider2D.gameObject.GetComponent<FlyEyeReversedScript>() != null)
            {
                eye2 = collider2D.gameObject.GetComponent<FlyEyeReversedScript>();
                eye2.health -= damage;  // Deduct health

                // If health is 0 or below, destroy the enemy
                if (eye2.health <= 0)
                {
                    Destroy(gameObject1);
                }
            }
            else if (collider2D.gameObject.GetComponent<MushReversedScript>() != null)
            {
                mushroom2 = collider2D.gameObject.GetComponent<MushReversedScript>();
                mushroom2.health -= damage;  // Deduct health

                // If health is 0 or below, destroy the enemy
                if (mushroom2.health <= 0)
                {
                    Destroy(gameObject1);
                }
            }
            else if (collider2D.gameObject.GetComponent<SkeletonReversedScript>() != null)
            {
                skeleton2 = collider2D.gameObject.GetComponent<SkeletonReversedScript>();
                skeleton2.health -= damage;  // Deduct health

                // If health is 0 or below, destroy the enemy
                if (skeleton2.health <= 0)
                {
                    Destroy(gameObject1);
                }
            }
            else if (collider2D.gameObject.GetComponent<GoblinReversedScript>() != null)
            {
                goblin2 = collider2D.gameObject.GetComponent<GoblinReversedScript>();
                goblin2.health -= damage;  // Deduct health

                // If health is 0 or below, destroy the enemy
                if (goblin2.health <= 0)
                {
                    Destroy(gameObject1);
                }
            }
        }
    }
}
