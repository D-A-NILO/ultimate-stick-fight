using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackDistance = 0.8f;

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }


    public void Aim(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (mainCamera == null || attackPoint == null)
            return;

        Vector2 aimInput = context.ReadValue<Vector2>();

        Vector2 direction;

        if (context.control.device is Mouse)
        {
            Vector3 mousePosition = new Vector3(
                aimInput.x,
                aimInput.y,
                Mathf.Abs(mainCamera.transform.position.z - transform.position.z)
            );

            mousePosition = mainCamera.ScreenToWorldPoint(mousePosition);

            direction = ((Vector2)mousePosition -
                         (Vector2)transform.position).normalized;
        }
        else
        {
            direction = aimInput.normalized;

            // Prevent the attack point from moving when the stick is released
            if (direction.sqrMagnitude < 0.01f)
                return;
        }

        // Move attack point
        attackPoint.position = transform.position +
                               (Vector3)(direction * attackDistance);

        // Rotate attack point
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        attackPoint.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}


