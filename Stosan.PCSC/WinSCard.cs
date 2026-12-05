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

using System;
using System.Diagnostics;
using System.Text;
using Stosan.Smartcard.Apdu;
using Stosan.Smartcard.Hex;

namespace Stosan.Smartcard
{
    internal class WinSCard
    {
        /// <summary>
        ///     Indicates the established active protocol.
        /// </summary>
        private uint _ActiveSCardProtocol;

        /// <summary>
        ///     A handle that identifies the connection to the smart card.
        /// </summary>
        private IntPtr _Card;

        /// <summary>
        ///     The connected Reader Name
        /// </summary>
        private string _ConnectedReaderName;

        /// <summary>
        ///     A handle to the established resource manager context.
        ///     This handle can now be supplied to other functions attempting to do work within this context.
        /// </summary>
        private IntPtr _Context;

        /// <summary>
        ///     List of available readers.
        /// </summary>
        private string[] _ReaderStrings;


        /// <summary>
        ///     Indicates if the Trace is enabled or not.
        /// </summary>
        private bool _Trace = SmartcardTrace.Enabled;


        /// <summary>
        ///     Initializes a new instance of the <see cref="PCSC" /> class.
        /// </summary>
        public WinSCard()
        {
            _Context = (IntPtr) 0;
            _Card = (IntPtr) 0;
        }

        /// <summary>
        ///     Gets or sets a value indicating whether the WinSCard trace is enabled or not.
        /// </summary>
        /// <value><c>true</c> if [PCSC trace]; otherwise, <c>false</c>.</value>
        public bool TraceSCard
        {
            get { return _Trace; }
            set { _Trace = value; }
        }

        /// <summary>
        ///     Gets the established active protocol.
        /// </summary>
        /// <value>The active protocol.</value>
        private ScardProtocol SCardProtocol
        {
            get { return (ScardProtocol) _ActiveSCardProtocol; }
        }

        /// <summary>
        ///     Gets a value indicating whether the resourete manager context is extablished.
        /// </summary>
        /// <value><c>true</c> if [context extablished]; otherwise, <c>false</c>.</value>
        public bool IsRmContextEstablished
        {
            get { return _Context != (IntPtr) 0; }
        }

        /// <summary>
        ///     Gets a value indicating whether the card context is extablished.
        /// </summary>
        /// <value><c>true</c> if [context extablished]; otherwise, <c>false</c>.</value>
        public bool IsCardContextEstablished
        {
            get { return _Card != (IntPtr) 0; }
        }

        /// <summary>
        ///     Gets a value indicating whether smart card is present in the previous selected reader.
        /// </summary>
        /// <value><c>true</c> if [card activated]; otherwise, <c>false</c>.</value>
        public bool IsCardPresent
        {
            get { return !string.IsNullOrEmpty(ReaderName) && GetCardPresentState(_ConnectedReaderName); }
        }


        /// <summary>
        ///     Gets the Answer to reset (ATR).
        /// </summary>
        /// <value>The Answer to reset (ATR).</value>
        public byte[] Atr
        {
            get
            {
                if (_Card != (IntPtr) 0)
                {
                    var result = new byte[256];
                    int resultLength = result.Length;

                    int ret = WinscardWrapper.SCardGetAttrib(_Card,
                        (uint) ScardAttr.AtrString,
                        result,
                        ref resultLength);

                    if (resultLength > 0)
                    {
                        var baAtr = new byte[resultLength];
                        Array.Copy(result, baAtr, resultLength);
                        return baAtr;
                    }
                }
                return null;
            }
        }


        /// <summary>
        ///     Gets the Answer to reset (ATR) string.
        /// </summary>
        /// <value>The Answer to reset (ATR) string.</value>
        public string AtrString
        {
            get
            {
                byte[] baAtr = Atr;
                return baAtr?.ToHexString(true);
            }
        }

        /// <summary>
        ///     Gets an array of the names of available readers.
        /// </summary>
        /// <value>The names of available readers.</value>
        public string[] ReaderNames
        {
            get { return _ReaderStrings; }
        }

        /// <summary>
        ///     Gets the name of the previous selected reader.
        /// </summary>
        /// <value>The name of the selected reader.</value>
        public string ReaderName
        {
            get { return _ConnectedReaderName; }
        }

        /// <summary>
        ///     The EstablishContext function establishes the smart card resourete manager context.
        ///     The context is a user context, and any database operations are performed within the
        ///     domain of the user.
        /// </summary>
        public void EstablishContext()
        {
            EstablishContext(ScardScope.User);
        }

