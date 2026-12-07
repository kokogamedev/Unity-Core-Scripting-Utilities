using System.Collections.Generic;
using UnityEditor;

namespace PsigenVision.Utilities.Editor
{
    /// <summary>
    /// Represents a queue structure specifically designed for managing and processing modifications.
    /// This class ensures that modifications are stored in a controlled sequence and provides
    /// methods for adding, removing, and processing queued modifications. It is particularly
    /// useful in scenarios where changes need to be accumulated and handled in a FIFO order.
    /// </summary>
    public class ModificationQueue
    {
        /// <summary>
        /// Represents the serialized object that the modification queue operates on, allowing
        /// changes made to serialized properties to be applied to the associated object in the editor.
        /// </summary>
        public SerializedObject target => targetSerializedObject;

        /// <summary>
        /// Represents the total number of modification queues managed by the
        /// <see cref="ModificationQueue"/> class. This value determines how many
        /// independent serialized property queues are available for processing and
        /// cycling modifications.
        /// </summary>
        /// <remarks>
        /// The <c>queueCount</c> value is set during the initialization of a
        /// <see cref="ModificationQueue"/> instance and remains constant throughout
        /// its lifetime. It is used to allocate the necessary number of queues and
        /// to calculate the next queue in the cyclic rotation logic.
        /// </remarks>
        private int queueCount;

        /// <summary>
        /// Stores the index of the most recently processed modification queue in the <see cref="ModificationQueue"/> class.
        /// </summary>
        /// <remarks>
        /// This variable is used to keep track of the last queue that was modified or processed during operations
        /// such as applying modifications or enqueuing properties. It is updated during queue operations to ensure
        /// proper cycling through available queues. The value wraps around to maintain a circular queue logic.
        /// </remarks>
        private int lastQueueIndex;

        /// <summary>
        /// Stores multiple queues of <see cref="SerializedProperty"/> objects, enabling
        /// deferred modification and tracking for serialized objects in an editor context.
        /// </summary>
        private Queue<QueuedProperty>[] queues;

        /// <summary>
        /// Represents the SerializedObject associated with the modification queue.
        /// It serves as the target object for applying serialized property modifications
        /// within the queue management system.
        /// </summary>
        private SerializedObject targetSerializedObject;

        /// <summary>
        /// Applies all pending modifications in the modification queue to the serialized objects.
        /// </summary>
        /// <remarks>
        /// This method processes and applies changes from the queue of serialized modifications, ensuring
        /// that each modification is applied sequentially. It iterates through the queued modifications
        /// for the currently active queue index, applying changes using Unity's `ApplyModifiedProperties`
        /// on the corresponding serialized objects. After processing the queue, modifications are also
        /// applied to the target serialized object.
        /// </remarks>
        public void ApplyModifications()
        {
            NextQueue();
            while (queues[lastQueueIndex].Count > 0)
                queues[lastQueueIndex].Dequeue().ApplyModifiedProperties();
            targetSerializedObject.ApplyModifiedProperties(); //TODO: determine if this is redundant
            //Debug.Log("Applied Modifications for Queue " + lastQueueIndex);
        }

        /// <summary>
        /// Advances the current queue index to the next queue in a cyclic manner.
        /// Updates the public state to reflect the next queue to process.
        /// </summary>
        public void NextQueue() => lastQueueIndex = (lastQueueIndex + 1) % queueCount;

        /// <summary>
        /// Calculates and returns the index of the next queue in the rotation sequence.
        /// </summary>
        /// <returns>The index of the next queue in the sequence, cycling back to the start when the end is reached.</returns>
        public int GetNextQueueIndex() => (lastQueueIndex + 1) % queueCount;

        /// <summary>
        /// Adds a <see cref="SerializedProperty"/> to the specified modification queue for deferred processing.
        /// </summary>
        /// <param name="normalProperty">The <see cref="SerializedProperty"/> to be enqueued for modification.</param>
        /// <param name="queueIndex">
        /// The index of the queue to which the property should be added.
        /// If not explicitly specified (default value: -1), the property will be added to the next queue based on public queue rotation logic.
        /// </param>
        public void EnqueueProperty(SerializedProperty normalProperty, int queueIndex = -1)
        {
            queueIndex = queueIndex == -1 ? GetNextQueueIndex() : queueIndex;
            queues[queueIndex].Enqueue(new QueuedProperty(normalProperty));
        }

