using UnityEditor;
using UnityEngine;

namespace PsigenVision.Utilities.Editor
{
    public static class GUIDecorator
    {
        /// <summary>
        /// Draws a rectangular box in alignment with the provided reference rect in all aspects except its start and ending y-coordinates.
        /// </summary>
        /// <param name="referenceRect">The reference rect of arbitrary height from which width and x-positions will be derived.</param>
        /// <param name="yStart">The starting Y-coordinate for the box.</param>
        /// <param name="yEnd">The ending Y-coordinate for the box.</param>
        /// <param name="style">The style to be applied to the box.</param>
        public static void Box(this Rect referenceRect, float yStart, float yEnd, GUIStyle style)
        {
            var rect = new Rect(referenceRect.x, yStart, referenceRect.width, yEnd - yStart);
            GUI.Box(rect, GUIContent.none, style);
        }

        /// <summary>
        /// Draws a flat horizontal divider with optional spacing and a horizontal line of the provided color
        /// (also optionally omitted).
        /// </summary>
        /// <param name="softColor">The color to use for the divider line.</param>
        /// <param name="precedingSpace">If true, adds space before the divider line.</param>
        /// <param name="proceedingSpace">If true, adds space after the divider line.</param>
        /// <param name="drawLine">If true, draws the divider line. If false, only adjusts spacing.</param>
        public static void FlatDivider(Color softColor, bool precedingSpace = true, bool proceedingSpace = true,
            bool drawLine = true)
        {
            if (precedingSpace) EditorGUILayout.Space();
            var rect = EditorGUILayout.GetControlRect(false, 1);
            // Adjust padding
            rect.x -= 15; 
            rect.width += 30;

            // Draw a soft line
            if (drawLine)
                EditorGUI.DrawRect(rect, softColor);
            if (proceedingSpace) EditorGUILayout.Space();
        }
        /// <summary>
        /// Draws a flat horizontal divider with optional spacing and a horizontal line of soft color
        /// (also optionally omitted).
        /// </summary>
        /// <param name="precedingSpace">If true, adds space before the divider line.</param>
        /// <param name="proceedingSpace">If true, adds space after the divider line.</param>
        /// <param name="drawLine">If true, draws the divider line. If false, only adjusts spacing.</param>
        public static void FlatDivider(bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true) =>
            FlatDivider(new Color(0.2f, 0.2f, 0.2f, 1f), precedingSpace, proceedingSpace, drawLine);

        /// <summary>
        /// Draws a horizontal divider line within (but slightly wider than) the given reference rect, with optional spacing and a horizontal line of soft color
        /// (also optionally omitted).
        /// </summary>
        /// <param name="referenceRect">The reference rect within which to draw the divider.</param>
        /// <param name="softColor">The color of the divider line.</param>
        /// <param name="heightUsed">The total height used by the divider, including any spacing.</param>
        /// <param name="precedingSpace">Whether to add vertical spacing before the divider.</param>
        /// <param name="proceedingSpace">Whether to add vertical spacing after the divider.</param>
        /// <param name="drawLine">Whether to draw the divider line.</param>
        public static void FlatDivider(this Rect referenceRect, Color softColor, out float heightUsed,
            bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true)
        {
            heightUsed = 0;
            if (precedingSpace)
            {
                heightUsed += 20f;
                EditorGUI.DrawRect(new Rect(referenceRect.x, referenceRect.y, referenceRect.width, 20f), Color.clear);
            }
            var rect = referenceRect;
            // Adjust padding
            rect.height = 1;
            rect.x -= 15; 
            rect.width += 30;
            heightUsed += rect.height;

            // Draw a soft gray line
            // Use Color.gray with alpha for a "soft" look, or a specific soft color
            if (drawLine)
                EditorGUI.DrawRect(rect, softColor);
            if (proceedingSpace)
            {
                heightUsed += 20f;
                EditorGUI.DrawRect(new Rect(referenceRect.x, referenceRect.y, referenceRect.width, 20f), Color.clear);
            }
        }

