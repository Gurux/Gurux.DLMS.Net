//
// --------------------------------------------------------------------------
//  Gurux Ltd
//
//
//
// Filename:        $HeadURL$
//
// Version:         $Revision$,
//                  $Date$
//                  $Author$
//
// Copyright (c) Gurux Ltd
//
//---------------------------------------------------------------------------
//
//  DESCRIPTION
//
// This file is a part of Gurux Device Framework.
//
// Gurux Device Framework is Open Source software; you can redistribute it
// and/or modify it under the terms of the GNU General Public License
// as published by the Free Software Foundation; version 2 of the License.
// Gurux Device Framework is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
// See the GNU General Public License for more details.
//
// More information of Gurux products: https://www.gurux.org
//
// This code is licensed under the GNU General Public License v2.
// Full text may be retrieved at http://www.gnu.org/licenses/gpl-2.0.txt
//---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS
{
    /// <summary>
    /// Stores CoAP header fields, options and block transfer state used to transport DLMS messages.
    /// </summary>
    public class GXCoAPSettings
    {
        /// <summary>
        /// Gets or sets the CoAP version encoded in the message header.
        /// </summary>
        public byte Version
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the CoAP message type, such as confirmable or acknowledgement.
        /// </summary>
        public CoAPType Type
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the CoAP code class that selects the applicable method or response code.
        /// </summary>
        public CoAPClass Class
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the request method used when the code class identifies a method.
        /// </summary>
        public CoAPMethod Method
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the success response detail code.
        /// </summary>
        public CoAPSuccess Success
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the client error response detail code.
        /// </summary>
        public CoAPClientError ClientError
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the server error response detail code.
        /// </summary>
        public CoAPServerError ServerError
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the signaling message detail code.
        /// </summary>
        public CoAPSignaling Signaling
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the message identifier used for acknowledgement and duplicate detection.
        /// </summary>
        public UInt16 MessageId
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets the token value used to correlate requests and responses.
        /// </summary>
        public UInt64 Token
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the URI-Host option identifying the target host.
        /// </summary>
        public string Host
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the URI-Path option identifying the target resource.
        /// </summary>
        public string Path
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the URI-Port option identifying the target port.
        /// </summary>
        public UInt16 Port
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the value retained for a decoded If-None-Match option.
        /// </summary>
        public CoAPContentType IfNoneMatch
        {
            get;
            set;
        } = CoAPContentType.ApplicationOscore;

        /// <summary>
        /// Gets or sets the content format of the CoAP payload.
        /// </summary>
        public CoAPContentType ContentFormat
        {
            get;
            set;
        } = CoAPContentType.ApplicationOscore;

        /// <summary>
        /// Gets or sets the maximum response age in seconds.
        /// </summary>
        public UInt16 MaxAge
        {
            get;
            set;
        }

        /// <summary>
        /// Gets the current block transfer number maintained by the protocol implementation.
        /// </summary>
        public byte BlockNumber
        {
            get;
            internal set;
        }

        /// <summary>
        /// Gets or sets additional CoAP options indexed by option number.
        /// </summary>
        public SortedList<UInt16, object> Options
        {
            get;
            set;
        } = new SortedList<UInt16, object>();

        /// <summary>
        /// Resets header fields and option values to their reset defaults and clears the additional option collection.
        /// </summary>
        public void Reset()
        {
            Version = 0;
            Type = CoAPType.Confirmable;
            Class = CoAPClass.Method;
            Method = CoAPMethod.None;
            Success = CoAPSuccess.None;
            ClientError = CoAPClientError.BadRequest;
            ServerError = CoAPServerError.Internal;
            Signaling = CoAPSignaling.Unassigned;
            MessageId = 0;
            Token = 0;
            Host = null;
            Path = null;
            Port = 0;
            IfNoneMatch = CoAPContentType.None;
            ContentFormat = CoAPContentType.None;
            MaxAge = 0;
            BlockNumber = 0;
            Options.Clear();
        }
    }
}