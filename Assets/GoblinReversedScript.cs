using System.Linq.Expressions;
using UnityEditor;
using UnityEngine;

public class GoblinReversedScript : MonoBehaviour
{
    public GameObject apple;
    public Animation animation;
    public GameObject goblin;
    public Rigidbody2D rigidbody;
    public float moveSpeed = 5f;
    private Transform applePosition;
    public int health = 4;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        apple = GameObject.FindGameObjectWithTag("apple");
        applePosition = apple.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        goblin.transform.position = new Vector2(goblin.transform.position.x + moveSpeed * Time.deltaTime, goblin.transform.position.y);
        // Play the animation
        animation.Play();
        OnTriggerEnter2D(goblin.GetComponent<Collider2D>());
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