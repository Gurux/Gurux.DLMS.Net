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
using System.Collections.Generic;
namespace Gurux.DLMS.Internal
{
    /// <summary>
    /// This class is used to calculate SN.
    /// </summary>
    internal class SerialnumberCounter
    {
        /// <summary>
        /// Splits a serial-number formula into operands and arithmetic operators.
        /// </summary>
        /// <param name="expressions">The normalized arithmetic formula to tokenize.</param>
        /// <returns>The ordered operands and arithmetic operator tokens.</returns>
        private static List<string> GetValues(string expressions)
        {
            List<string> values = new List<string>();
            int last = 0, index = 0;
            foreach(char ch in expressions)
            {
                switch (ch)
                {
                    case '%':
                    case '+':
                    case '-':
                    case '*':
                    case '/':
                    {
                        values.Add(expressions.Substring(last, index - last));
                        values.Add(ch.ToString());
                        last = index + 1;
                    }
                    break;
                    default:
                    break;
                }
                ++index;
            }
            if (index != last)
            {
                values.Add(expressions.Substring(last, index - last));
            }
            return values;
        }

        /// <summary>
        /// Resolves a formula operand as the device serial number or an integer literal.
        /// </summary>
        /// <param name="value">The value to convert or append.</param>
        /// <param name="sn">The serial number substituted for the sn operand.</param>
        /// <returns>The serial number for the sn operand, or the parsed integer literal.</returns>
        static long GetValue(string value, long sn)
        {
            if (value == "sn")
            {
                return sn;
            }
            return long.Parse(value);
        }

        /// <summary>
        /// Evaluates a formula containing integer operands, arithmetic operators and the sn serial-number placeholder.
        /// </summary>
        /// <param name="sn">Serial number</param>
        /// <param name="formula">The serial-number formula to evaluate.</param>
        /// <returns>The numeric result obtained by evaluating the serial-number formula.</returns>
        public static long Count(long sn, string formula)
        {
            List<string> values = GetValues(FormatString(formula));
            if (values.Count % 2 == 0)
            {
                throw new ArgumentException("Invalid serial number formula.");
            }
            long total = 0;
            long value = GetValue(values[0], sn);
            for (int index = 1; index != values.Count; index += 2)
            {
                if (values[index + 1] == "sn")
                {
                    total += value;
                    value = 0;
                }
                switch (values[index])
                {
                    case "%":
                        value = value % GetValue(values[index + 1], sn);
                        break;
                    case "+":
                        value = value + GetValue(values[index + 1], sn);
                        break;
                    case "-":
                        value = value - GetValue(values[index + 1], sn);
                        break;
                    case "*":
                        value = value * GetValue(values[index + 1], sn);
                        break;
                    case "/":
                        value = value / GetValue(values[index + 1], sn);
                        break;
                    default:
                        throw new ArgumentException("Invalid serial number formula.");
                }
            }
            total += value;
            return total;
        }

        /// <summary>
        /// Produce formatted string by the given math expression.
        /// </summary>
        /// <param name="expression">Unformatted math expression.</param>
        /// <returns>Formatted math expression.</returns>
        private static string FormatString(string expression)
        {
            if (string.IsNullOrEmpty(expression))
            {
                throw new ArgumentNullException("Expression is null or empty");
            }

            StringBuilder sb = new StringBuilder();
            foreach (char ch in expression)
            {
                if (ch == '(' || ch == ')')
                {
                    throw new ArgumentException("Invalid serial number formula.");
                }
                if (Char.IsWhiteSpace(ch))
                {
                    continue;
                }
                else if (Char.IsUpper(ch))
                {
                    sb.Append(Char.ToLower(ch));
                }
                else
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }        
    }
}
