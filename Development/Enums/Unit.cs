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

using System.Xml.Serialization;

namespace Gurux.DLMS.Enums
{
    /// <summary>
    /// Identifies the unit in a COSEM scaler-unit structure. Apply the separate scaler as value multiplied by 10 to the power of scaler; the unit code itself is not a multiplier.
    /// </summary>
    /// <remarks>
    /// Engineering value = raw value * 10^scaler. For example, raw 12345 with scaler -2 and ActiveEnergy represents 123.45 Wh. Codes 0 and 255 are distinct protocol values; do not silently substitute one for the other.
    /// </remarks>
    public enum Unit : int
    {
        /// <summary>
        /// No unit is specified by unit code 0.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 0 (0x00).
        /// </remarks>
        [XmlEnum("0")]
        None = 0,

        /// <summary>
        /// Time interval in years.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 1 (0x01).
        /// </remarks>
        [XmlEnum("1")]
        Year = 1,

        /// <summary>
        /// Time interval in months.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 2 (0x02).
        /// </remarks>
        [XmlEnum("2")]
        Month,

        /// <summary>
        /// Time interval in weeks.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 3 (0x03).
        /// </remarks>
        [XmlEnum("3")]
        Week,

        /// <summary>
        /// Time interval in days.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 4 (0x04).
        /// </remarks>
        [XmlEnum("4")]
        Day,

        /// <summary>
        /// Time interval in hours (h).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 5 (0x05).
        /// </remarks>
        [XmlEnum("5")]
        Hour,

        /// <summary>
        /// Time interval in minutes (min).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 6 (0x06).
        /// </remarks>
        [XmlEnum("6")]
        Minute,

        /// <summary>
        /// Time interval in seconds (s).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 7 (0x07).
        /// </remarks>
        [XmlEnum("7")]
        Second,

        /// <summary>
        /// Phase angle in degrees, with 180 degrees equal to pi radians.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 8 (0x08).
        /// </remarks>
        [XmlEnum("8")]
        PhaseAngleDegree,

        /// <summary>
        /// Temperature in degrees Celsius (deg C).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 9 (0x09).
        /// </remarks>
        [XmlEnum("9")]
        Temperature,

        /// <summary>
        /// Amount in the locally defined currency.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 10 (0x0A).
        /// </remarks>
        [XmlEnum("10")]
        LocalCurrency,

        /// <summary>
        /// Length in metres (m).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 11 (0x0B).
        /// </remarks>
        [XmlEnum("11")]
        Length,

        /// <summary>
        /// Speed in metres per second (m/s).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 12 (0x0C).
        /// </remarks>
        [XmlEnum("12")]
        Speed,

        /// <summary>
        /// Volume in cubic metres (m3).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 13 (0x0D).
        /// </remarks>
        [XmlEnum("13")]
        VolumeCubicMeter,

        /// <summary>
        /// Volume corrected to reference conditions, in cubic metres (m3).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 14 (0x0E).
        /// </remarks>
        [XmlEnum("14")]
        CorrectedVolume,

        /// <summary>
        /// Volume flow in cubic metres per hour (m3/h).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 15 (0x0F).
        /// </remarks>
        [XmlEnum("15")]
        VolumeFluxHour,

        /// <summary>
        /// Volume flow corrected to reference conditions, in cubic metres per hour (m3/h).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 16 (0x10).
        /// </remarks>
        [XmlEnum("16")]
        CorrectedVolumeFluxHour,

        /// <summary>
        /// Volume flow in cubic metres per day (m3/day).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 17 (0x11).
        /// </remarks>
        [XmlEnum("17")]
        VolumeFluxDay,

        /// <summary>
        /// Volume flow corrected to reference conditions, in cubic metres per day (m3/day).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 18 (0x12).
        /// </remarks>
        [XmlEnum("18")]
        CorrectedVolumeFluxDay,

        /// <summary>
        /// Volume in litres (L); one litre is 0.001 cubic metres.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 19 (0x13).
        /// </remarks>
        [XmlEnum("19")]
        VolumeLiter,

        /// <summary>
        /// Mass in kilograms (kg).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 20 (0x14).
        /// </remarks>
        [XmlEnum("20")]
        MassKg,

        /// <summary>
        /// Force in newtons (N).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 21 (0x15).
        /// </remarks>
        [XmlEnum("21")]
        Force,

        /// <summary>
        /// Energy in newton metres (N m), equivalent to joules.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 22 (0x16).
        /// </remarks>
        [XmlEnum("22")]
        Energy,

