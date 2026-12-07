using UnityEngine;

namespace PsigenVision.Utilities
{
    public static class RectHelper
    {
        /// <summary>
        /// Splits the given rectangle into two parts: a prefix rectangle with the specified width
        /// and a non-prefix rectangle that occupies the remaining area.
        /// </summary>
        /// <param name="rect">The rectangle to split.</param>
        /// <param name="prefixWidth">The width of the prefix rectangle.</param>
        /// <returns>A tuple containing the prefix rectangle and the remaining non-prefix rectangle.</returns>
        public static (Rect prefix, Rect nonPrefix) PrefixSplit(this Rect rect, float prefixWidth) =>
            (prefix: new Rect(rect.x, rect.y, prefixWidth, rect.height), 
                nonPrefix: new Rect(rect.x + prefixWidth, rect.y, rect.width - prefixWidth, rect.height));

        /// <summary>
        /// Splits the given rectangle into three parts: a prefix rectangle with the specified width,
        /// a divider rectangle with the specified padding,
        /// and a non-prefix rectangle that occupies the remaining area.
        /// </summary>
        /// <param name="rect">The rectangle to split.</param>
        /// <param name="prefixWidth">The width of the prefix rectangle.</param>
        /// <param name="padding">The width of the divider rectangle that separates the prefix and non-prefix rectangles. Default is 10.</param>
        /// <returns>A tuple containing the prefix rectangle, the divider rectangle, and the remaining non-prefix rectangle.</returns>
        public static (Rect prefix, Rect divider, Rect nonPrefix) PrefixDividerSplit(this Rect rect,
            float prefixWidth, float padding = 10f)
        {
            var primaryRects = rect.PrefixSplit(prefixWidth);
            var nonLabel = primaryRects.nonPrefix.PrefixSplit(2*padding + 1f);
            return (primaryRects.prefix, nonLabel.prefix, nonLabel.nonPrefix);
        }

        /// <summary>
        /// Splits the given rectangle into two parts: a suffix rectangle with the specified width at the end of the provided rect,
        /// and a non-suffix rectangle that occupies the remaining area.
        /// </summary>
        /// <param name="rect">The rectangle to split.</param>
        /// <param name="suffixWidth">The width of the suffix rectangle.</param>
        /// <returns>A tuple containing the remaining non-suffix rectangle and the suffix rectangle.</returns>
        public static (Rect nonSuffix, Rect suffix) SuffixSplit(this Rect rect, float suffixWidth) =>
            (nonSuffix: new Rect(rect.x, rect.y, rect.width - suffixWidth, rect.height),
                suffix: new Rect(rect.x + rect.width - suffixWidth, rect.y, suffixWidth, rect.height)); 

        /// <summary>
        /// Splits the given rectangle into three parts: a suffix rectangle with the specified width at the end of the provided rect,
        /// a divider rectangle with the specified padding preceding the suffix rect,
        /// and a non-suffix rectangle that occupies the remaining area.
        /// </summary>
        /// <param name="rect">The rectangle to split.</param>
        /// <param name="suffixWidth">The width of the suffix rectangle.</param>
        /// <param name="padding">The width of the divider rectangle that separates the suffix and non-suffix rectangles. Default is 10.</param>
        /// <returns>A tuple containing the reminaining non-suffix rectangle, the divider rectangle, and the suffix rectangle.</returns>
        public static (Rect nonSuffix, Rect divider, Rect suffix) SuffixDividerSplit(this Rect rect,
            float suffixWidth, float padding = 10f)
        {
            var primaryRects = rect.SuffixSplit(suffixWidth);
            var nonSuffixSplit = primaryRects.nonSuffix.SuffixSplit(2*padding + 1f);
            return (nonSuffixSplit.nonSuffix, nonSuffixSplit.suffix, primaryRects.suffix);
        }

        /// <summary>
        /// Splits a given rectangle into multiple equal-width smaller rectangles of specified height and calculates their positions horizontally.
        /// Optional padding can be applied between the rectangles, and validation checks can be skipped if desired.
        /// </summary>
        /// <param name="rectToSplit">The original rectangle to split horizontally.</param>
        /// <param name="height">The height of each resulting sub-rectangle.</param>
        /// <param name="numRects">The total number of resulting rectangles.</param>
        /// <param name="skipValidation">Indicates whether to skip validation checks for height, number of rectangles, and padding.</param>
        /// <param name="padding">The padding distance to be applied between the resulting rectangles.</param>
        /// <returns>An array of smaller rectangles resulting from the horizontal split.</returns>
        public static Rect[] HorizontalSplit(this Rect rectToSplit, float height, int numRects,
            bool skipValidation = false, float padding = 10f)
        {
            if (!skipValidation && (numRects <= 0 || height <= 0 || padding < 0)) return null;

            Rect[] splits = new Rect[numRects];
            int lastIndex = 0;
            
            float paddingScale = padding / rectToSplit.width;
            float widthScale = 1f / numRects - paddingScale; //common width scale - evenly dividing rect width while accounting for padding
            float commonWidth = widthScale * rectToSplit.width;
            
            float lastPosScale = 0;
            splits[0] = new Rect(rectToSplit.x, rectToSplit.y, widthScale * rectToSplit.width, height);
            for (int i = 1; i < numRects; i++)
            {
                splits[i] = new Rect(Pos(lastPosScale, widthScale), rectToSplit.y, commonWidth, height);
                lastPosScale += widthScale + paddingScale;
            }
            return splits;
            
            float Pos(float lastPosScale, float lastWidthScale) => 
                rectToSplit.x + (lastPosScale + lastWidthScale + paddingScale) * rectToSplit.width;
        }

