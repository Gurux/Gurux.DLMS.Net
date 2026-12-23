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

using Gurux.DLMS.Compression.Enums;

namespace Gurux.DLMS.Compression
{
    /// <summary>
    /// Provides input, output, and algorithm settings for a compression operation.
    /// </summary>
    public class GXCompressionArgs
    {
        /// <summary>
        /// Gets the compression or decompression operation requested by the caller.
        /// </summary>
        /// <remarks>
        /// Compression algorithms typically produce compressed data that is smaller in size than the original input data.
        /// Setting this property to Compress indicates that the OutputData contains compressed data,
        /// while setting it to Decompress indicates that the OutputData contains uncompressed data.
        /// </remarks>
        public CompressionOperation Operation { get; internal set; }

        /// <summary>
        /// Gets the compression algorithm and its settings.
        /// </summary>
        public GXCompressionOptions Options { get; internal set; }

        /// <summary>
        /// Gets the input data that is being compressed or decompressed.
        /// </summary>
        public byte[] InputData
        {
            get;
            internal set;
        }

        /// <summary>
        /// Gets or sets the result supplied by the compression or decompression handler.
        /// </summary>
        public byte[] OutputData
        {
            get;
            set;
        }

        /// <summary>
        /// Creates a new instance of the GXCompressionArgs class with the specified operation, options, and input data.
        /// </summary>
        /// <param name="operation">The compression operation to perform.</param>
        /// <param name="options">The compression algorithm and its settings.</param>
        /// <param name="inputData">The input data that is being compressed or decompressed.</param>
        public GXCompressionArgs(CompressionOperation operation, GXCompressionOptions options, byte[] inputData)
        {
            Operation = operation;
            Options = options;
            InputData = inputData;
        }
    }
}
