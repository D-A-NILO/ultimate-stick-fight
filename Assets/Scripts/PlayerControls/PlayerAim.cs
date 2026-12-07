using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAim : MonoBehaviour
{
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackDistance = 0.8f;


    private InputAction aimAct;

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;

        aimAct = InputSystem.actions.FindAction("Aim");
    }

    private void Update()
    {
        Aim();
    }

    private void Aim()
    {
        Vector2 mouseScreenPosition = aimAct.ReadValue<Vector2>();

        Vector3 mousePosition = new Vector3(
            mouseScreenPosition.x,
            mouseScreenPosition.y,
            Mathf.Abs(mainCamera.transform.position.z - transform.position.z)
        );

        mousePosition = mainCamera.ScreenToWorldPoint(mousePosition);

        Vector2 direction = (
            (Vector2)mousePosition - (Vector2)transform.position
        ).normalized;

        attackPoint.position = transform.position +
            (Vector3)(direction * attackDistance);

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        attackPoint.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}

