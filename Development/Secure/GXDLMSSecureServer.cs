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
using System.Text;
#if !WINDOWS_UWP
using System.Security.Cryptography;
#endif
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects;
using Gurux.DLMS.Compression;

namespace Gurux.DLMS.Secure
{
    /// <summary>
    /// Provides a DLMS server with ciphering and key management support.
    /// </summary>
    public abstract class GXDLMSSecureServer : GXDLMSServer
    {
        ///<summary>
        /// Initializes a secure server with the selected referencing mode and transport interface.
        /// </summary>
        ///<param name="logicalNameReferencing">Is logical name referencing used.</param>
        ///<param name="type">Interface type.</param>
        public GXDLMSSecureServer(bool logicalNameReferencing, InterfaceType type) :
            base(logicalNameReferencing, type)
        {
            //System title format is FLAG ID + serial number.
            byte[] st = new byte[8] { 0x47, 0x52, 0x58, 0x00, 0x00, 0x00, 0x00, 0x01 };
            Ciphering = new GXCiphering(st);
            Settings.Cipher = Ciphering;
        }

        ///<summary>
        /// Initializes a secure logical-name server using the supplied association and HDLC setup.
        /// </summary>
        /// <param name="ln">The logical name association settings.</param>
        /// <param name="hdlc">The HDLC interface settings.</param>
        public GXDLMSSecureServer(GXDLMSAssociationLogicalName ln, GXDLMSHdlcSetup hdlc) :
            base(ln, hdlc)
        {
            Ciphering = new GXCiphering(ASCIIEncoding.ASCII.GetBytes("ABCDEFGH"));
            Settings.Cipher = Ciphering;
        }

        ///<summary>
        /// Initializes a secure logical-name HDLC server and derives its system title from the manufacturer ID and serial number.
        /// </summary>
        ///<param name="ln">Logical name settings. </param>
        ///<param name="hdlc">
        /// Interface type.
        ///</param>
        ///<param name="flagID">
        /// Three letters FLAG ID.
        ///</param>
        ///<param name="serialNumber">
        /// Meter serial number. Size of serial number is 5 bytes.
        ///</param>
        public GXDLMSSecureServer(GXDLMSAssociationLogicalName ln, GXDLMSHdlcSetup hdlc, string flagID, UInt64 serialNumber) :
            base(ln, hdlc)
        {
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            GXByteBuffer bb = new GXByteBuffer();
            bb.Add(flagID);
            GXByteBuffer serial = new GXByteBuffer();
            serial.SetUInt64(serialNumber);
            bb.Set(serial.Data, 3, 5);
            Ciphering = new GXCiphering(bb.Array());
            Settings.Cipher = Ciphering;
        }

        ///<summary>
        /// Initializes a secure short-name HDLC server and derives its system title from the manufacturer ID and serial number.
        /// </summary>
        ///<param name="sn">Short name settings. </param>
        ///<param name="hdlc">
        /// Interface type.
        ///</param>
        ///<param name="flagID">
        /// Three letters FLAG ID.
        ///</param>
        ///<param name="serialNumber">
        /// Meter serial number. Size of serial number is 5 bytes.
        ///</param>
        public GXDLMSSecureServer(GXDLMSAssociationShortName sn, GXDLMSHdlcSetup hdlc, string flagID, UInt64 serialNumber) :
            base(sn, hdlc)
        {
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            GXByteBuffer bb = new GXByteBuffer();
            bb.Add(flagID);
            GXByteBuffer serial = new GXByteBuffer();
            serial.SetUInt64(serialNumber);
            bb.Set(serial.Data, 3, 5);
            Ciphering = new GXCiphering(bb.Array());
            Settings.Cipher = Ciphering;
        }

        ///<summary>
        /// Initializes a secure logical-name wrapper server and derives its system title from the manufacturer ID and serial number.
        /// </summary>
        ///<param name="ln">Logical name settings. </param>
        ///<param name="flagID">
        /// Three letters FLAG ID.
        ///</param>
        ///<param name="serialNumber">
        /// Meter serial number. Size of serial number is 5 bytes.
        ///</param>
        /// <param name="wrapper">The TCP/UDP wrapper settings.</param>
        public GXDLMSSecureServer(GXDLMSAssociationLogicalName ln, GXDLMSTcpUdpSetup wrapper, string flagID, UInt64 serialNumber) :
            base(ln, wrapper)
        {
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            GXByteBuffer bb = new GXByteBuffer();
            bb.Add(flagID);
            GXByteBuffer serial = new GXByteBuffer();
            serial.SetUInt64(serialNumber);
            bb.Set(serial.Data, 3, 5);
            Ciphering = new GXCiphering(bb.Array());
            Settings.Cipher = Ciphering;
        }

