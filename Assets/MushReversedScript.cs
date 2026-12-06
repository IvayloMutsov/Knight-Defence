using System.Linq.Expressions;
using UnityEditor;
using UnityEngine;

public class MushReversedScript : MonoBehaviour
{
    public GameObject apple;
    public Animation animation;
    public GameObject mushroom;
    public Rigidbody2D rigidbody;
    public float moveSpeed = 2f;
    private Transform applePosition;
    public int health = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        apple = GameObject.FindGameObjectWithTag("apple");
        applePosition = apple.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        mushroom.transform.position = new Vector2(mushroom.transform.position.x + moveSpeed * Time.deltaTime, mushroom.transform.position.y);
        // Play the animation
        animation.Play();
        OnTriggerEnter2D(mushroom.GetComponent<Collider2D>());
    }

    // This method handles collision with the apple
    void OnTriggerEnter2D(Collider2D collider2D)
    {
        if (collider2D.gameObject.tag == "apple")
        {
            Destroy(apple);
        }
    }
}