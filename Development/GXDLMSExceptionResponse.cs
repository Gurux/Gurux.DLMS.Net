// --------------------------------------------------------------------------
// Gurux Ltd
//
// Copyright (c) Gurux Ltd.
//
// This file is part of Gurux Device Framework.
//
// Commit: $Format:%H$
// Date:   $Format:%cI$
//
// This software is available under either of the following licenses:
//
// 1. GNU General Public License, version 2 only (GPL-2.0-only).
//    See the LICENSE file included with this distribution.
//
// 2. A commercial license granted by Gurux Ltd under a separate written
//    agreement. Use under this option requires a valid commercial license
//    and is governed by the terms of that agreement.
//
// If you have not obtained a commercial license from Gurux Ltd,
// use of this software is governed by GPL-2.0-only.
//
// Commercial licensing: https://www.gurux.fi/
//
// SPDX-License-Identifier: GPL-2.0-only OR LicenseRef-Gurux-Commercial
// --------------------------------------------------------------------------

using System;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS
{
    /// <summary>
    /// Reports a DLMS exception response with state and service error information.
    /// </summary>
    /// <remarks>
    /// https://www.gurux.fi/Gurux.DLMS.ErrorCodes
    /// </remarks>
    public class GXDLMSExceptionResponse : Exception
    {
        /// <summary>
        /// Gets the state error reported by the meter.
        /// </summary>
        public ExceptionStateError ExceptionStateError
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the service error reported by the meter.
        /// </summary>
        public ExceptionServiceError ExceptionServiceError
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the additional value supplied with the exception response.
        /// </summary>
        public object Value
        {
            get;
            private set;
        }


        /// <summary>
        /// Initializes an exception from the state and service errors in a DLMS exception response.
        /// </summary>
        /// <param name="error">The state error reported by the device.</param>
        /// <param name="type">The service error reported by the device.</param>
        /// <param name="value">The expected invocation counter, when supplied with an invocation counter error.</param>
        internal GXDLMSExceptionResponse(ExceptionStateError error, ExceptionServiceError type, object value)
            : base("Exception response. \"" + GetStateError(error) + "\"-exception. " + GetServiceError(type, value))
        {
            ExceptionStateError = error;
            ExceptionServiceError = type;
            Value = value;
            HelpLink = "https://www.gurux.fi/Gurux.DLMS.ErrorCodes";
        }

        /// <summary>
        /// Returns the description of an exception response state error.
        /// </summary>
        /// <returns>The state error description, or an empty string for an unrecognized error.</returns>
        /// <param name="stateError">The exception response state error to describe.</param>
        private static string GetStateError(ExceptionStateError stateError)
        {
            switch (stateError)
            {
                case ExceptionStateError.ServiceNotAllowed:
                    return "Service not allowed";
                case ExceptionStateError.ServiceUnknown:
                    return "Service unknown";
            }
            return string.Empty;
        }

        /// <summary>
        /// Returns the description of an exception response service error.
        /// </summary>
        /// <returns>The service error description, including an invocation counter when provided.</returns>
        /// <param name="serviceError">The exception response service error to describe.</param>
        /// <param name="value">The expected invocation counter, when supplied with an invocation counter error.</param>
        private static string GetServiceError(ExceptionServiceError serviceError, object value)
        {
            switch (serviceError)
            {
                case ExceptionServiceError.OperationNotPossible:
                    return "Operation not possible";
                case ExceptionServiceError.OtherReason:
                    return "Other reason";
                case ExceptionServiceError.ServiceNotSupported:
                    return "Service not supported";
                case ExceptionServiceError.PduTooLong:
                    return "PDU is too long";
                case ExceptionServiceError.DecipheringError:
                    return "Deciphering failed";
                case ExceptionServiceError.InvocationCounterError:
                    return "Invocation counter is invalid. Expected value is " + Convert.ToString(value);
            }
            return string.Empty;
        }
    }
}