        /// <summary>
        ///     The EstablishContext function establishes the smart card resourete manager context.
        /// </summary>
        /// <param name="dwScope">
        ///     Scope of the resource manager context.
        /// </param>
        public void EstablishContext(ScardScope dwScope)
        {
            int ret = WinscardWrapper.SCardEstablishContext((uint) dwScope, IntPtr.Zero, IntPtr.Zero, out _Context);
            if (ret != 0)
                throw new SmartcardException(_Trace, "SCard.EstablishContext", ret);
            Trace.WriteLineIf(_Trace, $"    SCard.EstablishContext({dwScope})");
        }

        /// <summary>
        ///     The SCardListReaders function provides the list of readers.
        /// </summary>
        /// <returns>
        ///     The names of available readers.
        /// </returns>
        public string[] ListReaders()
        {
            int pcchReaders = 0;
            _ReaderStrings = null;

            // Get first the mszReaders buffer length
            int ret = WinscardWrapper.SCardListReaders(_Context, null, null, ref pcchReaders);
            if (ret != 0)
            {
                throw new SmartcardException(_Trace, "SCard.ListReaders", ret);
            }
            var mszReaders = new byte[pcchReaders];

            // Get list of readers
            ret = WinscardWrapper.SCardListReaders(_Context, null, mszReaders, ref pcchReaders);

            if (ret == 0)
            {
                Trace.WriteLineIf(_Trace, "    SCard.ListReaders...");

                if (pcchReaders > 2)
                {
                    _ReaderStrings = Encoding.ASCII.GetString(mszReaders).Substring(0, pcchReaders - 2).Split('\0');

                    for (int i = 0; i < _ReaderStrings.Length; i++)
                    {
                        Trace.WriteLineIf(_Trace, $"        Reader {i:#0}: {_ReaderStrings[i]}");
                    }
                }
            }
            return _ReaderStrings;
        }

        /// <summary>
        ///     The WaitForCardPresent function blocks execution until there is one card
        ///     present in the previous selected reader.
        /// </summary>
        public void WaitForCardPresent()
        {
            if (string.IsNullOrEmpty(ReaderName) == false)
            {
                WaitForCardPresent(_ConnectedReaderName);
            }
        }

        /// <summary>
        ///     The WaitForCardPresent function blocks execution until there is one card in the reader.
        /// </summary>
        /// <param name="szReader">
        ///     The name of the reader that contains the target card.
        /// </param>
        /// <param name="timeOut"></param>
        public void WaitForCardPresent(string szReader, int timeOut = 0)
        {
            var readerStates = new ScardReaderstate[1];
            readerStates[0].m_szReader = szReader;
            readerStates[0].m_dwEventState = (uint) ScardCardState.Unaware;
            readerStates[0].m_dwCurrentState = (uint) ScardCardState.Unaware;
            int ret = WinscardWrapper.SCardGetStatusChange(_Context, 10, readerStates, 1);
            if (ret != 0)
                throw new SmartcardException(_Trace, "SCard.WaitForCardPresent", ret);

            if ((readerStates[0].m_dwEventState & (uint) ScardCardState.Present) == (uint) ScardCardState.Present)
                return;
            Trace.WriteLineIf(TraceSCard, "    Wait for card present...");

            do
            {
                ret = WinscardWrapper.SCardGetStatusChange(_Context, 10, readerStates, 1);
                if (ret != 0)
                    throw new SmartcardException(_Trace, "SCard.WaitForCardPresent", ret);
            }
            while ((readerStates[0].m_dwEventState & (uint) ScardCardState.Present) != (uint) ScardCardState.Present);
        }

        /// <summary>
        ///     The WaitForCardRemoval function blocks execution until there is no card
        ///     present in the previous selected the selected reader.
        /// </summary>
        public void WaitForCardRemoval()
        {
            if (string.IsNullOrEmpty(ReaderName) == false)
            {
                WaitForCardRemoval(_ConnectedReaderName);
            }
        }