        /// <summary>
        /// Pressure in pascals (Pa), equivalent to newtons per square metre.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 23 (0x17).
        /// </remarks>
        [XmlEnum("23")]
        PressurePascal,

        /// <summary>
        /// Pressure in bar; one bar is 100,000 pascals.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 24 (0x18).
        /// </remarks>
        [XmlEnum("24")]
        PressureBar,

        /// <summary>
        /// Energy in joules (J), equivalent to watt seconds.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 25 (0x19).
        /// </remarks>
        [XmlEnum("25")]
        EnergyJoule,

        /// <summary>
        /// Thermal power in joules per hour (J/h).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 26 (0x1A).
        /// </remarks>
        [XmlEnum("26")]
        ThermalPower,

        /// <summary>
        /// Active power in watts (W), equivalent to joules per second.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 27 (0x1B).
        /// </remarks>
        [XmlEnum("27")]
        ActivePower,

        /// <summary>
        /// Apparent power in volt-amperes (VA).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 28 (0x1C).
        /// </remarks>
        [XmlEnum("28")]
        ApparentPower,

        /// <summary>
        /// Reactive power in vars (var).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 29 (0x1D).
        /// </remarks>
        [XmlEnum("29")]
        ReactivePower,

        /// <summary>
        /// Active energy in watt-hours (Wh).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 30 (0x1E).
        /// </remarks>
        [XmlEnum("30")]
        ActiveEnergy,

        /// <summary>
        /// Apparent energy in volt-ampere-hours (VAh).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 31 (0x1F).
        /// </remarks>
        [XmlEnum("31")]
        ApparentEnergy,

        /// <summary>
        /// Reactive energy in var-hours (varh).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 32 (0x20).
        /// </remarks>
        [XmlEnum("32")]
        ReactiveEnergy,

        /// <summary>
        /// Electric current in amperes (A).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 33 (0x21).
        /// </remarks>
        [XmlEnum("33")]
        Current,

        /// <summary>
        /// Electric charge in coulombs (C), equivalent to ampere seconds.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 34 (0x22).
        /// </remarks>
        [XmlEnum("34")]
        ElectricalCharge,

        /// <summary>
        /// Electric potential difference in volts (V).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 35 (0x23).
        /// </remarks>
        [XmlEnum("35")]
        Voltage,

        /// <summary>
        /// Electric field strength in volts per metre (V/m).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 36 (0x24).
        /// </remarks>
        [XmlEnum("36")]
        ElectricalFieldStrength,

        /// <summary>
        /// Capacitance in farads (F), equivalent to coulombs per volt.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 37 (0x25).
        /// </remarks>
        [XmlEnum("37")]
        Capacity,

        /// <summary>
        /// Electrical resistance in ohms, equivalent to volts per ampere.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 38 (0x26).
        /// </remarks>
        [XmlEnum("38")]
        Resistance,

        /// <summary>
        /// Electrical resistivity in ohm metres.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 39 (0x27).
        /// </remarks>
        [XmlEnum("39")]
        Resistivity,

        /// <summary>
        /// Magnetic flux in webers (Wb), equivalent to volt seconds.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 40 (0x28).
        /// </remarks>
        [XmlEnum("40")]
        MagneticFlux,

        /// <summary>
        /// Magnetic flux density in teslas (T), equivalent to webers per square metre.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 41 (0x29).
        /// </remarks>
        [XmlEnum("41")]
        Induction,

        /// <summary>
        /// Magnetic field strength in amperes per metre (A/m).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 42 (0x2A).
        /// </remarks>
        [XmlEnum("42")]
        Magnetic,

        /// <summary>
        /// Inductance in henries (H), equivalent to webers per ampere.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 43 (0x2B).
        /// </remarks>
        [XmlEnum("43")]
        Inductivity,

        /// <summary>
        /// Frequency in hertz (Hz), equivalent to cycles per second.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 44 (0x2C).
        /// </remarks>
        [XmlEnum("44")]
        Frequency,

        /// <summary>
        /// Active-energy meter constant or pulse value in reciprocal watt-hours (1/Wh).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 45 (0x2D).
        /// </remarks>
        [XmlEnum("45")]
        Active,

        /// <summary>
        /// Reactive-energy meter constant or pulse value in reciprocal var-hours (1/varh).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 46 (0x2E).
        /// </remarks>
        [XmlEnum("46")]
        Reactive,

