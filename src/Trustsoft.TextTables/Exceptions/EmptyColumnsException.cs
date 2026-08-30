// -------------------------Copyright © 2025 M.Sukhanov. All rights reserved.-------------------------
//  <copyright file="EmptyColumnsException.cs" author="M.Sukhanov">
//      Copyright © 2025 M.Sukhanov. All rights reserved.
//  </copyright>
//  <date>18.01.2025</date>
// -------------------------Copyright © 2025 M.Sukhanov. All rights reserved.-------------------------

namespace Trustsoft.TextTables.Exceptions;

using System;

/// <summary>
///   The exception that is thrown when an operation requires columns
///   but the column collection is empty.
/// </summary>
public class EmptyColumnsException : TextTableException
{
    /// <summary>
    ///   Initializes a new instance of the <see cref="EmptyColumnsException"/> class.
    /// </summary>
    public EmptyColumnsException()
        : base("Column list is empty, set the columns first.")
    {
    }

    /// <summary>
    ///   Initializes a new instance of the <see cref="EmptyColumnsException"/> class
    ///   with a specified error message.
    /// </summary>
    /// <param name="message"> The message that describes the error. </param>
    public EmptyColumnsException(string message)
        : base(message)
    {
    }

    /// <summary>
    ///   Initializes a new instance of the <see cref="EmptyColumnsException"/> class
    ///   with a specified error message and a reference to the inner exception
    ///   that is the cause of this exception.
    /// </summary>
    /// <param name="message"> The message that describes the error. </param>
    /// <param name="innerException">
    ///   The exception that is the cause of the current exception, or a null reference
    ///   if no inner exception is specified.
    /// </param>
    public EmptyColumnsException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