        /// <summary>
        /// Draws a horizontal divider line within (but slightly wider than) the given reference rect, with optional spacing and a horizontal line of soft color
        /// (also optionally omitted).
        /// </summary>
        /// <param name="referenceRect">The reference rect within which to draw the divider.</param>
        /// <param name="heightUsed">The total height used by the divider, including any spacing.</param>
        /// <param name="precedingSpace">Whether to add a space above the divider. Defaults to true.</param>
        /// <param name="proceedingSpace">Whether to add a space below the divider. Defaults to true.</param>
        /// <param name="drawLine">Whether to draw the horizontal divider line. Defaults to true.</param>
        public static void FlatDivider(this Rect referenceRect, out float heightUsed, bool precedingSpace = true,
            bool proceedingSpace = true, bool drawLine = true) =>
            referenceRect.FlatDivider(new Color(0.2f, 0.2f, 0.2f, 1f), out heightUsed, precedingSpace, proceedingSpace, drawLine);

        /// <summary>
        /// Draws a horizontal divider line within (but slightly wider than) the given reference rect, with optional spacing and a horizontal line of the provided soft color
        /// (also optionally omitted). Outputs an updated row-rect displaced vertically by the height of the divider.
        /// </summary>
        /// <param name="referenceRect">The reference rect within which to draw the divider.</param>
        /// <param name="currentRow">The current row of the custom editor in which the divider is being drawn. This is updated based on the height delta of the divider.</param>
        /// <param name="softColor">The color of the divider line.</param>
        /// <param name="precedingSpace">Specifies whether to include spacing above the line.</param>
        /// <param name="proceedingSpace">Specifies whether to include spacing below the line.</param>
        /// <param name="drawLine">Indicates whether to draw the horizontal divider line.</param>
        /// <param name="skipShift">Indicates whether to skip shifting the current row rect vertically by the height of the divider.</param>
        public static void FlatDivider(this Rect referenceRect, ref Rect currentRow, Color softColor,
            bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true, bool skipShift = false)
        {
            float heightUsed = 0;
            if (precedingSpace)
            {
                if (!skipShift) heightUsed += 20f;
                EditorGUI.DrawRect(new Rect(referenceRect.x, referenceRect.y, referenceRect.width, 20f), Color.clear);
            }
            var rect = referenceRect;
            // Adjust padding
            rect.height = 1;
            rect.x -= 15; 
            rect.width += 30;
            if (!skipShift) heightUsed += rect.height;

            // Draw a soft gray line
            // Use Color.gray with alpha for a "soft" look, or a specific soft color
            if (drawLine)
                EditorGUI.DrawRect(rect, softColor);
            if (proceedingSpace)
            {
                if (!skipShift) heightUsed += 20f;
                EditorGUI.DrawRect(new Rect(referenceRect.x, referenceRect.y, referenceRect.width, 20f), Color.clear);
            }

            if (!skipShift) currentRow.y += heightUsed;
        }
        
        /// <summary>
        /// Draws a horizontal divider line within (but slightly wider than) the given reference rect, with optional spacing and a horizontal line of soft color
        /// (also optionally omitted). Outputs an updated row-rect displaced vertically by the height of the divider.
        /// </summary>
        /// <param name="referenceRect">The reference rect within which to draw the divider.</param>
        /// <param name="currentRow">The current row of the custom editor in which the divider is being drawn. This is updated based on the height delta of the divider.</param>
        /// <param name="precedingSpace">Specifies whether to include spacing above the line.</param>
        /// <param name="proceedingSpace">Specifies whether to include spacing below the line.</param>
        /// <param name="drawLine">Indicates whether to draw the horizontal divider line.</param>
        /// <param name="skipShift">Indicates whether to skip shifting the current row rect vertically by the height of the divider.</param>
        public static void FlatDivider(this Rect referenceRect, ref Rect currentRow, bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true, bool skipShift = false) => 
            referenceRect.FlatDivider(ref currentRow, new Color(0.2f, 0.2f, 0.2f, 1f), precedingSpace, proceedingSpace, drawLine, skipShift);

        //Layout Vertical Dividers
        
        /// <summary>
        /// Draws a vertical divider line based off of the last control rect, optionally applying preceding and
        /// proceeding spacing as well as a configurable soft color.
        /// </summary>
        /// <param name="softColor">The color of the divider line, allowing for transparency or customization.</param>
        /// <param name="spaceWidth">The amount of spacing added on either side of the divider, if enabled.</param>
        /// <param name="precedingSpace">Specifies whether to include additional spacing before the divider.</param>
        /// <param name="proceedingSpace">Specifies whether to include additional spacing after the divider.</param>
        /// <param name="drawLine">Determines whether the divider line should be drawn.</param>
        public static void VerticalDivider(Color softColor,
            float spaceWidth = 4.5f, bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true) => 
            EditorGUILayout.GetControlRect().VerticalDivider(softColor, spaceWidth, precedingSpace, proceedingSpace, drawLine);


