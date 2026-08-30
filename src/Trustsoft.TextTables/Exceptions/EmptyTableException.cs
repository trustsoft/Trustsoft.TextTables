// -------------------------Copyright © 2025 M.Sukhanov. All rights reserved.-------------------------
//  <copyright file="EmptyTableException.cs" author="M.Sukhanov">
//      Copyright © 2025 M.Sukhanov. All rights reserved.
//  </copyright>
//  <date>18.01.2025</date>
// -------------------------Copyright © 2025 M.Sukhanov. All rights reserved.-------------------------

namespace Trustsoft.TextTables.Exceptions;

using System;

/// <summary>
///   The exception that is thrown when an operation is attempted on an empty table.
/// </summary>
public class EmptyTableException : TextTableException
{
    /// <summary>
    ///   Initializes a new instance of the <see cref="EmptyTableException"/> class.
    /// </summary>
    public EmptyTableException()
        : base("The table is empty and cannot be processed.")
    {
    }

    /// <summary>
    ///   Initializes a new instance of the <see cref="EmptyTableException"/> class
    ///   with a specified error message.
    /// </summary>
    /// <param name="message"> The message that describes the error. </param>
    public EmptyTableException(string message)
        : base(message)
    {
    }

    /// <summary>
    ///   Initializes a new instance of the <see cref="EmptyTableException"/> class
    ///   with a specified error message and a reference to the inner exception
    ///   that is the cause of this exception.
    /// </summary>
    /// <param name="message"> The message that describes the error. </param>
    /// <param name="innerException">
    ///   The exception that is the cause of the current exception, or a null reference
    ///   if no inner exception is specified.
    /// </param>
    public EmptyTableException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
