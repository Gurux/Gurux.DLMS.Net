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
using System.IO;
#if !__MOBILE__ && !WINDOWS_UWP && (NETFRAMEWORK || NET5_0_OR_GREATER)
using System.Security.AccessControl;
using System.Security.Principal;
#endif

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// Provides file access permissions and Windows process security helpers.
    /// </summary>
    class GXFileInfo
    {
        /// <summary>Grants local Users Modify access to a directory and its descendants on Windows.</summary>
        /// <param name="path">Directory to update.</param>
        public static void UpdateDirectorySecurity(string path)
        {
#if !__MOBILE__ && !WINDOWS_UWP && (NETFRAMEWORK || NET5_0_OR_GREATER)
#if NET5_0_OR_GREATER
            if (!OperatingSystem.IsWindows())
#else
            if (Environment.OSVersion.Platform != PlatformID.Win32NT)
#endif
            {
                return;
            }
            DirectoryInfo directory = new DirectoryInfo(path);
            DirectorySecurity security = directory.GetAccessControl(AccessControlSections.Access);
            if (UpdateSecurity(security, true))
            {
                directory.SetAccessControl(security);
            }
#endif
        }

        /// <summary>Grants local Users Modify access to a file on Windows, including existing files.</summary>
        /// <param name="filePath">File to update.</param>
        public static void UpdateFileSecurity(string filePath)
        {
#if !__MOBILE__ && !WINDOWS_UWP && (NETFRAMEWORK || NET5_0_OR_GREATER)
#if NET5_0_OR_GREATER
            if (!OperatingSystem.IsWindows())
#else
            if (Environment.OSVersion.Platform != PlatformID.Win32NT)
#endif
            {
                return;
            }
            FileInfo file = new FileInfo(filePath);
            FileSecurity security = file.GetAccessControl(AccessControlSections.Access);
            if (UpdateSecurity(security, false))
            {
                file.SetAccessControl(security);
            }
#endif
        }

#if !__MOBILE__ && !WINDOWS_UWP && (NETFRAMEWORK || NET5_0_OR_GREATER)
        /// <summary>Replaces the legacy broad access grant with local Users Modify access when necessary.</summary>
        /// <param name="security">The file or directory access control rules to update.</param>
        /// <param name="directory">True to apply inheritance to descendant files and directories.</param>
        /// <returns>True when the access rules were changed; otherwise, false.</returns>
#if NET5_0_OR_GREATER
        [System.Runtime.Versioning.SupportedOSPlatform("windows")]
#endif
        private static bool UpdateSecurity(FileSystemSecurity security, bool directory)
        {
            SecurityIdentifier users = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);
            SecurityIdentifier everyone = new SecurityIdentifier(WellKnownSidType.WorldSid, null);
            InheritanceFlags inheritance = directory
                ? InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit
                : InheritanceFlags.None;
            bool hasModify = false;
            bool changed = false;
            foreach (FileSystemAccessRule rule in security.GetAccessRules(true, true, typeof(SecurityIdentifier)))
            {
                if (rule.AccessControlType != AccessControlType.Allow)
                {
                    continue;
                }
                // Replace only the explicit broad grant made by the previous implementation.
                if (!rule.IsInherited && rule.IdentityReference.Equals(everyone) &&
                    rule.FileSystemRights == FileSystemRights.FullControl &&
                    rule.InheritanceFlags == inheritance &&
                    (rule.PropagationFlags == PropagationFlags.None ||
                     rule.PropagationFlags == PropagationFlags.NoPropagateInherit))
                {
                    security.RemoveAccessRuleSpecific(rule);
                    changed = true;
                }
                if (rule.IdentityReference.Equals(users) &&
                    (rule.FileSystemRights & FileSystemRights.Modify) == FileSystemRights.Modify &&
                    (rule.InheritanceFlags & inheritance) == inheritance &&
                    rule.PropagationFlags == PropagationFlags.None)
                {
                    hasModify = true;
                }
            }
            if (!hasModify)
            {
                security.AddAccessRule(new FileSystemAccessRule(users, FileSystemRights.Modify,
                    inheritance, PropagationFlags.None, AccessControlType.Allow));
                changed = true;
            }
            return changed;
        }
#endif
    }
}
