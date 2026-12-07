using UnityEditor;
using UnityEngine;

namespace PsigenVision.Utilities
{
    public static class Styles
    {
        public static class Area
        {
            /// <summary>
            /// Represents a GUIStyle with a light gray appearance, utilizing the background
            /// defined by Texture2D.grayTexture. It is styled with normal font settings,
            /// a font size of 12, left-aligned text, and ellipsis clipping to ensure content
            /// remains legible and concise in UI components. The style is derived from
            /// EditorStyles.helpBox.
            /// </summary>
            public static readonly GUIStyle lightGray = new GUIStyle(EditorStyles.helpBox)
            {
                fontStyle = FontStyle.Normal,
                fontSize = 12,
                alignment = TextAnchor.MiddleLeft,
                clipping = TextClipping.Ellipsis,
                normal =
                {
                    background = Texture2D.grayTexture
                }
            };

            /// <summary>
            /// Represents a GUIStyle with a dark gray appearance, utilizing the background
            /// defined by Texture2D.blackTexture. It is styled with normal font settings,
            /// a font size of 12, left-aligned text, and ellipsis clipping to maintain clarity
            /// within UI elements. The style is built from EditorStyles.helpBox.
            /// </summary>
            public static readonly GUIStyle darkGray = new GUIStyle(EditorStyles.helpBox)
            {
                fontStyle = FontStyle.Normal,
                fontSize = 12,
                alignment = TextAnchor.MiddleLeft,
                clipping = TextClipping.Ellipsis,
                normal =
                {
                    background = Texture2D.blackTexture
                }
            };

            /// <summary>
            /// A static class containing various predefined GUIStyle configurations for designing box elements
            /// in a Unity editor environment.
            /// </summary>
            public static class Boxes
            {
                /// <summary>
                /// Represents a GUIStyle with a neutral gray appearance, derived from
                /// the `Styles.Area.lightGray` style. 
                /// </summary>
                public static readonly GUIStyle gray = new GUIStyle(Styles.Area.lightGray);

                /// <summary>
                /// Represents a GUIStyle with a dark-themed appearance, tailored for Unity editor UI elements.
                /// It is derived from Styles.Area.darkGray, inheriting its properties, including the background
                /// set to Texture2D.blackTexture, standard font settings, a font size of 12, left-aligned text,
                /// and ellipsis clipping. This style is ideal for creating visually distinct, dark-colored UI components.
                /// </summary>
                public static readonly GUIStyle dark = new GUIStyle(Styles.Area.darkGray);

                /// <summary>
                /// Represents a GUIStyle with a white appearance, inheriting properties from
                /// the darkGray style. This style features a black text color and a white texture
                /// background, making it suitable for use in UI components where high contrast
                /// is desired. The style ensures text remains legible and visually distinct
                /// against its background.
                /// </summary>
                public static readonly GUIStyle white = new(Styles.Area.darkGray)
                {
                    normal =
                    {
                        textColor = Color.black,
                        background = Texture2D.whiteTexture
                    }
                };

                /// <summary>
                /// Represents a GUIStyle with a red background, using the Texture2D.redTexture as its
                /// background. This style is suitable for creating visually distinct UI elements that
                /// require a prominent and alerting appearance in a Unity editor environment.
                /// </summary>
                public static readonly GUIStyle red = new()
                {
                    normal =
                    {
                        background = Texture2D.redTexture
                    }
                };

                /// <summary>
                /// Represents a GUIStyle with a linear gray appearance, utilizing a background defined
                /// by Texture2D.linearGrayTexture. It is derived from the gray style within Styles.Area.Boxes,
                /// preserving its overall text and alignment settings while adapting the background texture
                /// to provide a smooth gradient-based gray coloration.
                /// </summary>
                public static readonly GUIStyle linearGray = new(gray)
                {
                    normal =
                    {
                        background = Texture2D.linearGrayTexture
                    }
                };