        /// <summary>
        /// Apparent-energy meter constant or pulse value in reciprocal volt-ampere-hours (1/VAh).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 47 (0x2F).
        /// </remarks>
        [XmlEnum("47")]
        Apparent,

        /// <summary>
        /// Integrated squared voltage in volt-squared hours (V2h).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 48 (0x30).
        /// </remarks>
        [XmlEnum("48")]
        V260,

        /// <summary>
        /// Integrated squared current in ampere-squared hours (A2h).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 49 (0x31).
        /// </remarks>
        [XmlEnum("49")]
        A260,

        /// <summary>
        /// Mass flow in kilograms per second (kg/s).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 50 (0x32).
        /// </remarks>
        [XmlEnum("50")]
        MassKgPerSecond,

        /// <summary>
        /// Electrical conductance in siemens (S), equivalent to reciprocal ohms.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 51 (0x33).
        /// </remarks>
        [XmlEnum("51")]
        Conductance,

        /// <summary>
        /// Thermodynamic temperature in kelvins (K).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 52 (0x34).
        /// </remarks>
        [XmlEnum("52")]
        Kelvin,

        /// <summary>
        /// Meter constant or pulse value in reciprocal volt-squared hours (1/V2h).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 53 (0x35).
        /// </remarks>
        [XmlEnum("53")]
        RU2h,

        /// <summary>
        /// Meter constant or pulse value in reciprocal ampere-squared hours (1/A2h).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 54 (0x36).
        /// </remarks>
        [XmlEnum("54")]
        RI2h,

        /// <summary>
        /// Volume meter constant or pulse value in reciprocal cubic metres (1/m3).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 55 (0x37).
        /// </remarks>
        [XmlEnum("55")]
        CubicMeterRV,

        /// <summary>
        /// Ratio expressed as a percentage (%).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 56 (0x38).
        /// </remarks>
        [XmlEnum("56")]
        Percentage,
        // Ah ampere-hours 
        /// <summary>
        /// Electric charge in ampere-hours (Ah).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 57 (0x39).
        /// </remarks>
        [XmlEnum("57")]
        AmpereHour,

        /// <summary>
        /// Energy per volume in watt-hours per cubic metre (Wh/m3).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 60 (0x3C).
        /// </remarks>
        [XmlEnum("60")]
        EnergyPerVolume = 60,

        /// <summary>
        /// Calorific value or Wobbe index in joules per cubic metre (J/m3).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 61 (0x3D).
        /// </remarks>
        [XmlEnum("61")]
        Wobbe = 61,

        /// <summary>
        /// Molar fraction of a gas component expressed in mole percent (mol %).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 62 (0x3E).
        /// </remarks>
        [XmlEnum("62")]
        MolePercent = 62,

        /// <summary>
        /// Mass density in grams per cubic metre (g/m3).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 63 (0x3F).
        /// </remarks>
        [XmlEnum("63")]
        MassDensity = 63,

        /// <summary>
        /// Dynamic viscosity in pascal seconds (Pa s).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 64 (0x40).
        /// </remarks>
        [XmlEnum("64")]
        PascalSecond = 64,

        /// <summary>
        /// Specific energy in joules per kilogram (J/kg).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 65 (0x41).
        /// </remarks>
        [XmlEnum("65")]
        JouleKilogram = 65,

        /// <summary>
        /// Pressure in gram-force per square centimetre.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 66 (0x42).
        /// </remarks>
        [XmlEnum("66")]
        PressureGramPerSquareCentimeter = 66,

        /// <summary>
        /// Pressure in standard atmospheres (atm).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 67 (0x43).
        /// </remarks>
        [XmlEnum("67")]
        PressureAtmosphere = 67,

        /// <summary>
        /// Signal power in decibels relative to one milliwatt (dBm).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 70 (0x46).
        /// </remarks>
        [XmlEnum("70")]
        SignalStrengthMilliWatt = 70,

        /// <summary>
        /// Signal voltage in decibels relative to one microvolt (dB microvolt).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 71 (0x47).
        /// </remarks>
        [XmlEnum("71")]
        SignalStrengthMicroVolt = 71,

        /// <summary>
        /// Logarithmic ratio in decibels (dB); the reference quantity is defined by the measured value.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 72 (0x48).
        /// </remarks>
        [XmlEnum("72")]
        dB = 72,

        /// <summary>
        /// Length in inches (in).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 128 (0x80).
        /// </remarks>
        [XmlEnum("128")]
        Inch = 128,

