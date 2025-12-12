using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("”правление")]
    [SerializeField]
    private float speed = 5.0f;
    [SerializeField]
    private float turnSpeed = 5.0f;
    [SerializeField]
    private bool stay = false;
    [SerializeField]
    private bool isSecondPlayer = false;


    private float horizontalInput;
    private float forwardInput;
    private float lockZ;
    private string HorizontalAxis = "Horizontal";
    //private string VerticalAxis = "Vertical";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lockZ = transform.position.z;
        if (isSecondPlayer) {
            HorizontalAxis = "Horizontal1";
            //VerticalAxis = "Vertical1";
        }
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis(HorizontalAxis);
        forwardInput = (Input.GetAxis("Vertical1") + Input.GetAxis("Vertical") > 0) ? 1 : 0;

        //Move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed * forwardInput);

        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * horizontalInput);

        if (stay)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, lockZ);
        }
    }
}
