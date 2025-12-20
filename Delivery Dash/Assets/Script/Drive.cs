using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Drive : MonoBehaviour
{
    [SerializeField] float currentSpeed = 10f;
    [SerializeField] float steerSpeed = 200f;
    [SerializeField] float boostSpeed = 5f;
    [SerializeField] float regularSpeed = 10f;
    [SerializeField] TMP_Text BoostText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float steer = 0f;
        float move = 0f;
        if (Keyboard.current.wKey.isPressed)
        {
            move = 1f;
        }

        else if (Keyboard.current.sKey.isPressed)
        {
            move = -1f;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1f;
        }
       
        else if (Keyboard.current.dKey.isPressed)
        {
            steer = -1f;
        }
        float  moveAmount= move * currentSpeed * Time.deltaTime;
        float  steerAmount= steer * steerSpeed * Time.deltaTime;
        transform.Rotate(0, 0, steerAmount);
        transform.Translate(0, moveAmount, 0);
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            Destroy(collision.gameObject);
            BoostText.gameObject.SetActive(true);
                        currentSpeed+=boostSpeed;
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        currentSpeed=regularSpeed;
        BoostText.gameObject.SetActive(false);
            
    }
}