        /// <summary>
        /// Length in feet (ft).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 129 (0x81).
        /// </remarks>
        [XmlEnum("129")]
        Foot = 129,

        /// <summary>
        /// Mass in pounds (lb).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 130 (0x82).
        /// </remarks>
        [XmlEnum("130")]
        Pound = 130,

        /// <summary>
        /// Temperature in degrees Fahrenheit (deg F).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 131 (0x83).
        /// </remarks>
        [XmlEnum("131")]
        Fahrenheit = 131,

        /// <summary>
        /// Absolute temperature in degrees Rankine (deg R).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 132 (0x84).
        /// </remarks>
        [XmlEnum("132")]
        Rankine = 132,

        /// <summary>
        /// Area in square inches (in2).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 133 (0x85).
        /// </remarks>
        [XmlEnum("133")]
        SquareInch = 133,

        /// <summary>
        /// Area in square feet (ft2).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 134 (0x86).
        /// </remarks>
        [XmlEnum("134")]
        SquareFoot = 134,

        /// <summary>
        /// Area in acres.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 135 (0x87).
        /// </remarks>
        [XmlEnum("135")]
        Acre = 135,

        /// <summary>
        /// Volume in cubic inches (in3).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 136 (0x88).
        /// </remarks>
        [XmlEnum("136")]
        CubicInch = 136,

        /// <summary>
        /// Volume in cubic feet (ft3).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 137 (0x89).
        /// </remarks>
        [XmlEnum("137")]
        CubicFoot = 137,

        /// <summary>
        /// Volume in acre-feet.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 138 (0x8A).
        /// </remarks>
        [XmlEnum("138")]
        AcreFoot = 138,

        /// <summary>
        /// Volume in imperial gallons.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 139 (0x8B).
        /// </remarks>
        [XmlEnum("139")]
        GallonImperial = 139,

        /// <summary>
        /// Volume in US gallons.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 140 (0x8C).
        /// </remarks>
        [XmlEnum("140")]
        GallonUS = 140,

        /// <summary>
        /// Force in pounds-force (lbf).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 141 (0x8D).
        /// </remarks>
        [XmlEnum("141")]
        PoundForce = 141,

        /// <summary>
        /// Pressure in pounds-force per square inch (psi).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 142 (0x8E).
        /// </remarks>
        [XmlEnum("142")]
        PoundForcePerSquareInch = 142,

        /// <summary>
        /// Mass density in pounds per cubic foot (lb/ft3).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 143 (0x8F).
        /// </remarks>
        [XmlEnum("143")]
        PoundPerCubicFoot = 143,

        /// <summary>
        /// Dynamic viscosity in pounds per foot second (lb/(ft s)).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 144 (0x90).
        /// </remarks>
        [XmlEnum("144")]
        PoundPerFootSecond = 144,

        /// <summary>
        /// Kinematic viscosity in square feet per second (ft2/s).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 145 (0x91).
        /// </remarks>
        [XmlEnum("145")]
        SquareFootPerSecond = 145,

        /// <summary>
        /// Energy in British thermal units (Btu).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 146 (0x92).
        /// </remarks>
        [XmlEnum("146")]
        BritishThermalUnit = 146,

        /// <summary>
        /// Energy in European therms.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 147 (0x93).
        /// </remarks>
        [XmlEnum("147")]
        ThermEU = 147,

        /// <summary>
        /// Energy in US therms.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 148 (0x94).
        /// </remarks>
        [XmlEnum("148")]
        ThermUS = 148,

        /// <summary>
        /// Specific energy in British thermal units per pound (Btu/lb).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 149 (0x95).
        /// </remarks>
        [XmlEnum("149")]
        BritishThermalUnitPerPound = 149,

        /// <summary>
        /// Energy per volume in British thermal units per cubic foot (Btu/ft3).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 150 (0x96).
        /// </remarks>
        [XmlEnum("150")]
        BritishThermalUnitPerCubicFoot = 150,

        /// <summary>
        /// Volume expressed in cubic feet, using COSEM unit code 151.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 151 (0x97).
        /// </remarks>
        [XmlEnum("151")]
        CubicFeet = 151,

        /// <summary>
        /// Speed in feet per second (ft/s).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 152 (0x98).
        /// </remarks>
        [XmlEnum("152")]
        FootPerSecond = 152,

        /// <summary>
        /// Volume flow in cubic feet per second.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 153 (0x99).
        /// </remarks>
        [XmlEnum("153")]
        CubicFootPerSecond = 153,

