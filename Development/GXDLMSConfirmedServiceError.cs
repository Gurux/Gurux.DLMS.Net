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

using System;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS
{
    /// <summary>
    /// Reports a confirmed DLMS service error, including its service category and error value.
    /// </summary>
    /// <remarks>
    /// https://www.gurux.fi/Gurux.DLMS.ErrorCodes
    /// </remarks>
    public class GXDLMSConfirmedServiceError : Exception
    {
        /// <summary>
        /// Initializes an exception describing a confirmed service error reported by the device.
        /// </summary>
        /// <param name="service">The confirmed service that reported the error.</param>
        /// <param name="type">The category used to interpret the service error value.</param>
        /// <param name="value">The category-specific service error value reported by the device.</param>
        internal GXDLMSConfirmedServiceError(ConfirmedServiceError service, ServiceError type, byte value)
            : base("ServiceError " + GetConfirmedServiceError(service) + " exception. " + GetServiceError(type) + " " + GetServiceErrorValue(type, value))
        {
            ConfirmedServiceError = service;
            ServiceError = type;
            ServiceErrorValue = value;
            HelpLink = " https://www.gurux.fi/Gurux.DLMS.ErrorCodes";
        }


        /// <summary>
        /// Returns the description of a confirmed service error category.
        /// </summary>
        /// <returns>The error category description, or an empty string for an unrecognized category.</returns>
        /// <param name="stateError">The confirmed service category to describe.</param>
        private static string GetConfirmedServiceError(ConfirmedServiceError stateError)
        {
            switch (stateError)
            {
                case ConfirmedServiceError.InitiateError:
                    return "Initiate Error";
                case ConfirmedServiceError.Read:
                    return "Read";
                case ConfirmedServiceError.Write:
                    return "Write";
                default:
                    break;
            }
            return string.Empty;
        }

        /// <summary>
        /// Returns the description of a DLMS service error category.
        /// </summary>
        /// <returns>The service category description, or an empty string for an unrecognized category.</returns>
        /// <param name="error">The service error category used to interpret the error.</param>
        internal static string GetServiceError(ServiceError error)
        {
            switch (error)
            {
                case ServiceError.ApplicationReference:
                    return "ApplicationReference";
                case ServiceError.HardwareResource:
                    return "HardwareResource";
                case ServiceError.VdeStateError:
                    return "VdeStateError";
                case ServiceError.Service:
                    return "Service";
                case ServiceError.Definition:
                    return "Definition";
                case ServiceError.Access:
                    return "Access";
                case ServiceError.Initiate:
                    return "Initiate";
                case ServiceError.LoadDataSet:
                    return "Load data set";
                case ServiceError.Task:
                    return "Task";
                case ServiceError.OtherError:
                    return "Other Error";
                default:
                    break;
            }
            return string.Empty;
        }

        /// <summary>
        /// Returns the description of an error value within its service error category.
        /// </summary>
        /// <returns>The error value description for the specified category, or an empty string if unavailable.</returns>
        /// <param name="error">The service error category used to interpret the error.</param>
        /// <param name="value">The category-specific service error value reported by the device.</param>
        private static string GetServiceErrorValue(ServiceError error, byte value)
        {
            switch (error)
            {
                case ServiceError.ApplicationReference:
                    return ((ApplicationReference)value).ToString();
                case ServiceError.HardwareResource:
                    return ((HardwareResource)value).ToString();
                case ServiceError.VdeStateError:
                    return ((VdeStateError)value).ToString();
                case ServiceError.Service:
                    return ((Service)value).ToString();
                case ServiceError.Definition:
                    return ((Definition)value).ToString();
                case ServiceError.Access:
                    return ((Access)value).ToString();
                case ServiceError.Initiate:
                    return ((Initiate)value).ToString();
                case ServiceError.LoadDataSet:
                    return ((LoadDataSet)value).ToString();
                case ServiceError.Task:
                    return ((Task)value).ToString();
                case ServiceError.OtherError:
                    return value.ToString();
                default:
                    break;
            }
            return string.Empty;
        }

        /// <summary>
        /// Gets the confirmed service that reported the error.
        /// </summary>
        public ConfirmedServiceError ConfirmedServiceError
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the category used to interpret the service error value.
        /// </summary>
        public ServiceError ServiceError
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the category-specific service error value reported by the device.
        /// </summary>
        public byte ServiceErrorValue
        {
            get;
            private set;
        }
    }
}
