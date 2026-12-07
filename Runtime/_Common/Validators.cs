using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;

namespace PsigenVision.Utilities
{
    /// <summary>
    /// Represents a queue of validators that processes and validates input data in a sequential manner.
    /// Can be handled one validator at a time, or as a sequence of validators all at once.   
    /// </summary>
    /// <typeparam name="T">
    /// The type of data processed and validated by the validator queue.
    /// </typeparam>
    public struct ValidatorQueue<T>
    {
        #region Public Properties

        /// <summary>
        /// Indicates whether the validation queue is complete, meaning there are no more validators remaining to process.
        /// </summary>
        /// <value>
        /// Returns true if the queue contains no validators; otherwise, false.
        /// </value>
        /// <remarks>
        /// This property provides a convenient way to check if all validators have been processed.
        /// It is particularly useful for ensuring that further validation or processing methods are
        /// not invoked on an empty queue, helping to prevent invalid operations or runtime errors.
        /// </remarks>
        public bool Complete => validators.Count <= 0;

        /// <summary>
        /// Gets the count of remaining validators in the queue.
        /// </summary>
        /// <value>
        /// An integer representing the number of validators still pending in the queue.
        /// </value>
        /// <remarks>
        /// This property provides insight into the state of the validator queue by
        /// indicating how many validators are yet to be processed. It can be useful
        /// for tracking progress in scenarios where sequential validation is performed.
        /// </remarks>
        public int Remaining => validators.Count;

        /// <summary>
        /// Gets the total number of validators that were originally added to the queue.
        /// </summary>
        /// <remarks>
        /// This property represents the cumulative count of validators enqueued in the system
        /// since its initialization. It does not decrease when validators are dequeued or processed.
        /// Useful for tracking the size of the queue at its fullest capacity.
        /// </remarks>
        public int TotalCount => totalCount;

        #endregion

        #region Private Fields

        /// <summary>
        /// Represents a queue of validators used to validate and process items of a specific type.
        /// </summary>
        /// <typeparam name="T">The type of items to be validated and processed.</typeparam>
        /// <remarks>
        /// This structure provides a way to enqueue and process a sequence of validators,
        /// ensuring that each item is validated and optionally transformed by defined rules.
        /// It supports methods for sequential validation, peeking, skipping, and forcibly processing the next item.
        /// </remarks>
        public readonly Queue<Validator<T>> validators;
        
        /// <summary>
        /// The total count of validators that have been added to the queue.
        /// </summary>
        private int totalCount;

        #endregion

        #region Public Methods

        /// <summary>
        /// Processes the next validator in the queue on the provided input, returning the result
        /// of the validation and optionally checking for completion of all validations.
        /// </summary>
        /// <param name="in">The input data to be validated or processed.</param>
        /// <param name="out">The output data resulting from the validation or processing.</param>
        /// <param name="checkForCompletion">
        /// A boolean indicating whether to check if the queue of validators has been completely processed before validation.
        /// </param>
        /// <returns>
        /// A <see cref="Result"/> value representing the status of the operation:
        /// Complete if all validators have been processed, Fail if validation fails, or Pass if validation succeeds.
        /// </returns>
        public Result ValidateNext(in T @in, out T @out, bool checkForCompletion = true)
        {
            if (checkForCompletion && Complete)
            {
                @out = default;
                return Result.Complete;
            }

            var processor = validators.Dequeue();
            if (processor.HasValidator)
                return !processor.Validate(in @in, out @out) ? Result.Fail : Result.Pass;
            @out = processor.ForceProcess(@in);
            return Result.Pass;
        }

