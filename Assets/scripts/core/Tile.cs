using UnityEngine;

namespace OneMoreFloor.Core
{
    /// <summary>
    /// Represents a single grid tile in the tactical map.
    /// Stores its grid coordinates, handles highlight visuals,
    /// and exposes selection hooks for interaction systems.
    /// </summary>
    public class Tile : MonoBehaviour
    {
        /// <summary>
        /// X coordinate of this tile in the grid.
        /// Assigned by GridManager during initialization.
        /// </summary>
        public int X { get; private set; }

        /// <summary>
        /// Y coordinate of this tile in the grid.
        /// Assigned by GridManager during initialization.
        /// </summary>
        public int Y { get; private set; }

        /// <summary>
        /// Cached reference to the tile's MeshRenderer.
        /// Used to apply highlight materials.
        /// </summary>
        private MeshRenderer meshRenderer;

        // ---------------------------------------------------------
        // Selection Pulse Animation Fields
        // ---------------------------------------------------------

        /// <summary>
        /// True while the tile is selected and visually pulsing.
        /// </summary>
        private bool isPulsing = false;

        /// <summary>
        /// Speed of the selection pulse animation.
        /// Higher values make the pulse cycle faster.
        /// </summary>
        private float pulseSpeed = 2f;

        /// <summary>
        /// Minimum emissive intensity used during the pulse.
        /// Represents the "resting" glow level.
        /// </summary>
        private float pulseIntensityMin = 1f;

        /// <summary>
        /// Maximum emissive intensity used during the pulse.
        /// Represents the peak glow level at the top of the pulse.
        /// </summary>
        private float pulseIntensityMax = 2.2f;

        /// <summary>
        /// Internal timer used to drive the sine-based pulse animation.
        /// Incremented over time while pulsing.
        /// </summary>
        private float pulseTimer = 0f;

        /// <summary>
        /// Unity callback invoked when the object awakens.
        /// Caches the MeshRenderer reference for highlight control.
        /// </summary>
        private void Awake()
        {
            meshRenderer = GetComponentInChildren<MeshRenderer>();
        }

        /// <summary>
        /// Unity callback invoked once per frame.
        /// Drives the selection pulse animation when active.
        /// </summary>
        private void Update()
        {
            if (!isPulsing || meshRenderer == null)
                return;

            // Advance the pulse timer
            pulseTimer += Time.deltaTime * pulseSpeed;

            // Compute a smooth oscillation between min and max intensity
            float t = (Mathf.Sin(pulseTimer) + 1f) * 0.5f;
            float intensity = Mathf.Lerp(pulseIntensityMin, pulseIntensityMax, t);

            // Get the base emission color
            Color baseEmission = meshRenderer.material.GetColor("_EmissionColor");

            // Normalize manually (Color doesn't have .normalized)
            float maxChannel = Mathf.Max(baseEmission.r, Mathf.Max(baseEmission.g, baseEmission.b));
            if (maxChannel > 0f)
                baseEmission /= maxChannel;

            // Apply scaled emission
            meshRenderer.material.SetColor("_EmissionColor", baseEmission * intensity);
        }

        /// <summary>
        /// Initializes this tile with its grid coordinates.
        /// Called automatically by GridManager when generating the grid.
        /// </summary>
        public void Init(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>
        /// Called when this tile is selected by the player.
        /// This is a hook for visual feedback, highlighting, or UI updates.
        /// </summary>
        public void OnSelected()
        {
            Debug.Log($"{name} was selected.");
        }

        /// <summary>
        /// Applies the hover highlight material.
        /// Called when the cursor moves over this tile.
        /// </summary>
        public void HighlightHover()
        {
            StopPulse();
            meshRenderer.material = HighlightManager.Instance.GetHoverMaterial();
        }

        /// <summary>
        /// Applies the selected highlight material.
        /// Called when this tile becomes the active selection.
        /// Also starts the selection pulse animation.
        /// </summary>
        public void HighlightSelected()
        {
            meshRenderer.material = HighlightManager.Instance.GetSelectedMaterial();
            StartPulse();
        }

        /// <summary>
        /// Restores the default tile material.
        /// Called when the tile is no longer hovered or selected.
        /// Also stops any active selection pulse.
        /// </summary>
        public void ClearHighlight()
        {
            StopPulse();
            meshRenderer.material = HighlightManager.Instance.GetDefaultMaterial();
        }

        /// <summary>
        /// Enables the selection pulse animation and resets its timer.
        /// Invoked when the tile becomes selected.
        /// </summary>
        private void StartPulse()
        {
            isPulsing = true;
            pulseTimer = 0f;
        }

        /// <summary>
        /// Disables the selection pulse animation and restores
        /// the emission intensity to its baseline value.
        /// Invoked when the tile is deselected or its highlight is cleared.
        /// </summary>
        private void StopPulse()
        {
            isPulsing = false;

            if (meshRenderer == null)
                return;

            // Reset emission to baseline
            Color baseEmission = meshRenderer.material.GetColor("_EmissionColor");

            float maxChannel = Mathf.Max(baseEmission.r, Mathf.Max(baseEmission.g, baseEmission.b));
            if (maxChannel > 0f)
                baseEmission /= maxChannel;

            meshRenderer.material.SetColor("_EmissionColor", baseEmission * pulseIntensityMin);
        }
    }
}
