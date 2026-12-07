using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManger : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnpoints;

    private bool keyboardMouseJoined = false;
    private bool gamepadJoined = false;


    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current == null) return;

        if (!keyboardMouseJoined && Keyboard.current.spaceKey.wasPressedThisFrame)
        { 
            var player = PlayerInput.Instantiate(playerPrefab, controlScheme: "Keyboard and Mouse", pairWithDevice: Keyboard.current);

            if (spawnpoints.Length > 0)
            { 
                player.transform.position = spawnpoints[0].position;
            }

            keyboardMouseJoined = true;
        }

        foreach (var gamepad in Gamepad.all)
        {
            if (gamepad.buttonSouth.wasPressedThisFrame && !gamepadJoined)
            {
                PlayerInput.Instantiate(playerPrefab, controlScheme: "Controller", pairWithDevice: gamepad);

                gamepadJoined = true;
            }

            
        }
    }
}
