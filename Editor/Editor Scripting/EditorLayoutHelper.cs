using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace PsigenVision.Utilities.Editor
{
    public static class EditorLayoutHelper
    {
        /// <summary>
        /// Displays a serialized property's value as read-only text with a label in the Unity Editor layout (using EditorGUILayout).
        /// </summary>
        /// <param name="property">The serialized property to display.</param>
        /// <param name="label">The label content to display alongside the property.</param>
        public static void DisplayLayoutField(SerializedProperty property, GUIContent label) =>
            EditorGUILayout.LabelField(label, property.GetValueText().AsContent());

        /// <summary>
        /// Displays a message within the Unity Editor layout using a styled HelpBox.
        /// </summary>
        /// <param name="info">The informational text to display.</param>
        /// <param name="messageType">The type of the message (e.g., Info, Warning, Error) which determines the style of the HelpBox. Defaults to MessageType.Info.</param>
        public static void DisplayInLayoutBox(this string info, MessageType messageType = MessageType.Info) =>
            EditorGUILayout.HelpBox(info, messageType);
        
        #region Copy Text Fields

        #region Copy Text Fields - No Styling

        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(textToCopy, new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"),
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(textToCopy, new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"),
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }
        
        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth, string tooltip,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip),
                    new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"),
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip),
                new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"),
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth, GUIContent copyButtonContent,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(textToCopy, new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(copyButtonContent,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(textToCopy, new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(copyButtonContent,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth, string tooltip,
            GUIContent copyButtonContent,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip),
                    new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(copyButtonContent,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip),
                new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(copyButtonContent,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }

        #endregion

        #region Copy Text Fields - Shared Styling

        //With Shared GUI Styles
        
        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth, GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(textToCopy, style, new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"), style,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(textToCopy, style, new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"), style,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth, string tooltip, GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip), style,
                    new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"), style,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip), style,
                new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"), style,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth, GUIContent copyButtonContent,
            GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(textToCopy, style, new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(copyButtonContent, style,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(textToCopy, style, new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(copyButtonContent, style,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and custom styling to be applied to both button and text.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="style">The GUIStyle to use for displaying both the text and copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth, string tooltip,
            GUIContent copyButtonContent, GUIStyle style,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip), style,
                    new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(copyButtonContent, style,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip), style,
                new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(copyButtonContent, style,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }

        #endregion

        #region Copy Text Fields - Individualized Styling

        //With Separate GUI Styles
        
        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth, GUIStyle textStyle,
            GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(textToCopy, textStyle, new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"), buttonStyle,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(textToCopy, textStyle, new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"), buttonStyle,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth, string tooltip, GUIStyle textStyle,
            GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip), textStyle,
                    new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"), buttonStyle,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip), textStyle,
                new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(EditorGUIUtility.IconContent("Copy@2x"), buttonStyle,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth, GUIContent copyButtonContent,
            GUIStyle textStyle, GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(textToCopy, textStyle, new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(copyButtonContent, buttonStyle,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(textToCopy, textStyle, new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(copyButtonContent, buttonStyle,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }

        /// <summary>
        /// Displays an optionally processed string value in the Unity Editor layout as a readonly label, allowing the value to be copied to the clipboard via a button,
        /// and individual custom styling for both the text and copy button.
        /// </summary>
        /// <param name="text">The string to display and optionally copy to the clipboard.</param>
        /// <param name="buttonWidth">The width of the copy button.</param>
        /// <param name="copyButtonContent">The content to display on the copy button.</param>
        /// <param name="tooltip">The tooltip text to display when hovering over the string.</param>
        /// <param name="textStyle">The GUI style used to render the displayed text.</param>
        /// <param name="buttonStyle">The GUI style used to render the copy button.</param>
        /// <param name="drawLine">Determines whether to draw a vertical divider line between the readonly label and the copy button.</param>
        /// <param name="textProcessor">An optional function to process the string before display and copying.</param>
        /// <param name="heightLimit">Optional height constraint for the layout field. Set to -1 for no limit.</param>
        /// <param name="options">Additional layout options to customize the field's appearance and behavior.</param>
        public static void CopyTextLayoutField(this string text, float buttonWidth, string tooltip,
            GUIContent copyButtonContent, GUIStyle textStyle, GUIStyle buttonStyle,
            bool drawLine = false, Func<string, string> textProcessor = null, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            EditorGUILayout.BeginHorizontal(options);
            string textToCopy = (textProcessor != null) ? textProcessor(text) : text;
            if (!drawLine)
            {
                EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip), textStyle,
                    new[] { GUILayout.ExpandWidth(true), heightLimiter });
                if (GUILayout.Button(copyButtonContent, buttonStyle,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                    GUIUtility.systemCopyBuffer = textToCopy;
                EditorGUILayout.EndHorizontal();
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(new GUIContent(textToCopy, tooltip), textStyle,
                new[] { GUILayout.ExpandWidth(true), heightLimiter });
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();
            if (GUILayout.Button(copyButtonContent, buttonStyle,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                GUIUtility.systemCopyBuffer = textToCopy;
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
        }

        #endregion

        #endregion

        #region Select Folder Fields

        /// <summary>
        /// Displays a layout field in the Unity Editor for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// validation and processing callbacks, and customization of styles and UI behavior.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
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
        /// <param name="heightLimit">Specifies the maximum height for the layout field. Negative values default to the single line height.</param>
        /// <returns>Returns true if the path value has been modified; otherwise, false.</returns>
        public static bool SelectDirectoryLayoutField(ref string path, float buttonWidth, GUIContent pathFieldLabel,
            GUIContent pathFieldValueContent, GUIContent selectButtonContent, GUIStyle pathFieldStyle,
            GUIStyle buttonStyle, out bool valid, bool readOnly = false,
            Func<string, string> browserPathProcessor = null, Func<string, bool> pathValidator = null,
            bool validateBrowserSelection = false, bool drawLine = false, float heightLimit = -1f)
        {
            var heightLimiter = GUILayout.MaxHeight(heightLimit < 0f ? EditorGUIUtility.singleLineHeight : heightLimit);
            var stringFieldOptions = new[] { GUILayout.ExpandWidth(true), heightLimiter };
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            EditorGUILayout.BeginHorizontal(heightLimiter);

            bool changed;
            (bool validator, bool processor) has = (pathValidator != null, browserPathProcessor != null);

            if (!drawLine)
            {
                changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, has.validator, pathValidator, ref stringFieldOptions);
                if (GUILayout.Button(selectButtonContent, buttonStyle,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                {
                    EditorGUILayout.EndHorizontal(); //Bail out of the layout group early, as OpenFolderPanel introduces a re-entrancy issue within Unity's IMGUI system
                    return EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid,
                        validateBrowserSelection && has.validator, pathValidator, has.processor, browserPathProcessor);
                }
                EditorGUILayout.EndHorizontal();
                return changed;
            }

            EditorGUILayout.BeginVertical();
            changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, has.validator, pathValidator, ref stringFieldOptions);
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();

            if (GUILayout.Button(selectButtonContent, buttonStyle,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
            {
                EditorGUILayout.EndHorizontal(); //Bail out of the layout group early, as OpenFolderPanel introduces a re-entrancy issue within Unity's IMGUI system
                return EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid,
                    validateBrowserSelection && has.validator, pathValidator, has.processor, browserPathProcessor);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
            return changed;
        }

        /// <summary>
        /// Displays a layout field in the Unity Editor for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// optional validation and processing for both the selected folder and the entered path, and customization of styles and UI behavior.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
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
        /// <param name="heightLimit">Optional height limit for the layout field. Defaults to the standard single-line height when set to a value less than 0.</param>
        /// <returns>Returns true if the path value has changed; otherwise, false.</returns>
        public static bool SelectDirectoryLayoutField(ref string path, float buttonWidth, GUIContent pathFieldLabel,
            GUIContent pathFieldValueContent, GUIContent selectButtonContent, GUIStyle pathFieldStyle,
            GUIStyle buttonStyle, out bool valid, bool readOnly = false,
            bool validateBrowserOutput = false, Validator<string> browserOutputValidator = default,
            bool validateTextFieldOutput = false, Validator<string> textOutputValidator = default,
            bool drawLine = false, float heightLimit = -1f)
        {
            //SelectDirectoryLayoutField methods that display a field in an EditorGUILayout context for entering (text box) or displaying (label field) a path, a button that can open a folder selection dialog, validation and processing callbacks for the selected output, divider line drawing, various GUIContent-related and GUIStyle-related inputs, and optionally shifting a provided row-rect by the used height for rect-height tracking.
            //The validators that are optionally applied to the browser's output and/or the text-field's output if validation is enabled can be used to prevent modification of the path if validation fails, and/or process the path in the case of validation failure (or in all cases if this is a processor-only validator) 
            var heightLimiter = GUILayout.MaxHeight(heightLimit < 0f ? EditorGUIUtility.singleLineHeight : heightLimit);
            var stringFieldOptions = new[] { GUILayout.ExpandWidth(true), heightLimiter };
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            EditorGUILayout.BeginHorizontal(heightLimiter);

            bool changed;

            if (!drawLine)
            {
                changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator, ref stringFieldOptions);
                if (GUILayout.Button(selectButtonContent, buttonStyle,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                {
                    EditorGUILayout.EndHorizontal(); //Bail out of the layout group early, as OpenFolderPanel introduces a re-entrancy issue within Unity's IMGUI system
                    return (validateBrowserOutput)
                        ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                        : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
                }
                EditorGUILayout.EndHorizontal();
                return changed;
            }

            EditorGUILayout.BeginVertical();
            changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator, ref stringFieldOptions);
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();

            if (GUILayout.Button(selectButtonContent, buttonStyle,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
            {
                EditorGUILayout.EndHorizontal(); //Bail out of the layout group early, as OpenFolderPanel introduces a re-entrancy issue within Unity's IMGUI system
                return (validateTextFieldOutput)
                    ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                    : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
            return changed;
        }

        /// <summary>
        /// Displays a layout field in the Unity Editor for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// optional validation and processing for both the selected folder and the entered path, and customization of styles and UI behavior.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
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
        /// <param name="heightLimit">Optional height limit for the layout field. Defaults to the standard single-line height when set to a value less than 0.</param>
        /// <returns>Returns true if the path value has changed; otherwise, false.</returns>
        public static bool SelectDirectoryLayoutField(ref string path, float buttonWidth, GUIContent pathFieldLabel,
            GUIContent pathFieldValueContent, GUIContent selectButtonContent, GUIStyle pathFieldStyle,
            GUIStyle buttonStyle, out bool valid, bool readOnly = false,
            bool validateBrowserOutput = false, ValidatorQueue<string> browserOutputValidator = default,
            bool validateTextFieldOutput = false, ValidatorQueue<string> textOutputValidator = default,
            bool drawLine = false, float heightLimit = -1f)
        {
            var heightLimiter = GUILayout.MaxHeight(heightLimit < 0f ? EditorGUIUtility.singleLineHeight : heightLimit);
            var stringFieldOptions = new[] { GUILayout.ExpandWidth(true), heightLimiter };
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            EditorGUILayout.BeginHorizontal(heightLimiter);

            bool changed;

            if (!drawLine)
            {
                changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator, ref stringFieldOptions);
                if (GUILayout.Button(selectButtonContent, buttonStyle,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                {
                    EditorGUILayout.EndHorizontal(); //Bail out of the layout group early, as OpenFolderPanel introduces a re-entrancy issue within Unity's IMGUI system
                    return (validateBrowserOutput)
                        ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                        : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
                }
                EditorGUILayout.EndHorizontal();
                return changed;
            }

            EditorGUILayout.BeginVertical();
            changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator, ref stringFieldOptions);
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();

            if (GUILayout.Button(selectButtonContent, buttonStyle,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
            {
                EditorGUILayout.EndHorizontal(); //Bail out of the layout group early, as OpenFolderPanel introduces a re-entrancy issue within Unity's IMGUI system
                return (validateTextFieldOutput)
                    ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                    : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
            return changed;
        }
        
        /// <summary>
        /// Displays a layout field in the Unity Editor for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// validation and processing callbacks, and customization of styles and UI behavior.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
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
        /// <param name="heightLimit">Specifies the maximum height for the layout field. Negative values default to the single line height.</param>
        /// <param name="options">GUILayoutOptions to apply to the across this field, affecting both the button and text/label portions.</param>
        /// <returns>Returns true if the path value has been modified; otherwise, false.</returns>
        public static bool SelectDirectoryLayoutField(ref string path, float buttonWidth, GUIContent pathFieldLabel,
            GUIContent pathFieldValueContent, GUIContent selectButtonContent, GUIStyle pathFieldStyle,
            GUIStyle buttonStyle, out bool valid, bool readOnly = false,
            Func<string, string> browserPathProcessor = null, Func<string, bool> pathValidator = null,
            bool validateBrowserSelection = false, bool drawLine = false, float heightLimit = -1f,
            params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            var stringFieldOptions = new[] { GUILayout.ExpandWidth(true), heightLimiter };
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            EditorGUILayout.BeginHorizontal(options);

            bool changed;
            (bool validator, bool processor) has = (pathValidator != null, browserPathProcessor != null);

            if (!drawLine)
            {
                changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, has.validator, pathValidator, ref stringFieldOptions);
                if (GUILayout.Button(selectButtonContent, buttonStyle,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                {
                    EditorGUILayout.EndHorizontal(); //Bail out of the layout group early, as OpenFolderPanel introduces a re-entrancy issue within Unity's IMGUI system
                    return EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid,
                        validateBrowserSelection && has.validator, pathValidator, has.processor, browserPathProcessor);
                }
                EditorGUILayout.EndHorizontal();
                return changed;
            }

            EditorGUILayout.BeginVertical();
            changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, has.validator, pathValidator, ref stringFieldOptions);
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();

            if (GUILayout.Button(selectButtonContent, buttonStyle,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
            {
                EditorGUILayout.EndHorizontal(); //Bail out of the layout group early, as OpenFolderPanel introduces a re-entrancy issue within Unity's IMGUI system
                return EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid,
                    validateBrowserSelection && has.validator, pathValidator, has.processor, browserPathProcessor);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
            return changed;
        }

        /// <summary>
        /// Displays a layout field in the Unity Editor for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// optional validation and processing for both the selected folder and the entered path, and customization of styles and UI behavior.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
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
        /// <param name="heightLimit">Optional height limit for the layout field. Defaults to the standard single-line height when set to a value less than 0.</param>
        /// <param name="options">GUILayoutOptions to apply to the across this field, affecting both the button and text/label portions.</param>
        /// <returns>Returns true if the path value has changed; otherwise, false.</returns>
        public static bool SelectDirectoryLayoutField(ref string path, float buttonWidth, GUIContent pathFieldLabel,
            GUIContent pathFieldValueContent, GUIContent selectButtonContent, GUIStyle pathFieldStyle,
            GUIStyle buttonStyle, out bool valid, bool readOnly = false,
            bool validateBrowserOutput = false, Validator<string> browserOutputValidator = default,
            bool validateTextFieldOutput = false, Validator<string> textOutputValidator = default,
            bool drawLine = false, float heightLimit = -1f, params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            var stringFieldOptions = new[] { GUILayout.ExpandWidth(true), heightLimiter };
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            EditorGUILayout.BeginHorizontal(options);

            bool changed;

            if (!drawLine)
            {
                changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator, ref stringFieldOptions);
                if (GUILayout.Button(selectButtonContent, buttonStyle,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                {
                    EditorGUILayout.EndHorizontal(); //Bail out of the layout group early, as OpenFolderPanel introduces a re-entrancy issue within Unity's IMGUI system
                    return (validateBrowserOutput)
                        ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                        : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
                }
                EditorGUILayout.EndHorizontal();
                return changed;
            }

            EditorGUILayout.BeginVertical();
            changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator, ref stringFieldOptions);
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();

            if (GUILayout.Button(selectButtonContent, buttonStyle,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
            {
                EditorGUILayout.EndHorizontal(); //Bail out of the layout group early, as OpenFolderPanel introduces a re-entrancy issue within Unity's IMGUI system
                return (validateTextFieldOutput)
                    ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                    : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
            return changed;
        }


        /// <summary>
        /// Displays a layout field in the Unity Editor for selecting or displaying a directory path.
        /// Includes options for a text box or a read-only label, a button to open a folder selection dialog,
        /// optional validation and processing for both the selected folder and the entered path, and customization of styles and UI behavior.
        /// </summary>
        /// <param name="path">The directory path string to be displayed or edited. Passed by reference.</param>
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
        /// <param name="heightLimit">Optional height limit for the layout field. Defaults to the standard single-line height when set to a value less than 0.</param>
        /// <param name="options">GUILayoutOptions to apply to the across this field, affecting both the button and text/label portions.</param>
        public static bool SelectDirectoryLayoutField(ref string path, float buttonWidth, GUIContent pathFieldLabel,
            GUIContent pathFieldValueContent, GUIContent selectButtonContent, GUIStyle pathFieldStyle,
            GUIStyle buttonStyle, out bool valid, bool readOnly = false,
            bool validateBrowserOutput = false, ValidatorQueue<string> browserOutputValidator = default,
            bool validateTextFieldOutput = false, ValidatorQueue<string> textOutputValidator = default,
            bool drawLine = false, float heightLimit = -1f, params GUILayoutOption[] options)
        {
            options = EnforceMaxHeight(options, out var heightLimiter, heightLimit);
            var stringFieldOptions = new[] { GUILayout.ExpandWidth(true), heightLimiter };
            selectButtonContent ??=
                new GUIContent(EditorGUIUtility.IconContent("d_Project@2x").image, "Select directory");
            pathFieldLabel ??= new GUIContent(String.Empty);
            if (readOnly) pathFieldValueContent ??= new GUIContent(String.Empty);
            buttonStyle ??= GUI.skin.button;

            EditorGUILayout.BeginHorizontal(options);

            bool changed;

            if (!drawLine)
            {
                changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                    pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator, ref stringFieldOptions);
                if (GUILayout.Button(selectButtonContent, buttonStyle,
                        new[]
                        {
                            GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth),
                            GUILayout.ExpandWidth(false), heightLimiter
                        }))
                {
                    EditorGUILayout.EndHorizontal(); //Bail out of the layout group early, as OpenFolderPanel introduces a re-entrancy issue within Unity's IMGUI system
                    return (validateBrowserOutput)
                        ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                        : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);
                }
                EditorGUILayout.EndHorizontal();
                return changed;
            }

            EditorGUILayout.BeginVertical();
            changed = StringRefField(ref path, out valid, readOnly, ref pathFieldStyle, pathFieldLabel,
                pathFieldValueContent, validateTextFieldOutput, ref textOutputValidator, ref stringFieldOptions);
            EditorGUILayout.EndVertical();

            var lastRect = EditorGUILayout.BeginHorizontal(new[]
            {
                GUILayout.MaxWidth(9f + buttonWidth), GUILayout.MinWidth(9f + buttonWidth), GUILayout.ExpandWidth(false)
            });
            lastRect.HorizontalGroupDivider();

            if (GUILayout.Button(selectButtonContent, buttonStyle,
                    new[]
                    {
                        GUILayout.MaxWidth(buttonWidth), GUILayout.MinWidth(buttonWidth), GUILayout.ExpandWidth(false),
                        heightLimiter
                    }))
                return (validateTextFieldOutput)
                    ? EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid, browserOutputValidator)
                    : EditorHelper.OpenFolderPanel(ref path, pathFieldLabel.text, out valid);

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndHorizontal();
            return changed;
        }

        #endregion

        #region Methods - Validated String Fields

        #region Methods - Validated String Fields - With Layout Options

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with optional validation, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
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
        /// <param name="options">An array of GUILayoutOption modifiers to adjust the layout of the text field.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIStyle fieldStyle,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator, params GUILayoutOption[] options) =>
            StringRefField(ref text, out valid, readOnly, ref fieldStyle, fieldLabel,
                readonlyFieldValueContent, validateOutput, outputValidator,
                ref options);
        
        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with optional validation, read-only mode, and custom GUIContent.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="valid">
        /// Outputs a boolean indicating whether the provided output is valid, based on the specified validation logic.
        /// </param>
        /// <param name="readOnly">Determines whether the text field is read-only or editable.</param>
        /// <param name="fieldLabel">The label content displayed alongside the text field.</param>
        /// <param name="readonlyFieldValueContent">The content used to represent the current value of the text field in read-only contexts.</param>
        /// <param name="validatePath">Indicates whether to validate the string value against a custom validation function.</param>
        /// <param name="outputValidator">
        /// A function that validates the string value and allows modification in case of success, blocking modification in case of failure.
        /// </param>
        /// <param name="options">An array of GUILayoutOption modifiers to adjust the layout of the text field.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIContent fieldLabel,
            GUIContent readonlyFieldValueContent, bool validatePath, Func<string, bool> outputValidator,
            params GUILayoutOption[] options) =>
            StringRefField(ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent, validatePath,
                outputValidator, ref options);
        
        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        /// <param name="options">Additional layout options for customizing the field's appearance.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIStyle fieldStyle,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Validator<string> outputValidator, params GUILayoutOption[] options) =>
            StringRefField(ref text, out valid, readOnly, ref fieldStyle, fieldLabel,
                readonlyFieldValueContent, validateOutput, ref outputValidator,
                ref options); //display in an EditorGUILayout context either readonly representation (label field) or editable input (text field) of a string with validation and processing of the output when changes are detected, along with configurable label width, field width, divider line drawing, various GUIContent-related and GUIStyle-related inputs, and optionally shifting a provided row-rect by the used height for rect-height tracking.
        
        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom GUIContent.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        /// <param name="options">Additional layout options for customizing the field's appearance.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIContent fieldLabel,
            GUIContent readonlyFieldValueContent, bool validateOutput, Validator<string> outputValidator,
            params GUILayoutOption[] options) =>
            StringRefField(ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent,
                validateOutput, ref outputValidator, ref options);

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        /// <param name="options">Additional layout options for customizing the field's appearance.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIStyle fieldStyle,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            ValidatorQueue<string> outputValidator, params GUILayoutOption[] options) =>
            StringRefField(ref text, out valid, readOnly, ref fieldStyle, fieldLabel,
                readonlyFieldValueContent, validateOutput, ref outputValidator, ref options);

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        /// <param name="options">Additional layout options for customizing the field's appearance.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIContent fieldLabel,
            GUIContent readonlyFieldValueContent, bool validateOutput, ValidatorQueue<string> outputValidator,
            params GUILayoutOption[] options) =>
            StringRefField(ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent,
                validateOutput, ref outputValidator, ref options);

        #endregion

        #region Methods - Validated String Fields - Without Layout Options

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with optional validation, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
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
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIStyle fieldStyle,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator) =>
            StringRefField(ref text, out valid, readOnly, ref fieldStyle, fieldLabel,
                readonlyFieldValueContent, validateOutput, outputValidator);

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with optional validation, read-only mode, and custom GUIContent.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
        /// <param name="valid">
        /// Outputs a boolean indicating whether the provided output is valid, based on the specified validation logic.
        /// </param>
        /// <param name="readOnly">Determines whether the text field is read-only or editable.</param>
        /// <param name="fieldLabel">The label content displayed alongside the text field.</param>
        /// <param name="readonlyFieldValueContent">The content used to represent the current value of the text field in read-only contexts.</param>
        /// <param name="validatePath">Indicates whether to validate the string value against a custom validation function.</param>
        /// <param name="outputValidator">
        /// A function that validates the string value and allows modification in case of success, blocking modification in case of failure.
        /// </param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIContent fieldLabel,
            GUIContent readonlyFieldValueContent, bool validatePath, Func<string, bool> outputValidator) =>
            StringRefField(ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent, validatePath,
                outputValidator);

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIStyle fieldStyle,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Validator<string> outputValidator) =>
            StringRefField(ref text, out valid, readOnly, ref fieldStyle, fieldLabel,
                readonlyFieldValueContent, validateOutput, ref outputValidator);

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom GUIContent.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIContent fieldLabel,
            GUIContent readonlyFieldValueContent, bool validateOutput, Validator<string> outputValidator) =>
            StringRefField(ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent,
                validateOutput, ref outputValidator);

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIStyle fieldStyle,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            ValidatorQueue<string> outputValidator) =>
            StringRefField(ref text, out valid, readOnly, ref fieldStyle, fieldLabel,
                readonlyFieldValueContent, validateOutput, ref outputValidator);

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        public static bool StringField(ref string text, out bool valid, bool readOnly, GUIContent fieldLabel,
            GUIContent readonlyFieldValueContent, bool validateOutput,
            ValidatorQueue<string> outputValidator) =>
            StringRefField(ref text, out valid, readOnly, fieldLabel, readonlyFieldValueContent,
                validateOutput, ref outputValidator);

        #endregion

        #region Methods - Refbased - Validated Text Fields

        #region Methods - Refbased - Validated Text Fields - Without Layout Options

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with optional validation, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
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
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle);
                valid = true;
                return false;
            }

            string typedPath;
            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text, fieldStyle);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            text = EditorGUILayout.TextField(fieldLabel, text, fieldStyle);
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }

            valid = outputValidator(text);
            return true;
        }

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with optional validation, read-only mode, and custom GUIContent.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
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
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator)
        {
            if (readOnly)
            {
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text));
                valid = true;
                return false;
            }

            string typedPath;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            text = EditorGUILayout.TextField(fieldLabel, text);
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }

            valid = outputValidator(text);
            return true;
        }

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref Validator<string> outputValidator)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle);
                valid = true;
                return false;
            }

            string typedPath;
            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text, fieldStyle);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            typedPath = EditorGUILayout.TextField(fieldLabel, text, fieldStyle);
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
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom GUIContent.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            ref Validator<string> outputValidator)
        {
            if (readOnly)
            {
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text));
                valid = true;
                return false;
            }

            string typedPath;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            typedPath = EditorGUILayout.TextField(fieldLabel, text);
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
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref ValidatorQueue<string> outputValidator)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle);
                valid = true;
                return false;
            }

            string typedPath;
            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text, fieldStyle);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            typedPath = EditorGUILayout.TextField(fieldLabel, text, fieldStyle);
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
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            ref ValidatorQueue<string> outputValidator)
        {
            if (readOnly)
            {
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text), GUI.skin.label);
                valid = true;
                return false;
            }

            string typedPath;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            typedPath = EditorGUILayout.TextField(fieldLabel, text);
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

        #region Methods - Refbased - Validated Text Fields - With Layout Options

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with optional validation, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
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
        /// <param name="options">An array of GUILayoutOption modifiers to adjust the layout of the text field.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator, ref GUILayoutOption[] options)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle,
                    options);
                valid = true;
                return false;
            }

            string typedPath;
            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text, fieldStyle, options);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            text = EditorGUILayout.TextField(fieldLabel, text, fieldStyle, options);
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }

            valid = outputValidator(text);
            return true;
        }

        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with optional validation, read-only mode, and custom GUIContent.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The string value to be displayed and optionally modified.</param>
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
        /// <param name="options">An array of GUILayoutOption modifiers to adjust the layout of the text field.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            Func<string, bool> outputValidator, ref GUILayoutOption[] options)
        {
            if (readOnly)
            {
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text), options);
                valid = true;
                return false;
            }

            string typedPath;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text, options);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            text = EditorGUILayout.TextField(fieldLabel, text, options);
            if (!EditorGUI.EndChangeCheck())
            {
                valid = true;
                return false;
            }

            valid = outputValidator(text);
            return true;
        }
        
        /// <summary>
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        /// <param name="options">Additional layout options for customizing the field's appearance.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref Validator<string> outputValidator, ref GUILayoutOption[] options)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle,
                    options);
                valid = true;
                return false;
            }

            string typedPath;
            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text, fieldStyle, options);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            typedPath = EditorGUILayout.TextField(fieldLabel, text, fieldStyle, options);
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
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom GUIContent.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        /// <param name="options">Additional layout options for customizing the field's appearance.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            ref Validator<string> outputValidator, ref GUILayoutOption[] options)
        {
            if (readOnly)
            {
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text), options);
                valid = true;
                return false;
            }

            string typedPath;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text, options);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            typedPath = EditorGUILayout.TextField(fieldLabel, text, options);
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
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        /// <param name="options">Additional layout options for customizing the field's appearance.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            ref GUIStyle fieldStyle, GUIContent fieldLabel, GUIContent readonlyFieldValueContent,
            bool validateOutput, ref ValidatorQueue<string> outputValidator, ref GUILayoutOption[] options)
        {
            if (readOnly)
            {
                fieldStyle ??= GUI.skin.label;
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text), fieldStyle,
                    options);
                valid = true;
                return false;
            }

            string typedPath;
            fieldStyle ??= GUI.skin.textField;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text, fieldStyle, options);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            typedPath = EditorGUILayout.TextField(fieldLabel, text, fieldStyle, options);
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
        /// Displays a text field in the Unity Editor layout for editing a string value, with an optional validation and processing callback, read-only mode, and custom styling.
        /// This method is designed for hot-paths, relying on pass by reference where possible.
        /// </summary>
        /// <param name="text">The reference to the string variable to display and/or edit.</param>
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
        /// <param name="options">Additional layout options for customizing the field's appearance.</param>
        /// <returns>Returns true if an attempt was made to change this field, and false otherwise. If using validation, this returned value does not reflect whether the change was valid.</returns>
        public static bool StringRefField(ref string text, out bool valid, bool readOnly,
            GUIContent fieldLabel, GUIContent readonlyFieldValueContent, bool validateOutput,
            ref ValidatorQueue<string> outputValidator, ref GUILayoutOption[] options)
        {
            if (readOnly)
            {
                EditorGUILayout.LabelField(fieldLabel, readonlyFieldValueContent.WithName(text), options);
                valid = true;
                return false;
            }

            string typedPath;

            if (!validateOutput)
            {
                EditorGUI.BeginChangeCheck();
                text = EditorGUILayout.TextField(fieldLabel, text, options);
                valid = true;
                return EditorGUI.EndChangeCheck();
            }

            EditorGUI.BeginChangeCheck();
            typedPath = EditorGUILayout.TextField(fieldLabel, text, options);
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

        /// <summary>
        /// Ensures that the provided layout options include a maximum height constraint, creating a new array of layout options if necessary.
        /// </summary>
        /// <param name="options">The existing layout options to modify or append to.</param>
        /// <param name="heightLimiter">The resulting layout option that enforces the maximum height constraint.</param>
        /// <param name="heightLimit">The maximum height value to enforce. If not specified, the default height is used.</param>
        /// <returns>An array of layout options that includes the maximum height constraint.</returns>
        public static GUILayoutOption[] EnforceMaxHeight(this GUILayoutOption[] options,
            out GUILayoutOption heightLimiter, float heightLimit = -1f)
        {
            heightLimit = heightLimit > 0f ? heightLimit : EditorGUIUtility.singleLineHeight;
            // Handle case where original is null: return new array with just the override
            if (options == null || options.Length == 0)
            {
                heightLimiter = GUILayout.MaxHeight(heightLimit);
                return new GUILayoutOption[] { heightLimiter };
            }

            // Optimal path: Allocate once, copy, append
            var newOptions = new GUILayoutOption[options.Length + 1];
            Array.Copy(options, newOptions, options.Length);
            heightLimiter =
                newOptions[^1] = GUILayout.MaxHeight(heightLimit); // ^1 is compiled to [Length - 1], zero overhead

            return newOptions;
        }
    }
}