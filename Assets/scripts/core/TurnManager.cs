using UnityEngine;
using System;

namespace OneMoreFloor.Core
{
    /// <summary>
    /// Defines the possible states of the turn system.
    /// PlayerTurn  - Player may act and issue commands.
    /// EnemyTurn   - AI units perform their actions.
    /// Busy        - Temporary lockout state used during animations or transitions.
    /// </summary>
    public enum TurnState
    {
        PlayerTurn,
        EnemyTurn,
        Busy
    }

    /// <summary>
    /// Central authority for managing turn order in the tactical game.
    /// Controls transitions between player and enemy turns, broadcasts turn events,
    /// and ensures deterministic sequencing of gameplay actions.
    ///
    /// This class is the backbone of the turn-based loop and is referenced by:
    /// - TileSelectionManager
    /// - PlayerController
    /// - EnemyAI
    /// - UI systems (End Turn button)
    /// - Ability and action systems
    /// </summary>
    public class TurnManager : MonoBehaviour
    {
        /// <summary>
        /// Global singleton instance for easy access.
        /// Ensures only one TurnManager exists in the scene.
        /// </summary>
        public static TurnManager Instance { get; private set; }

        /// <summary>
        /// The current active turn state.
        /// </summary>
        public TurnState CurrentState { get; private set; }

        /// <summary>
        /// Fired when the player's turn begins.
        /// UI and player systems subscribe to this event.
        /// </summary>
        public event Action OnPlayerTurnStarted;

        /// <summary>
        /// Fired when the enemy turn begins.
        /// Enemy AI systems subscribe to this event.
        /// </summary>
        public event Action OnEnemyTurnStarted;

        /// <summary>
        /// Fired whenever a turn ends (player or enemy).
        /// Useful for cleanup, UI updates, and state resets.
        /// </summary>
        public event Action OnTurnEnded;

        /// <summary>
        /// Ensures singleton integrity and initializes the instance.
        /// </summary>
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        /// <summary>
        /// Begins the turn cycle when the scene starts.
        /// </summary>
        private void Start()
        {
            StartPlayerTurn();
        }

        /// <summary>
        /// Sets the state to PlayerTurn and notifies listeners.
        /// Called at the start of the game and after enemy turns.
        /// </summary>
        private void StartPlayerTurn()
        {
            CurrentState = TurnState.PlayerTurn;
            Debug.Log("Player Turn Started");

            OnPlayerTurnStarted?.Invoke();
        }

        /// <summary>
        /// Ends the player's turn and transitions to the enemy turn.
        /// Called by UI or PlayerController when the player ends their turn.
        /// </summary>
        public void EndPlayerTurn()
        {
            if (CurrentState != TurnState.PlayerTurn)
                return;

            Debug.Log("Player Turn Ended");
            OnTurnEnded?.Invoke();

            StartEnemyTurn();
        }

        /// <summary>
        /// Sets the state to EnemyTurn and notifies listeners.
        /// Triggers enemy AI behavior.
        /// </summary>
        private void StartEnemyTurn()
        {
            CurrentState = TurnState.EnemyTurn;
            Debug.Log("Enemy Turn Started");

            OnEnemyTurnStarted?.Invoke();

            // Placeholder for real enemy AI logic.
            // Replace this with a proper enemy action sequence.
            Invoke(nameof(FinishEnemyTurn), 1f);
        }

        /// <summary>
        /// Completes the enemy turn and transitions back to the player turn.
        /// </summary>
        private void FinishEnemyTurn()
        {
            Debug.Log("Enemy Turn Ended");
            OnTurnEnded?.Invoke();

            StartPlayerTurn();
        }

        /// <summary>
        /// Returns true if the game is currently in the player's turn.
        /// Used by input and action systems to gate behavior.
        /// </summary>
        public bool IsPlayerTurn()
        {
            return CurrentState == TurnState.PlayerTurn;
        }

        /// <summary>
        /// Returns true if the game is currently in the enemy turn.
        /// </summary>
        public bool IsEnemyTurn()
        {
            return CurrentState == TurnState.EnemyTurn;
        }
    }
}
