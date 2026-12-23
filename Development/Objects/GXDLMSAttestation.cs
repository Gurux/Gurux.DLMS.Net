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
using System.Xml.Serialization;
using System.Collections.Generic;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{

    /// <summary>Exposes certificate identities and qualification evidence used to verify device authenticity and conformity.</summary>
    /// <remarks>Initializes the protocol attributes with standard defaults.</remarks>
    /// <param name="ln">Six-component logical name.</param>
    /// <param name="sn">Short name address.</param>
    public class GXDLMSAttestation(string ln, ushort sn) : GXDLMSObject(ObjectType.Attestation, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        public GXDLMSAttestation() : this("0.0.43.3.0.255", 0)
        {
        }

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        /// <param name="ln">Six-component logical name.</param>
        public GXDLMSAttestation(string ln) : this(ln, 0)
        {
        }

        /// <summary>CMS SignedData attestation token returned by the attestor.</summary>
        [XmlIgnore]
        public byte[] AttestationToken { get; set; } = [];

        /// <summary>Certificate identities available in the attestor.</summary>
        [XmlIgnore]
        public List<GXDLMSAttestationCertificate> Certificates { get; set; } = [];

        /// <summary>CMS qualification declaration proving protocol compliance.</summary>
        [XmlIgnore]
        public byte[] QualificationDeclaration { get; set; } = [];

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, AttestationToken, Certificates, QualificationDeclaration];
        }

        /// <summary>Requests a fresh CMS attestation token bound to the verifier challenge.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <param name="data">Unpredictable, unique verifier challenge octets to bind into the attestation token.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] GenerateAttestationToken(GXDLMSClient client, byte[] data)
        {
            return client.Method(this, 1, data, DataType.OctetString);
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = [];
            for (int index = 1; index <= 4; ++index)
            {
                if (all || (index == 1 ? string.IsNullOrEmpty(LogicalName) : CanRead(index)))
                {
                    attributes.Add(index);
                }
            }
            return [.. attributes];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 4;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        public override DataType GetDataType(int index)
        {
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.OctetString,
                3 => DataType.Array,
                4 => DataType.OctetString,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex, nameof(index)),
            };
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemAttestationToken, Properties.Resources.CosemCertificates, Properties.Resources.CosemQualificationDeclaration];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [Properties.Resources.CosemGenerateAttestationToken];
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1: return GXCommon.LogicalNameToBytes(LogicalName);
                case 2: return AttestationToken;
                case 3: return EncodeCertificates(settings);
                case 4: return QualificationDeclaration;
                default: e.Error = ErrorCode.ReadWriteDenied; return null;
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1: LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2: AttestationToken = (byte[])e.Value;
                    break;
                case 3: DecodeCertificates(e.Value);
                    break;
                case 4: QualificationDeclaration = (byte[])e.Value;
                    break;
                default: e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc/>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            AttestationToken = GXCommon.HexToBytes(reader.ReadElementContentAsString("AttestationToken"));
            DecodeCertificates(reader.ReadElementContentAsObject("Certificates", new GXArray(), null, 0));
            QualificationDeclaration = GXCommon.HexToBytes(reader.ReadElementContentAsString("QualificationDeclaration"));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("AttestationToken", GXCommon.ToHex(AttestationToken, false));
            writer.WriteElementObject("Certificates", CertificateValues());
            writer.WriteElementString("QualificationDeclaration", GXCommon.ToHex(QualificationDeclaration, false));
        }


        /// <summary>Builds the typed certificate array for wire and XML persistence.</summary>
        /// <returns>The array of certificate_info structures.</returns>
        private GXArray CertificateValues()
        {
            GXArray values = [];
            foreach (GXDLMSAttestationCertificate certificate in Certificates ?? [])
            {
                values.Add(certificate.ToStructure());
            }
            return values;
        }

        /// <summary>Encodes certificate information using COSEM array and structure tags.</summary>
        /// <param name="settings">Current serialization settings.</param>
        /// <returns>The complete AXDR array.</returns>
        private byte[] EncodeCertificates(GXDLMSSettings settings)
        {
            GXByteBuffer data = new();
            GXCommon.SetData(settings, data, DataType.Array, CertificateValues());
            return data.Array();
        }

        /// <summary>Updates the certificate records from a decoded array.</summary>
        /// <param name="value">Decoded COSEM certificate array.</param>
        private void DecodeCertificates(object value)
        {
            Certificates = [];
            if (value != null)
            {
                foreach (object item in (IEnumerable<object>)value)
                {
                    Certificates.Add(GXDLMSAttestationCertificate.FromStructure(item));
                }
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
