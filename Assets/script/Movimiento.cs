using Unity.VisualScripting;
using UnityEngine;

public class Movimiento : MonoBehaviour
{
    float forceAmount = 10f;
    Vector3 fDirection = new Vector3(1f, 0f, 0f);
    int direction = 1;
    Rigidbody rb;
    bool changeForce = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
   private void FixedUpdate()
    {
        if (!changeForce)
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                direction = 1;
                rb.AddForce(fDirection * forceAmount * direction, ForceMode.Force);
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                direction = -1;
                rb.AddForce(fDirection * forceAmount * direction, ForceMode.Force);
            }
        }
        else
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                direction = 1;
                rb.AddTorque(fDirection * forceAmount * direction, ForceMode.Force);
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                direction = -1;
                rb.AddTorque(fDirection * forceAmount * direction, ForceMode.Force);
            }
        }

    }

    private void OnTriggerEnter(Collider other)
    {
       if(other.CompareTag("CambioF"))
        {
            changeForce = !changeForce;
        }
    }
}
