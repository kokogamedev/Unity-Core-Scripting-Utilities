using UnityEngine;

namespace PsigenVision.Utilities
{
    public static class QuaternionHelper
    {
        /// <summary>
        /// Computes the normalized planar rotation delta around the Y axis from the previous rotation to the current rotation.
        /// </summary>
        /// <param name="lastRotation">The rotation to use as the starting orientation.</param>
        /// <param name="currentRotation">The rotation to use as the target orientation.</param>
        /// <returns>A quaternion representing only the Y-axis rotation component between the two rotations, or the identity rotation if the planar component cannot be safely normalized.</returns>
        public static Quaternion XZPlanarRotation(Quaternion lastRotation, Quaternion currentRotation)
        {
            // Compute the rotation delta from lastRotation to currentRotation.
            //
            // This gives the rotation that, when applied to lastRotation, produces currentRotation:
            //
            //     currentRotation = worldDelta * lastRotation
            //
            // If lastRotation/currentRotation are Transform.rotation values, this delta is in world space.
            // If they are Transform.localRotation values, this delta is in local/parent space.
            Quaternion worldDelta = currentRotation * Quaternion.Inverse(lastRotation);

            // Extract the twist component around the Y axis.
            //
            // A pure Y-axis rotation quaternion has this shape:
            //
            //     x = 0
            //     y = sin(angle / 2)
            //     z = 0
            //     w = cos(angle / 2)
            //
            // So we keep only worldDelta.y and worldDelta.w, and discard x/z.
            //
            // This removes pitch/roll-like swing and keeps only yaw-like twist around Y.
            Quaternion yawDelta = new Quaternion(0f, worldDelta.y, 0f, worldDelta.w);

            // Compute the magnitude of the partial quaternion.
            //
            // Because we discarded x and z, yawDelta may no longer be normalized.
            // Unity rotations should be unit quaternions, so we need to normalize it before returning.
            float mag = Mathf.Sqrt(yawDelta.y * yawDelta.y + yawDelta.w * yawDelta.w);

            // If the magnitude is almost zero, we cannot safely normalize.
            //
            // This happens when both worldDelta.y and worldDelta.w are approximately zero.
            // A common example is a rotation close to 180 degrees around an axis perpendicular to Y.
            //
            // In that singular/ambiguous case, return identity as a safe "no planar yaw" fallback.
            if (mag < 0.0001f)
            {
                return Quaternion.identity;
            }

            // Return the normalized Y-axis rotation.
            //
            // The result is a unit quaternion representing only rotation around the Y axis.
            return new Quaternion(0f, yawDelta.y / mag, 0f, yawDelta.w / mag);
        }

        /// <summary>
        /// Extracts and normalizes the rotation component around the X axis from the specified quaternion.
        /// </summary>
        /// <param name="quaternion">The quaternion from which to extract the X-axis rotation component.</param>
        /// <returns>A quaternion representing only the X-axis rotation component, or the identity rotation if the component cannot be safely normalized.</returns>
        public static Quaternion GetXAxisRotation(this Quaternion quaternion)
        {
            // A quaternion stores rotation as four values: x, y, z, and w.
            // For a pure X-axis rotation, only x and w should be non-zero.
            // So, to extract the X-axis part, we keep x and w, and discard y and z.

            // Compute the length of the "X rotation pair": x and w.
            // This is the magnitude of the partial quaternion made from:
            //     x = quaternion.x
            //     y = 0
            //     z = 0
            //     w = quaternion.w
            //
            // The formula is the standard 2D magnitude:
            //     sqrt(x^2 + w^2)
            //
            // We need this so we can normalize the result afterward.
            float a = Mathf.Sqrt((quaternion.w * quaternion.w) + (quaternion.x * quaternion.x));

            // If x and w are both extremely close to zero, then the extracted X-axis
            // rotation would have almost zero length.
            //
            // Dividing by a very tiny number could produce unstable results, NaN,
            // or Infinity.
            //
            // In that degenerate case, we return Quaternion.identity, which means:
            //     "no rotation"
            //
            // This is a safe fallback because there is no reliable X-axis rotation
            // to extract from the x/w pair.
            if (a < 0.0001f)
            {
                return Quaternion.identity;
            }

            // Build a new quaternion containing only the X-axis rotation.
            //
            // x is kept, because x represents the vector component for rotation
            // around the X axis.
            //
            // y is set to 0 because we want to remove any Y-axis contribution.
            //
            // z is set to 0 because we want to remove any Z-axis contribution.
            //
            // w is kept, because w is the scalar part of the quaternion and is
            // required to describe the angle of rotation.
            //
            // Both x and w are divided by a so the returned quaternion has length 1.
            // Unity rotations should be unit quaternions, so this normalization step
            // is important.
            return new Quaternion(
                x: quaternion.x / a,
                y: 0f,
                z: 0f,
                w: quaternion.w / a);
        }

