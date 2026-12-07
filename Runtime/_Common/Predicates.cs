using System;

namespace PsigenVision.Utilities
{
    public static class Predicates
    {
        /// <summary>
        /// Evaluates a condition and updates the toggle value based on the result.
        /// Invokes the callback if the toggle value changes.
        /// </summary>
        /// <param name="toggle">The reference to the boolean variable to be updated.</param>
        /// <param name="checkerFlag">The boolean value used as the checker condition.</param>
        /// <param name="postChangeCallback">The callback to invoke if the toggle value changes.</param>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle(ref bool toggle, bool checkerFlag, Action<bool> postChangeCallback)
        {
            bool before = toggle;
            
            toggle = checkerFlag;
            
            if (toggle != before)
                postChangeCallback?.Invoke(toggle);
            
            return toggle;
        }

        /// <summary>
        /// Evaluates a condition and updates the toggle value based on the result.
        /// Invokes the pre-change and post-change callbacks if the toggle value changes.
        /// </summary>
        /// <param name="toggle">The reference to the boolean variable to be updated.</param>
        /// <param name="checkerFlag">The boolean value used as the checker condition.</param>
        /// <param name="preChangeCallback">The callback to invoke before updating the toggle value.</param>
        /// <param name="postChangeCallback">The callback to invoke after updating the toggle value.</param>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle(ref bool toggle, bool checkerFlag, Action<bool> preChangeCallback,
            Action<bool> postChangeCallback)
        {
            bool before = toggle;

            bool changeInvoked = before != checkerFlag;
            if (changeInvoked)
                preChangeCallback?.Invoke(checkerFlag);
            
            toggle = checkerFlag;
            
            if (changeInvoked)
                postChangeCallback?.Invoke(toggle);
            
            return toggle;
        }
        
