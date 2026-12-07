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
using Gurux.DLMS.Enums;
using System;

namespace Gurux.DLMS
{
    /// <summary>
    /// XML translator message detailed data.
    /// </summary>
    public class GXDLMSTranslatorMessage
    {
        /// <summary>
        /// Gets or sets the encoded transport frame or PDU to translate.
        /// </summary>
        public GXByteBuffer Message
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the XML produced by translation.
        /// </summary>
        public string Xml
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the command extracted from the translated message.
        /// </summary>
        public Command Command
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the system title extracted from association or protected message data.
        /// </summary>
        public byte[] SystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the dedicated key extracted from an association request.
        /// </summary>
        public byte[] DedicatedKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the transport framing used to interpret the message.
        /// </summary>
        public InterfaceType InterfaceType
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the source address extracted from the frame.
        /// </summary>
        public int SourceAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the destination address extracted from the frame.
        /// </summary>
        public int TargetAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets flags identifying any remaining transport frames or application data blocks.
        /// </summary>
        public RequestTypes MoreData
        {
            get;
            internal set;
        }

        /// <summary>
        /// Gets or sets the exception encountered while translating the message.
        /// </summary>
        public Exception Exception
        {
            get;
            internal set;
        }
        
    }
}