using System.Linq.Expressions;
using UnityEditor;
using UnityEngine;

public class FlyEyeReversedScript : MonoBehaviour
{
    public GameObject apple;
    public Animation animation;
    public GameObject flyingEye;
    public Rigidbody2D rigidbody;
    public float moveSpeed = 3f;
    private Transform applePosition;
    public int health = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        apple = GameObject.FindGameObjectWithTag("apple");
        applePosition = apple.GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if (flyingEye.transform.position.x == applePosition.position.x)
        {
            // Move the flyingEye downward
            rigidbody.velocity = new Vector2(0, transform.position.y - moveSpeed);
        }
        else
        {
            // You can also set horizontal movement if you want the flyingEye to move in the x-axis.
            flyingEye.transform.position = new Vector2(flyingEye.transform.position.x + moveSpeed * Time.deltaTime, flyingEye.transform.position.y);
        }
        // Play the animation
        animation.Play();
        OnTriggerEnter2D(flyingEye.GetComponent<Collider2D>());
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