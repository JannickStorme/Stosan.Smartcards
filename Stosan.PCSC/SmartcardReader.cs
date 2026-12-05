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
using Stosan.Smartcard.Apdu;
using Stosan.Smartcard.Hex;

namespace Stosan.Smartcard
{
    /// <summary>
    ///     A high level PC/SC  API.
    /// </summary>
    internal class SmartcardReader
    {
        /// <summary>
        ///     WinScard Functions.
        /// </summary>
        private readonly WinSCard _WinSCard;

        /// <summary>
        ///     Stores the actual smartcard reader name.
        /// </summary>
        private string _ReaderName;


        /// <summary>
        ///     Initializes a new instance of the <see cref="SmartcardReader" /> class.
        /// </summary>
        public SmartcardReader()
        {
            _WinSCard = new WinSCard();
#if DEBUG
            _WinSCard.TraceSCard = true;
#endif
            _ReaderName = null;
        }

        public WinSCard WinSCard
        {
            get { return _WinSCard; }
        }

        ///// <summary>
        /////     Establishes the smart card resourete manager context and provides the list of readers.
        ///// </summary>
        //public void Connect()
        //{
        //    Connect(null);
        //}

        ///// <summary>
        /////     Establishes the smart card resourete manager context and provides the list of readers.
        ///// </summary>
        ///// <param name="dwScope">Scope of the resource manager context.</param>
        //public void Connect(SCARD_SCOPE dwScope)
        //{
        //    Connect(null, dwScope);
        //}

        /// <summary>
        ///     Establishes the smart card resourete manager context and selectes the specified reader.
        /// </summary>
        /// <param name="readerName">
        ///     The name of the reader that contains the target card.
        /// </param>
        public void Connect(string readerName)
        {
            Connect(readerName, ScardScope.System);
        }

        /// <summary>
        ///     Establishes the smart card resourete manager context and selectes the specified reader.
        /// </summary>
        /// <param name="readerName">
        ///     The name of the reader that contains the target card.
        /// </param>
        /// <param name="dwScope">Scope of the resource manager context.</param>
        public void Connect(string readerName, ScardScope dwScope)
        {
            _WinSCard.EstablishContext(dwScope);
            _ReaderName = readerName;
        }

        /// <summary>
        ///     Activates the card.
        /// </summary>
        public void ActivateCard()
        {
            ActivateCard(ScardShareMode.Exclusive, ScardProtocol.Tx);
        }

        /// <summary>
        ///     Activates the card.
        /// </summary>
        /// <param name="dwPrefProtocol">
        ///     A bitmask of acceptable protocols for the connection. Possible values may be combined with the OR operation.
        /// </param>
        public void ActivateCard(ScardProtocol dwPrefProtocol)
        {
            ActivateCard(ScardShareMode.Exclusive, dwPrefProtocol);
        }

        /// <summary>
        ///     Activates the card.
        /// </summary>
        /// <param name="dwShareMode">
        ///     A flag that indicates whether other applications may form connections to the card.
        /// </param>
        /// <param name="dwPrefProtocol">
        ///     A bitmask of acceptable protocols for the connection. Possible values may be combined with the OR operation.
        /// </param>
        public void ActivateCard(ScardShareMode dwShareMode, ScardProtocol dwPrefProtocol)
        {
            //_WinSCard.WaitForCardPresent(_ReaderName);

            _WinSCard.Connect(_ReaderName, dwShareMode, dwPrefProtocol);
        }

        /// <summary>
        ///     Disconnects the an established connection to a smart card and closes
        ///     an established resource manager context, freeing any resources allocated
        ///     under that context.
        /// </summary>
        public void Disconnect()
        {
            Disconnect(ScardDisconnect.Unpower);
        }

