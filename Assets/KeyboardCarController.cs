using UnityEngine;

public class KeyboardCarController : MonoBehaviour
{
    public float acceleration = 10f;
    public float braking = 15f;
    public float steering = 3f;
    public float maxSpeed = 50f;
    
    private Rigidbody rb;
    private float currentSpeed = 0f;
    private float steerAngle = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Bajar el centro de masa para evitar que vuelque fácilmente
        rb.centerOfMass = new Vector3(0, -1f, 0);
    }

    void Update()
    {
        // Aceleración y frenado
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            currentSpeed += acceleration * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            currentSpeed -= braking * Time.deltaTime;
        }
        else
        {
            // Fricción natural
            currentSpeed *= 0.98f;
        }

        // Limitar velocidad
        currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed / 2, maxSpeed);

        // Dirección
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            steerAngle -= steering * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            steerAngle += steering * Time.deltaTime;
        }
        else
        {
            steerAngle *= 0.9f; // Retorno al centro
        }

        // Aplicar movimiento
        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up * steerAngle * currentSpeed * 0.1f);
    }
    void FixedUpdate()
    {
        // Frena la rotación loca (vueltas infinitas) cuando choca
        rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, Vector3.zero, Time.fixedDeltaTime * 5f);
    }
}
