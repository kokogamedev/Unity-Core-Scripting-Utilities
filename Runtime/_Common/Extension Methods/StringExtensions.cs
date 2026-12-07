using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace PsigenVision.Utilities
{
    public static class StringExtensions
    {
        /// <summary>
        /// Validates whether the provided string is a valid C# member name.
        /// A valid member name must start with a letter or underscore, can be followed
        /// by letters, digits, or underscores, and must not match any reserved C# keywords.
        /// </summary>
        /// <param name="variableName">The string to validate as a potential C# member name.</param>
        /// <returns>True if the string is a valid C# member name; otherwise, false.</returns>
        public static bool IsValidMemberName(this string variableName)
        {
            /* Breakdown of the Pattern
             ^ ... $: Anchors the search to the start and end of the string to ensure the entire input is validated.
            (?!(?:keyword1|keyword2|...)$): This is a negative lookahead. It checks if the input matches any C# reserved keyword exactly and fails the match if it does.
            [a-zA-Z_]: Ensures the first character is either a letter or an underscore, which is a requirement for C# identifiers.
            [a-zA-Z0-9_]*: Allows the rest of the string to contain letters, numbers, or underscores.
             */
            string pattern = @"^(?!(?:abstract|as|base|bool|break|byte|case|catch|char|checked|class|const|continue|decimal|default|delegate|do|double|else|enum|event|explicit|extern|false|finally|fixed|float|for|foreach|goto|if|implicit|in|int|interface|internal|is|lock|long|namespace|new|null|object|operator|out|override|params|private|protected|public|readonly|ref|return|sbyte|sealed|short|sizeof|stackalloc|static|string|struct|switch|this|throw|true|try|typeof|uint|ulong|unchecked|unsafe|ushort|using|virtual|void|volatile|while)$)[a-zA-Z_][a-zA-Z0-9_]*$";
            return Regex.IsMatch(variableName, pattern);
        }

        /// <summary>
        /// Determines whether the provided string is a valid dot-separated path.
        /// A valid dot-separated path consists of segments separated by dots, where each segment
        /// must be a valid C# member name as per C# identifier naming rules.
        /// </summary>
        /// <param name="dotSeparatedPath">The string to validate as a dot-separated path.</param>
        /// <returns>True if the string is a valid dot-separated path; otherwise, false.</returns>
        public static bool IsValidDotSeparatedPath(this string dotSeparatedPath)
        {
            if (string.IsNullOrEmpty(dotSeparatedPath)) return false;
            var parts = dotSeparatedPath.Split('.');
            foreach (var part in parts)
                if (part.Length == 0 || !part.IsValidMemberName()) return false;

            return true;
        }

        /// <summary>
        /// Appends a unique numeric suffix to the original name if it conflicts with existing names.
        /// Ensures that the resulting name is unique within the provided set of names and optionally adds it to the set.
        /// </summary>
        /// <param name="originalName">The base name to modify if it already exists in the collection.</param>
        /// <param name="existingNames">A reference to a set containing names to check for uniqueness.</param>
        /// <param name="addToHashset">A boolean flag indicating whether the generated unique name should be added to the set.</param>
        /// <param name="withUnderscore">Determines if the appended number should be prefixed with an underscore.</param>
        /// <returns>A unique name. If no conflict exists, returns the original name; otherwise, returns the modified unique name.</returns>
        public static string AppendDigitForUniqueName(this string originalName, ref HashSet<string> existingNames,
            bool withUnderscore = false, bool addToHashset = true)
        {
            if (!addToHashset)
                return GenerateUniqueName(originalName, existingNames, withUnderscore);

            string uniqueName = GenerateUniqueName(originalName, existingNames, withUnderscore);
            existingNames.Add(uniqueName);
            return uniqueName;
        }

        /// <summary>
        /// Generates a unique name by appending a number to the original name, ensuring it does not conflict with any existing names in the provided set.
        /// If the name already exists, increments the number until a unique name is found.
        /// </summary>
        /// <param name="originalName">The base name to start with before generating a unique variation.</param>
        /// <param name="existingNames">A collection of names to check against for uniqueness.</param>
        /// <param name="withUnderscore">Determines if the appended number should be prefixed with an underscore.</param>
        /// <returns>A unique string that does not exist in the provided set of existing names.</returns>
        private static string GenerateUniqueName(string originalName, HashSet<string> existingNames,
            bool withUnderscore)
        {
            int counter = 1;
            string formattedName = originalName;

            while (existingNames.Contains(formattedName))
            {
                formattedName = (withUnderscore) ? $"{originalName}_{counter++}" : $"{originalName}{counter++}";
            }

            return formattedName;
        }

        /// <summary>
        /// Escapes special characters in the input string by replacing them with their escaped equivalents.
        /// This is useful for preparing strings for scenarios where specific characters (e.g., backslashes, tabs, or quotes)
        /// could cause issues, such as serialization or formatting.
        /// </summary>
        /// <param name="input">The input string containing special characters to be escaped.</param>
        /// <returns>A new string with the specific special characters replaced by their escaped representations.</returns>
        public static string EscapeSpecialChars(string input) => input.EscapeSpecial();
        
        /// <summary>
        /// Escapes special characters in the input string by replacing them with their escaped equivalents.
        /// This is useful for preparing strings for scenarios where specific characters (e.g., backslashes, tabs, or quotes)
        /// could cause issues, such as serialization or formatting.
        /// </summary>
        /// <param name="input">The input string containing special characters to be escaped.</param>
        /// <returns>A new string with the specific special characters replaced by their escaped representations.</returns>
        public static string EscapeSpecial(this string input)
        {
            {
                if (string.IsNullOrEmpty(input)) return input;

                return input
                    .Replace("\\", @"\\")   // Backslash
                    .Replace("\"", "\\\"")  // Double quote
                    .Replace("\t", @"\t")   // Tab
                    .Replace("\n", @"\n")   // New line
                    .Replace("\r", @"\r")   // Carriage return
                    .Replace("\b", @"\b")   // Backspace
                    .Replace("\f", @"\f");  // Form feed
            }
        }

        /// <summary>
        /// Determines whether the specified string matches any reserved C# keyword.
        /// </summary>
        /// <param name="s">The string to check against the list of reserved C# keywords.</param>
        /// <returns>True if the string is a reserved C# keyword; otherwise, false.</returns>
        private static bool IsCSharpKeyword(this string s)
        {
            // Set of C# keywords for O(1) lookup
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
                "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else",
                "enum", "event", "explicit", "extern", "false", "finally", "fixed", "float", "for",
                "foreach", "goto", "if", "implicit", "in", "int", "interface", "internal", "is", "lock",
                "long", "namespace", "new", "null", "object", "operator", "out", "override", "params",
                "private", "protected", "public", "readonly", "ref", "return", "sbyte", "sealed", "short",
                "sizeof", "stackalloc", "static", "string", "struct", "switch", "this", "throw", "true",
                "try", "typeof", "uint", "ulong", "unchecked", "unsafe", "ushort", "using", "virtual",
                "void", "volatile", "while"
            }.Contains(s);
        }

        /// <summary>
        /// Sanitizes a string assuming it is meant to be a C# member name by replacing invalid C# member name characters with a specified replacement.
        /// If the resulting string starts with a digit, an underscore is prepended to ensure validity.
        /// </summary>
        /// <param name="s">The input string to sanitize.</param>
        /// <param name="replacement">The string to replace invalid characters with. Defaults to an underscore ('_').</param>
        /// <returns>A sanitized string that adheres to C# member naming rules.</returns>
        public static string SanitizeInvalidCsharpCharacters(this string s, string replacement = "_")
        {
            s = Regex.Replace(s, RegexPatterns.Csharp.memberCharacters, replacement);
            // Step 2: If it starts with a digit, prepend '_'
            if (char.IsDigit(s[0]))
            {
                s = "_" + s;
            }
            return s;
        }

        /// <summary>
        /// Ensures the provided string does not conflict with reserved C# keywords by appending or prepending a specified string.
        /// </summary>
        /// <param name="s">The string to sanitize for keyword conflicts.</param>
        /// <param name="appender">The string to append or prepend if the input is a C# keyword. Defaults to an underscore ("_").</param>
        /// <param name="prependInstead">When set to true, prepends the appender to the input instead of appending it. Defaults to false.</param>
        /// <returns>The sanitized string, modified if it was a C# keyword to avoid conflicts.</returns>
        public static string SanitizeCsharpKeywords(this string s, string appender = "_", bool prependInstead = false)
        {
            if (s.IsCSharpKeyword())
                return (prependInstead) ? appender += s : s += appender;
            return s;
        }

        /// <summary>
        /// Replaces all whitespace characters in the provided string with a specified replacement string.
        /// This ensures that the resulting string does not contain any spaces or other whitespace characters.
        /// </summary>
        /// <param name="s">The input string from which whitespace characters will be sanitized.</param>
        /// <param name="replacement">The string to replace each whitespace character. Defaults to "_".</param>
        /// <returns>A new string with all whitespace characters replaced by the specified replacement string.</returns>
        public static string SanitizeWhitespaces(this string s, string replacement = "_") =>
            s.Replace(" ", replacement);
    }
}