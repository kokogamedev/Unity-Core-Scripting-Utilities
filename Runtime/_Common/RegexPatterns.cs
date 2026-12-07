using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace PsigenVision.Utilities
{
    public static class RegexPatterns
    {
        /// <summary>
        /// A tuple containing regular expressions used for validating and manipulating C# member names.
        /// </summary>
        /// <remarks>
        /// This tuple includes the following components:
        /// - `memberName`: A regex pattern for validating whether a string adheres to C# member name rules, including reserved keywords and invalid characters.
        /// - `memberCharacters`: A regex pattern for identifying invalid characters in C# member names.
        /// - `containsKeywords`: A regex pattern to detect reserved C# keywords.
        /// </remarks>
        /// <example>
        /// Use these patterns to validate or sanitize member names for C# code that must conform to language rules.
        /// </example>
        public static readonly (string memberName, string memberCharacters, string containsKeywords) Csharp = 
            (
                memberName: @"^(?:(?:abstract|as|base|bool|break|byte|case|catch|char|checked|class|const|continue|decimal|default|delegate|do|double|else|enum|event|explicit|extern|false|finally|fixed|float|for|foreach|goto|if|implicit|in|int|interface|internal|is|lock|long|namespace|new|null|object|operator|out|override|params|private|protected|public|readonly|ref|return|sbyte|sealed|short|sizeof|stackalloc|static|string|struct|switch|this|throw|true|try|typeof|uint|ulong|unchecked|unsafe|ushort|using|virtual|void|volatile|while)$|[^\w]|^\d|^\s*$|.*[^a-zA-Z0-9_].*)",
                memberCharacters: @"[^a-zA-Z0-9_]",
                containsKeywords: @"^(?:abstract|as|base|bool|break|byte|case|catch|char|checked|class|const|continue|decimal|default|delegate|do|double|else|enum|event|explicit|extern|false|finally|fixed|float|for|foreach|goto|if|implicit|in|int|interface|internal|is|lock|long|namespace|new|null|object|operator|out|override|params|private|protected|public|readonly|ref|return|sbyte|sealed|short|sizeof|stackalloc|static|string|struct|switch|this|throw|true|try|typeof|uint|ulong|unchecked|unsafe|ushort|using|virtual|void|volatile|while)$"
            );
        
    }
}