        /// <summary>
        ///     Disconnects the an established connection to a smart card and closes
        ///     an established resource manager context, freeing any resources allocated
        ///     under that context.
        /// </summary>
        /// <param name="disposition">Action to take on the card in the connected reader on close.</param>
        public void Disconnect(ScardDisconnect disposition)
        {
            _WinSCard.Disconnect(disposition);
            _WinSCard.ReleaseContext();
            _ReaderName = null;
        }

        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="cmdApdu">Hexadecimal string containing the command ADPU.</param>
        /// <returns></returns>
        public RespApdu Exchange(string cmdApdu)
        {
            return Exchange(cmdApdu, null);
        }

        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="cmdApdu">Hexadecimal  string containing the command APDU.</param>
        /// <param name="expectedSw1Sw2">The expected status word SW1SW2.</param>
        /// <returns></returns>
        public RespApdu Exchange(string cmdApdu, ushort? expectedSw1Sw2)
        {
            byte[] responseBuffer = Exchange(HexEncoding.GetBytes(cmdApdu), expectedSw1Sw2);
            var respApdu = new RespApdu(responseBuffer);
            return respApdu;
        }

        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="cmdApdu">The command ADPU.</param>
        /// <returns>The response APDU.</returns>
        public RespApdu Exchange(CmdApdu cmdApdu)
        {
            return Exchange(cmdApdu, null);
        }

        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="cmdApdu">The command ADPU.</param>
        /// <param name="expectedSw1Sw2">The expected status word SW1SW2.</param>
        /// <returns>The response APDU.</returns>
        public RespApdu Exchange(CmdApdu cmdApdu, ushort? expectedSw1Sw2)
        {
            byte[] responseBuffer = Exchange(cmdApdu.GetBytes(), expectedSw1Sw2);
            var respApdu = new RespApdu(responseBuffer);
            return respApdu;
        }

        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="sendBuffer">The command ADPU.</param>
        /// <returns>The response APDU.</returns>
        public byte[] Exchange(byte[] sendBuffer)
        {
            return Exchange(sendBuffer, null);
        }

        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="sendBuffer">The command ADPU.</param>
        /// <param name="expectedSw1Sw2">The expected status word SW1SW2.</param>
        /// <returns>The response APDU.</returns>
        public byte[] Exchange(byte[] sendBuffer, ushort? expectedSw1Sw2)
        {
            byte[] responseBuffer = null;
            Exchange(sendBuffer, out responseBuffer, expectedSw1Sw2);
            return responseBuffer;
        }


        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="sendBuffer">The command ADPU.</param>
        /// <param name="responseBuffer">The response APDU.</param>
        public void Exchange(byte[] sendBuffer, out byte[] responseBuffer)
        {
            Exchange(sendBuffer, out responseBuffer, null);
        }


        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="sendBuffer">The command ADPU.</param>
        /// <param name="responseBuffer">The response APDU.</param>
        /// <param name="expectedSw1Sw2">The expected status word SW1SW2.</param>
        public void Exchange(byte[] sendBuffer, out byte[] responseBuffer, ushort? expectedSw1Sw2)
        {
            int responseLength = 0;
            Exchange(sendBuffer, sendBuffer.Length, out responseBuffer, out responseLength, expectedSw1Sw2);
        }

        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="sendBuffer">The command ADPU.</param>
        /// <param name="sendLength">Length of the command ADPU.</param>
        /// <param name="responseBuffer">The response APDU.</param>
        /// <param name="responseLength">Length of the response APDU.</param>
        public void Exchange(byte[] sendBuffer, int sendLength, out byte[] responseBuffer, out int responseLength)
        {
            Exchange(sendBuffer, sendLength, out responseBuffer, out responseLength, null);
        }

        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="sendBuffer">The command ADPU.</param>
        /// <param name="sendLength">Length of the command ADPU.</param>
        /// <param name="responseBuffer">The response APDU.</param>
        /// <param name="responseLength">Length of the response APDU.</param>
        /// <param name="expectedSw1Sw2">The expected status word SW1SW2.</param>
        public void Exchange(byte[] sendBuffer, int sendLength, out byte[] responseBuffer, out int responseLength,
            ushort? expectedSw1Sw2)
        {
            responseBuffer = null;

            CmdApdu cmdApud;

            if (sendBuffer.Length == sendLength)
            {
                cmdApud = new CmdApdu(sendBuffer);
            }
            else
            {
                var baSendTemp = new byte[sendLength];
                Array.Copy(sendBuffer, baSendTemp, sendLength);
                cmdApud = new CmdApdu(baSendTemp);
            }

            int respBufferSize = 2;

            if ((cmdApud.Le != null))
            {
                respBufferSize = (int) cmdApud.Le + 2;
            }
            var baTempResp = new byte[respBufferSize];
            responseLength = baTempResp.Length;

            Exchange(sendBuffer, sendLength, baTempResp, ref responseLength, expectedSw1Sw2);

            responseBuffer = new byte[responseLength];
            Array.Copy(baTempResp, responseBuffer, responseLength);
        }

        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="sendBuffer">The command ADPU.</param>
        /// <param name="sendLength">Length of the command ADPU.</param>
        /// <param name="responseBuffer">The response APDU.</param>
        /// <param name="responseLength">
        ///     Supplies the length, in bytes, of the response APDU buffer  and
        ///     receives the actual number of bytes received from the smart card.
        /// </param>
        public void Exchange(byte[] sendBuffer, int sendLength, byte[] responseBuffer, ref int responseLength)
        {
            Exchange(sendBuffer, sendLength, responseBuffer, ref responseLength, null);
        }

        /// <summary>
        ///     The function Exchange sends a command APDU to a smart card and returns the response ADPU from the card.
        /// </summary>
        /// <param name="sendBuffer">The command ADPU.</param>
        /// <param name="sendLength">Length of the command ADPU.</param>
        /// <param name="responseBuffer">The response APDU.</param>
        /// <param name="responseLength">
        ///     Supplies the length, in bytes, of the response APDU buffer  and
        ///     receives the actual number of bytes received from the smart card.
        /// </param>
        /// <param name="expectedSw1Sw2">The expected status word SW1SW2.</param>
        public void Exchange(byte[] sendBuffer, int sendLength, byte[] responseBuffer, ref int responseLength,
            ushort? expectedSw1Sw2)
        {
            if (sendBuffer == null)
            {
                throw new ArgumentNullException(nameof(sendBuffer));
            }

            if (responseBuffer == null)
            {
                throw new ArgumentNullException(nameof(responseBuffer));
            }

            _WinSCard.Transmit(sendBuffer, sendLength, responseBuffer, ref responseLength);

            var respApdu = new RespApdu(responseBuffer, responseLength);

            if (expectedSw1Sw2 == null) 
                return;
            // Verify for a valid response status word SW1SW2.
            if (expectedSw1Sw2 != respApdu.SW1SW2)
            {
                throw new ApduException(_WinSCard.TraceSCard, 0, (ushort) expectedSw1Sw2, respApdu.SW1SW2);
            }
        }
    }
}