                /// <summary>
                /// Represents a GUIStyle with a gray-blue appearance, utilizing the background
                /// defined by EditorTextures.GrayBlue. It inherits its base characteristics from
                /// the gray style, making it suitable for UI components where a subtle gray-blue
                /// visual accent is desired.
                /// </summary>
                public static readonly GUIStyle grayBlue = new(gray)
                {
                    normal =
                    {
                        background = EditorTextures.GrayBlue
                    }
                };

                /// <summary>
                /// Represents a GUIStyle with a darker gray-blue appearance, utilizing the background
                /// texture provided by EditorTextures.DarkerGrayBlue. This style is based on the
                /// gray GUIStyle, inheriting its text and layout settings, and is intended for use
                /// in UI components requiring a subdued, professional color scheme.
                /// </summary>
                public static readonly GUIStyle darkerGrayBlue = new(gray)
                {
                    normal =
                    {
                        background = EditorTextures.DarkerGrayBlue
                    }
                };

                /// <summary>
                /// Represents a GUIStyle with the darkest gray-blue visual theme available in the EditorTextures class. The style is based on the
                /// predefined gray style and is customized with a background texture provided by
                /// EditorTextures.DarkestGrayBlue. This style is designed for consistent and visually
                /// cohesive user interface elements that require a darker color tone with a subtle blue hue.
                /// </summary>
                public static readonly GUIStyle darkestGrayBlue = new(gray)
                {
                    normal =
                    {
                        background = EditorTextures.DarkestGrayBlue
                    }
                };
            }
        }

        public static class Foldout
        {
            /// <summary>
            /// Represents a GUIStyle with a bold font style, a font size of 12,
            /// and center-aligned text, designed for use with foldout UI components.
            /// It is derived from EditorStyles.toolbarButton, resulting in a button-like, 
            /// left-aligned clickable tab on which the foldout label is displayed. Clicking this tab
            /// changes the shade of that tab, and responds like a foldout.
            /// </summary>
            public static readonly GUIStyle GrayTab = new GUIStyle(EditorStyles.toolbarButton)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 12,
                alignment = TextAnchor.MiddleCenter
            };

            /// <summary>
            /// Represents a GUIStyle with a bold font style, a font size of 15, and
            /// centered text alignment. It is based on the EditorStyles.helpBox, and
            /// is styled to create a visually distinct appearance for UI elements requiring
            /// emphasis or sectioning in Unity editor tooling. Its appearance ends up resembling a large
            /// dividing box with bold centered label that responds like a foldout when clicked.
            /// </summary>
            public static readonly GUIStyle GrayBox = new GUIStyle(EditorStyles.helpBox)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 15,
                alignment = TextAnchor.MiddleCenter
            };
            
