/*
Copyright (c) 2011, Gerhard H. Schalk, www.smartcard-magic.net
All rights reserved.

Redistribution and use in source and binary forms, with or without modification, are permitted provided that the following conditions are met:
Redistributions of source code must retain the above copyright notice, this list of conditions and the following disclaimer.
Redistributions in binary form must reproduce the above copyright notice, this list of conditions and the following disclaimer in the 
documentation and/or other materials provided with the distribution.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT 
LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT 
HOLDER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT 
LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON 
ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE 
USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.*/

namespace Stosan.Smartcard
{
    /// <summary>
    ///     Defines for the scope input parameter of SCardEstablishContext.
    ///     Generally, only User should be used.
    /// </summary>
    internal enum ScardScope : uint
    {
        /// <summary>
        ///     The context is a user context, and any database operations are performed within the
        ///     domain of the user.
        /// </summary>
        User = 0,

        /// <summary>
        ///     The context is that of the current terminal, and any database operations are performed
        ///     within the domain of that terminal.  (The calling application must have appropriate
        ///     access permissions for any database actions.)
        /// </summary>
        Terminal = 1,

        /// <summary>
        ///     The context is the system context, and any database operations are performed within the
        ///     domain of the system.  (The calling application must have appropriate access
        ///     permissions for any database actions.)
        /// </summary>
        System = 2
    }

    /// <summary>
    ///     Defines for the scope input parameter of SCardEstablishContext.
    ///     Generally, only User should be used.
    /// </summary>
    internal enum ScardShareMode : uint
    {
        /// <summary>
        ///     This application is willing to share the card with other applications.
        /// </summary>
        Exclusive = 1,

        /// <summary>
        ///     This application is not willing to share the card with other applications.
        /// </summary>
        Shared = 2,

        /// <summary>
        ///     This application is allocating the reader for its private use, and will be controlling it directly.
        ///     No other applications are allowed access to it.
        /// </summary>
        Direct = 3
    }

    /// <summary>
    ///     The Smart Card Protocol.
    /// </summary>
    internal enum ScardProtocol : uint
    {
        /// <summary>
        ///     There is no active protocol.
        /// </summary>
        Undefined = 0x00000000,

        /// <summary>
        ///     T=0 is the active protocol.
        /// </summary>
        T0 = 0x00000001,

        /// <summary>
        ///     T=1 is the active protocol.
        /// </summary>
        T1 = 0x00000002,

        /// <summary>
        ///     Raw is the active protocol.
        /// </summary>
        Raw = 0x00010000,


        /// <summary>
        ///     Use implicit Protocol Type Selection (PST)
        /// </summary>
        Default = 0x80000000,

        /// <summary>
        ///     T=1 or T=0 can be the active protocol
        /// </summary>
        Tx = T0 | T1
    }

    /// <summary>
    ///     Defines the action to take on the card in the connected reader on close.
    /// </summary>
    internal enum ScardDisconnect : uint
    {
        /// <summary>
        ///     Don't do anything special on close
        /// </summary>
        Leave = 0,

        /// <summary>
        ///     Reset the card on close
        /// </summary>
        Reset = 1,

        /// <summary>
        ///     Power down the card on close
        /// </summary>
        Unpower = 2,

        /// <summary>
        ///     Eject the card on close
        /// </summary>
        Eject = 3
    }


    /// <summary>
    ///     Current state of the reader, as seen by the application.
    ///     This field can take on any of the following values, in combination, as a bitmask.
    /// </summary>
    internal enum ScardCardState : uint
    {
        /// <summary>
        ///     The application is unaware of the current state, and would like to know.
        ///     The use of this value results in an immediate return from state transition
        ///     monitoring services. This is represented by all bits set to zero.
        /// </summary>
        Unaware = 0x00000000,

        /// <summary>
        ///     The application requested that this reader be ignored.  No other
        ///     bits will be set.
        /// </summary>
        Ignore = 0x00000001,

        /// <summary>
        ///     This implies that there is a difference between the state believed by
        ///     the application, and the state known by the Service Manager.  When this
        ///     bit is set, the application may assume a significant state change has
        ///     occurred on this reader.
        /// </summary>
        Changed = 0x00000002,

        /// <summary>
        ///     This implies that the given reader name is not recognized by the Service Manager.
        ///     If this bit is set, then SCARD_STATE_CHANGED and SCARD_STATE_IGNORE will also be set.
        /// </summary>
        Unknown = 0x00000004,

        /// <summary>
        ///     This implies that the actual state of this reader is not available.
        ///     If this bit is set, then all the following bits are clear.
        /// </summary>
        Unavailable = 0x00000008,

        /// <summary>
        ///     This implies that there is not card in the reader.  If this bit is set, all the
        ///     following bits will be clear.
        /// </summary>
        Empty = 0x00000010,

        /// <summary>
        ///     // This implies that there is a card in the reader.
        /// </summary>
        Present = 0x00000020,

