using UnityEngine;

namespace OneMoreFloor.Core
{
    /// <summary>
    /// Centralized manager responsible for providing highlight materials
    /// and controlling visual feedback for tile interactions.
    ///
    /// This class stores references to highlight materials and exposes
    /// helper methods for applying and clearing highlights on tiles.
    /// </summary>
    public class HighlightManager : MonoBehaviour
    {
        /// <summary>
        /// Global singleton instance for easy access.
        /// Ensures only one HighlightManager exists in the scene.
        /// </summary>
        public static HighlightManager Instance { get; private set; }

        [Header("Highlight Materials")]
        [SerializeField] private Material hoverMaterial;
        [SerializeField] private Material selectedMaterial;
        [SerializeField] private Material defaultMaterial;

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
        /// Returns the material used when a tile is hovered by the cursor.
        /// </summary>
        public Material GetHoverMaterial() => hoverMaterial;

        /// <summary>
        /// Returns the material used when a tile is selected.
        /// </summary>
        public Material GetSelectedMaterial() => selectedMaterial;

        /// <summary>
        /// Returns the default tile material.
        /// </summary>
        public Material GetDefaultMaterial() => defaultMaterial;
    }
}
