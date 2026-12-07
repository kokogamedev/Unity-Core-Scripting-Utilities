using System;
using UnityEditor;
using UnityEngine;

namespace PsigenVision.Utilities.Editor
{
    public static class EditorGUIHelper
    {
        /// <summary>
        /// Draws a prefix label followed by a vertical divider line within a specific rect area using the specified style and label width.
        /// </summary>
        /// <param name="prefixRect">The <see cref="Rect"/> defining the area where the prefix and divider will be displayed.</param>
        /// <param name="label">The <see cref="GUIContent"/> containing the text and optional tooltip for the label.</param>
        /// <param name="labelWidth">The width allocated for the label within the prefix area.</param>
        /// <param name="style">The optional <see cref="GUIStyle"/> used for styling the label. If null, the default style is used.</param>
        /// <param name="skipValidation">If true, skips the validity checks for label width and rect width.</param>
        public static void PrefixDividerLabel(this Rect prefixRect, GUIContent label, float labelWidth,
            GUIStyle style = null, bool skipValidation = false)
        {
            if (!skipValidation && labelWidth > prefixRect.width)
                Debug.LogError(
                    $"Cannot have a prefix label whose width ({labelWidth}) exceeds the rect's width ({prefixRect.width})");
            var rects = prefixRect.PrefixSplit(labelWidth);
            var padding = (prefixRect.width - labelWidth - 2f) / 2f;
            rects.nonPrefix.VerticalDivider(out float widthUsed, padding);
            EditorGUI.PrefixLabel(rects.prefix, label, style);
        }

        /// <summary>
        /// Displays a serialized property's value as read-only text with a label.
        /// </summary>
        /// <param name="rect">The <see cref="Rect"/> defining the position and dimensions of the field.</param>
        /// <param name="property">The <see cref="SerializedProperty"/> to display.</param>
        /// <param name="label">The <see cref="GUIContent"/> containing the label text and optional tooltip for the field.</param>
        public static void DisplayField(Rect rect, SerializedProperty property, GUIContent label) =>
            EditorGUI.LabelField(rect, label, property.GetValueText().AsContent());

        /// <summary>
        /// Draws a message box in the specified rectangle with the provided informational text and message type styling.
        /// </summary>
        /// <param name="info">The informational text to display within the message box.</param>
        /// <param name="rect">The <see cref="Rect"/> defining the position and dimensions of the message box.</param>
        /// <param name="messageType">The <see cref="MessageType"/> that determines the visual styling of the message box. Defaults to <see cref="MessageType.Info"/>.</param>
        public static void DisplayInBox(this string info, Rect rect, MessageType messageType = MessageType.Info) =>
            EditorGUI.HelpBox(rect, info, messageType);

        /// <summary>
        /// Draws a message as a help box at the specified position, with an optional adjustment to a row's position for rect-tracking.
        /// </summary>
        /// <param name="info">The string message to display within the help box.</param>
        /// <param name="rect">The <see cref="Rect"/> specifying the position and size of the help box.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="messageType">The <see cref="MessageType"/> indicating the type of message (e.g., Info, Warning, Error). Defaults to <see cref="MessageType.Info"/>.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void DisplayInBox(this string info, Rect rect, ref Rect currentRow,
            MessageType messageType = MessageType.Info, bool skipShift = false)
        {
            EditorGUI.HelpBox(rect, info, messageType);
            if (!skipShift) currentRow.y += rect.height;
        }

        /// <summary>
        /// Displays a responsive foldout UI element in a specified rectangular area with customizable behavior and style.
        /// </summary>
        /// <param name="foldoutRect">The <see cref="Rect"/> defining the area where the foldout will be displayed.</param>
        /// <param name="currentRow">A reference to the current row's <see cref="Rect"/>. This is adjusted if shifting the position is enabled.</param>
        /// <param name="toggle">A reference to the toggle state of the foldout, which can be modified by user interaction.</param>
        /// <param name="label">The <see cref="GUIContent"/> label to be displayed alongside the foldout control.</param>
        /// <param name="changeCallback">An optional <see cref="Action{T}"/> invoked when the toggle state changes.</param>
        /// <param name="style">The <see cref="GUIStyle"/> used to style the foldout control.</param>
        /// <param name="shiftHeight">The vertical shift applied to the row position if shifting is enabled. If set to a value less than 0, the foldout rect's height is used.</param>
        /// <param name="customLabelWidth">An optional width for the label. If set to a value less than 0, the default label width is used.</param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns the updated toggle state of the foldout control.</returns>
        public static bool ResponsiveFoldout(this Rect foldoutRect, ref bool toggle, ref Rect currentRow,
            GUIContent label, Action<bool> changeCallback,
            GUIStyle style,
            float shiftHeight = -1, float customLabelWidth = -1, bool skipShift = false)
        {
            bool before = toggle;
            if (customLabelWidth < 0)
                toggle = EditorGUI.Foldout(foldoutRect, toggle, label, true, style);
            else
            {
                float originalLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = customLabelWidth;
                toggle = EditorGUI.Foldout(foldoutRect, toggle, label, true, style);
                EditorGUIUtility.labelWidth = originalLabelWidth;
            }

            if (!skipShift) currentRow.y += shiftHeight < 0 ? foldoutRect.height : shiftHeight;

            if (toggle != before)
                changeCallback?.Invoke(toggle);

            return toggle;
        }