        /// <summary>
        /// Volume flow in cubic feet per minute.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 154 (0x9A).
        /// </remarks>
        [XmlEnum("154")]
        CubicFootPerMin = 154,

        /// <summary>
        /// Volume flow in cubic feet per hour.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 155 (0x9B).
        /// </remarks>
        [XmlEnum("155")]
        CubicFootPerHour = 155,

        /// <summary>
        /// Volume flow in cubic feet per day.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 156 (0x9C).
        /// </remarks>
        [XmlEnum("156")]
        CubicFootPerDay = 156,

        /// <summary>
        /// Volume flow in acre-feet per second.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 157 (0x9D).
        /// </remarks>
        [XmlEnum("157")]
        AcreFootPerSecond = 157,

        /// <summary>
        /// Volume flow in acre-feet per minute.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 158 (0x9E).
        /// </remarks>
        [XmlEnum("158")]
        AcreFootPerMin = 158,

        /// <summary>
        /// Volume flow in acre-feet per hour.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 159 (0x9F).
        /// </remarks>
        [XmlEnum("159")]
        AcreFootPerHour = 159,

        /// <summary>
        /// Volume flow in acre-feet per day.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 160 (0xA0).
        /// </remarks>
        [XmlEnum("160")]
        AcreFootPerDay = 160,

        /// <summary>
        /// Volume expressed in imperial gallons, using COSEM unit code 161.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 161 (0xA1).
        /// </remarks>
        [XmlEnum("161")]
        ImperialGallon = 161,

        /// <summary>
        /// Volume flow in imperial gallons per second.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 162 (0xA2).
        /// </remarks>
        [XmlEnum("162")]
        ImperialGallonPerSecond = 162,

        /// <summary>
        /// Volume flow in imperial gallons per minute.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 163 (0xA3).
        /// </remarks>
        [XmlEnum("163")]
        ImperialGallonPerMin = 163,

        /// <summary>
        /// Volume flow in imperial gallons per hour.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 164 (0xA4).
        /// </remarks>
        [XmlEnum("164")]
        ImperialGallonPerHour = 164,

        /// <summary>
        /// Volume flow in imperial gallons per day.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 165 (0xA5).
        /// </remarks>
        [XmlEnum("165")]
        ImperialGallonPerDay = 165,

        /// <summary>
        /// Volume expressed in US gallons, using COSEM unit code 166.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 166 (0xA6).
        /// </remarks>
        [XmlEnum("166")]
        USGallon = 166,

        /// <summary>
        /// Volume flow in US gallons per second.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 167 (0xA7).
        /// </remarks>
        [XmlEnum("167")]
        USGallonPerSecond = 167,

        /// <summary>
        /// Volume flow in US gallons per minute.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 168 (0xA8).
        /// </remarks>
        [XmlEnum("168")]
        USGallonPerMin = 168,

        /// <summary>
        /// Volume flow in US gallons per hour.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 169 (0xA9).
        /// </remarks>
        [XmlEnum("169")]
        USGallonPerHour = 169,

        /// <summary>
        /// Volume flow in US gallons per day.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 170 (0xAA).
        /// </remarks>
        [XmlEnum("170")]
        USGallonPerDay = 170,

        /// <summary>
        /// Power in British thermal units per second.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 171 (0xAB).
        /// </remarks>
        [XmlEnum("171")]
        BritishThermalUnitPerSecond = 171,

        /// <summary>
        /// Power in British thermal units per minute.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 172 (0xAC).
        /// </remarks>
        [XmlEnum("172")]
        BritishThermalUnitPerMinute = 172,

        /// <summary>
        /// Power in British thermal units per hour.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 173 (0xAD).
        /// </remarks>
        [XmlEnum("173")]
        BritishThermalUnitPerHour = 173,

        /// <summary>
        /// Power in British thermal units per day.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 174 (0xAE).
        /// </remarks>
        [XmlEnum("174")]
        BritishThermalUnitPerDay = 174,

        /// <summary>
        /// A unit outside the enumerated unit list is used; its meaning must be supplied separately.
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 254 (0xFE).
        /// </remarks>
        [XmlEnum("254")]
        OtherUnit = 254,

        /// <summary>
        /// The value has no associated physical unit (unit code 255).
        /// </summary>
        /// <remarks>
        /// COSEM unit code: 255 (0xFF).
        /// </remarks>
        [XmlEnum("255")]
        NoUnit = 255
    }
}
