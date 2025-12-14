using UnityEngine;

public class Car : MonoBehaviour
{
    public static Car instance;
    public Rigidbody2D carBody; // Rigidbody2D utama mobil
    public float speed;
    public Axle[] axles;
    private bool isPaused = false;

    // Awake
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    // Pedal
    public void OnGas()
    {
        if (isPaused) return;  // Cegah input saat pause
        SetTorque(-speed);
    }

    public void OnBrake()
    {
        if (isPaused) return;  // Cegah input saat pause
        SetTorque(speed);
    }

    void SetTorque(float speed)
    {
        foreach (Axle axle in axles)
        {
            axle.wheel.AddTorque(speed * axle.speedMultiplier);
        }
    }

    public void PauseCar()
    {
        isPaused = true;
        Debug.Log("Car paused.");
        
        // Hentikan semua roda
        foreach (Axle axle in axles)
        {
            if (axle.wheel != null)
            {
                axle.wheel.angularVelocity = 0f;
                axle.wheel.velocity = Vector2.zero; // Hentikan gerakan roda
            }
        }
        
        // Hentikan dan freeze mobil utama
        if (carBody != null)
        {
            carBody.velocity = Vector2.zero;
            carBody.angularVelocity = 0f;
            carBody.constraints = RigidbodyConstraints2D.FreezeAll;  // Freeze semua gerakan (position, rotation)
        }
    }
    
    public void ResumeCar()
    {
        isPaused = false;
        Debug.Log("Car resumed.");
        
        // Unfreeze mobil utama
        if (carBody != null)
        {
            carBody.constraints = RigidbodyConstraints2D.None;  // Kembali normal
        }
    }
}

[System.Serializable]
public class Axle
{
    public Rigidbody2D wheel;
    public float speedMultiplier;
}