        /// <summary>
        /// Executes a series of validators sequentially on the provided input. Each validator processes the output
        /// of the previous one, with the sequence terminating if any validator fails.
        /// </summary>
        /// <param name="in">The initial input data to be passed through the sequence of validators.</param>
        /// <param name="out">The final output data after being processed by the sequence of validators, or the last valid result if a failure occurs.</param>
        /// <returns>
        /// A boolean value indicating whether all validators in the sequence were successfully executed:
        /// true if all validations succeed, false if any validator fails.
        /// </returns>
        public bool ValidateAsSequence(in T @in, out T @out)
        {
            @out = @in;
            foreach (var validator in validators)
            {
                if (!validator.Validate(in @out, out @out))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Forcefully processes the next validator in the queue using the provided input, regardless of its current validity,
        /// and returns the processed output. Throws an exception if the queue is empty and completion is checked.
        /// </summary>
        /// <param name="in">The input data to be processed by the next validator.</param>
        /// <param name="checkForCompletion">
        /// A boolean indicating whether to check if the validator queue is empty before attempting to process the next validator.
        /// </param>
        /// <returns>
        /// The processed output of type <typeparamref name="T"/> after applying the next validator's processor.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when there are no validators in the queue, and <paramref name="checkForCompletion"/> is set to true.
        /// </exception>
        public T ForceProcessNext(T @in, bool checkForCompletion = true) => (!checkForCompletion || Complete)
            ? validators.Dequeue().ForceProcess(@in)
            : throw new InvalidOperationException("Processor forcefully invoked on an empty validator queue.");

        /// <summary>
        /// Evaluates whether the next validator in the queue deems the provided input as valid,
        /// without dequeuing it or modifying the queue state.
        /// </summary>
        /// <param name="in">The input data to evaluate against the next validator.</param>
        /// <param name="checkForCompletion">
        /// A boolean indicating whether to check if all validators have been processed before performing the validation.
        /// </param>
        /// <returns>
        /// A boolean value indicating whether the input satisfies the conditions of the next validator in the queue.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the queue is empty and the next validator cannot be evaluated.
        /// </exception>
        public bool IsNextValidPeek(T @in, bool checkForCompletion = true) => (!checkForCompletion || Complete)
            ? validators.Peek().IsValid(@in)
            : throw new InvalidOperationException("IsValid check invoked on an empty validator queue.");

        /// <summary>
        /// Checks if the next validator in the queue validates the provided input successfully.
        /// If validation succeeds, returns true; otherwise, false. In either case, the validator is dequeued. 
        /// Optionally enforces a completion check on the queue before performing the validation.
        /// </summary>
        /// <param name="in">The input data to be validated against the next validator in the queue.</param>
        /// <param name="checkForCompletion">
        /// A boolean indicating whether to enforce a check for completion of all validators before attempting validation.
        /// </param>
        /// <returns>
        /// A boolean value indicating whether the input is valid according to the next validator in the queue.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the method is invoked on an empty validator queue while completion checking is enabled.
        /// </exception>
        public bool IsNextValid(T @in, bool checkForCompletion = true) => (!checkForCompletion || Complete)
            ? validators.Dequeue().IsValid(@in)
            : throw new InvalidOperationException("IsValid check invoked on an empty validator queue.");

        /// <summary>
        /// Retrieves the next validator in the queue without removing it, allowing inspection of the upcoming validator.
        /// </summary>
        /// <returns>
        /// The next <see cref="Validator{T}"/> in the queue if available.
        /// Throws an exception if the queue is empty.
        /// </returns>
        public Validator<T> Peek() => validators.Peek();

        /// <summary>
        /// Skips the next validator in the queue without processing or validation.
        /// If the queue is incomplete and the check for completion is enforced, an exception is thrown.
        /// </summary>
        /// <param name="checkForCompletion">
        /// A boolean indicating whether to ensure all validators in the queue have been processed before performing the skip operation.
        /// </param>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the queue is empty and the check for completion is enabled.
        /// </exception>
        public void Skip(bool checkForCompletion = true)
        {
            if (!checkForCompletion || Complete)
                validators.Dequeue();
            else throw new InvalidOperationException("Skip invoked on an empty validator queue.");
        }

        /// <summary>
        /// Adds a new validator to the queue for later processing.
        /// </summary>
        /// <param name="addition">The validator to be added to the queue.</param>
        public void Enqueue(Validator<T> addition) => validators.Enqueue(addition);

        /// <summary>
        /// Adds a new validator to the queue, utilizing the provided validation and processing functions.
        /// </summary>
        /// <param name="validator">
        /// A function that defines the validation logic to be applied to an input of type <typeparamref name="T"/>.
        /// </param>
        /// <param name="processor">
        /// A function that defines the processing logic to be applied to an input of type <typeparamref name="T"/> if the validation passes.
        /// </param>
        public void Enqueue([NotNull] Func<T, bool> validator, [NotNull] Func<T, T> processor) =>
            validators.Enqueue(new(validator, processor));

        #endregion

        #region Constructors

        public ValidatorQueue([NotNull] params Validator<T>[] processors)
        {
            this.validators = new(processors);
            totalCount = processors.Length;
        }
        
        public ValidatorQueue([NotNull] List<Validator<T>> processors)
        {
            this.validators = new Queue<Validator<T>>(processors);
            totalCount = processors.Count;
        }

        public ValidatorQueue([NotNull] Queue<Validator<T>> processors, bool asCopy = true)
        {
            this.validators = (asCopy) ? new Queue<Validator<T>>(processors) : processors;
            totalCount = processors.Count;
        }

        #endregion

        #region Implicit Operator Overloads

        public static implicit operator ValidatorQueue<T>(ValidatorSequence<T> sequence) => new(sequence.validators);

        #endregion

        /// <summary>
        /// Represents the outcome of a validation or processing operation within the <see cref="ValidatorQueue{T}"/>.
        /// </summary>
        /// <remarks>
        /// The result can indicate whether the operation was successfully completed,
        /// failed validation, or passed validation.
        /// </remarks>
        public enum Result
        {
            /// <summary>
            /// Represents the state where all validation or processing tasks in a queue have been completed.
            /// </summary>
            /// <remarks>
            /// Used to indicate that no remaining tasks or validators are pending in a sequence.
            /// </remarks>
            Complete,

            /// <summary>
            /// Indicates that the validation or processing of an item in the queue has failed.
            /// </summary>
            /// <remarks>
            /// Used to represent a state where the current validation or processing attempt did not succeed,
            /// and appropriate handling may be required to recover, skip, or process the failure.
            /// </remarks>
            Fail,

            /// <summary>
            /// Represents the state where an item successfully passes through all validation checks.
            /// </summary>
            /// <remarks>
            /// Used to indicate that a given item has met the validation criteria and can proceed to the next stage in processing.
            /// </remarks>
            Pass
        }
    }

    /// <summary>
    /// Represents a sequence of validators that validates and processes input data in a sequential manner.
    /// </summary>
    /// <typeparam name="T">
    /// The type of data processed and validated by the validator sequence.
    /// </typeparam>
    public struct ValidatorSequence<T>
    {
        #region Public Getters

        /// <summary>
        /// Gets the number of validators contained in the sequence.
        /// </summary>
        /// <remarks>
        /// This property indicates the total count of validation rules or operations
        /// defined within the sequence. The count represents how many validators are
        /// currently stored in the collection backing the <c>ValidatorSequence</c>.
        /// </remarks>
        public int Count => count;

        #endregion

        #region Private Fields

        /// <summary>
        /// Represents a collection of validation rules to process input values.
        /// </summary>
        /// <remarks>
        /// Each validator in the collection is applied in sequence, using a defined validation
        /// logic and optional processing logic. The collection facilitates adding, removing,
        /// retrieving, and validating items with the encapsulated logic.
        /// </remarks>
        public readonly List<Validator<T>> validators;
        
        /// <summary>
        /// The number of validators in the sequence.
        /// </summary>
        private int count;

        #endregion

        #region Public Methods

        /// <summary>
        /// Validates an input value against a sequence of validators and tracks the process.
        /// </summary>
        /// <param name="in">The input value to be validated.</param>
        /// <param name="out">The resulting value after validation and processing.</param>
        /// <returns>Returns a Result struct containing whether the validation passed and the index of the last validator executed.</returns>
        public Result ValidateAndTrack(in T @in, out T @out)
        {
            bool success = true;
            @out = @in;
            for (int i = 0; i < count; i++)
            {
                if (success = validators[i].Validate(in @out, out @out)) 
                    return new Result(false, i);
            }
            return new Result(true, count - 1);
        }

        /// <summary>
        /// Validates the input data based on predefined rules or criteria.
        /// </summary>
        /// <param name="inputData">The data to be validated.</param>
        /// <returns>True if the input data is valid; otherwise, false.</returns>
        public bool Validate(in T @in, out T @out)
        {
            bool success = true;
            @out = @in;
            for (int i = 0; i < count; i++)
            {
                if (success = validators[i].Validate(in @out, out @out)) 
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Adds a new validator to the sequence of validation rules.
        /// </summary>
        /// <param name="addition">The validator to be added to the sequence.</param>
        public void Add(Validator<T> addition) => validators.Add(addition);

        /// <summary>
        /// Adds a new validator to the collection of validation rules.
        /// </summary>
        /// <param name="validator">The function representing the validation logic to be applied to the input value.</param>
        /// <param name="processor">The function representing the processing logic to transform the input value after validation.</param>
        public void Add([NotNull] Func<T, bool> validator, [NotNull] Func<T, T> processor) =>
            validators.Add(new(validator, processor));

        /// <summary>
        /// Removes the specified validator from the sequence of validators if it exists.
        /// </summary>
        /// <param name="toRemove">The validator to be removed from the sequence.</param>
        /// <returns>Returns true if the validator was successfully removed; otherwise, false.</returns>
        public bool Remove(Validator<T> toRemove) => validators.Remove(toRemove);

        /// <summary>
        /// Attempts to retrieve the validator at the specified index in the sequence.
        /// </summary>
        /// <param name="index">The zero-based index of the validator to retrieve.</param>
        /// <param name="validator">When the method returns, contains the validator at the specified index if it exists; otherwise, it contains the default value of the validator type.</param>
        /// <returns>Returns true if the validator is successfully retrieved; otherwise, false.</returns>
        public bool TryGet(int index, out Validator<T> validator)
        {
            if (index > count - 1)
            {
                validator = default;
                return false;
            }
            validator = validators[index];
            return true;
        }

        #endregion

        #region Constructors

        public ValidatorSequence([NotNull] params Validator<T>[] processors)
        {
            this.validators = processors.ToList();
            this.count = processors.Length;
        }
        
        public ValidatorSequence([NotNull] List<Validator<T>> processors)
        {
            this.validators = processors;
            this.count = processors.Count;
        }
        
        public ValidatorSequence([NotNull] Queue<Validator<T>> processors)
        {
            this.validators = processors.ToList();
            this.count = processors.Count;
        }

        #endregion
        
        #region Implicit Operator Overloads

        public static implicit operator ValidatorSequence<T>(ValidatorQueue<T> queue) => new(queue.validators);

        #endregion

        /// <summary>
        /// Represents the outcome of a validation process, indicating whether the validation succeeded
        /// and the index of the last validator executed in the sequence.
        /// </summary>
        public struct Result
        {
            /// <summary>
            /// Indicates whether the validation process was successful.
            /// </summary>
            /// <remarks>
            /// This variable holds the result of the validation operation.
            /// A value of <c>true</c> signifies that all validation rules in the sequence passed successfully,
            /// whereas a value of <c>false</c> indicates that one or more validation rules failed.
            /// </remarks>
            public readonly bool pass;

            /// <summary>
            /// Gets the index of the last validator executed during the validation process.
            /// </summary>
            /// <remarks>
            /// This value indicates the zero-based position of the most recently applied validator in the sequence.
            /// It is useful for determining how far into the validation sequence the process proceeded,
            /// especially when the validation fails and troubleshooting is required.
            /// </remarks>
            public readonly int lastValidatorIndex;
            
            public Result(bool pass, int lastValidatorIndex)
            {
                this.pass = pass;
                this.lastValidatorIndex = lastValidatorIndex;
            }
        }
    }

    /// <summary>
    /// Encapsulates the validate-process algorithm for a single input type.
    /// The validator represents a utility class for validating input values against specific criteria or rules to ensure their correctness and adherence to expected formats.
    /// The processor is responsible for modifying or transforming the input data based on the validation results.
    /// Optionally, this can serve as a simple validator with no processing, or a processor with no validation.
    /// </summary>
    /// <remarks>
    /// This struct provides methods and functionalities to enforce rules and constraints
    /// on input data, ensuring that it meets predefined validation criteria.
    /// </remarks>
    public struct Validator<T> : IEquatable<Validator<T>>
    {
        #region Public Getters and Read-Only Fields

        /// <summary>
        /// Represents the validation function used to determine whether an input value
        /// meets specific criteria or rules.
        /// </summary>
        /// <remarks>
        /// The validation function is responsible for evaluating input data and returning
        /// a boolean indicating whether the input satisfies the defined constraints.
        /// </remarks>
        public readonly Func<T, bool> validator;

        /// <summary>
        /// Defines a processor function to manipulate or transform the input value of type <typeparamref name="T"/>.
        /// </summary>
        /// <remarks>
        /// This function is used to modify the input value when necessary, typically in conjunction with a validation operation.
        /// If no associated validation logic is present, the processor can still be invoked to transform the input directly as needed.
        /// </remarks>
        public readonly Func<T, T> processor;
        
        /// <summary>
        /// Whether validation logic is present. If false, this validator processes without validation.
        /// </summary>
        /// <remarks>
        /// This property determines if the current instance contains a validation function.
        /// If <c>true</c>, the instance can perform validation checks using the defined validator.
        /// If <c>false</c>, the instance functions as a processor-only.
        /// </remarks>
        public bool HasValidator => hasValidator;

        /// <summary>
        /// Gets a value indicating whether the current validator has an associated processor.
        /// </summary>
        /// <remarks>
        /// This property determines if there is a defined processing function within the validator.
        /// It is <c>true</c> if a processor is present, allowing the transformation or manipulation of inputs,
        /// and <c>false</c> otherwise.
        /// </remarks>
        public bool HasProcessor => hasProcessor;

        #endregion

        #region Private Fields

        /// <summary>
        /// Indicates whether a validator is associated with the current context or object.
        /// </summary>
        private bool hasValidator;

        /// <summary>
        /// Indicates whether a processor is present or assigned.
        /// </summary>
        private bool hasProcessor;

        #endregion

        #region Public Methods

        /// <summary>
        /// Determines whether the input satisfies the conditions defined by the validator.
        /// </summary>
        /// <param name="in">The input value to be validated.</param>
        /// <returns>Returns true if the input meets the validation conditions; otherwise, throws an InvalidOperationException if the validator is not configured to perform validation.</returns>
        /// <exception cref="InvalidOperationException">Thrown when attempting to invoke validation on a processor-only validator.</exception>
        public bool IsValid(in T @in) => !hasValidator
            ? throw new InvalidOperationException("IsValid check forcefully executed on a processor-only validator")
            : validator.Invoke(@in);

        /// <summary>
        /// Validates the input data against defined validation logic. 
        /// If a processor is present, it applies and outputs the transformation/manipulation of the input in the case of validation failure.
        /// </summary>
        /// <param name="in">The input data to be validated.</param>
        /// <param name="out">The output data resulting from the validation process, potentially transformed.</param>
        /// <returns>Returns true if the input data meets the validation criteria; otherwise, false.</returns>
        public bool Validate(in T @in, out T @out)
        {
            if (hasValidator)
            {
                var success = validator.Invoke(@in);
                @out = (success || !hasProcessor) ? @in : processor(@in);
                return success;
            }
            @out = processor.Invoke(@in);
            return true;
        }

        /// <summary>
        /// Forcefully processes the input item using the associated processor function, bypassing any validation checks.
        /// </summary>
        /// <param name="in">The input item to be processed by the processor function.</param>
        /// <returns>Returns the result of the processor function applied to the input item.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the method is invoked on a validator that does not contain a processor function.</exception>
        public T ForceProcess(in T @in) => !hasProcessor
            ? throw new InvalidOperationException("Processor forcefully invoked on a validator containing no processor")
            : processor.Invoke(@in);

        #endregion

        #region Constructors

        public Validator([NotNull] Func<T, bool> validator, [NotNull] Func<T, T> processor)
        {
            this.validator = validator;
            this.processor = processor;
            hasValidator = true;
            hasProcessor = true;
        }
        
        public Validator([NotNull] Func<T, T> processor)
        {
            this.processor = processor;
            this.validator = null;
            hasValidator = false;
            hasProcessor = true;
        }
        public Validator([NotNull] Func<T, bool> validator)
        {
            this.processor = null;
            this.validator = validator;
            hasValidator = true;
            hasProcessor = false;
        }

        #endregion
        
        #region Implicit Operator Overloads

        public static implicit operator Validator<T>((Func<T, bool> validator, Func<T, T> processor) validatorSet) => new(validatorSet.validator, validatorSet.processor);
        public static implicit operator Validator<T>(Func<T, bool> validator) => new(validator);
        public static implicit operator Validator<T>(Func<T, T> processor) => new(processor);
        
        public static implicit operator (Func<T, bool> validator, Func<T, T> processor)(Validator<T> validator) => new(validator.validator, validator.processor);
        public static implicit operator Func<T, bool>(Validator<T> validator) => validator.validator;
        public static implicit operator Func<T, T>(Validator<T> validator) => validator.processor;

        #endregion

        #region Equality Operators

        public bool Equals(Validator<T> other)
        {
            return Equals(validator, other.validator) && Equals(processor, other.processor) && hasValidator == other.hasValidator && hasProcessor == other.hasProcessor;
        }

        public override bool Equals(object obj)
        {
            return obj is Validator<T> other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(validator, processor, hasValidator, hasProcessor);
        }

        #endregion
    }
}