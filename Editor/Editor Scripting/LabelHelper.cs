using UnityEditor;
using UnityEngine;

namespace PsigenVision.Utilities.Editor
{
    public static class LabelHelper
    {
        /// <summary>
        /// Converts the provided string into a <see cref="GUIContent"/> instance with the text set to the provided label.
        /// </summary>
        /// <param name="label">The string to be converted into <see cref="GUIContent"/>.</param>
        /// <returns>A new <see cref="GUIContent"/> instance with the text set to the value of the provided label.</returns>
        public static GUIContent AsContent(this string label) => new (label);

        /// <summary>
        /// Converts a string into a <see cref="GUIContent"/> with the string as its display text and the specified tooltip.
        /// </summary>
        /// <param name="label">The string to be converted into a <see cref="GUIContent"/>.</param>
        /// <param name="tooltip">The tooltip text to add to the GUIContent object.</param>
        /// <returns>A <see cref="GUIContent"/> object containing the given string as its display text and the specified tooltip.</returns>
        public static GUIContent AsContent(this string label, string tooltip) => new (label, tooltip);

        /// <summary>
        /// Converts a given string into a <see cref="GUIContent"/> object with the specified display text and the specified tooltip.
        /// </summary>
        /// <param name="label">The string to be used as the display text of the returned <see cref="GUIContent"/>.</param>
        /// <returns>A <see cref="GUIContent"/> object with the specified display text and tooltip.</returns>
        public static GUIContent AsContent((string display, string tooltip) label) => new (label.display, label.tooltip);

        /// <summary>
        /// Adds a tooltip to the specified GUIContent object.
        /// </summary>
        /// <param name="label">The GUIContent object to which the tooltip will be added.</param>
        /// <param name="tooltip">The tooltip text to add to the GUIContent object.</param>
        /// <returns>A new GUIContent object with the specified text, image, and tooltip.</returns>
        public static GUIContent WithTooltip(this GUIContent label, string tooltip) => new (label.text, label.image, tooltip);

        /// <summary>
        /// Updates the display text of the specified GUIContent instance with the provided name while retaining its image and tooltip.
        /// </summary>
        /// <param name="label">The original GUIContent instance whose text will be replaced.</param>
        /// <param name="name">The new display text for the GUIContent instance.</param>
        /// <returns>A new GUIContent instance with updated display text and the original image and tooltip preserved.</returns>
        public static GUIContent WithName(this GUIContent label, string name) => new (name, label.image, label.tooltip);

        /// <summary>
        /// Updates the <see cref="GUIContent"/> instance by setting a specified icon while preserving its existing text and tooltip.
        /// </summary>
        /// <param name="label">The existing <see cref="GUIContent"/> instance to modify.</param>
        /// <param name="icon">The name of the desired icon, typically a Unity Editor built-in icon name.</param>
        /// <returns>A new <see cref="GUIContent"/> instance with the original text, the specified icon, and the existing tooltip.</returns>
        public static GUIContent WithIcon(this GUIContent label, string icon) => new (label.text, EditorGUIUtility.IconContent(icon).image, label.tooltip);

        /// <summary>
        /// Replaces the image of the specified GUIContent with the image from the provided icon.
        /// </summary>
        /// <param name="label">The original GUIContent whose image will be replaced.</param>
        /// <param name="icon">The GUIContent containing the image to be used as the replacement.</param>
        /// <returns>A new GUIContent instance with the original text and tooltip, but with the image from the provided icon.</returns>
        public static GUIContent WithIcon(this GUIContent label, GUIContent icon) => new (label.text, icon.image, label.tooltip);

        /// <summary>
        /// Creates a new <see cref="GUIContent"/> instance using the provided tooltip and image,
        /// while omitting the display text.
        /// </summary>
        /// <param name="label">The original <see cref="GUIContent"/> that supplies the image and tooltip.</param>
        /// <returns>A new <see cref="GUIContent"/> with an empty display text, the original image, and tooltip.</returns>
        public static GUIContent WithoutDisplayText(this GUIContent label) => new (string.Empty, label.image, label.tooltip);
    }
}