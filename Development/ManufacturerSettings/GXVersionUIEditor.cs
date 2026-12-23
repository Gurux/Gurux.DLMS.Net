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
using Gurux.DLMS.Objects;
using System;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// User can select correct COSEM object version.
    /// </summary>
    public class GXVersionUIEditor : UITypeEditor
    {
        System.Windows.Forms.Design.IWindowsFormsEditorService m_EdSvc = null;

        /// <summary>
        /// Shows editor dlg.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>The drop-down editor style.</returns>
        public override UITypeEditorEditStyle GetEditStyle(System.ComponentModel.ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.DropDown;
        }

        /// <summary>
        /// Overrides the method used to provide basic behaviour for selecting editor.
        /// Shows our custom control for editing the value.
        /// </summary>
        /// <param name="context">The context of the editing control</param>
        /// <param name="provider">A valid service provider</param>
        /// <param name="value">The current value of the object to edit</param>
        /// <returns>The new value of the object</returns>
        public override object EditValue(System.ComponentModel.ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            if (context == null || context.Instance == null || provider == null)
            {
                return base.EditValue(context, provider, value);
            }
            GXObisCode item = context.Instance as GXObisCode;
            if (item == null)
            {
                return base.EditValue(context, provider, value);
            }
            if ((m_EdSvc = (System.Windows.Forms.Design.IWindowsFormsEditorService)provider.GetService(typeof(System.Windows.Forms.Design.IWindowsFormsEditorService))) == null)
            {
                return value;
            }
            ListBox lb = new ListBox();
            GXDLMSObject target = GXDLMSClient.CreateObject(item.ObjectType);
            if (target != null)
            {
                for (int pos = 0; pos != 1 + (target as IGXDLMSBase).GetMaxSupportedVersion(); ++pos)
                {
                    lb.Items.Add(pos);
                }
                lb.SelectedItem = item.Version;
            }
            else
            {
                lb.Items.Add(0);
                lb.SelectedIndex = 0;
            }
#if !NET6_0
            lb.SelectionMode = SelectionMode.One;
#endif
            lb.SelectedValueChanged += OnListBoxSelectedValueChanged;
            m_EdSvc.DropDownControl(lb);
            if(lb.SelectedItem == null)
            {
                return value;
            }
            return lb.SelectedItem;
        }
        /// <summary>
        /// Closes the version selection drop-down when the selection changes.
        /// </summary>
        /// <param name="sender">The control that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        private void OnListBoxSelectedValueChanged(object sender, EventArgs e)
        {
            // close the drop down as soon as something is clicked
            m_EdSvc.CloseDropDown();
        }
    }
}
