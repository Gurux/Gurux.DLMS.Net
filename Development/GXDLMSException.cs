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
    /// Reports a DLMS access error or an association rejection with diagnostic information.
    /// </summary>
    /// <remarks>
    /// https://www.gurux.fi/Gurux.DLMS.ErrorCodes
    /// </remarks>
    public class GXDLMSException : Exception
    {
        /// <summary>
        /// Initializes a new instance with the specified error information.
        /// </summary>
        /// <param name="errCode">DLMS error code.</param>
        public GXDLMSException(int errCode)
            : base(GXDLMS.GetDescription((ErrorCode)errCode))
        {
            ErrorCode = errCode;
            HelpLink = "https://www.gurux.fi/Gurux.DLMS.ErrorCodes#" + ErrorCode;
        }

        /// <summary>
        /// Initializes a new instance with the specified error information.
        /// </summary>
        /// <param name="message">Message describing the error.</param>
        public GXDLMSException(string message)
            : base(message)
        {

        }

        /// <summary>
        /// Constructor for AARE error.
        /// </summary>
        /// <param name="result">The association result to describe.</param>
        /// <param name="diagnostic">The association diagnostic to describe.</param>
        internal GXDLMSException(AssociationResult result, SourceDiagnostic diagnostic) : this(result, diagnostic, null)
        {

        }

        /// <summary>
        /// Constructor for AARE error.
        /// </summary>
        /// <param name="result">The association result to describe.</param>
        /// <param name="diagnostic">The association diagnostic to describe.</param>
        /// <param name="extra">Additional text appended to the association error description.</param>
        internal GXDLMSException(AssociationResult result, SourceDiagnostic diagnostic, string extra)
            : base("Connection is " + GetResult(result) + ". " + GetDiagnostic(diagnostic) + extra)
        {
            Result = result;
            Diagnostic = (byte)diagnostic;
            HelpLink = "https://www.gurux.fi/Gurux.DLMS.ErrorCodes";
        }


        /// <summary>
        /// Constructor for AARE error.
        /// </summary>
        /// <param name="result">The association result to describe.</param>
        /// <param name="diagnostic">The association diagnostic to describe.</param>
        internal GXDLMSException(AssociationResult result, AcseServiceProvider diagnostic)
            : base("Connection is " + GetResult(result) + ". " + GetDiagnostic(diagnostic))
        {
            Result = result;
            Diagnostic = (byte)diagnostic;
            HelpLink = "https://www.gurux.fi/Gurux.DLMS.ErrorCodes";
        }

        /// <summary>
        /// Returns the description of an association result.
        /// </summary>
        /// <param name="result">The association result to describe.</param>
        /// <returns>The descriptive association result text.</returns>
        static string GetResult(AssociationResult result)
        {
            if (result == AssociationResult.PermanentRejected)
            {
                return "permanently rejected";
            }
            if (result == AssociationResult.TransientRejected)
            {
                return "transient rejected";
            }
            throw new InvalidOperationException();
        }

        /// <summary>
        /// Returns the description of an association diagnostic.
        /// </summary>
        /// <param name="diagnostic">The association diagnostic to describe.</param>
        /// <returns>The descriptive association diagnostic text.</returns>
        static string GetDiagnostic(AcseServiceProvider diagnostic)
        {
            string str;
            switch (diagnostic)
            {
                case AcseServiceProvider.None:
                    str = "None.";
                    break;
                case AcseServiceProvider.NoReasonGiven:
                    str = "No reason given.";
                    break;
                case AcseServiceProvider.NoCommonAcseVersion:
                    str = "No Common AcseVersion.";
                    break;
                default:
                    str = "Unknown diagnostic error.";
                    break;
            }
            return str;
        }

        /// <summary>
        /// Returns the description of an association diagnostic.
        /// </summary>
        /// <param name="diagnostic">The association diagnostic to describe.</param>
        /// <returns>The descriptive association diagnostic text.</returns>
        static string GetDiagnostic(SourceDiagnostic diagnostic)
        {
            string str;
            switch (diagnostic)
            {
                case SourceDiagnostic.None:
                    str = "None";
                    break;
                case SourceDiagnostic.NoReasonGiven:
                    str = "No reason is given.";
                    break;
                case SourceDiagnostic.ApplicationContextNameNotSupported:
                    str = "The application context name is not supported.";
                    break;
                case SourceDiagnostic.CallingApTitleNotRecognized:
                    str = "Calling AP title not recognized.";
                    break;
                case SourceDiagnostic.CallingApInvocationIdentifierNotRecognized:
                    str = "Calling AP invocation Identifier not recognized.";
                    break;
                case SourceDiagnostic.CallingAeQualifierNotRecognized:
                    str = "Calling AE qualifier not recognized.";
                    break;
                case SourceDiagnostic.CallingAeInvocationIdentifierNotRecognized:
                    str = "Calling AE invocation identifier not recognized";
                    break;
                case SourceDiagnostic.CalledApTitleNotRecognized:
                    str = "Called AP title not recognized.";
                    break;
                case SourceDiagnostic.CalledApInvocationIdentifierNotRecognized:
                    str = "Called AP invocation identifier not recognized.";
                    break;
                case SourceDiagnostic.CalledAeQualifierNotRecognized:
                    str = "Called AE qualifier not recognized.";
                    break;
                case SourceDiagnostic.CalledAeInvocationIdentifierNotRecognized:
                    str = "Called AE invocation identifier not recognized.";
                    break;
                case SourceDiagnostic.AuthenticationMechanismNameNotRecognized:
                    str = "Authentication mechanism name not recognized.";
                    break;
                case SourceDiagnostic.AuthenticationMechanismNameReguired:
                    str = "Authentication mechanism name is required.";
                    break;
                case SourceDiagnostic.AuthenticationFailure:
                    str = "Authentication failure.";
                    break;
                case SourceDiagnostic.AuthenticationRequired:
                    str = "Authentication is required.";
                    break;
                default:
                    str = "Unknown diagnostic error.";
                    break;
            }
            return str;
        }

        /// <summary>
        /// Gets the DLMS access error code associated with the exception.
        /// </summary>
        public int ErrorCode
        {
            get;
            internal set;
        }


        /// <summary>
        /// Gets the association result reported in the AARE response.
        /// </summary>
        public AssociationResult Result
        {
            get;
            internal set;
        }

        /// <summary>
        /// Gets the association diagnostic reported in the AARE response.
        /// </summary>
        public byte Diagnostic
        {
            get;
            internal set;
        }
    }
}