        /// <summary>
        ///     The WaitForCardRemoval function blocks execution until there is no card in the reader.
        /// </summary>
        /// <param name="szReader">
        ///     The name of the reader that contains the target card.
        /// </param>
        public void WaitForCardRemoval(string szReader)
        {
            var readerStates = new ScardReaderstate[1];
            readerStates[0].m_szReader = szReader;
            readerStates[0].m_dwEventState = (uint) ScardCardState.Unaware;
            readerStates[0].m_dwCurrentState = (uint) ScardCardState.Unaware;

            int ret = WinscardWrapper.SCardGetStatusChange(_Context, 10, readerStates, 1);
            if (ret != 0)
                throw new SmartcardException(_Trace, "SCard.WaitForCardRemoval", ret);

            if ((readerStates[0].m_dwEventState & (uint) ScardCardState.Empty) == (uint) ScardCardState.Empty)
            {
                return;
            }
            Trace.WriteLineIf(TraceSCard, "    Wait for card removal...");

            do
            {
                ret = WinscardWrapper.SCardGetStatusChange(_Context, 10, readerStates, 1);
                if (ret != 0) throw new SmartcardException(_Trace, "SCard.WaitForCardRemoval", ret);
            } while ((readerStates[0].m_dwEventState & (uint) ScardCardState.Empty) != (uint) ScardCardState.Empty);
        }

        /// <summary>
        ///     Gets a value indicating whether smart card is present.
        /// </summary>
        /// <param name="szReader">
        ///     The name of the reader that contains the target card.
        /// </param>
        /// <value><c>true</c> if [card activated]; otherwise, <c>false</c>.</value>
        public bool GetCardPresentState(string szReader)
        {
            var readerStates = new ScardReaderstate[1];
            readerStates[0].m_szReader = szReader;
            readerStates[0].m_dwEventState = (uint) ScardCardState.Unaware;
            readerStates[0].m_dwCurrentState = (uint) ScardCardState.Unaware;

            int ret = WinscardWrapper.SCardGetStatusChange(_Context, 100, readerStates, 1);
            if (ret != 0) throw new SmartcardException(_Trace, "SCard.Connect", ret);

            return (readerStates[0].m_dwEventState & (uint) ScardCardState.Present) == (uint) ScardCardState.Present;
        }


        /// <summary>
        ///     The SCardConnect function establishes a connection (using a specific resource manager context)
        ///     between the calling application and a smart card contained by a specific reader.
        ///     If no card exists in the specified reader, an error is returned.
        /// </summary>
        /// <param name="szReader">
        ///     The name of the reader that contains the target card.
        /// </param>
        public void Connect(string szReader)
        {
            Connect(szReader, ScardShareMode.Shared, ScardProtocol.Tx);
        }

        /// <summary>
        ///     The SCardConnect function establishes a connection (using a specific resource manager context)
        ///     between the calling application and a smart card contained by a specific reader.
        ///     If no card exists in the specified reader, an error is returned.
        /// </summary>
        /// <param name="szReader">
        ///     The name of the reader that contains the target card.
        /// </param>
        /// <param name="dwShareMode">
        ///     A flag that indicates whether other applications may form connections to the card.
        /// </param>
        /// <param name="dwPrefProtocol">
        ///     A bitmask of acceptable protocols for the connection. Possible values may be combined with the OR operation.
        /// </param>
        public void Connect(string szReader, ScardShareMode dwShareMode, ScardProtocol dwPrefProtocol)
        {
            int ret = WinscardWrapper.SCardConnect(_Context, szReader, (uint) dwShareMode, (uint) dwPrefProtocol,
                out _Card, out _ActiveSCardProtocol);
            if (ret == 0)
            {
                _ConnectedReaderName = szReader;
                Trace.WriteLineIf(_Trace,
                    $"    SCard.Connect({szReader}, SHARE_MODE.{dwShareMode}, SCARD_PROTOCOL.{dwPrefProtocol})");
                Trace.WriteLineIf(_Trace,
                    $"        Active Protocol: SCARD_PROTOCOL.{(ScardProtocol) _ActiveSCardProtocol} ");
                Trace.WriteLineIf(TraceSCard, HexFormatting.Dump("        ATR: 0x", Atr, Atr.Length, 24));
            }
            else
            {
                _ConnectedReaderName = null;
                throw new SmartcardException(_Trace, "SCard.Connect", ret);
                //Trace.WriteLineIf(pcscTrace, String.Format("    Error: SCardConnect failed with 0x{0:X8}.", ret));
            }
        }