        /// <summary>
        ///     This implies that there is a card in the reader with an ATR matching one of
        ///     the target cards. If this bit is set, SCARD_STATE_PRESENT will also be set.
        ///     This bit is only returned on the SCardLocateCard() service.
        /// </summary>
        Atrmatch = 0x00000040,

        /// <summary>
        ///     // This implies that the card in the reader is allocated for exclusive use by
        ///     another application. If this bit is set, SCARD_STATE_PRESENT will also be set.
        /// </summary>
        Exclusive = 0x00000080,

        /// <summary>
        ///     This implies that the card in the reader is in use by one or more other applications,
        ///     but may be connected to in shared mode.  If this bit is set, SCARD_STATE_PRESENT will
        ///     also be set.
        /// </summary>
        Inuse = 0x00000100,

        /// <summary>
        ///     This implies that the card in the reader is unresponsive or not supported by
        ///     the reader or software.
        /// </summary>
        Mute = 0x00000200,

        /// <summary>
        ///     This implies that the card in the reader has not been powered up.
        /// </summary>
        Unpowered = 0x00000400
    }

    internal enum ScardClass : uint
    {
        /// <summary>
        ///     Vendor information definitions
        /// </summary>
        VendorInfo = 1,

        /// <summary>
        ///     Communication definitions
        /// </summary>
        Communications = 2,

        /// <summary>
        ///     Protocol definitions
        /// </summary>
        Protocol = 3,

        /// <summary>
        ///     Power Management definitions
        /// </summary>
        PowerMgmt = 4,

        /// <summary>
        ///     Security Assurance definitions
        /// </summary>
        Security = 5,

        /// <summary>
        ///     Mechanical characteristic definitions
        /// </summary>
        Mechanical = 6,

        /// <summary>
        ///     Vendor specific definitions
        /// </summary>
        VendorDefined = 7,

        /// <summary>
        ///     Interface Device Protocol options
        /// </summary>
        IfdProtocol = 8,

        /// <summary>
        ///     ICC State specific definitions
        /// </summary>
        IccState = 9,

        /// <summary>
        ///     // performace counters
        /// </summary>
        Perf = 0x7ffe,

        /// <summary>
        ///     // System-specific definitions
        /// </summary>
        System = 0x7fff,
    }

    /// <summary>
    /// </summary>
    internal enum ScardAttr : uint
    {
        /// <summary>
        ///     Vendor name.
        /// </summary>
        VendorName = (ScardClass.VendorInfo << 16) | 0x0100,

        /// <summary>
        ///     Vendor-supplied interface device type (model designation of reader).
        /// </summary>
        VendorIfdType = (ScardClass.VendorInfo << 16) | 0x0101,

        /// <summary>
        ///     Vendor-supplied interface device version (DWORD in the form 0xMMmmbbbb where
        ///     MM = major version, mm = minor version, and bbbb = build number).
        /// </summary>
        VendorIfdVersion = (ScardClass.VendorInfo << 16) | 0x0102,

        /// <summary>
        ///     Vendor-supplied interface device serial number.
        /// </summary>
        VendorIfdSerialNo = (ScardClass.VendorInfo << 16) | 0x0103,

        /// <summary>
        ///     WORD encoded as 0xDDDDCCCC, where DDDD = data channel type and CCCC = channel number:
        ///     The following encodings are defined for DDDD:
        ///     0x01 serial I/O; CCCC is a port number.
        ///     0x02 parallel I/O; CCCC is a port number.
        ///     0x04 PS/2 keyboard port; CCCC is zero.
        ///     0x08 SCSI; CCCC is SCSI ID number.
        ///     0x10 IDE; CCCC is device number.
        ///     0x20 USB; CCCC is device number.
        ///     0xFy vendor-defined interface with y in the range zero through 15; CCCC is vendor defined.
        /// </summary>
        ChannelId = (ScardClass.Communications << 16) | 0x0110,

        /// <summary>
        ///     DWORD encoded as 0x0rrrpppp where rrr is RFU and should be 0x000.
        ///     pppp encodes the supported protocol types. A '1' in a given bit position
        ///     indicates support for the associated ISO protocol, so if bits zero and one are set,
        ///     both T=0 and T=1 protocols are supported.
        /// </summary>
        ProtocolTypes = (ScardClass.Protocol << 16) | 0x0120,

        /// <summary>
        ///     Default clock rate, in kHz.
        /// </summary>
        DefaultClk = (ScardClass.Protocol << 16) | 0x0121,

        /// <summary>
        ///     Maximum clock rate, in kHz.
        /// </summary>
        MaxClk = (ScardClass.Protocol << 16) | 0x0122,

        /// <summary>
        ///     Default data rate, in bps.
        /// </summary>
        DefaultDataRate = (ScardClass.Protocol << 16) | 0x0123,

        /// <summary>
        ///     Maximum data rate, in bps.
        /// </summary>
        MaxDataRate = (ScardClass.Protocol << 16) | 0x0124,

