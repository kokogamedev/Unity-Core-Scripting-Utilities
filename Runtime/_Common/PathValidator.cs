using System;
using System.IO;

namespace PsigenVision.Utilities.Editor
{
    public static class PathValidator
    {
        /// <summary>
        /// Represents a predefined array of characters that are considered invalid within directory names in Unity 
        /// according to typical filesystem constraints. This includes characters such as '/', '?', '<',
        /// '>', '\\', ':', '*', '|', and '\"'.
        /// </summary>
        public static readonly char[] InvalidDirectoryChars = {'/', '?', '<', '>', '\\', ':', '*', '|', '\"'};

        /// <summary>
        /// Validates the given file path based on criteria such as invalid characters, format, and length.
        /// Generates a summary of specific validation issues encountered in the provided path.
        /// </summary>
        /// <param name="path">The file path to validate.</param>
        /// <param name="results">
        /// Output tuple providing details of validation results:
        /// - nullOrWhitespace: Indicates whether the path is null or consists only of whitespace.
        /// - invalidChars: Indicates whether the path contains invalid characters.
        /// - invalidFormat: Indicates whether the path has an invalid format.
        /// - pathTooLong: Indicates whether the path exceeds system-defined length restrictions.
        /// </param>
        /// <returns>
        /// A boolean value indicating whether the provided file path is valid.
        /// Returns true if the path is valid, otherwise false.
        /// </returns>
        public static bool IsValidFilePath(this string path,
            out (bool nullOrWhitespace, bool invalidChars, bool invalidFormat, bool pathTooLong) results)
        {
            results = (false, false, false, false);
            // Check for invalid characters
            if (ContainsInvalidDirectoryChars(path, out (bool nullOrWhitespace, bool invalidChars) charCheckResults))
            {
                results.nullOrWhitespace = charCheckResults.nullOrWhitespace;
                results.invalidChars = charCheckResults.invalidChars;
                return false;
            }

            try
            {
                // Validates format, length, and drive existence
                string fullPath = Path.GetFullPath(path);
                return true;
            }
            catch (ArgumentException)
            {
                // Invalid path format
                results.invalidFormat = true;
                return false;
            }
            catch (PathTooLongException)
            {
                // Path exceeds system limits
                results.pathTooLong = true;
                return false;
            }
            catch (NotSupportedException)
            {
                // Invalid characters like colons in the middle of the path
                results.invalidChars = true;
                return false;
            }
        }

        /// <summary>
        /// Validates whether the given path is a valid relative path.
        /// Checks for issues such as null or whitespace, invalid characters, and whether the path is absolute or UNC.
        /// </summary>
        /// <param name="path">The path to validate.</param>
        /// <param name="results">
        /// Output tuple providing details of validation results:
        /// - nullOrWhitespace: Indicates whether the path is null or consists only of whitespace.
        /// - invalidChars: Indicates whether the path contains invalid characters.
        /// - pathIsRooted: Indicates whether the path is an absolute path.
        /// </param>
        /// <returns>
        /// A boolean value indicating whether the given path is a valid relative path.
        /// Returns true if the path is valid, otherwise false.
        /// </returns>
        public static bool IsValidRelativePath(this string path,
            out (bool nullOrWhitespace, bool invalidChars, bool pathIsRooted) results)
        {
            // 1. Check for invalid characters and null/whitespace
            if (path.ContainsInvalidDirectoryChars(out (bool nullOrWhitespace, bool invalidChars) charCheckResults))
            {
                results = (charCheckResults.nullOrWhitespace, charCheckResults.invalidChars, false);
                return false;
            }

            // 2. Ensure it is not an absolute or UNC path
            // IsPathRooted returns true for "C:\...", "\...", or "\\server\share"
            if (Path.IsPathRooted(path))
            {
                results = (false, false, true);
                return false;
            }

            results = (false, false, false);
            return true;
        }

        /// <summary>
        /// Determines whether the specified directory path contains invalid characters or is null/whitespace.
        /// Provides information about the nature of invalidity, if any.
        /// </summary>
        /// <param name="path">The directory path to validate.</param>
        /// <param name="results">
        /// Output tuple providing details of validation results:
        /// - nullOrWhitespace: Indicates whether the path is null or consists only of whitespace.
        /// - invalidChars: Indicates whether the path contains invalid directory characters.
        /// </param>
        /// <param name="allowWhiteSpace">
        /// A boolean flag indicating whether to allow paths containing only whitespace characters.
        /// If false, paths consisting solely of whitespace are considered invalid.
        /// </param>
        /// <returns>
        /// A boolean value indicating whether the provided directory path contains invalid characters.
        /// Returns true if invalid characters are found or the path is null/whitespace, otherwise false.
        /// </returns>
        public static bool ContainsInvalidDirectoryChars(this string path,
            out (bool nullOrWhitespace, bool invalidChars) results, bool allowWhiteSpace = false)
        {
            if (allowWhiteSpace ? path == null : string.IsNullOrWhiteSpace(path))
            {
                results = (true, false);
                return true;
            }
            
            var pathWithoutForwardSlashes = path.Split("/");
            for (int i = 0; i < pathWithoutForwardSlashes.Length; i++)
            {
                var pathPart = pathWithoutForwardSlashes[i];
                if (string.IsNullOrEmpty(pathPart) || pathPart.IndexOfAny(InvalidDirectoryChars) >= 0)
                {
                    results = (false, true);
                    return true;
                }
            }
            results = (false, false);
            return false;
        }
    }
}