        /// <summary>
        /// Splits the given rectangle into a prefix rectangle with the specified width and a fixed height,
        /// and an array of sub-rectangles obtained by horizontally splitting the remaining area of the rectangle.
        /// </summary>
        /// <param name="referenceRect">The reference rectangle to split.</param>
        /// <param name="height">The height to apply to all resulting rectangles.</param>
        /// <param name="prefixWidth">The width of the prefix rectangle.</param>
        /// <param name="splitCount">The number of sub-rectangles to generate by horizontally splitting the non-prefix area.</param>
        /// <param name="rects">An output containing the prefix rectangle and the array of sub-rectangles created from the remaining area.</param>
        /// <param name="skipValidationCheck">A flag that determines whether to skip validation checks during the split operation.</param>
        /// <param name="padding">The padding to apply between the horizontally split sub-rectangles.</param>
        public static void PrefixHorizontalSplit
        (this Rect referenceRect, float height, float prefixWidth, int splitCount,
            out (Rect prefix, Rect[] splits) rects, bool skipValidationCheck = false, float padding = 10f)
        {
            var prefixSplit = referenceRect.WithHeight(height).PrefixSplit(prefixWidth);
            var splitRects = prefixSplit.nonPrefix.HorizontalSplit(height, splitCount, skipValidationCheck, padding);
            rects = (prefixSplit.prefix, splitRects);
        }

        /// <summary>
        /// Splits the provided rectangle into two parts: a prefix rectangle with a specified width and height,
        /// and an array of equally divided rectangles that occupy the remaining horizontal space.
        /// </summary>
        /// <param name="referenceRect">The rectangle to split.</param>
        /// <param name="height">The height to apply to all resulting rectangles.</param>
        /// <param name="prefixWidth">The width of the prefix rectangle.</param>
        /// <param name="splitCount">The number of equally divided rectangles in the remaining horizontal space.</param>
        /// <param name="skipValidationCheck">Indicates whether to skip validation checks for split calculations.</param>
        /// <param name="padding">The padding to apply between each resulting rectangle.</param>
        /// <returns>A tuple containing the prefix rectangle and an array of equally divided rectangles from the remaining space.</returns>
        public static (Rect prefix, Rect[] splits) PrefixHorizontalSplit
        (this Rect referenceRect, float height, float prefixWidth, int splitCount, bool skipValidationCheck = false,
            float padding = 10f)
        {
            var prefixSplit = referenceRect.WithHeight(height).PrefixSplit(prefixWidth);
            var splitRects = prefixSplit.nonPrefix.HorizontalSplit(height, splitCount, skipValidationCheck, padding);
            return (prefixSplit.prefix, splitRects);
        }

        /// <summary>
        /// Creates a new rectangle with the same position and width as the given rectangle,
        /// but with the specified height.
        /// </summary>
        /// <param name="rect">The original rectangle to modify.</param>
        /// <param name="height">The new height for the rectangle.</param>
        /// <returns>A new rectangle with the specified height.</returns>
        public static Rect WithHeight(this Rect rect, float height) => new Rect(rect.x, rect.y, rect.width, height);

        /// <summary>
        /// Creates a new rectangle with the same position and height as the given rectangle, but with the specified width.
        /// </summary>
        /// <param name="rect">The original rectangle to modify.</param>
        /// <param name="width">The new width to set for the rectangle.</param>
        /// <returns>A new rectangle with the specified width and the same position and height as the original rectangle.</returns>
        public static Rect WithWidth(this Rect rect, float width) => new Rect(rect.x, rect.y, width, rect.height);

        /// <summary>
        /// Shifts the Y position of the given rectangle by the specified amount.
        /// </summary>
        /// <param name="rect">The rectangle to modify.</param>
        /// <param name="shift">The amount to shift the Y position.</param>
        /// <returns>A new rectangle with the Y position adjusted by the specified shift amount.</returns>
        public static Rect ShiftY(this Rect rect, float shift) =>
            new Rect(rect.x, rect.y + shift, rect.width, rect.height);

        /// <summary>
        /// Shifts the position of the given rectangle along the X-axis by the specified amount.
        /// </summary>
        /// <param name="rect">The rectangle to be shifted.</param>
        /// <param name="shift">The amount to shift the rectangle along the X-axis.</param>
        /// <returns>A new rectangle that has been shifted along the X-axis by the specified amount.</returns>
        public static Rect ShiftX(this Rect rect, float shift) =>
            new Rect(rect.x + shift, rect.y, rect.width, rect.height);

        /// <summary>
        /// Resizes the given rectangle by setting its width and height to the specified values while keeping its position unchanged.
        /// </summary>
        /// <param name="rect">The rectangle to resize.</param>
        /// <param name="width">The new width of the rectangle.</param>
        /// <param name="height">The new height of the rectangle.</param>
        /// <returns>A new rectangle with the specified width and height, and the same position as the original rectangle.</returns>
        public static Rect Resize(this Rect rect, float width, float height) =>
            new Rect(rect.x, rect.y, width, height);
    }
}