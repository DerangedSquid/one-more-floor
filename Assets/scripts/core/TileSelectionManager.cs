using UnityEngine;
using System;

namespace OneMoreFloor.Core
{
    /// <summary>
    /// Handles all player-driven tile selection and hover logic.
    /// Performs raycasts from the camera, detects tile interactions,
    /// applies highlight effects, and broadcasts selection events.
    ///
    /// This class acts as the primary input layer for the tactical grid.
    /// Only processes input during the player's turn.
    /// </summary>
    public class TileSelectionManager : MonoBehaviour
    {
        /// <summary>
        /// Global singleton instance for easy access.
        /// Ensures only one TileSelectionManager exists in the scene.
        /// </summary>
        public static TileSelectionManager Instance { get; private set; }

        /// <summary>
        /// Event fired whenever a tile is successfully selected.
        /// Subscribers (PlayerController, UI, etc.) can react to tile selection.
        /// </summary>
        public event Action<Tile> OnTileSelected;

        /// <summary>
        /// LayerMask used to filter raycast hits so only tiles are selectable.
        /// Must be assigned in the Inspector.
        /// </summary>
        [SerializeField] private LayerMask tileLayerMask;

        /// <summary>
        /// Cached reference to the main camera for raycasting.
        /// Assigned manually in the Inspector.
        /// </summary>
        [SerializeField] private Camera mainCamera;

        /// <summary>
        /// The tile currently being hovered by the cursor.
        /// Used to manage hover highlight transitions.
        /// </summary>
        private Tile currentHoverTile;

        /// <summary>
        /// The tile currently selected by the player.
        /// Used to maintain persistent selection highlight.
        /// </summary>
        private Tile currentSelectedTile;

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
        /// Polls for player input each frame.
        /// Handles hover highlighting and tile selection.
        /// Only active during the player's turn.
        /// </summary>
        private void Update()
        {
            if (!TurnManager.Instance.IsPlayerTurn())
                return;

            if (mainCamera == null)
            {
                Debug.LogError("TileSelectionManager: Main Camera reference is missing!");
                return;
            }

            HandleHover();

            if (Input.GetMouseButtonDown(0))
            {
                TrySelectTile();
            }
        }

        /// <summary>
        /// Performs a raycast from the mouse position to detect hovered tiles.
        /// Applies hover highlight when appropriate.
        /// </summary>
        private void HandleHover()
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, tileLayerMask))
            {
                Tile tile = hit.collider.GetComponent<Tile>();

                if (tile != null && tile != currentHoverTile)
                {
                    // Clear previous hover highlight
                    if (currentHoverTile != null && currentHoverTile != currentSelectedTile)
                        currentHoverTile.ClearHighlight();

                    // Apply hover highlight
                    if (tile != currentSelectedTile)
                        tile.HighlightHover();

                    currentHoverTile = tile;
                }
            }
            else
            {
                // Clear hover when cursor leaves tiles
                if (currentHoverTile != null && currentHoverTile != currentSelectedTile)
                    currentHoverTile.ClearHighlight();

                currentHoverTile = null;
            }
        }

        /// <summary>
        /// Attempts to raycast from the mouse position into the world.
        /// If a tile is hit, selection is processed.
        /// </summary>
        private void TrySelectTile()
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, tileLayerMask))
            {
                Tile tile = hit.collider.GetComponent<Tile>();

                if (tile != null)
                {
                    SelectTile(tile);
                }
            }
        }

        /// <summary>
        /// Handles the logic for selecting a tile.
        /// Applies selection highlight, clears previous selection,
        /// invokes tile callbacks, and broadcasts selection events.
        /// </summary>
        /// <param name="tile">The tile that was clicked.</param>
        private void SelectTile(Tile tile)
        {
            Debug.Log($"Tile Selected: {tile.name}");

            // Clear previous selection highlight
            if (currentSelectedTile != null)
                currentSelectedTile.ClearHighlight();

            // Apply new selection highlight
            tile.HighlightSelected();
            currentSelectedTile = tile;

            // Notify the tile itself
            tile.OnSelected();

            // Notify any listeners (PlayerController, UI, etc.)
            OnTileSelected?.Invoke(tile);
        }
    }
}
