using UnityEngine;

/// <summary>
/// Reads player input and feeds it to CarController and WeaponManager.
/// </summary>
[RequireComponent(typeof(CarController))]
public class PlayerInput : MonoBehaviour
{
    private CarController car;
    private WeaponManager weapon;

    void Awake()
    {
        car = GetComponent<CarController>();
        weapon = GetComponent<WeaponManager>();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.raceState != GameManager.RaceState.Racing)
        {
            car.throttleInput = 0f;
            car.steerInput = 0f;
            car.brakeInput = false;
            return;
        }

        // Driving input
        car.throttleInput = Input.GetAxis("Vertical");
        car.steerInput = Input.GetAxis("Horizontal");
        car.brakeInput = Input.GetKey(KeyCode.LeftShift);

        // Use power-up
        if (Input.GetKeyDown(KeyCode.Space) && weapon != null)
        {
            weapon.UseCurrentPowerUp();
        }
    }
}
