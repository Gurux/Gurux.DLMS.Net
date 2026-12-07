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
using System.Windows.Forms;

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>Provides a dialog for editing XML text.</summary>
    public partial class GXXmlEditor : Form
    {
        /// <summary>Initializes the XML editor with the supplied XML text.</summary>
        /// <param name="value">The initial XML text.</param>
        public GXXmlEditor(string value)
        {
            InitializeComponent();
            ValueTb.Text = value;
        }

        /// <summary>Gets the XML text accepted by the editor.</summary>
        public string Value
        {
            get;
            private set;
        }

        /// <summary>
        /// Accepts the XML text entered in the editor and displays any error that prevents acceptance.
        /// </summary>
        /// <param name="sender">The control that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        private void OKBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Value = ValueTb.Text;
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.None;
            }
        }
    }
}