        /// <summary>
        ///     Maximum bytes for information file size device.
        /// </summary>
        MaxIfsd = (ScardClass.Protocol << 16) | 0x0125,

        /// <summary>
        ///     Zero if device does not support power down while smart card is inserted. Nonzero otherwise.
        /// </summary>
        PowerMgmtSupport = (ScardClass.PowerMgmt << 16) | 0x0131,

        /// <summary>
        /// </summary>
        UserToCardAuthDevice = (ScardClass.Security << 16) | 0x0140,

        /// <summary>
        /// </summary>
        UserAuthInputDevice = (ScardClass.Security << 16) | 0x0142,

        /// <summary>
        /// </summary>
        Characteristics = (ScardClass.Mechanical << 16) | 0x0150,

        /// <summary>
        /// </summary>
        CurrentProtocolType = (ScardClass.IfdProtocol << 16) | 0x0201,

        /// <summary>
        /// </summary>
        CurrentClk = (ScardClass.IfdProtocol << 16) | 0x0202,

        /// <summary>
        /// </summary>
        CurrentF = (ScardClass.IfdProtocol << 16) | 0x0203,

        /// <summary>
        /// </summary>
        CurrentD = (ScardClass.IfdProtocol << 16) | 0x0204,

        /// <summary>
        /// </summary>
        CurrentN = (ScardClass.IfdProtocol << 16) | 0x0205,

        /// <summary>
        /// </summary>
        CurrentW = (ScardClass.IfdProtocol << 16) | 0x0206,

        /// <summary>
        /// </summary>
        CurrentIfsc = (ScardClass.IfdProtocol << 16) | 0x0207,

        /// <summary>
        /// </summary>
        CurrentIfsd = (ScardClass.IfdProtocol << 16) | 0x0208,

        /// <summary>
        /// </summary>
        CurrentBwt = (ScardClass.IfdProtocol << 16) | 0x0209,

        /// <summary>
        /// </summary>
        CurrentCwt = (ScardClass.IfdProtocol << 16) | 0x020a,

        /// <summary>
        /// </summary>
        CurrentEbcEncoding = (ScardClass.IfdProtocol << 16) | 0x020b,

        /// <summary>
        /// </summary>
        ExtendedBwt = (ScardClass.IfdProtocol << 16) | 0x020c,

        /// <summary>
        ///     Single byte indicating smart card presence:
        ///     0 = not present
        ///     1 = card present but not swallowed (applies only if reader supports smart card swallowing)
        ///     2 = card present (and swallowed if reader supports smart card swallowing)
        ///     4 = card confiscated.
        /// </summary>
        IccPresence = (ScardClass.IccState << 16) | 0x0300,

        /// <summary>
        /// </summary>
        IccInterfaceStatus = (ScardClass.IccState << 16) | 0x0301,

        /// <summary>
        /// </summary>
        CurrentIoState = (ScardClass.IccState << 16) | 0x0302,

        /// <summary>
        ///     Answer to reset (ATR) string.
        /// </summary>
        AtrString = (ScardClass.IccState << 16) | 0x0303,

        /// <summary>
        /// </summary>
        IccTypePerAtr = (ScardClass.IccState << 16) | 0x0304,

        /// <summary>
        /// </summary>
        EscReset = (ScardClass.VendorDefined << 16) | 0xA000,

        /// <summary>
        /// </summary>
        EscCancel = (ScardClass.VendorDefined << 16) | 0xA003,

        /// <summary>
        /// </summary>
        EscAuthrequest = (ScardClass.VendorDefined << 16) | 0xA005,

        /// <summary>
        /// </summary>
        Maxinput = (ScardClass.VendorDefined << 16) | 0xA007,

        /// <summary>
        /// </summary>
        DeviceUnit = (ScardClass.System << 16) | 0x0001,

        /// <summary>
        /// </summary>
        DeviceInUse = (ScardClass.System << 16) | 0x0002,

        /// <summary>
        /// </summary>
        DeviceFriendlyNameA = (ScardClass.System << 16) | 0x0003,

        /// <summary>
        /// </summary>
        DeviceSystemNameA = (ScardClass.System << 16) | 0x0004,

        /// <summary>
        /// </summary>
        DeviceFriendlyNameW = (ScardClass.System << 16) | 0x0005,

        /// <summary>
        /// </summary>
        DeviceSystemNameW = (ScardClass.System << 16) | 0x0006,

        /// <summary>
        /// </summary>
        SupressT1IfsRequest = (ScardClass.System << 16) | 0x0007,

        /// <summary>
        /// </summary>
        PerfNumTransmissions = (ScardClass.Perf << 16) | 0x0001,

        /// <summary>
        /// </summary>
        PerfBytesTransmitted = (ScardClass.Perf << 16) | 0x0002,

        /// <summary>
        /// </summary>
        PerfTransmissionTime = (ScardClass.Perf << 16) | 0x0003
    }
}