        /// <summary>
        ///     The SCardTransmit function sends a service request to the smart card and expects to receive data back from the
        ///     card.
        /// </summary>
        /// <param name="sendBuffer">
        ///     The actual data to be written to the card.
        /// </param>
        /// <param name="sendLength">
        ///     The length, in bytes, of the sendBuffer parameter.
        /// </param>
        /// <param name="responseBuffer">
        ///     Returned data from the card.
        /// </param>
        /// <param name="responseLength">
        ///     Supplies the length, in bytes, of the responseBuffer parameter and receives the actual
        ///     number of bytes received from the smart card.
        /// </param>
        public void Transmit(byte[] sendBuffer, int sendLength, byte[] responseBuffer, ref int responseLength)
        {
            ScardIoRequest scardPci;
            scardPci.dwProtocol = _ActiveSCardProtocol;
            scardPci.cbPciLength = 8;

            Trace.WriteLineIf(_Trace, HexFormatting.Dump("--> C-APDU: 0x", sendBuffer, sendLength, 16, ValueFormat.HexAscii));

            int ret = WinscardWrapper.SCardTransmit(_Card, ref scardPci, sendBuffer,
                sendLength,
                IntPtr.Zero,
                responseBuffer,
                ref responseLength);

            if (ret != 0)
                throw new SmartcardException(_Trace, "SCard.Transmit", ret);
            var respApdu = new RespApdu(responseBuffer, responseLength);
            if (SmartcardTrace.IncludeCardData)
                Trace.WriteLineIf(_Trace, respApdu.ToString());
            else
                Trace.WriteLineIf(_Trace, $"<-- R-APDU: {responseLength} bytes (data not logged), SW1SW2: 0x{respApdu.SW1SW2:X04}");
        }

        /// <summary>
        ///     The SCardGetAttrib function gets the current reader attributes.
        ///     It does not affect the state of the reader, driver, or card.
        /// </summary>
        /// <param name="AttrId">
        ///     Identifier for the attribute to get.
        /// </param>
        public void GetAttrib(ScardAttr AttrId)
        {
            var respBuffer = new byte[512];
            int respLength = respBuffer.Length;
            GetAttrib(AttrId, respBuffer, ref respLength);
        }

        /// <summary>
        ///     The SCardGetAttrib function gets the current reader attributes.
        ///     It does not affect the state of the reader, driver, or card.
        /// </summary>
        /// <param name="attrId">
        ///     Identifier for the attribute to get.
        /// </param>
        public void GetAttrib(uint attrId)
        {
            var respBuffer = new byte[512];
            int respLength = respBuffer.Length;
            GetAttrib(attrId, respBuffer, ref respLength);
        }

        /// <summary>
        ///     The SCardGetAttrib function gets the current reader attributes.
        ///     It does not affect the state of the reader, driver, or card.
        /// </summary>
        /// <param name="attrId">
        ///     Identifier for the attribute to get.
        /// </param>
        /// <param name="responseBuffer">
        ///     The response buffer.
        /// </param>
        /// <param name="responseLength">
        ///     Supplies the length of the responseBuffer in bytes, and receives the actual length
        ///     of the received attribute.
        /// </param>
        public void GetAttrib(ScardAttr attrId, byte[] responseBuffer, ref int responseLength)
        {
            GetAttrib((uint) attrId, responseBuffer, ref responseLength);
        }

        /// <summary>
        ///     The SCardGetAttrib function gets the current reader attributes.
        ///     It does not affect the state of the reader, driver, or card.
        /// </summary>
        /// <param name="attrId">
        ///     Identifier for the attribute to get.
        /// </param>
        /// <param name="responseBuffer">
        ///     The response buffer.
        /// </param>
        /// <param name="responseLength">
        ///     Supplies the length of the responseBuffer in bytes, and receives the actual length
        ///     of the received attribute.
        /// </param>
        public void GetAttrib(uint attrId, byte[] responseBuffer, ref int responseLength)
        {
            Trace.WriteLineIf(_Trace, $"    SCard.SCardGetAttrib(AttrId: {(ScardAttr) attrId})");
            int ret = WinscardWrapper.SCardGetAttrib(_Card, attrId, responseBuffer, ref responseLength);
            if (ret != 0)
                throw new SmartcardException(_Trace, "SCard.Control", ret);
            Trace.WriteLineIf(_Trace, HexFormatting.Dump("        Attr. Value: 0x", responseBuffer, responseLength, 16, ValueFormat.HexAscii));
        }


