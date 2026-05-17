using UnityEngine;

// Reads player keyboard input and feeds it to CarController and WeaponManager
[RequireComponent(typeof(CarController))]
public class PlayerInputHandler : MonoBehaviour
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

        // Smooth analog input for movement
        car.throttleInput = Input.GetAxis("Vertical");
        car.steerInput = Input.GetAxis("Horizontal");
        car.brakeInput = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        // Power-up: check multiple methods for reliability
        if (weapon != null)
        {
            bool spacePressed = Input.GetKeyDown(KeyCode.Space);

            // Fallback: also try new Input System if available
            if (!spacePressed)
            {
                try
                {
                    var kb = UnityEngine.InputSystem.Keyboard.current;
                    if (kb != null) spacePressed = kb.spaceKey.wasPressedThisFrame;
                }
                catch { }
            }

            if (spacePressed)
            {
                Debug.Log("SPACE pressed! PowerUp: " + (InventoryManager.Instance != null ? InventoryManager.Instance.currentPowerUp.ToString() : "No inventory"));
                weapon.UseCurrentPowerUp();
            }
        }
    }
}