        /// <summary>
        /// Draws a horizontal group divider with optional color, spacing, and line properties.
        /// This must be used directly after the start of a horizontal group.
        /// </summary>
        /// <param name="lastHorizontalGroupRect">The rect of the last horizontal group. This must be the rect obtained
        /// immediately after calling EditorGUILayout.BeginHorizontal().</param>
        /// <param name="softColor">The color of the divider line.</param>
        /// <param name="spaceWidth">The width of the spacing created by the divider.</param>
        /// <param name="precedingSpace">Indicates if spacing should be applied before the divider.</param>
        /// <param name="proceedingSpace">Indicates if spacing should be applied after the divider.</param>
        /// <param name="drawLine">Specifies whether a line should be drawn as part of the divider.</param>
        public static void HorizontalGroupDivider(this Rect lastHorizontalGroupRect, Color softColor,
            float spaceWidth = 4.5f, bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true)
        {
            //CAUTION:
            //1. Only works if directly preceded by Rect lastHorizontalGroupRect = EditorGUILayout.BeginHorizontal()
            //2. Requires the lastHorizontalGroupRect to be the rect of the last horizontal group.
            //3. This must be drawn directly after the last horizontal group begins, not following any other controls
            lastHorizontalGroupRect.VerticalDivider(softColor, out var width, spaceWidth, precedingSpace, proceedingSpace, drawLine);
            GUILayout.Space(width);
        }

        /// <summary>
        /// Draws a horizontal group divider with dark gray color for an optional line and spacing.
        /// This must be used directly after the start of a horizontal group.
        /// </summary>
        /// <param name="lastHorizontalGroupRect">The rect of the last horizontal group. This must be the rect obtained
        /// immediately after calling EditorGUILayout.BeginHorizontal().</param>
        /// <param name="spaceWidth">The width of the spacing created by the divider.</param>
        /// <param name="precedingSpace">Indicates if spacing should be applied before the divider.</param>
        /// <param name="proceedingSpace">Indicates if spacing should be applied after the divider.</param>
        /// <param name="drawLine">Specifies whether a line should be drawn as part of the divider.</param>
        public static void HorizontalGroupDivider(this Rect lastHorizontalGroupRect,
            float spaceWidth = 4.5f, bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true) =>
            HorizontalGroupDivider(lastHorizontalGroupRect, new Color(0.2f, 0.2f, 0.2f, 1f), spaceWidth, precedingSpace, proceedingSpace, drawLine);
        
        /// <summary>
        /// Draws a vertical divider line of a soft gray color based off of the last control rect, optionally applying preceding and
        /// proceeding spacing.
        /// </summary>
        /// <param name="spaceWidth">The amount of spacing added on either side of the divider, if enabled.</param>
        /// <param name="precedingSpace">Specifies whether to include additional spacing before the divider.</param>
        /// <param name="proceedingSpace">Specifies whether to include additional spacing after the divider.</param>
        /// <param name="drawLine">Determines whether the divider line should be drawn.</param>
        public static void VerticalDivider(float spaceWidth = 4.5f, bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true) =>
            VerticalDivider(new Color(0.2f, 0.2f, 0.2f, 1f), spaceWidth, precedingSpace, proceedingSpace, drawLine);
        
        //Non-layout Vertical Dividers
        
        
        /// <summary>
        /// Draws a vertical divider line within the specified reference rectangle, optionally applying preceding and
        /// proceeding spacing as well as a configurable soft color.
        /// </summary>
        /// <param name="referenceRect">The reference rectangle that determines the position and height of the divider.</param>
        /// <param name="softColor">The color of the divider line, allowing for transparency or customization.</param>
        /// <param name="widthUsed">The total width occupied by the divider, including the optional preceding and proceeding spacing.</param>
        /// <param name="spaceWidth">The amount of spacing added on either side of the divider, if enabled.</param>
        /// <param name="precedingSpace">Specifies whether to include additional spacing before the divider.</param>
        /// <param name="proceedingSpace">Specifies whether to include additional spacing after the divider.</param>
        /// <param name="drawLine">Determines whether the divider line should be drawn.</param>
        public static void VerticalDivider(this Rect referenceRect, Color softColor, out float widthUsed,
            float spaceWidth = 4.5f, bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true)
        {
            widthUsed = 0;

            var rect = referenceRect;
            // Adjust padding
            rect.width = 2;
            rect.y -= 1.5f;
            rect.height += 3;
            widthUsed += rect.width;
            
            if (precedingSpace)
            {
                widthUsed += spaceWidth;
                EditorGUI.DrawRect(new Rect(referenceRect.x, rect.y, spaceWidth, rect.height), Color.clear);
                rect.x += spaceWidth;
            }

            // Draw a soft gray line
            // Use Color.gray with alpha for a "soft" look, or a specific soft color
            if (drawLine) EditorGUI.DrawRect(rect, softColor);
            
            if (proceedingSpace)
            {
                widthUsed += spaceWidth;
                EditorGUI.DrawRect(new Rect(rect.x + rect.width, rect.y, spaceWidth, referenceRect.height), Color.clear);
            }
        }
        