        /// <summary>
        ///     The SCardControl function gives you direct control of the reader.
        ///     You can call it any time after a successful call to SCardConnect and before
        ///     a successful call to SCardDisconnect. The effect on the state of the reader
        ///     depends on the control code.
        /// </summary>
        /// <param name="dwControlCode">
        ///     Control code for the operation. This value identifies the specific operation to be performed.
        /// </param>
        /// <param name="inBuffer">
        ///     A buffer that contains the data required to perform the operation.
        ///     This parameter can be null if the dwControlCode parameter specifies an operation that does
        ///     not require input data.
        /// </param>
        /// <param name="inBufferLength">
        ///     Length of the input buffer.
        /// </param>
        /// <param name="outBuffer">
        ///     The output buffer.
        /// </param>
        /// <param name="outBufferSize">
        ///     Size, in bytes, of the output buffer.
        /// </param>
        /// <param name="bytesReturned">
        ///     Supplies the length, in bytes, of the outBuffer parameter.
        /// </param>
        public void Control(uint dwControlCode, byte[] inBuffer, int inBufferLength, byte[] outBuffer, int outBufferSize,
            ref int bytesReturned)
        {
            Trace.WriteLineIf(_Trace, $"    SCard.Control (Cntrl Code: 0x{dwControlCode:X}");
            int ret = WinscardWrapper.SCardControl(_Card,
                dwControlCode,
                inBuffer,
                inBufferLength,
                outBuffer,
                outBufferSize,
                ref bytesReturned);
            if (ret != 0)
                throw new SmartcardException(_Trace, "SCard.Control", ret);
            Trace.WriteLineIf(_Trace, HexFormatting.Dump("        Value: 0x", outBuffer, bytesReturned, 16, ValueFormat.HexAscii));
        }

        /// <summary>
        ///     The SCardDisconnect function terminates a connection previously opened between the calling
        ///     application and a smart card in the target reader.
        /// </summary>
        /// <returns>
        ///     If the function succeeds, the function returns SCARD_S_SUCCESS.
        ///     If the function fails, it returns an error code.
        /// </returns>
        public void Disconnect()
        {
            Disconnect(ScardDisconnect.Unpower);
        }


        /// <summary>
        ///     The SCardDisconnect function terminates a connection previously opened between the calling
        ///     application and a smart card in the target reader.
        /// </summary>
        /// <param name="disposition">
        ///     Action to take on the card in the connected reader on close.
        /// </param>
        /// <returns>
        ///     If the function succeeds, the function returns SCARD_S_SUCCESS.
        ///     If the function fails, it returns an error code.
        /// </returns>
        public void Disconnect(ScardDisconnect disposition)
        {
            _ConnectedReaderName = null;
            if (_Card == (IntPtr) 0)
                return;
            if (InTransaction)
            {
                // Release the card for other applications; a failure here does not matter, the disconnect follows.
                WinscardWrapper.SCardEndTransaction(_Card, (uint) ScardDisconnect.Leave);
                InTransaction = false;
            }
            int ret = WinscardWrapper.SCardDisconnect(_Card, (uint) disposition);
            _Card = (IntPtr) 0;
            _ReaderStrings = null;
            if (ret != 0)
                throw new SmartcardException(_Trace, "SCard.Disconnect", ret);
            Trace.WriteLineIf(_Trace, $"    SCard.Disconnect(SCARD_DISCONNECT.{disposition})...");
        }

        /// <summary>True between <see cref="BeginTransaction" /> and <see cref="EndTransaction" /> (or the disconnect).</summary>
        public bool InTransaction { get; private set; }

        /// <summary>
        ///     Starts a transaction on the connected card: until <see cref="EndTransaction" /> or the disconnect, other
        ///     applications cannot send commands in between (in shared mode they could select another file between our
        ///     SELECT and READ BINARY). Waits while another application holds a transaction.
        /// </summary>
        public void BeginTransaction()
        {
            if (InTransaction) return;
            int ret = WinscardWrapper.SCardBeginTransaction(_Card);
            if (ret != 0)
                throw new SmartcardException(_Trace, "SCard.BeginTransaction", ret);
            InTransaction = true;
            Trace.WriteLineIf(_Trace, "    SCard.BeginTransaction");
        }

        /// <summary>Ends the transaction; the card stays as it is (SCARD_LEAVE_CARD).</summary>
        public void EndTransaction()
        {
            if (!InTransaction) return;
            InTransaction = false;
            int ret = WinscardWrapper.SCardEndTransaction(_Card, (uint) ScardDisconnect.Leave);
            if (ret != 0)
                throw new SmartcardException(_Trace, "SCard.EndTransaction", ret);
            Trace.WriteLineIf(_Trace, "    SCard.EndTransaction");
        }