        /// <summary>
        /// Evaluates a condition and updates the toggle value based on the result.
        /// Invokes the pre-change and post-change callbacks if the toggle value changes.
        /// </summary>
        /// <param name="toggle">The reference to the boolean variable to be updated.</param>
        /// <param name="checkerFlag">The boolean value used as the checker condition.</param>
        /// <param name="preChangeCallback">The callback to invoke before updating the toggle value.</param>
        /// <param name="postChangeCallback">The callback to invoke after updating the toggle value.</param>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle(ref bool toggle, bool checkerFlag, Action preChangeCallback,
            Action<bool> postChangeCallback)
        {
            bool before = toggle;

            bool changeInvoked = before != checkerFlag;
            if (changeInvoked)
                preChangeCallback?.Invoke();
            
            toggle = checkerFlag;
            
            if (changeInvoked)
                postChangeCallback?.Invoke(toggle);
            
            return toggle;
        }

        /// <summary>
        /// Evaluates a condition based on a provided checker function and updates the toggle value based on the result.
        /// Invokes the callback if the toggle value changes.
        /// </summary>
        /// <param name="toggle">The reference to the boolean variable to be updated.</param>
        /// <param name="checker">The function that evaluates the condition and returns a boolean result.</param>
        /// <param name="postChangeCallback">The callback to invoke if the toggle value changes.</param>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle(ref bool toggle, Func<bool> checker, Action<bool> postChangeCallback)
        {
            bool before = toggle;

            toggle = checker();

            if (toggle != before)
                postChangeCallback?.Invoke(toggle);
            
            return toggle;
        }

        /// <summary>
        /// Evaluates a condition based on a provided checker function and updates the toggle value based on the result.
        /// Triggers callbacks before and after the toggle value change when applicable.
        /// </summary>
        /// <param name="toggle">The reference to the boolean variable to be updated.</param>
        /// <param name="checker">The function that evaluates the condition and returns a boolean value.</param>
        /// <param name="preChangeCallback">The callback to invoke with the new value before updating the toggle.</param>
        /// <param name="postChangeCallback">The callback to invoke with the updated value after the toggle is changed.</param>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle(ref bool toggle, Func<bool> checker, Action<bool> preChangeCallback,
            Action<bool> postChangeCallback)
        {
            bool before = toggle;
            bool after = checker();
            bool changed = after != before;
            
            if (changed) preChangeCallback?.Invoke(after);

            toggle = after;
            
            if (changed) postChangeCallback?.Invoke(after);
            
            return toggle;
        }
        
        /// <summary>
        /// Evaluates a condition based on a provided checker function and updates the toggle value based on the result.
        /// Triggers callbacks before and after the toggle value change when applicable.
        /// </summary>
        /// <param name="toggle">The reference to the boolean variable to be updated.</param>
        /// <param name="checker">The function that evaluates the condition and returns a boolean value.</param>
        /// <param name="preChangeCallback">The callback to invoke with the new value before updating the toggle.</param>
        /// <param name="postChangeCallback">The callback to invoke with the updated value after the toggle is changed.</param>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle(ref bool toggle, Func<bool> checker, Action preChangeCallback,
            Action<bool> postChangeCallback)
        {
            bool before = toggle;
            bool after = checker();
            bool changed = after != before;
            
            if (changed) preChangeCallback?.Invoke();

            toggle = after;
            
            if (changed) postChangeCallback?.Invoke(after);
            
            return toggle;
        }

        /// <summary>
        /// Evaluates a condition using a provided parameter and checker function, updating the toggle value based on the result.
        /// Invokes the callback if the toggle value changes.
        /// </summary>
        /// <typeparam name="T">The type of the parameter to be evaluated by the checker function.</typeparam>
        /// <param name="toggle">The reference to the boolean variable to be updated.</param>
        /// <param name="parameter">The parameter to be passed to the checker function.</param>
        /// <param name="checker">The function that determines whether the condition is met, based on the parameter.</param>
        /// <param name="postChangeCallback">The callback to invoke if the toggle value changes.</param>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle<T>(ref bool toggle, T parameter, Func<T, bool> checker,
            Action<bool> postChangeCallback)
        {
            bool before = toggle;

            toggle = checker(parameter);

            if (toggle != before)
                postChangeCallback?.Invoke(toggle);
            
            return toggle;
        }

        /// <summary>
        /// Evaluates a condition using a provided parameter based on a provided checker function and updates the toggle value based on the result.
        /// Triggers callbacks before and after the toggle value change when applicable.
        /// </summary>
        /// <param name="toggle">The reference to the boolean variable to be updated.</param>
        /// <param name="parameter">A parameter of type T to be passed to the checker function.</param>
        /// <param name="checker">The function that evaluates the condition using the provided parameter.</param>
        /// <param name="preChangeCallback">The callback to invoke before the toggle value is updated if a change occurs.</param>
        /// <param name="postChangeCallback">The callback to invoke after the toggle value is updated if a change occurs.</param>
        /// <typeparam name="T">The type of the parameter used by the checker function.</typeparam>
        /// <returns>True if the toggle value was updated; otherwise, false.</returns>
        public static bool ResponsiveToggle<T>(ref bool toggle, T parameter, Func<T, bool> checker,
            Action<bool> preChangeCallback, Action<bool> postChangeCallback)
        {
            bool before = toggle;
            bool after = checker(parameter);
            bool changed = after != before;

            if (changed) preChangeCallback?.Invoke(after);

            toggle = after;
            
            if (changed) postChangeCallback?.Invoke(after);
            
            return toggle;
        }
        
        /// <summary>
        /// Evaluates a condition using a provided parameter based on a provided checker function and updates the toggle value based on the result.
        /// Triggers callbacks before and after the toggle value change when applicable.
        /// </summary>
        /// <param name="toggle">The reference to the boolean variable to be updated.</param>
        /// <param name="parameter">A parameter of type T to be passed to the checker function.</param>
        /// <param name="checker">The function that evaluates the condition using the provided parameter.</param>
        /// <param name="preChangeCallback">The callback to invoke before the toggle value is updated if a change occurs.</param>
        /// <param name="postChangeCallback">The callback to invoke after the toggle value is updated if a change occurs.</param>
        /// <typeparam name="T">The type of the parameter used by the checker function.</typeparam>
        /// <returns>True if the toggle value was updated; otherwise, false.</returns>
        public static bool ResponsiveToggle<T>(ref bool toggle, T parameter, Func<T, bool> checker,
            Action preChangeCallback, Action<bool> postChangeCallback)
        {
            bool before = toggle;
            bool after = checker(parameter);
            bool changed = after != before;

            if (changed) preChangeCallback?.Invoke();

            toggle = after;
            
            if (changed) postChangeCallback?.Invoke(after);
            
            return toggle;
        }

        /// <summary>
        /// Evaluates a condition using two parameters and updates the toggle value based on the result.
        /// Invokes the specified callback if the toggle value changes.
        /// </summary>
        /// <param name="toggle">A reference to the boolean variable to be updated.</param>
        /// <param name="parameter1">The first parameter to pass to the condition checker function.</param>
        /// <param name="parameter2">The second parameter to pass to the condition checker function.</param>
        /// <param name="checker">A function that evaluates the condition using the provided parameters.</param>
        /// <param name="postChangeCallback">The callback to invoke when the toggle value changes.</param>
        /// <typeparam name="T">The type of the first parameter to the checker function.</typeparam>
        /// <typeparam name="U">The type of the second parameter to the checker function.</typeparam>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle<T, U>(ref bool toggle, T parameter1, U parameter2, Func<T, U, bool> checker,
            Action<bool> postChangeCallback)
        {
            bool before = toggle;

            toggle = checker(parameter1, parameter2);

            if (toggle != before)
                postChangeCallback?.Invoke(toggle);

            return toggle;
        }
        
        /// <summary>
        /// Evaluates a condition using two parameters based on a provided checker function and updates the toggle value based on the result.
        /// Triggers callbacks before and after the toggle value change when applicable.
        /// </summary>
        /// <param name="toggle">A reference to the boolean variable to be updated.</param>
        /// <param name="parameter1">The first parameter to pass to the condition checker function.</param>
        /// <param name="parameter2">The second parameter to pass to the condition checker function.</param>
        /// <param name="checker">A function that evaluates the condition using the provided parameters.</param>
        /// <param name="preChangeCallback">The callback to invoke before the toggle value is updated if a change occurs.</param>
        /// <param name="postChangeCallback">The callback to invoke after the toggle value is updated if a change occurs.</param>
        /// <typeparam name="T">The type of the first parameter to the checker function.</typeparam>
        /// <typeparam name="U">The type of the second parameter to the checker function.</typeparam>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle<T, U>(ref bool toggle, T parameter1, U parameter2, Func<T, U, bool> checker,
            Action<bool> preChangeCallback, Action<bool> postChangeCallback)
        {
            bool before = toggle;
            bool after = checker(parameter1, parameter2);
            bool changed = after != before;

            if (changed) preChangeCallback?.Invoke(after);

            toggle = after;
            
            if (changed) postChangeCallback?.Invoke(after);
            
            return toggle;
        }
        
        /// <summary>
        /// Evaluates a condition using two parameters based on a provided checker function and updates the toggle value based on the result.
        /// Triggers callbacks before and after the toggle value change when applicable.
        /// </summary>
        /// <param name="toggle">A reference to the boolean variable to be updated.</param>
        /// <param name="parameter1">The first parameter to pass to the condition checker function.</param>
        /// <param name="parameter2">The second parameter to pass to the condition checker function.</param>
        /// <param name="checker">A function that evaluates the condition using the provided parameters.</param>
        /// <param name="preChangeCallback">The callback to invoke before the toggle value is updated if a change occurs.</param>
        /// <param name="postChangeCallback">The callback to invoke after the toggle value is updated if a change occurs.</param>
        /// <typeparam name="T">The type of the first parameter to the checker function.</typeparam>
        /// <typeparam name="U">The type of the second parameter to the checker function.</typeparam>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle<T, U>(ref bool toggle, T parameter1, U parameter2, Func<T, U, bool> checker,
            Action preChangeCallback, Action<bool> postChangeCallback)
        {
            bool before = toggle;
            bool after = checker(parameter1, parameter2);
            bool changed = after != before;

            if (changed) preChangeCallback?.Invoke();

            toggle = after;
            
            if (changed) postChangeCallback?.Invoke(after);
            
            return toggle;
        }

        /// <summary>
        /// Evaluates a condition using three parameters and updates the toggle value based on the result.
        /// Invokes the callback if the toggle value changes.
        /// </summary>
        /// <param name="toggle">The reference to the boolean variable to be updated.</param>
        /// <param name="parameter1">The first parameter to be passed to the condition checker function.</param>
        /// <param name="parameter2">The second parameter to be passed to the condition checker function.</param>
        /// <param name="parameter3">The third parameter to be passed to the condition checker function.</param>
        /// <param name="checker">The function that evaluates the condition using the provided parameters.</param>
        /// <param name="postChangeCallback">The callback to invoke if the toggle value changes.</param>
        /// <typeparam name="T">The type of the first parameter.</typeparam>
        /// <typeparam name="U">The type of the second parameter.</typeparam>
        /// <typeparam name="V">The type of the third parameter.</typeparam>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle<T, U, V>(ref bool toggle, T parameter1, U parameter2, V parameter3,
            Func<T, U, V, bool> checker, Action<bool> postChangeCallback)
        {
            bool before = toggle;

            toggle = checker(parameter1, parameter2, parameter3);

            if (toggle != before)
                postChangeCallback?.Invoke(toggle);

            return toggle;
        }
        /// <summary>
        /// Evaluates a condition using three parameters based on a provided checker function and updates the toggle value based on the result.
        /// Triggers callbacks before and after the toggle value change when applicable.
        /// </summary>
        /// <param name="toggle">A reference to the boolean variable to be updated.</param>
        /// <param name="parameter1">The first parameter to pass to the condition checker function.</param>
        /// <param name="parameter2">The second parameter to pass to the condition checker function.</param>
        /// <param name="checker">A function that evaluates the condition using the provided parameters.</param>
        /// <param name="preChangeCallback">The callback to invoke before the toggle value is updated if a change occurs.</param>
        /// <param name="postChangeCallback">The callback to invoke after the toggle value is updated if a change occurs.</param>
        /// <typeparam name="T">The type of the first parameter to the checker function.</typeparam>
        /// <typeparam name="U">The type of the second parameter to the checker function.</typeparam>
        /// <typeparam name="V">The type of the third parameter to the checker function.</typeparam>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle<T, U, V>(ref bool toggle, T parameter1, U parameter2, V parameter3,
            Func<T, U, V, bool> checker, Action<bool> preChangeCallback, Action<bool> postChangeCallback)
        {
            bool before = toggle;
            bool after = checker(parameter1, parameter2, parameter3);
            bool changed = after != before;

            if (changed) preChangeCallback?.Invoke(after);

            toggle = after;
            
            if (changed) postChangeCallback?.Invoke(after);
            
            return toggle;
        }
        
        /// <summary>
        /// Evaluates a condition using three parameters based on a provided checker function and updates the toggle value based on the result.
        /// Triggers callbacks before and after the toggle value change when applicable.
        /// </summary>
        /// <param name="toggle">A reference to the boolean variable to be updated.</param>
        /// <param name="parameter1">The first parameter to pass to the condition checker function.</param>
        /// <param name="parameter2">The second parameter to pass to the condition checker function.</param>
        /// <param name="checker">A function that evaluates the condition using the provided parameters.</param>
        /// <param name="preChangeCallback">The callback to invoke before the toggle value is updated if a change occurs.</param>
        /// <param name="postChangeCallback">The callback to invoke after the toggle value is updated if a change occurs.</param>
        /// <typeparam name="T">The type of the first parameter to the checker function.</typeparam>
        /// <typeparam name="U">The type of the second parameter to the checker function.</typeparam>
        /// <typeparam name="V">The type of the third parameter to the checker function.</typeparam>
        /// <returns>True if the toggle value was updated to true; otherwise, false.</returns>
        public static bool ResponsiveToggle<T, U, V>(ref bool toggle, T parameter1, U parameter2, V parameter3,
            Func<T, U, V, bool> checker, Action preChangeCallback, Action<bool> postChangeCallback)
        {
            bool before = toggle;
            bool after = checker(parameter1, parameter2, parameter3);
            bool changed = after != before;

            if (changed) preChangeCallback?.Invoke();

            toggle = after;
            
            if (changed) postChangeCallback?.Invoke(after);
            
            return toggle;
        }
    }
}