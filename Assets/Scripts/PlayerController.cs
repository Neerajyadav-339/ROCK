using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 0;
    public TextMeshProUGUI countText;
    public GameObject winImageObject;
    public TextMeshProUGUI loseText;

    public GameObject restartButton;

    private Rigidbody rb;
    private int count;
    private float movementx;
    private float movementy;

   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        winImageObject.SetActive(false);
        loseText.gameObject.SetActive(false);
        restartButton.SetActive(false);
    }

    void OnMove(InputValue MovementValue)
    {
        Vector2 movementVector = MovementValue.Get<Vector2>();
        movementx = movementVector.x;
        movementy = movementVector.y;
    }

    void SetCountText()
    { 
       countText.text = "Count: " + count.ToString();
        if (count >= 11)
        {
            winImageObject.SetActive(true);
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }


    void FixedUpdate()
    {
  
        Vector3 movement = new Vector3 (movementx, 0.0f, movementy); 
        rb.AddForce(movement * speed);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            loseText.gameObject.SetActive(true);
            loseText.GetComponent<TextMeshProUGUI>().text = "You Lose";
            restartButton.SetActive(true);


        }
            }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUP"))
        {
            other.gameObject.SetActive(false);
            count++;
            
            SetCountText();
        }
    }
}
