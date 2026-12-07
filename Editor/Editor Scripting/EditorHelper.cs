using System;
using UnityEditor;

namespace PsigenVision.Utilities.Editor
{
    public partial class EditorHelper
    {
        /// <summary>
        /// Opens a folder selection panel and processes the selected path based on specified conditions.
        /// </summary>
        /// <param name="path">The selected folder path. Will be updated if a new path is chosen.</param>
        /// <param name="panelTitle">The title displayed on the folder selection panel.</param>
        /// <param name="valid">Indicates whether the selected path is considered valid. Will be updated based on validation logic.</param>
        /// <param name="validateOutput">Determines whether to validate the selected path against the provided validation function.</param>
        /// <param name="pathValidator">A function to validate the selected path. Returns true if the path is valid, otherwise false.</param>
        /// <param name="processOutput">Determines whether to process the selected path using the provided path processor function.</param>
        /// <param name="browserPathProcessor">A function to process the selected path. Typically used to modify the folder path.</param>
        /// <returns>True if the folder path is updated, otherwise false.</returns>
        public static bool OpenFolderPanel(ref string path, string panelTitle, out bool valid,
            bool validateOutput = false, Func<string, bool> pathValidator = null,
            bool processOutput = false, Func<string, string> browserPathProcessor = null)
        {
            string selected = String.Empty;
            //Open native OS folder dialog
            selected = EditorUtility.OpenFolderPanel(panelTitle, selected, "");
            //Check if the selected path is not empty
            if (!String.IsNullOrEmpty(selected))
            {
                valid = (validateOutput) ? pathValidator(path) : true; 
                path = processOutput ? browserPathProcessor(selected) : selected;
                return true; //Indicates the path has been changed
            }

            valid = true;
            return false;
        }

        /// <summary>
        /// Displays a folder selection dialog to choose a directory and validates the selected path based on the provided validation logic.
        /// </summary>
        /// <param name="path">The current folder path, which will be updated to the selected path if valid.</param>
        /// <param name="panelTitle">The title text displayed on the folder selection dialog.</param>
        /// <param name="valid">Outputs whether the selected folder path is valid based on the validation logic.</param>
        /// <param name="outputValidator">A validator that verifies the selected path and potentially modifies it before assigning it to the path.</param>
        /// <returns>True if the folder path is successfully updated, otherwise false.</returns>
        public static bool OpenFolderPanel(ref string path, string panelTitle, out bool valid,
            [JetBrains.Annotations.NotNull] Validator<string> outputValidator)
        {
            string selected = String.Empty;
            //Open native OS folder dialog
            selected = EditorUtility.OpenFolderPanel(panelTitle, selected, "");
            //Check if the selected path is not empty
            if (!String.IsNullOrEmpty(selected))
            {
                valid = outputValidator.Validate(selected, out selected); 
                if (valid) path = selected;
                return valid; //Indicates the path has been changed
            }

            valid = true;
            return false;
        }

        /// <summary>
        /// Opens a folder selection panel, validates and processes the selected path based on specified conditions.
        /// </summary>
        /// <param name="path">The folder path provided by the caller. Will be updated if a new path is selected and validated.</param>
        /// <param name="panelTitle">The title displayed on the folder selection panel.</param>
        /// <param name="valid">Indicates whether the selected path is valid after applying validation logic.</param>
        /// <param name="outputValidators"></param>
        /// <returns>True if the folder path is updated as a result of user selection, validation, or processing; otherwise, false.</returns>
        public static bool OpenFolderPanel(ref string path, string panelTitle, out bool valid,
            [JetBrains.Annotations.NotNull] params Validator<string>[] outputValidators)
        {
            string selected = String.Empty;
            //Open native OS folder dialog
            selected = EditorUtility.OpenFolderPanel(panelTitle, selected, "");
            //Check if the selected path is not empty
            if (!String.IsNullOrEmpty(selected))
            {
                valid = new ValidatorSequence<string>(outputValidators).Validate(selected, out selected);
                if (valid) path = selected;
                return valid; //Indicates the path has been changed
            }

            valid = true;
            return false;
        }
        
        public static bool OpenFolderPanel(ref string path, string panelTitle, out bool valid,
            ValidatorQueue<string> outputValidators)
        {
            string selected = String.Empty;
            //Open native OS folder dialog
            selected = EditorUtility.OpenFolderPanel(panelTitle, selected, "");
            //Check if the selected path is not empty
            if (!String.IsNullOrEmpty(selected))
            {
                valid = outputValidators.ValidateAsSequence(selected, out selected);
                if (valid) path = selected;
                return valid; //Indicates the path has been changed
            }

            valid = true;
            return false;
        }
    }
}