        /// <summary>
        /// Enqueues a struct property into the modification queue for processing such that its changes are reflected on the original struct instance.
        /// </summary>
        /// <param name="innerProperty">
        /// The inner property representing the struct element to be modified.
        /// </param>
        /// <param name="outerProperty">
        /// The parent property that contains the struct property, used to apply changes to the struct copy to the original struct instance.
        /// </param>
        /// <param name="relativePath">
        /// The dot-separated path from the parent property to the inner property
        /// </param>
        /// <param name="queueIndex">
        /// The index of the queue where the property should be enqueued. If not specified, the next available queue will be used.
        /// </param>
        public void EnqueueStructProperty(SerializedProperty innerProperty, SerializedProperty outerProperty,
            string relativePath, int queueIndex = -1)
        {
            queueIndex = queueIndex == -1 ? GetNextQueueIndex() : queueIndex;
            queues[queueIndex].Enqueue(new QueuedProperty(innerProperty, outerProperty, relativePath));
        }

        /// <summary>
        /// Represents a queue data structure designed specifically for handling
        /// modifications, enabling the storage, retrieval, and processing of
        /// queued changes in a sequential manner.
        /// </summary>
        public ModificationQueue(int queueCount, SerializedObject targetSerializedObject)
        {
            this.targetSerializedObject = targetSerializedObject;
            this.queueCount = queueCount;
            //Initialize modification queues
            queues = new Queue<QueuedProperty>[queueCount];
            for (int i = 0; i < queueCount; i++)
                queues[i] = new Queue<QueuedProperty>();
            //Set the current "last queue index" to be the last, setting "simulation" at the restart point
            lastQueueIndex = queueCount - 1;
        }

        /// <summary>
        /// Represents a property queued for modification either as a reference-type (normal) or value-type (struct). 
        /// This struct is utilized within modification queues to ensure that property modifications
        /// are processed in an organized and predictable manner. It supports regular properties as well
        /// as struct properties driven by value-semantics with references to outer properties and relative paths.
        /// </summary>
        private struct QueuedProperty
        {
            /// <summary>
            /// Specifies the convention used to determine how modifications are applied to properties in the
            /// modification queue. This value dictates whether changes should be handled as part of normal
            /// serialized property modifications or as part of struct value-semantic data handling.
            /// </summary>
            ModificationConvention modificationConvention;

            /// <summary>
            /// Represents the serialized property of the value/reference that is queued for modification.
            /// </summary>
            SerializedProperty normalProperty;

            /// <summary>
            /// Represents an additional serialized property that provides supplementary
            /// context or data for modifications, particularly when handling struct-types driven by value-semantics
            /// which are not guaranteed to apply their changes to the original instance.
            /// </summary>
            private SerializedProperty outerProperty;

            /// <summary>
            /// Specifies the dot-separated relative path of a property within its parent property/object, used
            /// to locate and apply modifications to nested properties in serialization structures. This applies particularly
            /// when dealing with struct-types driven by value-semantics, where modifications may not directly affect the original instance.
            /// </summary>
            string relativePath;

            /// <summary>
            /// Applies any pending changes to serialized properties according to the specified modification convention.
            /// </summary>
            /// <remarks>
            /// This method determines the type of modification to perform on a serialized property based on its
            /// associated modification convention. It processes each case for applying property modifications:
            /// handling struct changes or applying general serialized property updates. The appropriate method
            /// for applying changes is selected and executed to ensure the serialized properties are updated as intended.
            /// </remarks>
            public void ApplyModifiedProperties()
            {
                switch (modificationConvention)
                {   
                    case ModificationConvention.Struct:
                        normalProperty.ApplyModifiedProperty(relativePath, outerProperty);
                        break;
                    case ModificationConvention.Normal:
                        normalProperty.serializedObject.ApplyModifiedProperties();
                        break;
                    default:
                        normalProperty.serializedObject.ApplyModifiedProperties();
                        break;
                }
            }

            public QueuedProperty(SerializedProperty normalProperty)
            {
                this.normalProperty = normalProperty;
                this.outerProperty = null;
                this.relativePath = null;
                this.modificationConvention = ModificationConvention.Normal;
            }

            public QueuedProperty(SerializedProperty structProperty, SerializedProperty outerProperty, string relativePath)
            {
                this.normalProperty = structProperty;
                this.outerProperty = outerProperty;
                this.relativePath = relativePath;
                this.modificationConvention = ModificationConvention.Struct;
            }
        }

        /// <summary>
        /// Specifies the modification convention used when applying changes to properties.
        /// This enumeration defines the behavior for handling normal properties or
        /// properties within stuct value-semantic data, ensuring that modifications are applied
        /// appropriately based on the type of property.
        /// </summary>
        public enum ModificationConvention
        {
            Struct,
            Normal
        }
    }
}