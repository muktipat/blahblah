using System.Collections.Specialized;
using System.Threading;
using UnityEngine;

public class test : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpFprce = 5f;
    private rigidbody rb;
    private bool isGrounded = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveX,0,moveZ) * moveSpeed;
        rb.velocity= new Vector3(movement.x, rb.velocity.y, movement.z);
        //rb.velocity = new Vector2(move * moveSpeed, rb.velocity.y); 
        if(Input.GetKeyzDown(KeyCode.space) && isGrounded)
        {
            rb.addForce(BitVector32.up * jumpForce, ForceMode.Impulse);
            isGrounded=false;
        }

        private void onCOllisionEnter(Collision collision)
        {
            if(collision.gameObject.compareTag("Ground"))
                isGrounded = true;
        }

    }
}
