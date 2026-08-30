// -------------------------Copyright © 2025 M.Sukhanov. All rights reserved.-------------------------
//  <copyright file="ColumnCountMismatchException.cs" author="M.Sukhanov">
//      Copyright © 2025 M.Sukhanov. All rights reserved.
//  </copyright>
//  <date>18.01.2025</date>
// -------------------------Copyright © 2025 M.Sukhanov. All rights reserved.-------------------------

namespace Trustsoft.TextTables.Exceptions;

using System;

/// <summary>
///   The exception that is thrown when the number of columns in a row
///   does not match the expected column count.
/// </summary>
public class ColumnCountMismatchException : TextTableException
{
    /// <summary>
    ///   Gets the expected number of columns.
    /// </summary>
    public int ExpectedCount { get; }

    /// <summary>
    ///   Gets the actual number of columns provided.
    /// </summary>
    public int ActualCount { get; }

    /// <summary>
    ///   Initializes a new instance of the <see cref="ColumnCountMismatchException"/> class
    ///   with default error message.
    /// </summary>
    public ColumnCountMismatchException()
        : base("The number of columns in the row does not match the expected count.")
    {
    }

    /// <summary>
    ///   Initializes a new instance of the <see cref="ColumnCountMismatchException"/> class
    ///   with a specified error message.
    /// </summary>
    /// <param name="message"> The message that describes the error. </param>
    public ColumnCountMismatchException(string message)
        : base(message)
    {
    }

    /// <summary>
    ///   Initializes a new instance of the <see cref="ColumnCountMismatchException"/> class
    ///   with specified expected and actual column counts.
    /// </summary>
    /// <param name="expectedCount"> The expected number of columns. </param>
    /// <param name="actualCount"> The actual number of columns provided. </param>
    public ColumnCountMismatchException(int expectedCount, int actualCount)
        : base($"The number of columns in the row ({expectedCount}) does not match the values 'width' ({actualCount}).")
    {
        this.ExpectedCount = expectedCount;
        this.ActualCount = actualCount;
    }

    /// <summary>
    ///   Initializes a new instance of the <see cref="ColumnCountMismatchException"/> class
    ///   with a specified error message and a reference to the inner exception
    ///   that is the cause of this exception.
    /// </summary>
    /// <param name="message"> The message that describes the error. </param>
    /// <param name="innerException">
    ///   The exception that is the cause of the current exception, or a null reference
    ///   if no inner exception is specified.
    /// </param>
    public ColumnCountMismatchException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    ///   Initializes a new instance of the <see cref="ColumnCountMismatchException"/> class
    ///   with specified expected and actual column counts and an inner exception.
    /// </summary>
    /// <param name="expectedCount"> The expected number of columns. </param>
    /// <param name="actualCount"> The actual number of columns provided. </param>
    /// <param name="innerException">
    ///   The exception that is the cause of the current exception, or a null reference
    ///   if no inner exception is specified.
    /// </param>
    public ColumnCountMismatchException(int expectedCount, int actualCount, Exception? innerException)
        : base($"The number of columns in the row ({expectedCount}) does not match the values 'width' ({actualCount}).", innerException)
    {
        this.ExpectedCount = expectedCount;
        this.ActualCount = actualCount;
    }
}