        /// <summary>
        /// Displays a responsive foldout UI element in a specified rectangular area with customizable behavior.
        /// </summary>
        /// <param name="foldoutRect">The <see cref="Rect"/> defining the area where the foldout will be displayed.</param>
        /// <param name="currentRow">A reference to the current row's <see cref="Rect"/>. This is adjusted if shifting the position is enabled.</param>
        /// <param name="toggle">A reference to the toggle state of the foldout, which can be modified by user interaction.</param>
        /// <param name="label">The <see cref="GUIContent"/> label to be displayed alongside the foldout control.</param>
        /// <param name="changeCallback">An optional <see cref="Action{T}"/> invoked when the toggle state changes.</param>
        /// <param name="shiftHeight">The vertical shift applied to the row position if shifting is enabled. If set to a value less than 0, the foldout rect's height is used.</param>
        /// <param name="customLabelWidth">An optional width for the label. If set to a value less than 0, the default label width is used.</param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns the updated toggle state of the foldout control.</returns>
        public static bool ResponsiveFoldout(this Rect foldoutRect, ref bool toggle, ref Rect currentRow,
            GUIContent label, Action<bool> changeCallback,
            float shiftHeight = -1, float customLabelWidth = -1, bool skipShift = false)
        {
            bool before = toggle;
            if (customLabelWidth < 0)
                toggle = EditorGUI.Foldout(foldoutRect, toggle, label, true);
            else
            {
                float originalLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = customLabelWidth;
                toggle = EditorGUI.Foldout(foldoutRect, toggle, label, true);
                EditorGUIUtility.labelWidth = originalLabelWidth;
            }

            if (!skipShift) currentRow.y += shiftHeight < 0 ? foldoutRect.height : shiftHeight;

            if (toggle != before)
                changeCallback?.Invoke(toggle);

            return toggle;
        }

        /// <summary>
        /// Begins a responsive foldout header group element in a specified rectangular area with customizable behavior and style.
        /// </summary>
        /// <remarks>
        /// Any content called after this method that is intended to be enclosed within the foldout header group must be followed by a call to
        /// EditorGUI.EndFoldoutHeaderGroup().
        /// </remarks>
        /// <param name="foldoutRect">The <see cref="Rect"/> defining the area where the foldout will be displayed.</param>
        /// <param name="currentRow">A reference to the current row's <see cref="Rect"/>. This is adjusted by the provided shiftHeight if shifting the position is enabled.</param>
        /// <param name="toggle">A reference to the toggle state of the foldout, which can be modified by user interaction.</param>
        /// <param name="label">The <see cref="GUIContent"/> label to be displayed alongside the foldout control.</param>
        /// <param name="changeCallback">An optional <see cref="Action{T}"/> invoked when the toggle state changes.</param>
        /// <param name="style">The <see cref="GUIStyle"/> used to style the foldout control.</param>
        /// <param name="shiftHeight">The vertical shift applied to the row position if shifting is enabled. If set to a value less than 0, the foldout rect's height is used.</param>
        /// <param name="customLabelWidth">An optional width for the label. If set to a value less than 0, the default label width is used.</param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns the updated toggle state of the foldout control.</returns>
        public static bool ResponsiveFoldoutHeaderGroup(this Rect foldoutRect, ref bool toggle, ref Rect currentRow,
            GUIContent label, Action<bool> changeCallback,
            GUIStyle style,
            float shiftHeight = -1, float customLabelWidth = -1, bool skipShift = false)
        {
            bool before = toggle;
            if (customLabelWidth < 0)
                toggle = EditorGUI.BeginFoldoutHeaderGroup(foldoutRect, toggle, label, style);
            else
            {
                float originalLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = customLabelWidth;
                toggle = EditorGUI.BeginFoldoutHeaderGroup(foldoutRect, toggle, label, style);
                EditorGUIUtility.labelWidth = originalLabelWidth;
            }

            if (!skipShift) currentRow.y += shiftHeight < 0 ? foldoutRect.height : shiftHeight;

            if (toggle != before)
                changeCallback?.Invoke(toggle);

            return toggle;
        }

        /// <summary>
        /// Begins a responsive foldout header group element in a specified rectangular area with customizable behavior.
        /// </summary>
        /// <remarks>
        /// Any content called after this method that is intended to be enclosed within the foldout header group must be followed by a call to
        /// EditorGUI.EndFoldoutHeaderGroup().
        /// </remarks>
        /// <param name="foldoutRect">The <see cref="Rect"/> defining the area where the foldout will be displayed.</param>
        /// <param name="currentRow">A reference to the current row's <see cref="Rect"/>. This is adjusted by the provided shiftHeight if shifting the position is enabled.</param>
        /// <param name="toggle">A reference to the toggle state of the foldout, which can be modified by user interaction.</param>
        /// <param name="label">The <see cref="GUIContent"/> label to be displayed alongside the foldout control.</param>
        /// <param name="changeCallback">An optional <see cref="Action{T}"/> invoked when the toggle state changes.</param>
        /// <param name="shiftHeight">The vertical shift applied to the row position if shifting is enabled. If set to a value less than 0, the foldout rect's height is used.</param>
        /// <param name="customLabelWidth">An optional width for the label. If set to a value less than 0, the default label width is used.</param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns the updated toggle state of the foldout control.</returns>
        public static bool ResponsiveFoldoutHeaderGroup(this Rect foldoutRect, ref bool toggle, ref Rect currentRow,
            GUIContent label, Action<bool> changeCallback,
            float shiftHeight = -1, float customLabelWidth = -1, bool skipShift = false)
        {
            bool before = toggle;
            if (customLabelWidth < 0)
                toggle = EditorGUI.BeginFoldoutHeaderGroup(foldoutRect, toggle, label);
            else
            {
                float originalLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = customLabelWidth;
                toggle = EditorGUI.BeginFoldoutHeaderGroup(foldoutRect, toggle, label);
                EditorGUIUtility.labelWidth = originalLabelWidth;
            }

            if (!skipShift) currentRow.y += shiftHeight < 0 ? foldoutRect.height : shiftHeight;

            if (toggle != before)
                changeCallback?.Invoke(toggle);

            return toggle;
        }

        #region Copy Text Fields

        #region Copy Text Fields - Without Row-Shifting