        /// <summary>
        /// Extracts and normalizes the rotation component around the Y axis from the specified quaternion.
        /// </summary>
        /// <param name="quaternion">The quaternion from which to extract the Y-axis rotation component.</param>
        /// <returns>A quaternion containing only the Y-axis rotation component, or the identity rotation if the component cannot be safely normalized.</returns>
        public static Quaternion GetYAxisRotation(this Quaternion quaternion)
        {
            // A quaternion stores rotation as four values: x, y, z, and w.
            // For a pure Y-axis rotation, only y and w should be non-zero.
            // So, to extract the Y-axis part, we keep y and w, and discard x and z.

            // Compute the length of the "Y rotation pair": y and w.
            // This is the magnitude of the partial quaternion made from:
            //     x = 0
            //     y = quaternion.y
            //     z = 0
            //     w = quaternion.w
            //
            // The formula is:
            //     sqrt(y^2 + w^2)
            //
            // We use this value to normalize the extracted Y-axis quaternion.
            float a = Mathf.Sqrt((quaternion.w * quaternion.w) + (quaternion.y * quaternion.y));

            // If y and w are both almost zero, then the extracted Y-axis quaternion
            // would be too small to normalize safely.
            //
            // This can happen in edge cases, such as a rotation that is almost a
            // 180-degree turn around an axis perpendicular to Y.
            //
            // Returning Quaternion.identity avoids division by zero and gives a safe
            // "no Y rotation" fallback.
            if (a < 0.0001f)
            {
                return Quaternion.identity;
            }

            // Build a new quaternion containing only the Y-axis rotation.
            //
            // x is set to 0 because we are removing X-axis rotation.
            //
            // y is kept because y represents the vector component for rotation
            // around the Y axis.
            //
            // z is set to 0 because we are removing Z-axis rotation.
            //
            // w is kept because it is the scalar part needed to represent the
            // rotation angle.
            //
            // y and w are both divided by a so the result is normalized.
            return new Quaternion(
                x: 0f,
                y: quaternion.y / a,
                z: 0f,
                w: quaternion.w / a);
        }

        /// <summary>
        /// Extracts the normalized rotation component around the Z axis from the specified quaternion.
        /// </summary>
        /// <param name="quaternion">The quaternion from which to extract the Z-axis rotation component.</param>
        /// <returns>A quaternion representing only the Z-axis rotation component, or the identity rotation if the component cannot be safely normalized.</returns>
        public static Quaternion GetZAxisRotation(this Quaternion quaternion)
        {
            // A quaternion stores rotation as four values: x, y, z, and w.
            // For a pure Z-axis rotation, only z and w should be non-zero.
            // So, to extract the Z-axis part, we keep z and w, and discard x and y.

            // Compute the length of the "Z rotation pair": z and w.
            // This is the magnitude of the partial quaternion made from:
            //     x = 0
            //     y = 0
            //     z = quaternion.z
            //     w = quaternion.w
            //
            // The formula is:
            //     sqrt(z^2 + w^2)
            //
            // We use this value to normalize the extracted Z-axis quaternion.
            float a = Mathf.Sqrt((quaternion.w * quaternion.w) + (quaternion.z * quaternion.z));

            // If z and w are both almost zero, then the extracted Z-axis quaternion
            // would be too small to normalize safely.
            //
            // Dividing by a near-zero value can create invalid floating-point values.
            //
            // Returning Quaternion.identity gives a stable "no Z rotation" fallback.
            if (a < 0.0001f)
            {
                return Quaternion.identity;
            }

            // Build a new quaternion containing only the Z-axis rotation.
            //
            // x is set to 0 because we are removing X-axis rotation.
            //
            // y is set to 0 because we are removing Y-axis rotation.
            //
            // z is kept because z represents the vector component for rotation
            // around the Z axis.
            //
            // w is kept because it is the scalar part needed to represent the
            // rotation angle.
            //
            // z and w are both divided by a so the result is normalized.
            return new Quaternion(
                x: 0f,
                y: 0f,
                z: quaternion.z / a,
                w: quaternion.w / a);
        }
    }
}