using UnityEngine;
using System.Collections;

public enum EngineState
{
    Off,
    BatteryOn,
    Diagnostics,
    EngineOn
}

public enum Gear
{
    P,
    R,
    N,
    D
}

public class KeyboardCarController : MonoBehaviour
{
    [Header("Car Settings")]
    public float acceleration = 10f;
    public float braking = 15f;
    public float steering = 3f;
    public float maxSpeed = 50f;
    
    [Header("Engine & HUD")]
    public CarHUD hud;
    
    public EngineState engineState = EngineState.Off;
    public Gear currentGear = Gear.P;

    private Rigidbody rb;
    private float currentSpeed = 0f;
    private float steerAngle = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null) rb.centerOfMass = new Vector3(0, -1f, 0);
        UpdateHUD();
    }

    void Update()
    {
        HandleInput();
        HandleMovement();
    }

    private void HandleInput()
    {
        // 1. Interruptor de batería (tecla B)
        if (Input.GetKeyDown(KeyCode.B))
        {
            if (engineState == EngineState.Off)
            {
                engineState = EngineState.BatteryOn;
                UpdateHUD();
            }
            else
            {
                // Apagar todo
                engineState = EngineState.Off;
                currentSpeed = 0f;
                UpdateHUD();
            }
        }

        // 2. Cambios de Marcha (1=P, 2=R, 3=N, 4=D)
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            currentGear = Gear.P;
            UpdateHUD();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            currentGear = Gear.R;
            UpdateHUD();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            currentGear = Gear.N;
            UpdateHUD();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4))
        {
            currentGear = Gear.D;
            UpdateHUD();
        }

        // 3. Botón Start (tecla I para Ignition)
        if (Input.GetKeyDown(KeyCode.I))
        {
            if (engineState == EngineState.BatteryOn)
            {
                if (currentGear == Gear.P)
                {
                    StartCoroutine(IgnitionSequence());
                }
                else
                {
                    if (hud != null) hud.ShowAlert("¡Error! Pon el coche en P (Park) para encender.", 3f);
                }
            }
            else if (engineState == EngineState.EngineOn)
            {
                if (hud != null) hud.ShowAlert("El motor ya está encendido.", 2f);
            }
            else if (engineState == EngineState.Off)
            {
                if (hud != null) hud.ShowAlert("Activa primero la batería (B).", 2f);
            }
        }
    }

    private IEnumerator IgnitionSequence()
    {
        engineState = EngineState.Diagnostics;
        UpdateHUD();
        
        if (hud != null) hud.ShowAlert("Realizando autodiagnóstico...", 2f);
        
        // Simular tiempo de autodiagnóstico visual
        yield return new WaitForSeconds(2f);
        
        engineState = EngineState.EngineOn;
        UpdateHUD();
        
        if (hud != null) hud.ShowAlert("Motor ENCENDIDO", 2f);
    }

    private void HandleMovement()
    {
        // Solo podemos acelerar/frenar si el motor está encendido y estamos en D o R
        bool canMove = (engineState == EngineState.EngineOn) && (currentGear == Gear.D || currentGear == Gear.R);

        if (canMove)
        {
            // Aceleración y frenado
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                if (currentGear == Gear.D)
                    currentSpeed += acceleration * Time.deltaTime;
                else if (currentGear == Gear.R)
                    currentSpeed -= acceleration * Time.deltaTime; // Reversa
            }
            else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                // Frenar suavemente hacia 0
                if (currentSpeed > 0) currentSpeed -= braking * Time.deltaTime;
                else if (currentSpeed < 0) currentSpeed += braking * Time.deltaTime;
            }
            else
            {
                currentSpeed *= 0.98f; // Fricción natural
            }
        }
        else
        {
            // Si está apagado o en P/N, se frena naturalmente más rápido
            currentSpeed *= 0.95f;
            
            // Si está en P, el freno es total casi inmediato
            if (currentGear == Gear.P) currentSpeed *= 0.8f; 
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
            steerAngle *= 0.9f;
        }

        // Aplicar movimiento
        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up * steerAngle * currentSpeed * 0.1f);
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, Vector3.zero, Time.fixedDeltaTime * 5f);
        }
    }

    private void UpdateHUD()
    {
        if (hud != null)
        {
            hud.UpdateEngineStatus(engineState.ToString());
            hud.UpdateGear(currentGear.ToString());
        }
    }
}
