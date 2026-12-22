using System;
using System.Collections;
using Codice.Client.Common;

namespace PsigenVision.Utilities
{
    public class RoutineHelpers
    {
        /// <summary>
        /// Waits for the specified duration, then invokes the supplied callback if it is not null.
        /// </summary>
        /// <param name="duration">The number of seconds to wait before invoking the callback.</param>
        /// <param name="onReachedDuration">The action to invoke after the wait duration has elapsed.</param>
        /// <returns>An enumerator that waits for the specified duration and then invokes the callback.</returns>
        public static IEnumerator WaitToInvoke(float duration, Action onReachedDuration)
        {
            yield return WaitFor.Seconds(duration);
            onReachedDuration?.Invoke();
        }

        /// <summary>
        /// Creates a coroutine that waits for the specified duration and then invokes the provided callback with the supplied argument.
        /// </summary>
        /// <typeparam name="T">The type of the argument passed to the callback.</typeparam>
        /// <param name="duration">The number of seconds to wait before invoking the callback.</param>
        /// <param name="onReachedDuration">The callback to invoke after the wait completes. If null, no action is performed.</param>
        /// <param name="arg">The argument passed to the callback when it is invoked.</param>
        /// <returns>An enumerator that can be run as a coroutine to perform the delayed invocation.</returns>
        public static IEnumerator WaitToInvoke<T>(float duration, Action<T> onReachedDuration, T arg)
        {
            yield return WaitFor.Seconds(duration);
            onReachedDuration?.Invoke(arg);
        }

        /// <summary>
        /// Waits for the specified duration, then invokes the callback with the supplied arguments.
        /// </summary>
        /// <typeparam name="T1">The type of the first argument passed to the callback.</typeparam>
        /// <typeparam name="T2">The type of the second argument passed to the callback.</typeparam>
        /// <param name="duration">The amount of time, in seconds, to wait before invoking the callback.</param>
        /// <param name="onReachedDuration">The callback to invoke after the duration has elapsed.</param>
        /// <param name="arg1">The first argument to pass to the callback.</param>
        /// <param name="arg2">The second argument to pass to the callback.</param>
        /// <returns>An enumerator that waits for the specified duration before invoking the callback.</returns>
        public static IEnumerator WaitToInvoke<T1, T2>(float duration, Action<T1, T2> onReachedDuration, T1 arg1, T2 arg2)
        {
            yield return WaitFor.Seconds(duration);
            onReachedDuration?.Invoke(arg1, arg2);
        }

        /// <summary>
        /// Creates a coroutine routine that waits for the specified duration before invoking the provided callback with three arguments.
        /// </summary>
        /// <typeparam name="T1">The type of the first callback argument.</typeparam>
        /// <typeparam name="T2">The type of the second callback argument.</typeparam>
        /// <typeparam name="T3">The type of the third callback argument.</typeparam>
        /// <param name="duration">The duration, in seconds, to wait before invoking the callback.</param>
        /// <param name="onReachedDuration">The callback to invoke after the wait duration has elapsed.</param>
        /// <param name="arg1">The first argument to pass to the callback.</param>
        /// <param name="arg2">The second argument to pass to the callback.</param>
        /// <param name="arg3">The third argument to pass to the callback.</param>
        /// <returns>An enumerator that waits for the specified duration and then invokes the callback.</returns>
        public static IEnumerator WaitToInvoke<T1, T2, T3>(float duration, Action<T1, T2, T3> onReachedDuration, T1 arg1, T2 arg2, T3 arg3)
        {
            yield return WaitFor.Seconds(duration);
            onReachedDuration?.Invoke(arg1, arg2, arg3);
        }

        /// <summary>
        /// Creates a coroutine routine that waits for the specified duration and then invokes the supplied callback with four arguments.
        /// </summary>
        /// <typeparam name="T1">The type of the first callback argument.</typeparam>
        /// <typeparam name="T2">The type of the second callback argument.</typeparam>
        /// <typeparam name="T3">The type of the third callback argument.</typeparam>
        /// <typeparam name="T4">The type of the fourth callback argument.</typeparam>
        /// <param name="duration">The number of seconds to wait before invoking the callback.</param>
        /// <param name="onReachedDuration">The callback to invoke after the wait completes.</param>
        /// <param name="arg1">The first argument passed to the callback.</param>
        /// <param name="arg2">The second argument passed to the callback.</param>
        /// <param name="arg3">The third argument passed to the callback.</param>
        /// <param name="arg4">The fourth argument passed to the callback.</param>
        /// <returns>An enumerator that waits for the specified duration before invoking the callback.</returns>
        public static IEnumerator WaitToInvoke<T1, T2, T3, T4>(float duration, Action<T1, T2, T3, T4> onReachedDuration, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
        {
            yield return WaitFor.Seconds(duration);
            onReachedDuration?.Invoke(arg1, arg2, arg3, arg4);
        }

        /// <summary>
        /// Waits for the specified duration, then invokes the supplied callback with five arguments.
        /// </summary>
        /// <typeparam name="T1">The type of the first callback argument.</typeparam>
        /// <typeparam name="T2">The type of the second callback argument.</typeparam>
        /// <typeparam name="T3">The type of the third callback argument.</typeparam>
        /// <typeparam name="T4">The type of the fourth callback argument.</typeparam>
        /// <typeparam name="T5">The type of the fifth callback argument.</typeparam>
        /// <param name="duration">The number of seconds to wait before invoking <paramref name="onReachedDuration"/>.</param>
        /// <param name="onReachedDuration">The callback to invoke after the wait completes. If null, no callback is invoked.</param>
        /// <param name="arg1">The first argument passed to <paramref name="onReachedDuration"/>.</param>
        /// <param name="arg2">The second argument passed to <paramref name="onReachedDuration"/>.</param>
        /// <param name="arg3">The third argument passed to <paramref name="onReachedDuration"/>.</param>
        /// <param name="arg4">The fourth argument passed to <paramref name="onReachedDuration"/>.</param>
        /// <param name="arg5">The fifth argument passed to <paramref name="onReachedDuration"/>.</param>
        /// <returns>An enumerator that waits for the specified duration and then invokes the callback.</returns>
        public static IEnumerator WaitToInvoke<T1, T2, T3, T4, T5>(float duration, Action<T1, T2, T3, T4, T5> onReachedDuration, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
        {
            yield return WaitFor.Seconds(duration);
            onReachedDuration?.Invoke(arg1, arg2, arg3, arg4, arg5);
        }
    }
}