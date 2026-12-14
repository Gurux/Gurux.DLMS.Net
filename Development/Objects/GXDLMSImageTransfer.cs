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
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.Serialization;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object manages downloading and activating a software or firmware image in a meter. It exposes block transfer progress separately from image verification and activation.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to deliver a firmware update, resume missing blocks and check that the image is ready before activation.</para>
    /// <para>See the <see href="https://www.gurux.fi/Gurux.DLMS.Client">DLMS client example</see> for an image-update workflow.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSImageTransfer" />.</para>
    /// <para>COSEM interface class 18.</para>
    /// </remarks>
    public class GXDLMSImageTransfer : GXDLMSObject, IGXDLMSBase
    {
        private string storageDirectory;
        private uint maximumImageSize;
        private Func<string, uint, bool> verifyImage, activateImage;
        private byte[] transferIdentifier;
        private uint transferSize;
        private string ImagePath { get { return Path.Combine(storageDirectory, "image.bin"); } }

        /// <summary>Configures bounded file storage and application-owned verification and activation hooks.</summary>
        /// <param name="directory">Directory owned exclusively by this image object.</param>
        /// <param name="maximumSize">Maximum accepted image size in bytes.</param>
        /// <param name="verify">Verifier of the completed image; null denies verification.</param>
        /// <param name="activate">Activator of a verified image; null denies activation.</param>
        public void ConfigureStorage(string directory, uint maximumSize, Func<string, uint, bool> verify, Func<string, uint, bool> activate)
        {
            if (string.IsNullOrEmpty(directory) || maximumSize == 0) throw new ArgumentException("Invalid image storage configuration.");
            storageDirectory = Path.GetFullPath(directory); maximumImageSize = maximumSize;
            verifyImage = verify; activateImage = activate; Directory.CreateDirectory(storageDirectory);
            string checkpoint = Path.Combine(storageDirectory, "transfer.bin");
            if (!File.Exists(checkpoint)) return;
            using (var input = new BinaryReader(File.OpenRead(checkpoint)))
            {
                if (input.ReadUInt32() != 0x47584954) throw new InvalidDataException("Invalid image checkpoint.");
                uint size = input.ReadUInt32(), block = input.ReadUInt32();
                int length = input.ReadInt32();
                if (size == 0 || size > maximumSize || block != ImageBlockSize || length < 1 || length > 255) throw new InvalidDataException("Invalid image checkpoint bounds.");
                byte[] id = input.ReadBytes(length); string bitmap = input.ReadString();
                var status = (ImageTransferStatus)input.ReadByte();
                uint count = (size + block - 1) / block;
                if (id.Length != length || bitmap.Length != count || bitmap.Trim('0','1').Length != 0 || !File.Exists(ImagePath) || new FileInfo(ImagePath).Length != size)
                    throw new InvalidDataException("Invalid image checkpoint data.");
                transferSize=size; transferIdentifier=id; ImageTransferredBlocksStatus=bitmap; ImageTransferStatus=status;
                ImageFirstNotTransferredBlockNumber=(uint)(bitmap.IndexOf('0') < 0 ? bitmap.Length : bitmap.IndexOf('0'));
                ImageActivateInfo=new[] { new GXDLMSImageActivateInfo { Identification=id, Size=size } };
            }
        }
        private void SaveTransfer()
        {
            string path=Path.Combine(storageDirectory,"transfer.bin");
            using (var output = new BinaryWriter(File.Create(path+".tmp")))
            {
                output.Write(0x47584954u); output.Write(transferSize); output.Write(ImageBlockSize);
                output.Write(transferIdentifier.Length); output.Write(transferIdentifier);
                output.Write(ImageTransferredBlocksStatus); output.Write((byte)ImageTransferStatus);
                output.Flush(); ((FileStream)output.BaseStream).Flush(true);
            }
            // File.Replace is atomic for an existing checkpoint on both supported platforms.
            if (File.Exists(path)) File.Replace(path+".tmp",path,null); else File.Move(path+".tmp",path);
        }
        private byte[] InvokeStoredImage(ValueEventArgs e)
        {
            if (!ImageTransferEnabled || storageDirectory == null) { e.Error=ErrorCode.ReadWriteDenied; return null; }
            try
            {
                var value=e.Parameters as List<object>;
                if (e.Index==1)
                {
                    if (value==null || value.Count!=2 || !(value[0] is byte[] id) || id.Length==0 || id.Length>255 || !(value[1] is uint size) || size==0 || size>maximumImageSize || ImageBlockSize==0)
                        throw new ArgumentException("Invalid image initiation.");
                    if (transferIdentifier!=null && GXCommon.Compare(id,transferIdentifier) && size==transferSize && ImageTransferStatus==ImageTransferStatus.TransferInitiated) return null;
                    using (var file=File.Create(ImagePath)) { file.SetLength(size); file.Flush(true); }
                    transferIdentifier=(byte[])id.Clone(); transferSize=size;
                    ImageTransferredBlocksStatus=new string('0',checked((int)((size+ImageBlockSize-1)/ImageBlockSize)));
                    ImageFirstNotTransferredBlockNumber=0; ImageTransferStatus=ImageTransferStatus.TransferInitiated;
                    ImageActivateInfo=new[] {new GXDLMSImageActivateInfo {Identification=transferIdentifier, Size=size}};
                    SaveTransfer();
                }
                else if (e.Index==2)
                {
                    if (ImageTransferStatus!=ImageTransferStatus.TransferInitiated || value==null || value.Count!=2 || !(value[0] is uint index) || !(value[1] is byte[] block) || index>=ImageTransferredBlocksStatus.Length)
                        throw new ArgumentException("Invalid image block.");
                    long offset=(long)index*ImageBlockSize;
                    if (block.Length!=Math.Min((long)ImageBlockSize,transferSize-offset)) throw new ArgumentException("Invalid image block size.");
                    using (var file=new FileStream(ImagePath,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
                    {
                        file.Position=offset;
                        if (ImageTransferredBlocksStatus[(int)index]=='1') {
                            byte[] previous=new byte[block.Length]; if (file.Read(previous,0,previous.Length)!=previous.Length || !GXCommon.Compare(previous,block)) throw new ArgumentException("Conflicting image block.");
                        } else { file.Write(block,0,block.Length); file.Flush(true); }
                    }
                    char[] bitmap=ImageTransferredBlocksStatus.ToCharArray(); bitmap[(int)index]='1'; ImageTransferredBlocksStatus=new string(bitmap);
                    int first=ImageTransferredBlocksStatus.IndexOf('0'); ImageFirstNotTransferredBlockNumber=(uint)(first<0 ? bitmap.Length : first); SaveTransfer();
                }
                else if (e.Index==3)
                {
                    if (transferIdentifier==null || ImageTransferredBlocksStatus.IndexOf('0')>=0 || verifyImage==null) { e.Error=ErrorCode.ReadWriteDenied; return null; }
                    ImageTransferStatus=ImageTransferStatus.VerificationInitiated; SaveTransfer();
                    bool ok=verifyImage(ImagePath,transferSize); ImageTransferStatus=ok ? ImageTransferStatus.VerificationSuccessful : ImageTransferStatus.VerificationFailed; SaveTransfer();
                    if (!ok) e.Error=ErrorCode.ReadWriteDenied;
                }
                else if (e.Index==4)
                {
                    if (ImageTransferStatus!=ImageTransferStatus.VerificationSuccessful || activateImage==null) { e.Error=ErrorCode.ReadWriteDenied; return null; }
                    ImageTransferStatus=ImageTransferStatus.ActivationInitiated; SaveTransfer();
                    bool ok=activateImage(ImagePath,transferSize); ImageTransferStatus=ok ? ImageTransferStatus.ActivationSuccessful : ImageTransferStatus.ActivationFailed; SaveTransfer();
                    if (!ok) e.Error=ErrorCode.ReadWriteDenied;
                }
                else e.Error=ErrorCode.ReadWriteDenied;
            }
            catch (Exception) { e.Error=ErrorCode.ReadWriteDenied; }
            return null;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSImageTransfer" /> class.
        /// </summary>
        public GXDLMSImageTransfer()
        : this("0.0.44.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSImageTransfer" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSImageTransfer(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSImageTransfer" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSImageTransfer(string ln, ushort sn)
        : base(ObjectType.ImageTransfer, ln, sn)
        {
            ImageBlockSize = 200;
            ImageFirstNotTransferredBlockNumber = 0;
            ImageTransferEnabled = true;
            ImageActivateInfo = null;
            ImageTransferStatus = ImageTransferStatus.NotInitiated;
        }

        /// <summary>
        /// <para>Reports the size in bytes of the blocks used to transfer the image. The final block may be shorter.</para>
        /// <para>The meter determines the supported block size; do not assume this attribute is writable. Transfer blocks must also fit within the negotiated PDU limits.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Image block size).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 ImageBlockSize
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows which image blocks have been received, with one bit for each block.</para>
        /// <para>A zero bit marks a missing block. The first block is represented by the leftmost bit of the bit string.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Transferred blocks status).</para>
        /// </remarks>
        [XmlIgnore()]
        public string ImageTransferredBlocksStatus
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the first block still missing, helping a client resume an interrupted transfer.</para>
        /// <para>Block numbering starts at zero.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (First not transferred block number).</para>
        /// </remarks>
        [XmlIgnore()]
        public long ImageFirstNotTransferredBlockNumber
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Controls whether image transfer operations are allowed.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Image transfer enabled).</para>
        /// </remarks>
        [XmlIgnore()]
        public bool ImageTransferEnabled
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports the current stage or result of transfer, verification and activation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Image transfer status).</para>
        /// </remarks>
        [XmlIgnore()]
        public ImageTransferStatus ImageTransferStatus
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists images available for activation, with their size, identifier and signature information.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Image activation information).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSImageActivateInfo[] ImageActivateInfo
        {
            get;
            set;
        }

        /// <summary>
        /// Builds the request to invoke the image transfer initiate action.
        /// <para>Initiate image transfer. This method initiates a new image update. Some meters expect the image identifier to be the exact name the meter manufacturer has given. Some meters accept any name as an image identifier.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="imageIdentifier">The identifier of the image to transfer.</param>
        /// <param name="imageSize">The total image size in bytes.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] ImageTransferInitiate(GXDLMSClient client, byte[] imageIdentifier, long imageSize)
        {
            if (ImageBlockSize == 0)
            {
                throw new Exception("Invalid image block size");
            }
            if (ImageBlockSize > client.MaxReceivePDUSize)
            {
                throw new Exception("Image block size is bigger than max PDU size.");
            }
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Structure);
            data.SetUInt8((byte)2);
            GXCommon.SetData(client.Settings, data, DataType.OctetString, imageIdentifier);
            GXCommon.SetData(client.Settings, data, DataType.UInt32, imageSize);
            return client.Method(this, 1, data.Array(), DataType.Array);
        }

        /// <summary>
        /// Builds the request to invoke the image transfer initiate action.
        /// <para>Initiate image transfer. This method initiates a new image update. Some meters expect the image identifier to be the exact name the meter manufacturer has given. Some meters accept any name as an image identifier.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="imageIdentifier">The identifier of the image to transfer.</param>
        /// <param name="imageSize">The total image size in bytes.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] ImageTransferInitiate(GXDLMSClient client, string imageIdentifier, long imageSize)
        {
            return ImageTransferInitiate(client, ASCIIEncoding.ASCII.GetBytes(imageIdentifier), imageSize);
        }

        /// <summary>
        /// Builds the request to invoke the image block transfer action.
        /// <para>Move image blocks to the device. The image must be verified and activated after the image blocks are transferred.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="ImageBlockCount">Receives the total number of image blocks.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="image">The complete image bytes to divide into transfer blocks.</param>
        public byte[][] ImageBlockTransfer(GXDLMSClient client, byte[] image, out int ImageBlockCount)
        {
            return ImageBlockTransfer(client, image, 0, out ImageBlockCount);
        }

        /// <summary>
        /// Builds the request to invoke the image block transfer action.
        /// <para>Move image blocks to the device. The image must be verified and activated after the image blocks are transferred.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="image">The complete image bytes to divide into transfer blocks.</param>
        /// <param name="index">The zero-based number of the first block to transfer.</param>
        /// <param name="imageBlockCount">Receives the total number of image blocks, including blocks already transferred.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] ImageBlockTransfer(GXDLMSClient client, byte[] image, int index, out int imageBlockCount)
        {
            List<byte[]> packets = new List<byte[]>();
            byte[][] blocks = GetImageBlocks(image);
            imageBlockCount = blocks.Length;
            if (index >= imageBlockCount)
            {
                throw new ArgumentOutOfRangeException("Image start index is higher than image block count");
            }
            foreach (byte[] it in blocks)
            {
                if (index == 0)
                {
                    packets.AddRange(client.Method(this, 2, it, DataType.Array));
                }
                else
                {
                    --index;
                }
            }
            return packets.ToArray();
        }

        /// <summary>
        /// Builds the request to invoke the image block transfer action.
        /// <para>Move image blocks to the device. The image must be verified and activated after the image blocks are transferred.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="image">The complete image bytes to divide into transfer blocks.</param>
        /// <param name="blocksStatus">A bit string with one character per image block; blocks marked 1 are skipped.</param>
        /// <param name="imageBlockCount">Receives the total number of image blocks, including blocks already transferred.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] ImageBlockTransfer(GXDLMSClient client, byte[] image, string blocksStatus, out int imageBlockCount)
        {
            List<byte[]> packets = new List<byte[]>();
            byte[][] blocks = GetImageBlocks(image);
            imageBlockCount = blocks.Length;
            if (blocksStatus == null || blocksStatus.Length < imageBlockCount)
            {
                throw new ArgumentOutOfRangeException("Image start index is higher than image block count");
            }
            int index = 0;
            foreach (byte[] it in blocks)
            {
                if (blocksStatus == null || blocksStatus.Length < index || blocksStatus[index] != '1')
                {
                    packets.AddRange(client.Method(this, 2, it, DataType.Array));
                }
                ++index;
            }
            return packets.ToArray();
        }

        /// <summary>
        /// Returns image blocks to send to the meter.
        /// </summary>
        /// <param name="image">The complete image bytes to divide into transfer blocks.</param>
        /// <returns>Encoded structures containing each block number and its image bytes.</returns>
        public byte[][] GetImageBlocks(byte[] image)
        {
            int cnt = (int)(image.Length / ImageBlockSize);
            if (image.Length % ImageBlockSize != 0)
            {
                ++cnt;
            }
            List<byte[]> packets = new List<byte[]>();
            for (int pos = 0; pos != cnt; ++pos)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8((byte)2);
                GXCommon.SetData(null, data, DataType.UInt32, pos);
                byte[] tmp;
                int bytes = (int)(image.Length - ((pos + 1) * ImageBlockSize));
                //If last packet
                if (bytes < 0)
                {
                    bytes = (int)(image.Length - (pos * ImageBlockSize));
                    tmp = new byte[bytes];
                    Array.Copy(image, pos * (int)ImageBlockSize, tmp, 0, bytes);
                }
                else
                {
                    tmp = new byte[ImageBlockSize];
                    Array.Copy(image, (pos * (int)ImageBlockSize), tmp, 0, (int)ImageBlockSize);
                }
                GXCommon.SetData(null, data, DataType.OctetString, tmp);
                packets.Add(data.Array());
            }
            return packets.ToArray();
        }

        /// <summary>
        /// Builds the request to invoke the image verify action.
        /// <para>Requests verification of the transferred image before activation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] ImageVerify(GXDLMSClient client)
        {
            return client.Method(this, 3, 0, DataType.Int8);
        }

        /// <summary>
        /// Builds the request to invoke the image activate action.
        /// <para>Activates the verified image. Activation can take a long time; meters may reboot before replying.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 4. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] ImageActivate(GXDLMSClient client)
        {
            return client.Method(this, 4, 0, DataType.Int8);
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, ImageBlockSize, ImageTransferredBlocksStatus,
                              ImageFirstNotTransferredBlockNumber, ImageTransferEnabled, ImageTransferStatus, ImageActivateInfo
                            };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            return InvokeStoredImage(e);
        }

        /// <inheritdoc />
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = new List<int>();
            //LN is static and read only once.
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                attributes.Add(1);
            }
            //ImageBlockSize
            if (all || !IsRead(2))
            {
                attributes.Add(2);
            }
            //ImageTransferredBlocksStatus
            attributes.Add(3);
            //ImageFirstNotTransferredBlockNumber
            attributes.Add(4);
            //ImageTransferEnabled
            if (all || !IsRead(5))
            {
                attributes.Add(5);
            }
            //ImageTransferStatus
            attributes.Add(6);
            //ImageActivateInfo
            attributes.Add(7);
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             "Image Block Size", "Image Transferred Blocks Status",
                             "Image FirstNot Transferred Block Number",
                             "Image Transfer Enabled", "Image Transfer Status", "Image Activate Info"
                            };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Image transfer initiate", "Image block transfer",
                "Image verify", "Image activate"};
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 7;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 4;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (index == 1)
            {
                return DataType.OctetString;
            }
            if (index == 2)
            {
                return DataType.UInt32;
            }
            if (index == 3)
            {
                return DataType.BitString;
            }
            if (index == 4)
            {
                return DataType.UInt32;
            }
            if (index == 5)
            {
                return DataType.Boolean;
            }
            if (index == 6)
            {
                return DataType.Enum;
            }
            if (index == 7)
            {
                return DataType.Array;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <summary>
        /// Encodes image activation identifiers, sizes and signatures as a DLMS array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <returns>The encoded image-activation information array.</returns>
        private object GetImageActivateInfo(GXDLMSSettings settings)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Array);
            //ImageActivateInfo is returned only after verification is succeeded.
            if (ImageTransferStatus != ImageTransferStatus.VerificationSuccessful || ImageActivateInfo == null)
            {
                GXCommon.SetObjectCount(0, data);
            }
            else
            {
                GXCommon.SetObjectCount(ImageActivateInfo.Length, data);
                foreach (GXDLMSImageActivateInfo it in ImageActivateInfo)
                {
                    data.SetUInt8((byte)DataType.Structure);
                    data.SetUInt8(3);
                    GXCommon.SetData(settings, data, DataType.UInt32, it.Size);
                    if (it.Identification == null)
                    {
                        GXCommon.SetData(settings, data, DataType.OctetString, null);
                    }
                    else
                    {
                        GXCommon.SetData(settings, data, DataType.OctetString, it.Identification);
                    }
                    if (it.Signature == null || it.Signature.Length == 0)
                    {
                        GXCommon.SetData(settings, data, DataType.OctetString, null);
                    }
                    else
                    {
                        GXCommon.SetData(settings, data, DataType.OctetString, it.Signature);
                    }
                }
            }
            return data.Array();
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            object ret;
            switch (e.Index)
            {
                case 1:
                    ret = GXCommon.LogicalNameToBytes(LogicalName);
                    break;
                case 2:
                    ret = ImageBlockSize;
                    break;
                case 3:
                    ret = ImageTransferredBlocksStatus;
                    break;
                case 4:
                    ret = ImageFirstNotTransferredBlockNumber;
                    break;
                case 5:
                    ret = ImageTransferEnabled;
                    break;
                case 6:
                    ret = ImageTransferStatus;
                    break;
                case 7:
                    ret = GetImageActivateInfo(settings);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    ret = null;
                    break;
            }
            return ret;
        }
        /// <summary>
        /// Updates image activation information from a decoded DLMS array.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        private void SetImageActivateInfo(object value)
        {
            ImageActivateInfo = null;
            List<GXDLMSImageActivateInfo> list = new List<GXDLMSImageActivateInfo>();
            if (value != null)
            {
                foreach (object tmp in (IEnumerable<object>)value)
                {
                    List<object> it;
                    if (tmp is List<object>)
                    {
                        it = (List<object>)tmp;
                    }
                    else
                    {
                        it = new List<object>((object[])tmp);
                    }
                    GXDLMSImageActivateInfo item = new GXDLMSImageActivateInfo();
                    item.Size = Convert.ToUInt32(it[0]);
                    item.Identification = (byte[])it[1];
                    item.Signature = (byte[])it[2];
                    list.Add(item);
                }
            }
            ImageActivateInfo = list.ToArray();
        }

        /// <inheritdoc />
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2:
                    ImageBlockSize = Convert.ToUInt32(e.Value);
                    break;
                case 3:
                    ImageTransferredBlocksStatus = Convert.ToString(e.Value);
                    break;
                case 4:
                    ImageFirstNotTransferredBlockNumber = Convert.ToUInt32(e.Value);
                    break;
                case 5:
                    ImageTransferEnabled = Convert.ToBoolean(e.Value);
                    break;
                case 6:
                    ImageTransferStatus = (ImageTransferStatus)Convert.ToUInt32(e.Value);
                    break;
                case 7:
                    SetImageActivateInfo(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            ImageBlockSize = (UInt32)reader.ReadElementContentAsInt("ImageBlockSize");
            ImageTransferredBlocksStatus = reader.ReadElementContentAsString("ImageTransferredBlocksStatus");
            ImageFirstNotTransferredBlockNumber = reader.ReadElementContentAsLong("ImageFirstNotTransferredBlockNumber");
            ImageTransferEnabled = reader.ReadElementContentAsInt("ImageTransferEnabled") != 0;
            ImageTransferStatus = (ImageTransferStatus)reader.ReadElementContentAsInt("ImageTransferStatus");


            List<GXDLMSImageActivateInfo> list = new List<GXDLMSImageActivateInfo>();
            if (reader.IsStartElement("ImageActivateInfo", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSImageActivateInfo it = new GXDLMSImageActivateInfo();
                    it.Size = reader.ReadElementContentAsULong("Size");
                    it.Identification = GXCommon.HexToBytes(reader.ReadElementContentAsString("Identification"));
                    it.Signature = GXCommon.HexToBytes(reader.ReadElementContentAsString("Signature"));
                    list.Add(it);
                }
                reader.ReadEndElement("ImageActivateInfo");
            }
            ImageActivateInfo = list.ToArray();

        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("ImageBlockSize", ImageBlockSize);
            writer.WriteElementString("ImageTransferredBlocksStatus", ImageTransferredBlocksStatus);
            writer.WriteElementString("ImageFirstNotTransferredBlockNumber", ImageFirstNotTransferredBlockNumber);
            writer.WriteElementString("ImageTransferEnabled", ImageTransferEnabled);
            writer.WriteElementString("ImageTransferStatus", (int)ImageTransferStatus);
            writer.WriteStartElement("ImageActivateInfo");
            if (ImageActivateInfo != null)
            {
                foreach (GXDLMSImageActivateInfo it in ImageActivateInfo)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Size", it.Size);
                    writer.WriteElementString("Identification", GXCommon.ToHex(it.Identification, false));
                    writer.WriteElementString("Signature", GXCommon.ToHex(it.Signature, false));
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