        /// <summary>
        ///     The SCardReconnect function reestablishes an existing connection between the calling application and
        ///     a smart card. This function moves a card handle from direct access to general access, or acknowledges
        ///     and clears an error condition that is preventing further access to the card.
        /// </summary>
        public void Reconnect()
        {
            Reconnect(ScardShareMode.Exclusive, ScardProtocol.Tx, ScardDisconnect.Unpower);
        }

        /// <summary>
        ///     The SCardReconnect function reestablishes an existing connection between the calling application and
        ///     a smart card. This function moves a card handle from direct access to general access, or acknowledges
        ///     and clears an error condition that is preventing further access to the card.
        /// </summary>
        /// <param name="disconnectAction">
        ///     Action to take on the card in the connected reader on close.
        /// </param>
        /// <returns>
        ///     If the function succeeds, the function returns SCARD_S_SUCCESS.
        ///     If the function fails, it returns an error code.
        /// </returns>
        public void Reconnect(ScardDisconnect disconnectAction)
        {
            Reconnect(ScardShareMode.Exclusive, ScardProtocol.Tx, disconnectAction);
        }

        /// <summary>
        ///     The SCardReconnect function reestablishes an existing connection between the calling application and
        ///     a smart card. This function moves a card handle from direct access to general access, or acknowledges
        ///     and clears an error condition that is preventing further access to the card.
        /// </summary>
        /// <param name="dwShareMode">
        ///     A flag that indicates whether other applications may form connections to the card.
        /// </param>
        /// <param name="dwPrefProtocol">
        ///     A bitmask of acceptable protocols for the connection. Possible values may be combined with the OR operation.
        /// </param>
        /// <param name="disconnectAction">
        ///     Action to take on the card in the connected reader on close.
        /// </param>
        /// <returns>
        ///     If the function succeeds, the function returns SCARD_S_SUCCESS.
        ///     If the function fails, it returns an error code.
        /// </returns>
        public void Reconnect(ScardShareMode dwShareMode, ScardProtocol dwPrefProtocol,
            ScardDisconnect disconnectAction)
        {
            int ret = WinscardWrapper.SCardReconnect(_Card, (uint) dwShareMode, (uint) dwPrefProtocol,
                (uint) disconnectAction, out _ActiveSCardProtocol);
            if (ret != 0)
                throw new SmartcardException(_Trace, "SCard.Reconnect", ret);
            Trace.WriteLineIf(_Trace,
                $"    SCard.Reconnect(SHARE_MODE.{dwShareMode}, SCARD_PROTOCOL.{dwPrefProtocol}, SCARD_DISCONNECT.{disconnectAction} )");
            Trace.WriteLineIf(_Trace,
                $"        Active Protocol: SCARD_PROTOCOL.{(ScardProtocol) _ActiveSCardProtocol} ");
            Trace.WriteLineIf(TraceSCard, HexFormatting.Dump("        ATR: 0x", Atr, Atr.Length, 24));
        }

        /// <summary>
        ///     The SCardReleaseContext function closes an established resource manager context,
        ///     freeing any resources allocated under that context.
        /// </summary>
        /// <returns>
        ///     If the function succeeds, the function returns SCARD_S_SUCCESS.
        ///     If the function fails, it returns an error code.
        /// </returns>
        public void ReleaseContext()
        {
            _ConnectedReaderName = null;


            if (_Context == (IntPtr) 0)
                return;
            int ret = WinscardWrapper.SCardReleaseContext(_Context);
            _Context = (IntPtr) 0;
            if (ret != 0)
                throw new SmartcardException(_Trace, "SCard.ReleaseContext", ret);
            Trace.WriteLineIf(_Trace, "    SCard.ReleaseContext...");
        }

        /// <summary>
        ///     This function implements the functionality of the SCARD_CTL_CODE Macro (WinSmCrd.h).
        /// </summary>
        /// <param name="code">The Control Code.</param>
        /// <returns>
        ///     The WinSCardControl dwControlCode.
        /// </returns>
        public int GetSCardCtlCode(int code)
        {
            const int fileDeviceSmartcard = 0x00000031;
            const int methodBuffered = 0;
            const int fileAnyAccess = 0;

            return ((fileDeviceSmartcard) << 16) | ((fileAnyAccess) << 14) | ((code) << 2) | (methodBuffered);
        }
    }
}