        /// <summary>
        /// Draws a vertical divider line within the specified reference rectangle, optionally applying preceding and
        /// proceeding spacing as well as a configurable soft color.
        /// </summary>
        /// <param name="referenceRect">The reference rectangle that determines the position and height of the divider.</param>
        /// <param name="softColor">The color of the divider line, allowing for transparency or customization.</param>
        /// <param name="spaceWidth">The amount of spacing added on either side of the divider, if enabled.</param>
        /// <param name="precedingSpace">Specifies whether to include additional spacing before the divider.</param>
        /// <param name="proceedingSpace">Specifies whether to include additional spacing after the divider.</param>
        /// <param name="drawLine">Determines whether the divider line should be drawn.</param>
        public static void VerticalDivider(this Rect referenceRect, Color softColor,
            float spaceWidth = 4.5f, bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true)
        {
            var rect = referenceRect;
            // Adjust padding
            rect.width = 2;
            rect.y -= 1.5f;
            rect.height += 3;
            
            if (precedingSpace)
            {
                EditorGUI.DrawRect(new Rect(referenceRect.x, rect.y, spaceWidth, rect.height), Color.clear);
                rect.x += spaceWidth;
            }

            // Draw a soft gray line
            // Use Color.gray with alpha for a "soft" look, or a specific soft color
            if (drawLine) EditorGUI.DrawRect(rect, softColor);
            
            if (proceedingSpace)
            {
                EditorGUI.DrawRect(new Rect(rect.x + rect.width, rect.y, spaceWidth, referenceRect.height), Color.clear);
            }
        }
        
        /// <summary>
        /// Draws a vertical divider line of a soft gray color within the specified reference rectangle, optionally applying preceding and
        /// proceeding spacing.
        /// </summary>
        /// <param name="referenceRect">The reference rectangle that determines the position and height of the divider.</param>
        /// <param name="widthUsed">The total width occupied by the divider, including the optional preceding and proceeding spacing.</param>
        /// <param name="spaceWidth">The amount of spacing added on either side of the divider, if enabled.</param>
        /// <param name="precedingSpace">Specifies whether to include additional spacing before the divider.</param>
        /// <param name="proceedingSpace">Specifies whether to include additional spacing after the divider.</param>
        /// <param name="drawLine">Determines whether the divider line should be drawn.</param>
        public static void VerticalDivider(this Rect referenceRect, out float widthUsed, float spaceWidth = 4.5f, bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true) =>
            referenceRect.VerticalDivider(new Color(0.2f, 0.2f, 0.2f, 1f), out widthUsed, spaceWidth, precedingSpace, proceedingSpace, drawLine);
        
        /// <summary>
        /// Draws a vertical divider line of a soft gray color within the specified reference rectangle, optionally applying preceding and
        /// proceeding spacing.
        /// </summary>
        /// <param name="referenceRect">The reference rectangle that determines the position and height of the divider.</param>
        /// <param name="spaceWidth">The amount of spacing added on either side of the divider, if enabled.</param>
        /// <param name="precedingSpace">Specifies whether to include additional spacing before the divider.</param>
        /// <param name="proceedingSpace">Specifies whether to include additional spacing after the divider.</param>
        /// <param name="drawLine">Determines whether the divider line should be drawn.</param>
        public static void VerticalDivider(this Rect referenceRect, float spaceWidth = 4.5f, bool precedingSpace = true, bool proceedingSpace = true, bool drawLine = true) =>
            referenceRect.VerticalDivider(new Color(0.2f, 0.2f, 0.2f, 1f), spaceWidth, precedingSpace, proceedingSpace, drawLine);
    }
}