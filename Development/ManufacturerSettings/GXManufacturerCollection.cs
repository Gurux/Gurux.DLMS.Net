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
using System.IO;
using System.Xml.Serialization;
using System.Xml;
using System.Globalization;
using System.Net;

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// Stores manufacturer definitions and loads or saves their settings files.
    /// </summary>
#if !WINDOWS_UWP
    [Serializable]
#endif
    public class GXManufacturerCollection : List<GXManufacturer>
    {
        /// <summary>
        /// Finds a manufacturer by its identification string.
        /// </summary>
        /// <param name="id">The manufacturer identification string to match, ignoring case.</param>
        /// <returns>The matching manufacturer, or null when the identification is not found.</returns>
        public GXManufacturer FindByIdentification(string id)
        {
            foreach (GXManufacturer it in this)
            {
                if (string.Compare(it.Identification, id, true) == 0)
                {
                    return it;
                }
            }
            return null;
        }
#if !WINDOWS_UWP

        /// <summary>
        /// Downloads the bytes at the specified address using TLS 1.2 and the configured system proxy.
        /// </summary>
        /// <param name="address">The URL from which to download data.</param>
        /// <returns>The downloaded response bytes.</returns>
        private static byte[] DownloadData(string address)
        {
#if NET5_0_OR_GREATER
            using (var handler = new System.Net.Http.HttpClientHandler())
            {
                IWebProxy proxy = WebRequest.GetSystemWebProxy();
                if (proxy != null && proxy.Credentials != null)
                {
                    handler.Proxy = proxy;
                }
                handler.SslProtocols = System.Security.Authentication.SslProtocols.Tls12;
                using (var client = new System.Net.Http.HttpClient(handler))
                {
                    return client.GetByteArrayAsync(address).GetAwaiter().GetResult();
                }
            }
#else
            using (WebClient client = new WebClient())
            {
                IWebProxy proxy = WebRequest.GetSystemWebProxy();
                if (proxy != null && proxy.Credentials != null)
                {
                    client.Proxy = proxy;
                }
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                return client.DownloadData(address);
            }
#endif
        }

        /// <summary>
        /// Builds the manufacturer settings index URL with a random query value to avoid cached responses.
        /// </summary>
        /// <returns>The manufacturer settings index URL.</returns>
        private static string GetDownloadPath()
        {
            return "https://www.gurux.fi/obis/files.xml" + "?random = " + new Random().Next().ToString();
        }

        /// <summary>
        /// Is this first run.
        /// </summary>
        /// <returns>True if manufacturer settings have not yet been installed; otherwise, false.</returns>
        public static bool IsFirstRun()
        {
            string path = Path.Combine(ObisCodesPath, "files.xml");
            if (!System.IO.Directory.Exists(ObisCodesPath))
            {
                System.IO.Directory.CreateDirectory(ObisCodesPath);
            }
            GXFileInfo.UpdateDirectorySecurity(ObisCodesPath);
            // Repair settings created by an administrator as well as new files.
            foreach (string file in Directory.GetFiles(ObisCodesPath, "*.obx"))
            {
                GXFileInfo.UpdateFileSecurity(file);
            }
            if (File.Exists(path))
            {
                GXFileInfo.UpdateFileSecurity(path);
            }
            if (!System.IO.File.Exists(path))
            {
                System.IO.FileStream stream = System.IO.File.Create(path);
                stream.Close();
                GXFileInfo.UpdateFileSecurity(path);
                return true;
            }
            return new FileInfo(path).Length == 0;
        }

        /// <summary>
        /// Check if there are any updates available in Gurux www server.
        /// </summary>
        /// <returns>Returns true if there are any updates available.</returns>
        public static bool IsUpdatesAvailable()
        {
            //Do not check updates while debugging.
            if (System.Diagnostics.Debugger.IsAttached)
            {
                return false;
            }
            string path = Path.Combine(ObisCodesPath, "files.xml");
            if (!System.IO.File.Exists(path))
            {
                return true;
            }

            System.Xml.XmlDocument xml = new System.Xml.XmlDocument();
            try
            {
                xml.Load(path);
                MemoryStream ms = new MemoryStream(DownloadData(GetDownloadPath()));
                ms.Flush();
                ms.Position = 0;
                System.Xml.XmlDocument downloadsXml = new System.Xml.XmlDocument();
                downloadsXml.Load(ms);
                //Find manufacturer setting and compare dates.
                foreach (System.Xml.XmlNode it in downloadsXml.ChildNodes[1].ChildNodes)
                {
                    bool updated = true;
                    foreach (System.Xml.XmlNode node in xml.ChildNodes[1].ChildNodes)
                    {
                        if (string.Compare(node.InnerText, it.InnerText, true) == 0)
                        {
                            if (DateTime.ParseExact(node.Attributes["Modified"].Value, "dd-MM-yyyy", null).Date == DateTime.ParseExact(it.Attributes["Modified"].Value, "dd-MM-yyyy", CultureInfo.CurrentCulture).Date)
                            {
                                updated = false;
                            }
                            break;
                        }
                    }
                    if (updated)
                    {
                        return true;
                    }
                }
            }
            catch
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Computes an MD5 checksum and formats it as hyphen-separated hexadecimal bytes.
        /// </summary>
        /// <param name="data">The bytes to checksum.</param>
        /// <returns>The MD5 checksum formatted as hyphen-separated hexadecimal bytes.</returns>
        static protected string GetMD5Hash(byte[] data)
        {
            byte[] buff;
            System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();
            buff = md5.ComputeHash(data);
            return BitConverter.ToString(buff);
        }


        /// <summary>
        /// Computes the MD5 checksum of a file as hyphen-separated hexadecimal bytes.
        /// </summary>
        /// <param name="fileName">The file to checksum.</param>
        /// <returns>The MD5 checksum formatted as hyphen-separated hexadecimal bytes.</returns>
        static protected string GetMD5HashFromFile(string fileName)
        {
            byte[] buff;
            using (FileStream file = new FileStream(fileName, FileMode.Open))
            {
                System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();
                buff = md5.ComputeHash(file);
                file.Close();
            }
            return BitConverter.ToString(buff);
        }

        /// <summary>
        /// Update manufacturer settings from the Gurux www server.
        /// </summary>
        /// <returns>Returns directory where backups are made. Return null if no backups are made.</returns>
        public static string UpdateManufactureSettings()
        {
            IsFirstRun();
            string backupPath = Path.Combine(ObisCodesPath, "backup");
            if (!System.IO.Directory.Exists(backupPath))
            {
                System.IO.Directory.CreateDirectory(backupPath);
            }
            backupPath = Path.Combine(backupPath, Guid.NewGuid().ToString());
            byte[] files = DownloadData(GetDownloadPath());
            if (files != null)
            {
                System.IO.File.WriteAllBytes(Path.Combine(ObisCodesPath, "files.xml"), files);
                Gurux.DLMS.ManufacturerSettings.GXFileInfo.UpdateFileSecurity(Path.Combine(ObisCodesPath, "files.xml"));
                // Put the byte array into a stream and rewind it to the beginning
                MemoryStream ms = new MemoryStream(files);
                ms.Flush();
                ms.Position = 0;
                XmlDocument xml = new XmlDocument();
                xml.Load(ms);
                bool backup = false;
                foreach (XmlNode it in xml.ChildNodes[1].ChildNodes)
                {
                    string path = Path.Combine(ObisCodesPath, it.InnerText);
                    byte[] data = DownloadData("https://www.gurux.fi/obis/" + it.InnerText + "?random = " + new Random().Next().ToString());
                    //Make backup if file exists or content has change.
                    if (System.IO.File.Exists(path) && GetMD5Hash(data) != GetMD5HashFromFile(path))
                    {
                        if (!System.IO.Directory.Exists(backupPath))
                        {
                            System.IO.Directory.CreateDirectory(backupPath);
                        }
                        backup = true;
                        System.IO.File.Copy(path, Path.Combine(backupPath, it.InnerText));
                    }
                    System.IO.File.WriteAllBytes(path, data);
                    Gurux.DLMS.ManufacturerSettings.GXFileInfo.UpdateFileSecurity(path);
                }
                if (backup)
                {
                    return backupPath;
                }
            }
            return null;
        }
#endif

        /// <summary>
        /// Gets the directory containing manufacturer OBIS code settings.
        /// </summary>
        public static string ObisCodesPath
        {
            get
            {
                string path = string.Empty;
#if WINDOWS_UWP
                path = "OBIS";
#else
                if (Environment.OSVersion.Platform == PlatformID.Unix)
                {
                    path = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
                    path = Path.Combine(path, ".Gurux");
                }
                else
                {
                    //Vista: C:\ProgramData
                    //XP: c:\Program Files\Common Files
                    //XP = 5.1 & Vista = 6.0
                    if (Environment.OSVersion.Version.Major >= 6)
                    {
                        path = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                    }
                    else
                    {
                        path = Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles);
                    }
                    path = Path.Combine(path, "Gurux");
                }
                path = Path.Combine(path, "OBIS");
#endif
                return path;
            }
        }

        /// <summary>
        /// Loads manufacturer definitions from the settings directory into the supplied collection.
        /// </summary>
        /// <param name="Manufacturers">The collection that receives the loaded manufacturer definitions.</param>
        public static void ReadManufacturerSettings(GXManufacturerCollection Manufacturers)
        {
            ReadManufacturerSettings(Manufacturers, ObisCodesPath);
        }

        /// <summary>
        /// Loads manufacturer definitions from the settings directory into the supplied collection.
        /// </summary>
        /// <param name="Manufacturers">The collection that receives the loaded manufacturer definitions.</param>
        /// <param name="path">The directory containing manufacturer settings files.</param>
        public static void ReadManufacturerSettings(GXManufacturerCollection Manufacturers, String path)
        {
            Manufacturers.Clear();
            if (Directory.Exists(path))
            {
                Type[] extraTypes = new Type[] { typeof(GXManufacturerCollection), typeof(GXManufacturer), typeof(GXObisCodeCollection), typeof(GXObisCode), typeof(GXObisValueItem), typeof(GXObisValueItemCollection), typeof(GXDLMSAttribute), typeof(GXAttributeCollection) };
                XmlSerializer x = new XmlSerializer(typeof(GXManufacturer), extraTypes);
                foreach (string it in Directory.GetFiles(path, "*.obx"))
                {
                    using (Stream stream = File.Open(it, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        using (TextReader reader = new StreamReader(stream))
                        {
                            try
                            {
                                GXManufacturer man = (GXManufacturer)x.Deserialize(reader);
                                Manufacturers.Add(man);
                            }
                            catch (Exception Ex)
                            {
                                System.Diagnostics.Debug.WriteLine(Ex.Message);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Saves modified manufacturer definitions to the settings directory.
        /// </summary>
        public void WriteManufacturerSettings()
        {
            WriteManufacturerSettings(ObisCodesPath);
        }

        /// <summary>
        /// Saves modified manufacturer definitions to the settings directory.
        /// </summary>
        /// <param name="directory">The destination directory for manufacturer settings files.</param>
        public void WriteManufacturerSettings(string directory)
        {
            //Do not save empty list.
            if (this.Count != 0)
            {
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                GXFileInfo.UpdateDirectorySecurity(directory);
                Type[] extraTypes = new Type[] { typeof(GXManufacturerCollection), typeof(GXManufacturer), typeof(GXObisCodeCollection), typeof(GXObisCode), typeof(GXObisValueItem), typeof(GXObisValueItemCollection), typeof(GXDLMSAttribute), typeof(GXAttributeCollection) };
                XmlSerializer x = new XmlSerializer(typeof(GXManufacturer), extraTypes);
                foreach (GXManufacturer it in this)
                {
                    string name = it.Identification.ToLower();
                    string path = Path.Combine(directory, name) + ".obx";
                    if (it.Identification == "AUX")
                    {
                        path = Path.Combine(directory, "_" + name) + ".obx";
                    }
                    else if (it.Identification == "CON")
                    {
                        path = Path.Combine(directory, "_" + name) + ".obx";
                    }
                    if (!it.Removed)
                    {
                        if (File.Exists(path))
                        {
                            GXFileInfo.UpdateFileSecurity(path);
                        }
                        using (Stream stream = File.Open(path, FileMode.Create))
                        {
                            GXFileInfo.UpdateFileSecurity(path);
                            using (TextWriter writer = new StreamWriter(stream))
                            {
                                x.Serialize(writer, it);
                            }
                        }
                    }
                    else
                    {
                        File.Delete(path);
                    }
                }
            }
        }
    }
}