        ///<summary>
        /// Initializes a secure short-name wrapper server and derives its system title from the manufacturer ID and serial number.
        /// </summary>
        ///<param name="sn">Short name settings. </param>
        ///<param name="flagID">
        /// Three letters FLAG ID.
        ///</param>
        ///<param name="serialNumber">
        /// Meter serial number. Size of serial number is 5 bytes.
        ///</param>
        /// <param name="wrapper">The TCP/UDP wrapper settings.</param>
        public GXDLMSSecureServer(GXDLMSAssociationShortName sn, GXDLMSTcpUdpSetup wrapper, string flagID, UInt64 serialNumber) :
            base(sn, wrapper)
        {
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            GXByteBuffer bb = new GXByteBuffer();
            bb.Add(flagID);
            GXByteBuffer serial = new GXByteBuffer();
            serial.SetUInt64(serialNumber);
            bb.Set(serial.Data, 3, 5);
            Ciphering = new GXCiphering(bb.Array());
            Settings.Cipher = Ciphering;
        }

        ///<summary>
        /// Initializes a secure logical-name S-FSK server and derives its system title from the manufacturer ID and serial number.
        /// </summary>
        ///<param name="ln">Logical name settings. </param>
        ///<param name="mac">IEC 61334-4-512 settings.</param>
        ///<param name="flagID">
        /// Three letters FLAG ID.
        ///</param>
        ///<param name="serialNumber">
        /// Meter serial number. Size of serial number is 5 bytes.
        ///</param>
        public GXDLMSSecureServer(GXDLMSAssociationLogicalName ln, GXDLMSSFSKPhyMacSetUp mac, string flagID, UInt64 serialNumber) :
            base(ln, mac)
        {
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            GXByteBuffer bb = new GXByteBuffer();
            bb.Add(flagID);
            GXByteBuffer serial = new GXByteBuffer();
            serial.SetUInt64(serialNumber);
            bb.Set(serial.Data, 3, 5);
            Ciphering = new GXCiphering(bb.Array());
            Settings.Cipher = Ciphering;
        }

        ///<summary>
        /// Initializes a secure short-name S-FSK server and derives its system title from the manufacturer ID and serial number.
        /// </summary>
        ///<param name="sn">Short name settings. </param>
        ///<param name="mac">IEC 61334-4-512 settings.</param>
        ///<param name="flagID">
        /// Three letters FLAG ID.
        ///</param>
        ///<param name="serialNumber">
        /// Meter serial number. Size of serial number is 5 bytes.
        ///</param>
        public GXDLMSSecureServer(GXDLMSAssociationShortName sn, GXDLMSSFSKPhyMacSetUp mac, string flagID, UInt64 serialNumber) :
            base(sn, mac)
        {
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            if (flagID == null || flagID.Length != 3)
            {
                throw new ArgumentOutOfRangeException("Invalid FLAG ID.");
            }
            GXByteBuffer bb = new GXByteBuffer();
            bb.Add(flagID);
            GXByteBuffer serial = new GXByteBuffer();
            serial.SetUInt64(serialNumber);
            bb.Set(serial.Data, 3, 5);
            Ciphering = new GXCiphering(bb.Array());
            Settings.Cipher = Ciphering;
        }

        /// <summary>
        /// Gets or sets the compression options used for data transmission.
        /// </summary>
        public GXCompressionOptions CompressionOptions
        {
            get
            {
                return Settings.CompressionOptions;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(CompressionOptions));
                }
                Settings.CompressionOptions = value;
            }
        }

        /// <summary>
        /// Used to compress or decompress the data.
        /// </summary>
        protected event Action<GXCompressionArgs> OnCompression
        {
            add
            {
                Settings.compression += value;
            }
            remove
            {
                Settings.compression -= value;
            }
        }


        /// <summary>
        /// Ciphering settings.
        /// </summary>
        public GXCiphering Ciphering
        {
            get;
            private set;
        }

        /// <summary>
        /// Key Encrypting Key, also known as Master key.
        /// </summary>
        public byte[] Kek
        {
            get
            {
                return Settings.Kek;
            }
            set
            {
                Settings.Kek = value;
            }
        }
    }
}