            /// <summary>
            /// Represents a GUIStyle with a bold font style, a font size of 12,
            /// and center-aligned text, designed for use with foldout UI components.
            /// It is derived from EditorStyles.toolbarButton, resulting in a button-like, 
            /// left-aligned clickable tab on which the foldout label is displayed. Clicking this tab
            /// changes the shade of that tab, and responds like a foldout.
            /// </summary>
            /// <remarks>
            /// The color of the tab is Colors.darkerGrayBlue
            /// </remarks>
            public static readonly GUIStyle GrayBlueTab = new GUIStyle(EditorStyles.toolbarButton)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 12,
                alignment = TextAnchor.MiddleCenter,
                normal =
                {
                    background = EditorTextures.DarkerGrayBlue
                }
            };
            
            /// <summary>
            /// Represents a GUIStyle with a bold font style, a font size of 15, and
            /// centered text alignment. It is based on the EditorStyles.helpBox, and
            /// is styled to create a visually distinct appearance for UI elements requiring
            /// emphasis or sectioning in Unity editor tooling. Its appearance ends up resembling a large
            /// dividing box with bold centered label that responds like a foldout when clicked.
            /// </summary>
            /// <remarks>
            /// The color of the box is Colors.darkestGrayBlue
            /// </remarks>
            public static readonly GUIStyle GrayBlueBox = new GUIStyle(EditorStyles.helpBox)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 15,
                alignment = TextAnchor.MiddleCenter,
                normal =
                {
                    background = EditorTextures.DarkestGrayBlue
                }
            };
            
            /// <summary>
            /// Represents a GUIStyle with a bold font style, a font size of 15, and
            /// centered text alignment. It is based on the EditorStyles.helpBox, and
            /// is styled to create a visually distinct appearance for UI elements requiring
            /// emphasis or sectioning in Unity editor tooling. Its appearance ends up resembling a large
            /// dividing box with bold centered label that responds like a foldout when clicked.
            /// </summary>
            /// <remarks>
            /// The color of the box is Colors.blackBlue
            /// </remarks>
            public static readonly GUIStyle BlackBlueBox = new GUIStyle(EditorStyles.helpBox)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 15,
                alignment = TextAnchor.MiddleCenter,
                normal =
                {
                    background = EditorTextures.BlackBlue,
                    textColor = Colors.whiteBlue
                }
            };
        }

        public static class Prefix
        {
            /// <summary>
            /// Represents a GUIStyle derived from EditorStyles.miniBoldLabel, characterized by bold text styling
            /// with a font size of 12 and left-aligned text. Typically used for displaying compact, emphasized labels
            /// in user interface components.
            /// </summary>
            public static readonly GUIStyle smallBold = new GUIStyle(EditorStyles.miniBoldLabel)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleLeft
            };

            /// <summary>
            /// Represents a GUIStyle derived from EditorStyles.miniLabel, characterized by normal text styling
            /// with a font size of 12 and left-aligned text. Typically used for displaying compact and minimal labels
            /// in user interface components, offering a clean and subtle appearance.
            /// </summary>
            public static readonly GUIStyle smallBlack = new GUIStyle(EditorStyles.miniLabel)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleLeft
            };

            /// <summary>
            /// Represents a GUIStyle derived from EditorStyles.whiteMiniLabel, characterized by normal text styling
            /// with a font size of 12 and left-aligned text. Typically used for displaying compact and minimal labels
            /// in user interface components, with a white-colored text appearance for enhanced contrast and readability
            /// against darker backgrounds.
            /// </summary>
            public static readonly GUIStyle smallWhite = new GUIStyle(EditorStyles.whiteMiniLabel)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleLeft
            };
        }

        /// <summary>
        /// Represents a GUIStyle configured for toggle group components in Unity, using
        /// bold font styling, a font size of 12, and center-aligned text to enhance the
        /// visibility and clarity of toggle elements in the user interface.
        /// </summary>
        public static readonly GUIStyle toggle = new GUIStyle(EditorStyles.toggleGroup)
        {
            fontStyle = FontStyle.Bold,
            fontSize = 12,
            alignment = TextAnchor.MiddleCenter
        };
    }

    public static class Colors
    {
        /// <summary>
        /// Represents a light blue color with RGBA components of (0.8196f, 0.8588f, 0.8941f, 1.0f).
        /// </summary>
        public static readonly Color whiteBlue = new Color(0.8196f, 0.8588f, 0.8941f, 1.0f);

        /// <summary>
        /// Represents a muted blue-gray color with RGBA components of (0.28f, 0.30f, 0.37f, 1.0f).
        /// </summary>
        public static readonly Color grayBlue = new Color(0.28f, 0.30f, 0.37f);

        /// <summary>
        /// Represents a deep blue-black color with RGBA components of (0.0902f, 0.1176f, 0.14f, 1.0f).
        /// </summary>
        public static readonly Color blackBlue = new Color(0.0902f, 0.1176f, 0.14f, 1.0f);

        /// <summary>
        /// Represents a very dark gray-blue color with RGBA components of (0.133f, 0.180f, 0.224f, 1.0f).
        /// </summary>
        public static readonly Color darkestGrayBlue = new Color(0.133f, 0.180f, 0.224f, 1.0f);

        /// <summary>
        /// Represents a darker gray-blue color with RGBA components of (0.176f, 0.239f, 0.298f, 1.0f).
        /// </summary>
        public static readonly Color darkerGrayBlue = new Color(0.176f,  0.239f, 0.298f);
    }
}