        #region Copy Text Fields - Without Row-Shifting - No Styling

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy);
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                GUIUtility.systemCopyBuffer = textToCopy;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth, string tooltip,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip));
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip));
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                GUIUtility.systemCopyBuffer = textToCopy;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth, GUIContent copyButtonContent,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy);
                if (GUI.Button(splitRects.suffix, copyButtonContent))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                GUIUtility.systemCopyBuffer = textToCopy;
        }
        
        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth, string tooltip,
            GUIContent copyButtonContent,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip));
                if (GUI.Button(splitRects.suffix, copyButtonContent))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip));
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                GUIUtility.systemCopyBuffer = textToCopy;
        }

        #endregion
        
        #region Copy Text Fields - Without Row-Shifting - Shared Styling

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth, GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy, style);
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), style))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy, style);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), style))
                GUIUtility.systemCopyBuffer = textToCopy;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth, string tooltip, GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip), style);
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), style))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip), style);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), style))
                GUIUtility.systemCopyBuffer = textToCopy;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth, GUIContent copyButtonContent,
            GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy, style);
                if (GUI.Button(splitRects.suffix, copyButtonContent, style))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy, style);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, copyButtonContent, style))
                GUIUtility.systemCopyBuffer = textToCopy;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth, string tooltip,
            GUIContent copyButtonContent, GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip), style);
                if (GUI.Button(splitRects.suffix, copyButtonContent, style))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip), style);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, copyButtonContent, style))
                GUIUtility.systemCopyBuffer = textToCopy;
        }

        #endregion
        
        #region Copy Text Fields - Without Row-Shifting - Individualized Styling

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth, GUIStyle textStyle,
            GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy, textStyle);
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), buttonStyle))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy, textStyle);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), buttonStyle))
                GUIUtility.systemCopyBuffer = textToCopy;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth, string tooltip,
            GUIStyle textStyle, GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip), textStyle);
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), buttonStyle))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip), textStyle);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), buttonStyle))
                GUIUtility.systemCopyBuffer = textToCopy;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth, GUIContent copyButtonContent,
            GUIStyle textStyle, GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy, textStyle);
                if (GUI.Button(splitRects.suffix, copyButtonContent, buttonStyle))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy, textStyle);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, copyButtonContent, buttonStyle))
                GUIUtility.systemCopyBuffer = textToCopy;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        public static void CopyTextField(this string text, Rect rect, float buttonWidth, string tooltip,
            GUIContent copyButtonContent, GUIStyle textStyle, GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip), textStyle);
                if (GUI.Button(splitRects.suffix, copyButtonContent, buttonStyle))
                    GUIUtility.systemCopyBuffer = textToCopy;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip), textStyle);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, copyButtonContent, buttonStyle))
                GUIUtility.systemCopyBuffer = textToCopy;
        }

        #endregion

        #endregion

        #region Copy Text Fields - With Row-Shifting

        #region Copy Text Fields - With Row-Shifting - No Styling

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy);
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            string tooltip,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip));
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip));
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            GUIContent copyButtonContent,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                Debug.Log($"current rect: {rect}\nsplit rect: \n{splitRects.nonSuffix}\n{splitRects.suffix}");
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy);
                if (GUI.Button(splitRects.suffix, copyButtonContent))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            string tooltip, GUIContent copyButtonContent,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                Debug.Log($"current rect: {rect}\nsplit rect: \n{splitRects.nonSuffix}\n{splitRects.suffix}");
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip));
                if (GUI.Button(splitRects.suffix, copyButtonContent))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip));
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x")))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        #endregion

        #region Copy Text Fields - With Row-Shifting - Shared Styling

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy, style);
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), style))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy, style);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), style))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            string tooltip, GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip), style);
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), style))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip), style);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), style))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            GUIContent copyButtonContent, GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                Debug.Log($"current rect: {rect}\nsplit rect: \n{splitRects.nonSuffix}\n{splitRects.suffix}");
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy, style);
                if (GUI.Button(splitRects.suffix, copyButtonContent, style))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy, style);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, copyButtonContent, style))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            string tooltip, GUIContent copyButtonContent, GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                Debug.Log($"current rect: {rect}\nsplit rect: \n{splitRects.nonSuffix}\n{splitRects.suffix}");
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip), style);
                if (GUI.Button(splitRects.suffix, copyButtonContent, style))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip), style);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, copyButtonContent, style))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        #endregion
        
        #region Copy Text Fields - With Row-Shifting - Individualized Styling

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            GUIStyle textStyle, GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy, textStyle);
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), buttonStyle))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy, textStyle);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), buttonStyle))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            string tooltip, GUIStyle textStyle, GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip), textStyle);
                if (GUI.Button(splitRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), buttonStyle))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip), textStyle);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, EditorGUIUtility.IconContent("Copy@2x"), buttonStyle))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            GUIContent copyButtonContent, GUIStyle textStyle, GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                Debug.Log($"current rect: {rect}\nsplit rect: \n{splitRects.nonSuffix}\n{splitRects.suffix}");
                EditorGUI.LabelField(splitRects.nonSuffix, textToCopy, textStyle);
                if (GUI.Button(splitRects.suffix, copyButtonContent, buttonStyle))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, textToCopy, textStyle);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, copyButtonContent, buttonStyle))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        /// <summary>
        /// Displays an optionally processed string value in the specified rect as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="skipShift">A boolean indicating whether to skip shifting the row's position after drawing the help box. Defaults to <c>false</c>.</param>
        public static void CopyTextField(this string text, Rect rect, ref Rect currentRow, float buttonWidth,
            string tooltip, GUIContent copyButtonContent, GUIStyle textStyle, GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null, bool skipShift = false)
        {
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                Debug.Log($"current rect: {rect}\nsplit rect: \n{splitRects.nonSuffix}\n{splitRects.suffix}");
                EditorGUI.LabelField(splitRects.nonSuffix, new GUIContent(textToCopy, tooltip), textStyle);
                if (GUI.Button(splitRects.suffix, copyButtonContent, buttonStyle))
                    GUIUtility.systemCopyBuffer = textToCopy;

                if (!skipShift) currentRow.y += rect.height;
                return;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            EditorGUI.LabelField(dividedRects.nonSuffix, new GUIContent(textToCopy, tooltip), textStyle);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, copyButtonContent, buttonStyle))
                GUIUtility.systemCopyBuffer = textToCopy;

            if (!skipShift) currentRow.y += rect.height;
        }

        #endregion
        
        #endregion

        #endregion

        #region Select Folder Fields

        #region Select Folder Fields - Without Row-Shifting - Individualized Styling

        /// <summary>
        /// Displays a field in the Unity Editor within a specified rect for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// validation and processing callbacks, and customization of styles and UI behavior.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the "Select" button in the layout.</param>
        /// <param name="pathFieldLabel">The label content displayed next to the path field.</param>
        /// <param name="pathFieldValueContent">The content displayed within the path field, used in read-only mode.</param>
        /// <param name="selectButtonContent">The content to display on the "Select" button.</param>
        /// <param name="pathFieldStyle">The style to apply to the path field (e.g., text box or label).</param>
        /// <param name="buttonStyle">The style to apply to the "Select" button.</param>
        /// <param name="valid">An output parameter indicating whether the current path value passes validation.</param>
        /// <param name="readOnly">Indicates whether the path field should be displayed as read-only.</param>
        /// <param name="browserPathProcessor">An optional callback to process the path returned by the folder selection dialog.</param>
        /// <param name="pathValidator">An optional callback to validate the entered or selected path.</param>
        /// <param name="validateBrowserSelection">Specifies whether the selection from the folder dialog should also be validated.</param>
        /// <param name="drawLine">Indicates whether a vertical divider line should be drawn between the text or label field and the browser button.</param>
        /// <returns>Returns true if the path value has been modified; otherwise, false.</returns>
        public static bool SelectDirectoryField(Rect rect, ref string path, float buttonWidth,
            GUIContent pathFieldLabel, GUIContent pathFieldValueContent, GUIContent selectButtonContent,
            GUIStyle pathFieldStyle, GUIStyle buttonStyle, out bool valid, bool readOnly = false,
            Func<string, string> browserPathProcessor = null, Func<string, bool> pathValidator = null,
            bool validateBrowserSelection = false, bool drawLine = false)
        {
            bool changed;
            (bool validator, bool processor) has = (pathValidator != null, browserPathProcessor != null);
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                changed = StringRefField(splitRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, has.validator, pathValidator);
                if (GUI.Button(splitRects.suffix, selectButtonContent, buttonStyle))
                {
                    return EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid,
                        validateBrowserSelection && has.validator, pathValidator, has.processor,
                        browserPathProcessor);
                }

                return changed;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            changed = StringRefField(dividedRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, has.validator, pathValidator);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, selectButtonContent, buttonStyle))
                return EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid,
                    validateBrowserSelection && has.validator, pathValidator, has.processor,
                    browserPathProcessor);
            return changed;
        }
        
        /// <summary>
        /// Displays a field in the Unity Editor within a specified rect for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// optional validation and processing for both the selected folder and the entered path, and customization of styles and UI behavior.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the "Select" button in the layout.</param>
        /// <param name="pathFieldLabel">The label content displayed next to the path field.</param>
        /// <param name="pathFieldValueContent">The content displayed within the path field, used in read-only mode.</param>
        /// <param name="selectButtonContent">The content to display on the "Select" button.</param>
        /// <param name="pathFieldStyle">The style to apply to the path field (e.g., text box or label).</param>
        /// <param name="buttonStyle">The style to apply to the "Select" button.</param>
        /// <param name="valid">An output parameter indicating whether the current path value passes validation.</param>
        /// <param name="readOnly">Indicates whether the path field should be displayed as read-only.</param>
        /// <param name="validateBrowserOutput">
        /// If true, a validation function is applied to the output from the folder selection dialog.
        /// </param>
        /// <param name="browserOutputValidator">
        /// A validator function to process and/or validate the output from the folder selection dialog.
        /// If not a processor-only validator, modification is blocked in the case of validation failure.
        /// If a validating and processing validator, the output is only processed if validation fails.
        /// </param>
        /// <param name="validateTextFieldOutput">
        /// If true, a validation function is applied to the manually entered text in the path field.
        /// </param>
        /// <param name="textOutputValidator">
        /// A validator function to process and/or validate the manually entered path within the text field.
        /// If not a processor-only validator, modification is blocked in the case of validation failure.
        /// If a validating and processing validator, the output is only processed if validation fails.
        /// </param>
        /// <param name="drawLine">Indicates whether a vertical divider line should be drawn between the text or label field and the browser button.</param>
        /// <returns>Returns true if the path value has changed; otherwise, false.</returns>
        public static bool SelectDirectoryField(Rect rect, ref string path,
            float buttonWidth, GUIContent pathFieldLabel, GUIContent pathFieldValueContent,
            GUIContent selectButtonContent, GUIStyle pathFieldStyle, GUIStyle buttonStyle, out bool valid,
            bool readOnly = false,
            bool validateBrowserOutput = false, Validator<string> browserOutputValidator = default,
            bool validateTextFieldOutput = false, Validator<string> textOutputValidator = default,
            bool drawLine = false)
        {
            bool changed;
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                changed = StringRefField(splitRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator);
                if (GUI.Button(splitRects.suffix, selectButtonContent, buttonStyle))
                {
                    return (validateBrowserOutput)
                        ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                        : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
                }

                return changed;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            changed = StringRefField(dividedRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, selectButtonContent, buttonStyle))
                return (validateBrowserOutput)
                    ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                    : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
            return changed;
        }

        /// <summary>
        /// Displays a field in the Unity Editor within a specified rect for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// optional validation and processing for both the selected folder and the entered path, and customization of styles and UI behavior.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="buttonWidth">The width of the "Select" button in the layout.</param>
        /// <param name="pathFieldLabel">The label content displayed next to the path field.</param>
        /// <param name="pathFieldValueContent">The content displayed within the path field, used in read-only mode.</param>
        /// <param name="selectButtonContent">The content to display on the "Select" button.</param>
        /// <param name="pathFieldStyle">The style to apply to the path field (e.g., text box or label).</param>
        /// <param name="buttonStyle">The style to apply to the "Select" button.</param>
        /// <param name="valid">An output parameter indicating whether the current path value passes validation.</param>
        /// <param name="readOnly">Indicates whether the path field should be displayed as read-only.</param>
        /// <param name="validateBrowserOutput">
        /// If true, a validation function is applied to the output from the folder selection dialog.
        /// </param>
        /// <param name="browserOutputValidator">
        /// A queue of validator functions to process and/or validate the output from the folder selection dialog in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <param name="validateTextFieldOutput">
        /// If true, a validation function is applied to the manually entered text in the path field.
        /// </param>
        /// <param name="textOutputValidator">
        /// A queue of validator functions to process and/or validate the manually entered path within the text field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <param name="drawLine">Indicates whether a vertical divider line should be drawn between the text or label field and the browser button.</param>
        /// <returns>Returns true if the path value has changed; otherwise, false.</returns>
        public static bool SelectDirectoryField(Rect rect, ref string path,
            float buttonWidth, GUIContent pathFieldLabel, GUIContent pathFieldValueContent,
            GUIContent selectButtonContent, GUIStyle pathFieldStyle, GUIStyle buttonStyle, out bool valid,
            bool readOnly = false,
            bool validateBrowserOutput = false, ValidatorQueue<string> browserOutputValidator = default,
            bool validateTextFieldOutput = false, ValidatorQueue<string> textOutputValidator = default,
            bool drawLine = false)
        {
            bool changed;
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                changed = StringRefField(splitRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator);
                if (GUI.Button(splitRects.suffix, selectButtonContent, buttonStyle))
                {
                    return (validateBrowserOutput)
                        ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                        : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
                }

                return changed;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            changed = StringRefField(dividedRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, selectButtonContent, buttonStyle))
                return (validateBrowserOutput)
                    ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                    : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
            return changed;
        }

        #endregion

        #region Select Folder Fields - With Row-Shifting - Individualized Styling

        /// <summary>
        /// Displays a field in the Unity Editor within a specified rect for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// validation and processing callbacks, and customization of styles and UI behavior.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the "Select" button in the layout.</param>
        /// <param name="pathFieldLabel">The label content displayed next to the path field.</param>
        /// <param name="pathFieldValueContent">The content displayed within the path field, used in read-only mode.</param>
        /// <param name="selectButtonContent">The content to display on the "Select" button.</param>
        /// <param name="pathFieldStyle">The style to apply to the path field (e.g., text box or label).</param>
        /// <param name="buttonStyle">The style to apply to the "Select" button.</param>
        /// <param name="valid">An output parameter indicating whether the current path value passes validation.</param>
        /// <param name="readOnly">Indicates whether the path field should be displayed as read-only.</param>
        /// <param name="browserPathProcessor">An optional callback to process the path returned by the folder selection dialog.</param>
        /// <param name="pathValidator">An optional callback to validate the entered or selected path.</param>
        /// <param name="validateBrowserSelection">Specifies whether the selection from the folder dialog should also be validated.</param>
        /// <param name="drawLine">Indicates whether a vertical divider line should be drawn between the text or label field and the browser button.</param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if the path value has been modified; otherwise, false.</returns>
        public static bool SelectDirectoryField(Rect rect, ref Rect currentRow, ref string path, float buttonWidth,
            GUIContent pathFieldLabel, GUIContent pathFieldValueContent, GUIContent selectButtonContent,
            GUIStyle pathFieldStyle, GUIStyle buttonStyle, out bool valid, bool readOnly = false,
            Func<string, string> browserPathProcessor = null, Func<string, bool> pathValidator = null,
            bool validateBrowserSelection = false, bool drawLine = false, bool skipShift = false)
        {
            bool changed;
            (bool validator, bool processor) has = (pathValidator != null, browserPathProcessor != null);
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                changed = StringRefField(splitRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, has.validator, pathValidator);
                if (GUI.Button(splitRects.suffix, selectButtonContent, buttonStyle))
                    return EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid,
                        validateBrowserSelection && has.validator, pathValidator, has.processor,
                        browserPathProcessor);
                if (!skipShift) currentRow.y += rect.height;
                return changed;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            changed = StringRefField(dividedRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, has.validator, pathValidator);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, selectButtonContent, buttonStyle))
                return EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid,
                    validateBrowserSelection && has.validator, pathValidator, has.processor,
                    browserPathProcessor);

            if (!skipShift) currentRow.y += rect.height;
            return changed;
        }

        /// <summary>
        /// Displays a field in the Unity Editor within a specified rect for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// optional validation and processing for both the selected folder and the entered path, and customization of styles and UI behavior.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the "Select" button in the layout.</param>
        /// <param name="pathFieldLabel">The label content displayed next to the path field.</param>
        /// <param name="pathFieldValueContent">The content displayed within the path field, used in read-only mode.</param>
        /// <param name="selectButtonContent">The content to display on the "Select" button.</param>
        /// <param name="pathFieldStyle">The style to apply to the path field (e.g., text box or label).</param>
        /// <param name="buttonStyle">The style to apply to the "Select" button.</param>
        /// <param name="valid">An output parameter indicating whether the current path value passes validation.</param>
        /// <param name="readOnly">Indicates whether the path field should be displayed as read-only.</param>
        /// <param name="validateBrowserOutput">
        /// If true, a validation function is applied to the output from the folder selection dialog.
        /// </param>
        /// <param name="browserOutputValidator">
        /// A validator function to process and/or validate the output from the folder selection dialog.
        /// If not a processor-only validator, modification is blocked in the case of validation failure.
        /// If a validating and processing validator, the output is only processed if validation fails.
        /// </param>
        /// <param name="validateTextFieldOutput">
        /// If true, a validation function is applied to the manually entered text in the path field.
        /// </param>
        /// <param name="textOutputValidator">
        /// A validator function to process and/or validate the manually entered path within the text field.
        /// If not a processor-only validator, modification is blocked in the case of validation failure.
        /// If a validating and processing validator, the output is only processed if validation fails.
        /// </param>
        /// <param name="drawLine">Indicates whether a vertical divider line should be drawn between the text or label field and the browser button.</param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if the path value has changed; otherwise, false.</returns>
        public static bool SelectDirectoryField(Rect rect, ref Rect currentRow, ref string path, float buttonWidth,
            GUIContent pathFieldLabel, GUIContent pathFieldValueContent, GUIContent selectButtonContent,
            GUIStyle pathFieldStyle, GUIStyle buttonStyle, out bool valid, bool readOnly = false,
            bool validateBrowserOutput = false, Validator<string> browserOutputValidator = default,
            bool validateTextFieldOutput = false, Validator<string> textOutputValidator = default,
            bool drawLine = false, bool skipShift = false)
        {
            bool changed;
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                changed = StringRefField(splitRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator);
                if (GUI.Button(splitRects.suffix, selectButtonContent, buttonStyle))
                    return (validateBrowserOutput)
                        ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                        : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
                if (!skipShift) currentRow.y += rect.height;
                return changed;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            changed = StringRefField(dividedRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, selectButtonContent, buttonStyle))
                return (validateBrowserOutput)
                    ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                    : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);

            if (!skipShift) currentRow.y += rect.height;
            return changed;
        }
        
        /// <summary>
        /// Displays a field in the Unity Editor within a specified rect for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// optional validation and processing for both the selected folder and the entered path, and customization of styles and UI behavior.
        /// Optionally, adjust a provided row's position by the height of this field for rect-tracking.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="buttonWidth">The width of the "Select" button in the layout.</param>
        /// <param name="pathFieldLabel">The label content displayed next to the path field.</param>
        /// <param name="pathFieldValueContent">The content displayed within the path field, used in read-only mode.</param>
        /// <param name="selectButtonContent">The content to display on the "Select" button.</param>
        /// <param name="pathFieldStyle">The style to apply to the path field (e.g., text box or label).</param>
        /// <param name="buttonStyle">The style to apply to the "Select" button.</param>
        /// <param name="valid">An output parameter indicating whether the current path value passes validation.</param>
        /// <param name="readOnly">Indicates whether the path field should be displayed as read-only.</param>
        /// <param name="validateBrowserOutput">
        /// If true, a validation function is applied to the output from the folder selection dialog.
        /// </param>
        /// <param name="browserOutputValidator">
        /// A queue of validator functions to process and/or validate the output from the folder selection dialog in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <param name="validateTextFieldOutput">
        /// If true, a validation function is applied to the manually entered text in the path field.
        /// </param>
        /// <param name="textOutputValidator">
        /// A queue of validator functions to process and/or validate the manually entered path within the text field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <param name="drawLine">Indicates whether a vertical divider line should be drawn between the text or label field and the browser button.</param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if the path value has changed; otherwise, false.</returns>
        public static bool SelectDirectoryField(Rect rect, ref Rect currentRow, ref string path, float buttonWidth,
            GUIContent pathFieldLabel, GUIContent pathFieldValueContent, GUIContent selectButtonContent,
            GUIStyle pathFieldStyle, GUIStyle buttonStyle, out bool valid, bool readOnly = false,
            bool validateBrowserOutput = false, ValidatorQueue<string> browserOutputValidator = default,
            bool validateTextFieldOutput = false, ValidatorQueue<string> textOutputValidator = default,
            bool drawLine = false, bool skipShift = false)
        {
            bool changed;
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            if (!drawLine)
            {
                var splitRects = rect.SuffixSplit(buttonWidth);
                changed = StringRefField(splitRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator);
                if (GUI.Button(splitRects.suffix, selectButtonContent, buttonStyle))
                    return (validateBrowserOutput)
                        ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                        : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
                if (!skipShift) currentRow.y += rect.height;
                return changed;
            }

            var dividedRects = rect.SuffixDividerSplit(buttonWidth);

            changed = StringRefField(dividedRects.nonSuffix, ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator);
            dividedRects.divider.VerticalDivider();
            if (GUI.Button(dividedRects.suffix, selectButtonContent, buttonStyle))
                return (validateBrowserOutput)
                    ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                    : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);

            if (!skipShift) currentRow.y += rect.height;
            return changed;
        }

        #endregion

        #endregion
        
        #region Methods - Validated String Fields

        #region Methods - Validated String Fields

        #region Methods - Validated String Fields - Without Row-Shifting

        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with optional validation, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">
        /// Outputs a boolean indicating whether the provided output is valid, based on the specified validation logic.
        /// </param>
        /// <param name="readOnly">Determines whether the text field is read-only or editable.</param>
        /// <param name="fieldStyle">The custom GUIStyle to apply to the text field.</param>
        /// <param name="fieldLabel">The label content displayed alongside the text field.</param>
        /// <param name="readonlyFieldValueContent">The content used to represent the current value of the text field in read-only contexts.</param>
        /// <param name="validateOutput">Indicates whether to validate the string value against a custom validation function.</param>
        /// <param name="outputValidator">
        /// A function that validates the string value and allows modification in case of success, blocking modification in case of failure.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref string text, out bool valid, bool readOnly,
            GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator) => 
            StringRefField(rect, ref text, out valid, readOnly, ref fieldStyle, fieldLabel, readonlyFieldValueContent, validateOutput, outputValidator);
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with optional validation, read-only mode, and custom GUIContent.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">
        /// Outputs a boolean indicating whether the provided output is valid, based on the specified validation logic.
        /// </param>
        /// <param name="readOnly">Determines whether the text field is read-only or editable.</param>
        /// <param name="fieldLabel">The label content displayed alongside the text field.</param>
        /// <param name="readonlyFieldValueContent">The content used to represent the current value of the text field in read-only contexts.</param>
        /// <param name="validateOutput">Indicates whether to validate the string value against a custom validation function.</param>
        /// <param name="outputValidator">
        /// A function that validates the string value and allows modification in case of success, blocking modification in case of failure.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator) => 
            StringRefField(rect, ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent, validateOutput, outputValidator);
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldStyle">The GUIStyle used to style the text field.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A validator function to process and/or validate the manually entered value within the field.
        /// If not a processor-only validator, modification is blocked in the case of validation failure.
        /// If a validating and processing validator, the output is only processed if validation fails.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref string text, out bool valid, bool readOnly,
            GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, Validator<string> outputValidator) => 
            StringRefField(rect, ref text, out valid, readOnly, ref fieldStyle, fieldLabel, readonlyFieldValueContent, validateOutput, ref outputValidator);
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom GUIContent.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, Validator<string> outputValidator) => 
            StringRefField(rect, ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent, validateOutput, ref outputValidator);

        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldStyle">The GUIStyle used to style the text field.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref string text, out bool valid, bool readOnly,
            GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ValidatorQueue<string> outputValidator) => 
            StringRefField(rect, ref text, out valid, readOnly, ref fieldStyle, fieldLabel, readonlyFieldValueContent, validateOutput, ref outputValidator);
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ValidatorQueue<string> outputValidator) => 
            StringRefField(rect, ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent, validateOutput, ref outputValidator);

        #endregion
        
        #region Methods - Validated String Fields - With Row-Shifting

        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with optional validation, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">
        /// Outputs a boolean indicating whether the provided output is valid, based on the specified validation logic.
        /// </param>
        /// <param name="readOnly">Determines whether the text field is read-only or editable.</param>
        /// <param name="fieldStyle">The custom GUIStyle to apply to the text field.</param>
        /// <param name="fieldLabel">The label content displayed alongside the text field.</param>
        /// <param name="readonlyFieldValueContent">The content used to represent the current value of the text field in read-only contexts.</param>
        /// <param name="validateOutput">Indicates whether to validate the string value against a custom validation function.</param>
        /// <param name="outputValidator">
        /// A function that validates the string value and allows modification in case of success, blocking modification in case of failure.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator, bool skipShift = false) => 
            StringRefField(rect, ref currentRow, ref text, out valid, readOnly, ref fieldStyle, fieldLabel, readonlyFieldValueContent, validateOutput, outputValidator, skipShift);
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with optional validation, read-only mode, and custom GUIContent.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">
        /// Outputs a boolean indicating whether the provided output is valid, based on the specified validation logic.
        /// </param>
        /// <param name="readOnly">Determines whether the text field is read-only or editable.</param>
        /// <param name="fieldLabel">The label content displayed alongside the text field.</param>
        /// <param name="readonlyFieldValueContent">The content used to represent the current value of the text field in read-only contexts.</param>
        /// <param name="validateOutput">Indicates whether to validate the string value against a custom validation function.</param>
        /// <param name="outputValidator">
        /// A function that validates the string value and allows modification in case of success, blocking modification in case of failure.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator, bool skipShift = false) => 
            StringRefField(rect, ref currentRow, ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent, validateOutput, outputValidator, skipShift);
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldStyle">The GUIStyle used to style the text field.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A validator function to process and/or validate the manually entered value within the field.
        /// If not a processor-only validator, modification is blocked in the case of validation failure.
        /// If a validating and processing validator, the output is only processed if validation fails.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, Validator<string> outputValidator, bool skipShift = false) => 
            StringRefField(rect, ref currentRow, ref text, out valid, readOnly, ref fieldStyle, fieldLabel, readonlyFieldValueContent, validateOutput, ref outputValidator, skipShift);
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom GUIContent.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, Validator<string> outputValidator, bool skipShift = false) => 
            StringRefField(rect, ref currentRow, ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent, validateOutput, ref outputValidator, skipShift);

        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldStyle">The GUIStyle used to style the text field.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ValidatorQueue<string> outputValidator, bool skipShift = false) => 
            StringRefField(rect, ref currentRow, ref text, out valid, readOnly, ref fieldStyle, fieldLabel, readonlyFieldValueContent, validateOutput, ref outputValidator, skipShift);
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ValidatorQueue<string> outputValidator, bool skipShift = false) => 
            StringRefField(rect, ref currentRow, ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent, validateOutput, ref outputValidator, skipShift);

        #endregion
        
        #endregion

        #region Methods - Validated String Fields - Ref-based

        #region Methods - Validated String Fields - Without Row-Shifting

        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with optional validation, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">
        /// Outputs a boolean indicating whether the provided output is valid, based on the specified validation logic.
        /// </param>
        /// <param name="readOnly">Determines whether the text field is read-only or editable.</param>
        /// <param name="fieldStyle">The custom GUIStyle to apply to the text field.</param>
        /// <param name="fieldLabel">The label content displayed alongside the text field.</param>
        /// <param name="readonlyFieldValueContent">The content used to represent the current value of the text field in read-only contexts.</param>
        /// <param name="validateOutput">Indicates whether to validate the string value against a custom validation function.</param>
        /// <param name="outputValidator">
        /// A function that validates the string value and allows modification in case of success, blocking modification in case of failure.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle);
                valid = true;
                return false;
            }
            
            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            text = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }

            valid = outputValidator(text);
            return true;
        }

        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with optional validation, read-only mode, and custom GUIContent.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">
        /// Outputs a boolean indicating whether the provided output is valid, based on the specified validation logic.
        /// </param>
        /// <param name="readOnly">Determines whether the text field is read-only or editable.</param>
        /// <param name="fieldLabel">The label content displayed alongside the text field.</param>
        /// <param name="readonlyFieldValueContent">The content used to represent the current value of the text field in read-only contexts.</param>
        /// <param name="validateOutput">Indicates whether to validate the string value against a custom validation function.</param>
        /// <param name="outputValidator">
        /// A function that validates the string value and allows modification in case of success, blocking modification in case of failure.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator)
        {
            if (readOnly)
            {
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text));
                valid = true;
                return false;
            }

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            text = EditorGUI.TextField(rect, fieldLabel, text);
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }

            valid = outputValidator(text);
            return true;
        }
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldStyle">The GUIStyle used to style the text field.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A validator function to process and/or validate the manually entered value within the field.
        /// If not a processor-only validator, modification is blocked in the case of validation failure.
        /// If a validating and processing validator, the output is only processed if validation fails.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref Validator<string> outputValidator)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle);
                valid = true;
                return false;
            }

            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            var typedPath = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }


            if (valid = outputValidator.Validate(typedPath, out typedPath))
                text = typedPath;
            return valid;
        }
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom GUIContent.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref Validator<string> outputValidator)
        {
            if (readOnly)
            {
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text));
                valid = true;
                return false;
            }

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            var typedPath = EditorGUI.TextField(rect, fieldLabel, text);
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }


            if (valid = outputValidator.Validate(typedPath, out typedPath))
                text = typedPath;
            return valid;
        }

        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldStyle">The GUIStyle used to style the text field.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref ValidatorQueue<string> outputValidator)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle);
                valid = true;
                return false;
            }

            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            var typedPath = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }


            if (valid = outputValidator.ValidateAsSequence(typedPath, out typedPath))
                text = typedPath;
            return valid;
        }
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref ValidatorQueue<string> outputValidator)
        {
            if (readOnly)
            {
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text));
                valid = true;
                return false;
            }

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            var typedPath = EditorGUI.TextField(rect, fieldLabel, text);
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }


            if (valid = outputValidator.ValidateAsSequence(typedPath, out typedPath))
                text = typedPath;
            return valid;
        }

        #endregion
        
        #region Methods - Validated String Fields - With Row-Shifting

        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with optional validation, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">
        /// Outputs a boolean indicating whether the provided output is valid, based on the specified validation logic.
        /// </param>
        /// <param name="readOnly">Determines whether the text field is read-only or editable.</param>
        /// <param name="fieldStyle">The custom GUIStyle to apply to the text field.</param>
        /// <param name="fieldLabel">The label content displayed alongside the text field.</param>
        /// <param name="readonlyFieldValueContent">The content used to represent the current value of the text field in read-only contexts.</param>
        /// <param name="validateOutput">Indicates whether to validate the string value against a custom validation function.</param>
        /// <param name="outputValidator">
        /// A function that validates the string value and allows modification in case of success, blocking modification in case of failure.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator, bool skipShift = false)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle);
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return false;
            }
            
            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            text = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
            if (skipShift) currentRow.y += rect.height;
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }

            valid = outputValidator(text);
            return true;
        }

        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with optional validation, read-only mode, and custom GUIContent.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">
        /// Outputs a boolean indicating whether the provided output is valid, based on the specified validation logic.
        /// </param>
        /// <param name="readOnly">Determines whether the text field is read-only or editable.</param>
        /// <param name="fieldLabel">The label content displayed alongside the text field.</param>
        /// <param name="readonlyFieldValueContent">The content used to represent the current value of the text field in read-only contexts.</param>
        /// <param name="validateOutput">Indicates whether to validate the string value against a custom validation function.</param>
        /// <param name="outputValidator">
        /// A function that validates the string value and allows modification in case of success, blocking modification in case of failure.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator, bool skipShift = false)
        {
            if (readOnly)
            {
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text));
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return false;
            }

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text);
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            text = EditorGUI.TextField(rect, fieldLabel, text);
            if (skipShift) currentRow.y += rect.height;
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }

            valid = outputValidator(text);
            return true;
        }
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldStyle">The GUIStyle used to style the text field.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A validator function to process and/or validate the manually entered value within the field.
        /// If not a processor-only validator, modification is blocked in the case of validation failure.
        /// If a validating and processing validator, the output is only processed if validation fails.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref Validator<string> outputValidator, bool skipShift = false)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle);
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return false;
            }

            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            var typedPath = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
            if (skipShift) currentRow.y += rect.height;
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }


            if (valid = outputValidator.Validate(typedPath, out typedPath))
                text = typedPath;
            return valid;
        }
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom GUIContent.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref Validator<string> outputValidator, bool skipShift = false)
        {
            if (readOnly)
            {
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text));
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return false;
            }

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text);
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            var typedPath = EditorGUI.TextField(rect, fieldLabel, text);
            if (skipShift) currentRow.y += rect.height;
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }


            if (valid = outputValidator.Validate(typedPath, out typedPath))
                text = typedPath;
            return valid;
        }

        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldStyle">The GUIStyle used to style the text field.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref ValidatorQueue<string> outputValidator, bool skipShift = false)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle);
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return false;
            }

            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            var typedPath = EditorGUI.TextField(rect, fieldLabel, text, fieldStyle);
            if (skipShift) currentRow.y += rect.height;
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }


            if (valid = outputValidator.ValidateAsSequence(typedPath, out typedPath))
                text = typedPath;
            return valid;
        }
        
        /// <summary>
        /// Displays a text field in the specified rect for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="rect">The rect in which to display the copy-text field.</param>
        /// <param name="currentRow">The <see cref="Rect"/> representing the current row's position, which can be adjusted based on the height of the help box.</param>
        /// <param name="valid">Outputs whether the text passes validation.</param>
        /// <param name="readOnly">Indicates whether the field should be displayed as read-only.</param>
        /// <param name="fieldLabel">The label content displayed next to the text field.</param>
        /// <param name="readonlyFieldValueContent">The content of the text field to display.</param>
        /// <param name="validateOutput">Indicates whether the text field output should be validated.</param>
        /// <param name="outputValidator">
        /// A queue of validator functions to process and/or validate the manually entered value within the field in an all-or-nothing manner as if it were a sequence. 
        /// If not all the validators in the queue are processor-only validators, modification is blocked in the case of any validation failure.
        /// For any single validator in the queue that is a validating and processing validator, the output is only processed if validation fails, before handing it to the next validator in the queue.
        /// </param>
        /// <param name="skipShift">If true, prevents shifting the current row's position after rendering the foldout.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(Rect rect, ref Rect currentRow, ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref ValidatorQueue<string> outputValidator, bool skipShift = false)
        {
            if (readOnly)
            {
                EditorGUI.LabelField(rect, fieldLabel, readonlyFieldValueContent.WithName(text));
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return false;
            }

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUI.TextField(rect, fieldLabel, text);
                if (skipShift) currentRow.y += rect.height;
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            var typedPath = EditorGUI.TextField(rect, fieldLabel, text);
            if (skipShift) currentRow.y += rect.height;
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }


            if (valid = outputValidator.ValidateAsSequence(typedPath, out typedPath))
                text = typedPath;
            return valid;
        }

        #endregion

        #endregion

        #endregion
        
        
    }
}