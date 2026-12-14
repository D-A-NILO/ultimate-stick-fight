using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Wreckyard.Gameplay
{

    public class RoundFlow : MonoBehaviour
    {
        private const string CursorMap = "Cursor";
        private const string FightMap = "PlayerControls";

        [SerializeField] private ItemPile pile;
        [SerializeField] private GameObject startButton;
        [SerializeField] private Transform[] fightSpawnPoints;

        private bool isPlacing;

        private void OnEnable()
        {
            pile.AllPicked += HandleAllPicked;
        }

        private void OnDisable()
        {
            pile.AllPicked -= HandleAllPicked;
        }

        [ContextMenu("Start Round")]
        public void StartRound()
        {
            startButton.SetActive(false);
            isPlacing = false;

            foreach (PlayerInput player in PlayerInput.all)
            {
                GetFighter(player).SetActive(false);
                player.SwitchCurrentActionMap(CursorMap);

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

            foreach (PlayerInput player in PlayerInput.all)
            {
                if (player.GetComponent<BuildCursor>().enabled)
                {
                    return;
                }
            }

            isPlacing = false;
            StartFight();
        }

        private void StartFight()
        {
            List<Transform> freeSpawnPoints = new List<Transform>(fightSpawnPoints);

            foreach (PlayerInput player in PlayerInput.all)
            {
                int index = Random.Range(0, freeSpawnPoints.Count);
                Transform spawnPoint = freeSpawnPoints[index];
                freeSpawnPoints.RemoveAt(index);

                GameObject fighter = GetFighter(player);
                fighter.transform.position = spawnPoint.position;
                fighter.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
                fighter.GetComponent<Health>().ResetHealth();
                fighter.SetActive(true);

                player.SwitchCurrentActionMap(FightMap);
            }
        }

        private static GameObject GetFighter(PlayerInput player)
        {
            return player.GetComponentInChildren<Health>(true).gameObject;
        }
    }
}