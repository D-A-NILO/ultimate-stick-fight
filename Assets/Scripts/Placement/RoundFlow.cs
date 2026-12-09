using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Wreckyard.Gameplay
{
    // Runs one round: pick phase, then place phase.
    public class RoundFlow : MonoBehaviour
    {
        [SerializeField] private ItemPile pile;

        [SerializeField] private GameObject startButton;

        private bool isPlacing;

        private void OnEnable()
        {
            pile.AllPicked += HandleAllPicked;
        }

        private void OnDisable()
        {
            pile.AllPicked -= HandleAllPicked;
        }

        // Right-click this component's header in Play mode to start a round.
        [ContextMenu("Start Round")]
        public void StartRound()
        {
            startButton.SetActive(false);
            isPlacing = false;

            foreach (PlayerInput player in PlayerInput.all)
            {
                player.GetComponent<BuildCursor>().enabled = false;
                player.GetComponent<PickPointer>().enabled = true;
            }

            pile.NewPile();
        }

        private void HandleAllPicked()
        {
            StartCoroutine(StartPlacing());
        }

        private IEnumerator StartPlacing()
        {
            startButton.SetActive(true);
            // Wait one frame so the button press that made the last pick can't also place.
            yield return null;

            foreach (PlayerInput player in PlayerInput.all)
            {
                player.GetComponent<PickPointer>().enabled = false;
                player.GetComponent<BuildCursor>().enabled = true;
            }

            isPlacing = true;
        }

        private void Update()
        {
            if (!isPlacing)
            {
                return;
            }

            // The round is over when every player's cursor has switched itself off.
            foreach (PlayerInput player in PlayerInput.all)
            {
                if (player.GetComponent<BuildCursor>().enabled)
                {
                    return;
                }
            }

            isPlacing = false;
            Debug.Log("Everyone has placed their item.");
        }
    }
}