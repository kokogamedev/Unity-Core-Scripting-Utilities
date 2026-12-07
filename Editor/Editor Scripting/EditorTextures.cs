using UnityEngine;

namespace PsigenVision.Utilities
{
    public static class EditorTextures
    {
        /// <summary>
        /// Represents a flat 1x1 texture with a balanced grayish blue coloration, defined
        /// by the RGBA components of Colors.grayBlue - (0.28f, 0.30f, 0.37f).
        /// </summary>
        public static Texture2D GrayBlue
        {
            get {
                if (grayBlue != null) return grayBlue;
                
                Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);

                // Create an array of the desired color
                Color[] pixels = new Color[1 * 1];
                for (int i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = Colors.grayBlue;
                }

                texture.SetPixels(pixels);
                texture.Apply();
                
                return grayBlue = texture;
            } }

        private static Texture2D grayBlue;

        /// <summary>
        /// Represents a flat 1x1 texture with a muted grayish blue coloration, defined
        /// by the RGBA components of Colors.darkerGrayBlue - (0.176f,  0.239f, 0.298f);
        /// </summary>
        public static Texture2D DarkerGrayBlue { get {
            if (darkerGrayBlue != null) return darkerGrayBlue;

            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);

            // Create an array of the desired color
            Color[] pixels = new Color[1 * 1];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Colors.darkerGrayBlue;
            }

            texture.SetPixels(pixels);
            texture.Apply();
                
            return darkerGrayBlue = texture;
        } }

        private static Texture2D darkerGrayBlue;

        /// <summary>
        /// Represents a flat 1x1 texture whose pixels are a desaturated grayish blue color
        /// with RGBA components defined by Colors.darkestGrayBlue - (0.133f, 0.180f, 0.224f, 1.0f);.
        /// </summary>
        public static Texture2D DarkestGrayBlue { get {
            if (darkestGrayBlue != null) return darkestGrayBlue;

            Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);

            // Create an array of the desired color
            Color[] pixels = new Color[1 * 1];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = Colors.darkestGrayBlue;
            }

            texture.SetPixels(pixels);
            texture.Apply();
                
            return darkestGrayBlue = texture;
        } }
            
        private static Texture2D darkestGrayBlue;

        /// <summary>
        /// Represents a flat small 1x1 texture whose pixels are a deep blue color defined by
        /// Colors.blackBlue - (0.0902f, 0.1176f, 0.14f, 1.0f).
        /// </summary>
        public static Texture2D BlackBlue
        {
            get {
                if (blackBlue != null) return blackBlue;

                Texture2D texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);

                // Create an array of the desired color
                Color[] pixels = new Color[1 * 1];
                for (int i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = Colors.blackBlue;
                }

                texture.SetPixels(pixels);
                texture.Apply();
                
                return blackBlue = texture;
            } }

        private static Texture2D blackBlue;
    }
}