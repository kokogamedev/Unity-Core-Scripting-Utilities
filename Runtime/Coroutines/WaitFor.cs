using System.Collections.Generic;
using UnityEngine;

namespace PsigenVision.Utilities
{
    /// <summary>
    /// Provides reusable yield instructions for Unity coroutines.
    /// </summary>
    /// <remarks>
    /// Inspired/guided by git-amend's tutorials, and an analogous script can be found at https://github.com/adammyhre/Unity-Utils. 
    /// This utility centralizes common coroutine wait objects such as fixed update, end of frame, and time-based delays.
    /// Time-based waits are cached by duration to reduce repeated allocations when the same delay value is requested.
    /// Delays shorter than the current target frame duration may resolve to a single-frame wait.
    /// </remarks>
    public static class WaitFor {
        /// <summary>
        /// Cached yield instruction used to wait until the next Unity fixed update step.
        /// </summary>
        /// <remarks>
        /// Reuses a single <see cref="WaitForFixedUpdate"/> instance to avoid repeated allocations when yielding for fixed update timing.
        /// </remarks>
        static readonly WaitForFixedUpdate fixedUpdate = new WaitForFixedUpdate();

        /// <summary>
        /// Gets a cached Unity yield instruction that resumes a coroutine on the next fixed update step.
        /// </summary>
        /// <value>
        /// A shared <see cref="WaitForFixedUpdate"/> instance suitable for yielding in coroutines that should continue after Unity's fixed update cycle.
        /// </value>
        public static WaitForFixedUpdate FixedUpdate => fixedUpdate;

        /// <summary>
        /// Stores a reusable yield instruction that waits until the end of the current frame.
        /// </summary>
        static readonly WaitForEndOfFrame endOfFrame = new WaitForEndOfFrame();

        /// <summary>
        /// Gets a cached Unity yield instruction that waits until the end of the current frame.
        /// </summary>
        /// <value>
        /// A shared <see cref="WaitForEndOfFrame"/> instance.
        /// </value>
        /// <remarks>
        /// Intended for coroutine waits that should resume after rendering for the current frame has completed.
        /// </remarks>
        public static WaitForEndOfFrame EndOfFrame => endOfFrame;

        /// <summary>
        /// Stores cached <see cref="WaitForSeconds"/> instances keyed by their requested duration in seconds.
        /// </summary>
        /// <remarks>
        /// Used to reuse wait instruction instances for matching durations and avoid repeated allocations.
        /// Floating-point keys are compared using the configured comparer, allowing near-identical duration values to resolve to the same cached entry.
        /// </remarks>
        static readonly Dictionary<float, WaitForSeconds> WaitForSecondsManifest = new(100, new FloatComparer());

        /// <summary>
        /// Returns a cached <see cref="WaitForSeconds"/> instance for the specified duration.
        /// </summary>
        /// <param name="seconds">The number of seconds to wait.</param>
        /// <returns>
        /// A cached <see cref="WaitForSeconds"/> instance for the specified duration, or <c>null</c> when the duration is shorter than the current target frame interval.
        /// </returns>
        public static WaitForSeconds Seconds(float seconds) 
        {
            //If the seconds requested are less than the minimum frame rate, return null, which is the equivalent of a single frame
            if (seconds < 1f / Application.targetFrameRate) return null;
            
            //If the WaitForSecondsManifest does not contain the requested seconds, create a new WaitForSeconds object and add it to the manifest
            if (!WaitForSecondsManifest.TryGetValue(seconds, out var forSeconds)) 
            {
                forSeconds = new WaitForSeconds(seconds);
                WaitForSecondsManifest[seconds] = forSeconds;
            }
            //Return the WaitForSeconds object retrieved or created
            return forSeconds;
        }

        /// <summary>
        /// Compares single-precision floating-point values with a small tolerance for equality checks.
        /// </summary>
        /// <remarks>
        /// Two values are treated as equal when their absolute difference does not exceed Unity's floating-point epsilon.
        /// Hash codes are produced from the original floating-point value.
        /// </remarks>
        class FloatComparer : IEqualityComparer<float>
        {
            /// <summary>
            /// Determines whether two single-precision floating-point values are equal within Unity's epsilon tolerance.
            /// </summary>
            /// <param name="x">The first floating-point value to compare.</param>
            /// <param name="y">The second floating-point value to compare.</param>
            /// <returns>
            /// <see langword="true"/> if the absolute difference between <paramref name="x"/> and <paramref name="y"/> is less than or equal to <c>Mathf.Epsilon</c>; otherwise, <see langword="false"/>.
            /// </returns>
            public bool Equals(float x, float y) => Mathf.Abs(x - y) <= Mathf.Epsilon;

            /// <summary>
            /// Returns a hash code for the specified single-precision floating-point value.
            /// </summary>
            /// <param name="obj">The single-precision floating-point value for which to obtain a hash code.</param>
            /// <return>The hash code for <paramref name="obj" />.</return>
            public int GetHashCode(float obj) => obj.GetHashCode();
        }
    }
}