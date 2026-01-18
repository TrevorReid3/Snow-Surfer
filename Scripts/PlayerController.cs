using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueAmount = 1f;
    [SerializeField] float baseSpeed = 18f;
    [SerializeField] float boostSpeed = 22f;
    [SerializeField] ParticleSystem powerupEffect;
    [SerializeField] ScoreManager scoreManager;

    Vector2 moveVector;
    InputAction moveAction;
    Rigidbody2D myRigidBody2D;
    SurfaceEffector2D surfaceEffector2D;
    

    public bool canMove = true;
    float previousRotation;
    float totalRotation;
    int activePowerupCount;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        myRigidBody2D = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindFirstObjectByType<SurfaceEffector2D>();
    }

    void Update()
    {
        if (!canMove) return;

        moveVector = moveAction.ReadValue<Vector2>();
        CalculateFlips();
        
    }

    void FixedUpdate()
    {
        if (!canMove) return;

        RotatePlayer();
        BoostPlayer();
    }

    void RotatePlayer()
    {
        if (moveVector.x < 0)
        {
            myRigidBody2D.AddTorque(torqueAmount);
        }
        else if (moveVector.x > 0)
        {
            myRigidBody2D.AddTorque(-torqueAmount);
        }
    }

    void BoostPlayer()
    {
        surfaceEffector2D.speed = (moveVector.y > 0) ? boostSpeed : baseSpeed;
    }

    public void CalculateFlips()
    {
        float currentRotation = transform.rotation.eulerAngles.z;

        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);
        
        if (totalRotation > 330 || totalRotation < -330)
        {
            totalRotation = 0;
            scoreManager.AddScore(100);
        }


        previousRotation = currentRotation;
    }

    public void DisableControls()
    {
        canMove = false;
    }

    public void ActivatePowerup(PowerupSO powerup)
    {
        powerupEffect.Play();
        activePowerupCount += 1;

        if (powerup.GetPowerupType() == "speed")
        {
            baseSpeed += powerup.GetValueChange();
            boostSpeed += powerup.GetValueChange();
            
        }

        else if (powerup.GetPowerupType() == "torque")
        {
            torqueAmount += powerup.GetValueChange();
        }
    }

    public void DeactivatePowerup(PowerupSO powerup)
    {
        activePowerupCount -= 1;
        if (activePowerupCount == 0)
        {
            powerupEffect.Stop();
        }

        if (powerup.GetPowerupType() == "speed")
        {
            baseSpeed -= powerup.GetValueChange();
            boostSpeed -= powerup.GetValueChange();
        }
        else if (powerup.GetPowerupType() == "torque")
        {
            torqueAmount -= powerup.GetValueChange();
        }
    }
}
