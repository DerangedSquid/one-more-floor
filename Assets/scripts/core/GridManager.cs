using UnityEngine;

namespace OneMoreFloor.Core
{
    /// <summary>
    /// Responsible for generating and managing the tactical grid.
    /// Creates tile instances, assigns coordinates, and provides lookup utilities.
    /// 
    /// This class acts as the authoritative source of grid data for:
    /// - Player movement
    /// - Enemy AI
    /// - Pathfinding
    /// - Floor generation
    /// - Tile highlighting and selection
    /// </summary>
    public class GridManager : MonoBehaviour
    {
        /// <summary>
        /// Width of the grid in tiles (X dimension).
        /// </summary>
        [Header("Grid Settings")]
        [SerializeField] private int width = 10;

        /// <summary>
        /// Height of the grid in tiles (Y dimension).
        /// </summary>
        [SerializeField] private int height = 10;

        /// <summary>
        /// Size of each tile in world units.
        /// Controls spacing between tiles.
        /// </summary>
        [SerializeField] private float cellSize = 1f;

        /// <summary>
        /// Prefab used to instantiate tiles.
        /// Must contain a Tile component.
        /// </summary>
        [Header("Tile Prefab")]
        [SerializeField] private GameObject tilePrefab;

        /// <summary>
        /// 2D array storing references to all generated tiles.
        /// Allows fast lookup by grid coordinate.
        /// </summary>
        private Tile[,] grid;

        /// <summary>
        /// Global singleton instance for easy access.
        /// Ensures only one GridManager exists in the scene.
        /// </summary>
        public static GridManager Instance { get; private set; }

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
        /// Automatically generates the grid when the scene starts.
        /// </summary>
        private void Start()
        {
            GenerateGrid();
        }

        /// <summary>
        /// Creates the grid by instantiating tile prefabs at calculated world positions.
        /// Assigns coordinates to each tile and stores them in the grid array.
        /// </summary>
        private void GenerateGrid()
        {
            grid = new Tile[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector3 worldPos = GetWorldPosition(x, y);

                    GameObject tileObj = Instantiate(
                        tilePrefab,
                        worldPos,
                        Quaternion.identity,
                        transform
                    );

                    tileObj.name = $"Tile_{x}_{y}";

                    Tile tile = tileObj.GetComponent<Tile>();
                    tile.Init(x, y);

                    grid[x, y] = tile;
                }
            }
        }

        /// <summary>
        /// Converts grid coordinates into a world position.
        /// Used when spawning tiles or moving units.
        /// </summary>
        /// <param name="x">Grid X coordinate.</param>
        /// <param name="y">Grid Y coordinate.</param>
        /// <returns>World position of the tile.</returns>
        public Vector3 GetWorldPosition(int x, int y)
        {
            return new Vector3(x * cellSize, 0, y * cellSize);
        }

        /// <summary>
        /// Checks whether the given grid coordinates fall within the grid bounds.
        /// Prevents out-of-range access.
        /// </summary>
        /// <param name="x">Grid X coordinate.</param>
        /// <param name="y">Grid Y coordinate.</param>
        /// <returns>True if coordinates are valid; otherwise false.</returns>
        public bool IsInBounds(int x, int y)
        {
            return x >= 0 && y >= 0 && x < width && y < height;
        }

        /// <summary>
        /// Retrieves a tile by grid coordinate.
        /// Returns null if the coordinates are out of bounds.
        /// </summary>
        /// <param name="x">Grid X coordinate.</param>
        /// <param name="y">Grid Y coordinate.</param>
        /// <returns>The tile at the given coordinates, or null.</returns>
        public Tile GetTile(int x, int y)
        {
            if (!IsInBounds(x, y))
                return null;

            return grid[x, y];
        }

        /// <summary>
        /// Retrieves a tile based on a world position.
        /// Converts world coordinates into grid coordinates.
        /// </summary>
        /// <param name="worldPosition">World position to sample.</param>
        /// <returns>The tile at the corresponding grid location, or null.</returns>
        public Tile GetTile(Vector3 worldPosition)
        {
            int x = Mathf.FloorToInt(worldPosition.x / cellSize);
            int y = Mathf.FloorToInt(worldPosition.z / cellSize);

            return GetTile(x, y);
        }
    }
}
