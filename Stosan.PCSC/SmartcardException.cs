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

namespace Stosan.Smartcard
{
    /// <summary>
    ///     The exception that is thrown when a WinScard function error occurs.
    /// </summary>
    public class SmartcardException : ApplicationException
    {
        // Fields
        private readonly string _Message;
        private readonly int _Status;

        /// <summary>
        ///     Initializes a new instance of the <see cref="SmartcardException" /> class.
        /// </summary>
        /// <param name="enableTrace">if set to <c>true</c> [enable trace].</param>
        /// <param name="functionName">Name of the  PC/SC API function.</param>
        /// <param name="status">The WinSCard status value.</param>
        public SmartcardException(bool enableTrace, string functionName, int status)
        {
            WinSCardFunctionName = functionName;

            _Status = status;

            switch ((ScardError) _Status)
            {
                case ScardError.SCARD_F_INTERNAL_ERROR:
                    _Message += "An internal consistency check failed!";
                    break;
                case ScardError.SCARD_E_CANCELLED:
                    _Message += "The action was cancelled by an SCardCancel request!";
                    break;
                case ScardError.SCARD_E_INVALID_HANDLE:
                    _Message += "The supplied handle was invalid!";
                    break;
                case ScardError.SCARD_E_INVALID_PARAMETER:
                    _Message += "One or more of the supplied parameters could not be properly interpreted!";
                    break;
                case ScardError.SCARD_E_INVALID_TARGET:
                    _Message += "Registry startup information is missing or invalid!";
                    break;
                case ScardError.SCARD_E_NO_MEMORY:
                    _Message += "Not enough memory available to complete this command!";
                    break;
                case ScardError.SCARD_F_WAITED_TOO_LONG:
                    _Message += "An internal consistency timer has expired!";
                    break;
                case ScardError.SCARD_E_INSUFFICIENT_BUFFER:
                    _Message += "The data buffer to receive returned data is too small for the returned data!";
                    break;
                case ScardError.SCARD_E_UNKNOWN_READER:
                    _Message += "The specified reader name is not recognized!";
                    break;
                case ScardError.SCARD_E_TIMEOUT:
                    _Message += "The user-specified timeout value has expired!";
                    break;
                case ScardError.SCARD_E_SHARING_VIOLATION:
                    _Message += "The smart card cannot be accessed because of other connections outstanding!";
                    break;
                case ScardError.SCARD_E_NO_SMARTCARD:
                    _Message += "The operation requires a Smart Card, but no Smart Card is currently in the device!";
                    break;
                case ScardError.SCARD_E_UNKNOWN_CARD:
                    _Message += "The specified smart card name is not recognized!";
                    break;
                case ScardError.SCARD_E_CANT_DISPOSE:
                    _Message += "The system could not dispose of the media in the requested manner!";
                    break;
                case ScardError.SCARD_E_PROTO_MISMATCH:
                    _Message +=
                        "The requested protocols are incompatible with the protocol currently in use with the smart card!";
                    break;
                case ScardError.SCARD_E_NOT_READY:
                    _Message += "The reader or smart card is not ready to accept commands!";
                    break;
                case ScardError.SCARD_E_INVALID_VALUE:
                    _Message += "One or more of the supplied parameters values could not be properly interpreted!";
                    break;
                case ScardError.SCARD_E_SYSTEM_CANCELLED:
                    _Message += "The action was cancelled by the system, presumably to log off or shut down!";
                    break;
                case ScardError.SCARD_F_COMM_ERROR:
                    _Message += "An internal communications error has been detected!";
                    break;
                case ScardError.SCARD_F_UNKNOWN_ERROR:
                    _Message += "An internal error has been detected, but the source is unknown!";
                    break;
                case ScardError.SCARD_E_INVALID_ATR:
                    _Message += "An ATR obtained from the registry is not a valid ATR string!";
                    break;
                case ScardError.SCARD_E_NOT_TRANSACTED:
                    _Message += "An attempt was made to end a non-existent transaction!";
                    break;
                case ScardError.SCARD_E_READER_UNAVAILABLE:
                    _Message += "The specified reader is not currently available for use!";
                    break;
                case ScardError.SCARD_P_SHUTDOWN:
                    _Message += "The operation has been aborted to allow the server application to exit!";
                    break;
                case ScardError.SCARD_E_PCI_TOO_SMALL:
                    _Message += "The PCI Receive buffer was too small!";
                    break;
                case ScardError.SCARD_E_READER_UNSUPPORTED:
                    _Message += "The reader driver does not meet minimal requirements for support!";
                    break;
                case ScardError.SCARD_E_DUPLICATE_READER:
                    _Message += "The reader driver did not produce a unique reader name!";
                    break;
                case ScardError.SCARD_E_CARD_UNSUPPORTED:
                    _Message += "The smart card does not meet minimal requirements for support!";
                    break;
                case ScardError.SCARD_E_NO_SERVICE:
                    _Message += "The Smart card resource manager is not running!";
                    break;
                case ScardError.SCARD_E_SERVICE_STOPPED:
                    _Message += "The Smart card resource manager has shut down!";
                    break;
                case ScardError.SCARD_E_UNEXPECTED:
                    _Message += "An unexpected card error has occurred!";
                    break;
                case ScardError.SCARD_E_ICC_INSTALLATION:
                    _Message += "No Primary Provider can be found for the smart card!";
                    break;
                case ScardError.SCARD_E_ICC_CREATEORDER:
                    _Message += "The requested order of object creation is not supported!";
                    break;
                case ScardError.SCARD_E_UNSUPPORTED_FEATURE:
                    _Message += "This smart card does not support the requested feature!";
                    break;
                case ScardError.SCARD_E_DIR_NOT_FOUND:
                    _Message += "The identified directory does not exist in the smart card!";
                    break;
                case ScardError.SCARD_E_FILE_NOT_FOUND:
                    _Message += "The identified file does not exist in the smart card!";
                    break;
                case ScardError.SCARD_E_NO_DIR:
                    _Message += "The supplied path does not represent a smart card directory!";
                    break;
                case ScardError.SCARD_E_NO_FILE:
                    _Message += "The supplied path does not represent a smart card file!";
                    break;
                case ScardError.SCARD_E_NO_ACCESS:
                    _Message += "Access is denied to this file!";
                    break;
                case ScardError.SCARD_E_WRITE_TOO_MANY:
                    _Message += "The smartcard does not have enough memory to store the information!";
                    break;
                case ScardError.SCARD_E_BAD_SEEK:
                    _Message += "There was an error trying to set the smart card file object pointer!";
                    break;
                case ScardError.SCARD_E_INVALID_CHV:
                    _Message += "The supplied PIN is incorrect!";
                    break;
                case ScardError.SCARD_E_UNKNOWN_RES_MNG:
                    _Message += "An unrecognized error code was returned from a layered component!";
                    break;
                case ScardError.SCARD_E_NO_SUCH_CERTIFICATE:
                    _Message += "The requested certificate does not exist!";
                    break;
                case ScardError.SCARD_E_CERTIFICATE_UNAVAILABLE:
                    _Message += "The requested certificate could not be obtained!";
                    break;
                case ScardError.SCARD_E_NO_READERS_AVAILABLE:
                    _Message += "Cannot find a smart card reader!";
                    break;
                case ScardError.SCARD_E_COMM_DATA_LOST:
                    _Message += "A communications error with the smart card has been detected. Retry the operation!";
                    break;
                case ScardError.SCARD_E_NO_KEY_CONTAINER:
                    _Message += "The requested key container does not exist on the smart card!";
                    break;
                case ScardError.SCARD_E_SERVER_TOO_BUSY:
                    _Message += "The Smart card resource manager is too busy to complete this operation!";
                    break;
                case ScardError.SCARD_W_UNSUPPORTED_CARD:
                    _Message += "The reader cannot communicate with the smart card, due to ATR configuration conflicts!";
                    break;
                case ScardError.SCARD_W_UNRESPONSIVE_CARD:
                    _Message += "The smart card is not responding to a reset!";
                    break;
                case ScardError.SCARD_W_UNPOWERED_CARD:
                    _Message += "Power has been removed from the smart card, so that further communication is not possible!";
                    break;
                case ScardError.SCARD_W_RESET_CARD:
                    _Message += "The smart card has been reset, so any shared state information is invalid!";
                    break;
                case ScardError.SCARD_W_REMOVED_CARD:
                    _Message += "The smart card has been removed, so that further communication is not possible!";
                    break;
                case ScardError.SCARD_W_SECURITY_VIOLATION:
                    _Message += "Access was denied because of a security violation!";
                    break;
                case ScardError.SCARD_W_WRONG_CHV:
                    _Message += "The card cannot be accessed because the wrong PIN was presented!";
                    break;
                case ScardError.SCARD_W_CHV_BLOCKED:
                    _Message +=
                        "The card cannot be accessed because the maximum number of PIN entry attempts has been reached!";
                    break;
                case ScardError.SCARD_W_EOF:
                    _Message += "The end of the smart card file has been reached!";
                    break;
                case ScardError.SCARD_W_CANCELLED_BY_USER:
                    _Message += "The action was cancelled by the user!";
                    break;
                case ScardError.SCARD_W_CARD_NOT_AUTHENTICATED:
                    _Message += "No PIN was presented to the smart card!";
                    break;
                case ScardError.SCARD_W_CACHE_ITEM_NOT_FOUND:
                    _Message += "The requested item could not be found in the cache!";
                    break;
                case ScardError.SCARD_W_CACHE_ITEM_STALE:
                    _Message += "The requested cache item is too old and was deleted from the cache!";
                    break;
                case ScardError.SCARD_W_CACHE_ITEM_TOO_BIG:
                    _Message += "The new cache item exceeds the maximum per-item size defined for the cache!";
                    break;
                case ScardError.SCARD_S_SUCCESS:
                    break;
                default:
                    // Not a PC/SC code, e.g. 0x45D (ERROR_IO_DEVICE) from the reader driver: use the Windows text.
                    _Message += new System.ComponentModel.Win32Exception(status).Message;
                    break;
            }
            Trace.WriteLineIf(enableTrace, functionName + " Error 0x" + status.ToString("X08") + ": " + _Message);
        }


        /// <summary>
        ///     Gets a message that describes the current exception.
        /// </summary>
        /// <value></value>
        /// <returns>The error message that explains the reason for the exception, or an empty string("").</returns>
        public override string Message => _Message;

        /// <summary>
        ///     Gets the status.
        /// </summary>
        /// <value>The status.</value>
        public int Status => _Status;

        /// <summary>
        ///     Gets the name of the PC/SC API function name.
        /// </summary>
        /// <value>The name of the WinSCard function.</value>
        public string WinSCardFunctionName { get; }
    }
}