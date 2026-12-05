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

using Stosan.Smartcard.Apdu;

namespace Stosan.Smartcard
{
    /// <summary>
    ///     A high level PC/SC API: connect to a reader, activate the card, exchange APDUs, disconnect.
    /// </summary>
    internal class SmartcardReader
    {
        private readonly WinSCard _WinSCard = new WinSCard(); // tracing follows SmartcardTrace.Enabled
        private string _ReaderName;

        public WinSCard WinSCard => _WinSCard;

        /// <summary>
        ///     Establishes the smart card resource manager context and selects the specified reader.
        /// </summary>
        /// <param name="readerName">The name of the reader that contains the target card.</param>
        public void Connect(string readerName)
        {
            _WinSCard.EstablishContext(ScardScope.System);
            _ReaderName = readerName;
        }

        /// <summary>
        ///     Activates the card.
        /// </summary>
        /// <param name="dwShareMode">A flag that indicates whether other applications may form connections to the card.</param>
        /// <param name="dwPrefProtocol">
        ///     A bitmask of acceptable protocols for the connection. Possible values may be combined with the OR operation.
        /// </param>
        public void ActivateCard(ScardShareMode dwShareMode, ScardProtocol dwPrefProtocol)
        {
            _WinSCard.Connect(_ReaderName, dwShareMode, dwPrefProtocol);
        }

        /// <summary>
        ///     Disconnects from the card (and powers it down) and closes the resource manager context.
        /// </summary>
        public void Disconnect()
        {
            _WinSCard.Disconnect(ScardDisconnect.Unpower);
            _WinSCard.ReleaseContext();
            _ReaderName = null;
        }

        /// <summary>
        ///     Sends a command APDU to the card and returns the response APDU.
        /// </summary>
        public RespApdu Exchange(CmdApdu cmdApdu)
        {
            var sendBuffer = cmdApdu.GetBytes();
            // Room for the expected data (Le) and the status word SW1SW2.
            var responseBuffer = new byte[(cmdApdu.Le == null ? 0 : (int) cmdApdu.Le) + 2];
            var responseLength = responseBuffer.Length;
            _WinSCard.Transmit(sendBuffer, sendBuffer.Length, responseBuffer, ref responseLength);
            return new RespApdu(responseBuffer, responseLength);
        }
    }
}
