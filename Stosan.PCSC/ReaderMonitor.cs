using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Stosan.Smartcard.EID;

namespace Stosan.Smartcard
{
    /// <summary>
    ///     Raises <see cref="ReadersChanged" /> when a card reader is plugged in or taken out. Uses the PC/SC "PnP
    ///     notification" reader on a background thread. Like <see cref="CardMonitor" />, the event is raised on the
    ///     thread that made the monitor when that thread has a SynchronizationContext (a WinForms form).
    /// </summary>
    public sealed class ReaderMonitor : IDisposable
    {
        private const string PnpNotification = @"\\?PnP?\Notification";
        private const int Timeout = 500; // ms; how quickly Stop is noticed
        private const int ScardETimeout = unchecked((int) 0x8010000A);

        private readonly SynchronizationContext _Context = SynchronizationContext.Current;
        private volatile bool _Stopping;
        private Thread _Thread;

        /// <summary>The readers after the change (empty when the last one was taken out).</summary>
        public event EventHandler<IReadOnlyList<string>> ReadersChanged;

        public void Start()
        {
            if (_Thread != null) return;
            _Stopping = false;
            _Thread = new Thread(Run) {IsBackground = true, Name = "ReaderMonitor"};
            _Thread.Start();
        }

        /// <summary>Stops watching; waits at most a second for the thread. No events are raised afterwards.</summary>
        public void Stop()
        {
            var thread = _Thread;
            if (thread == null) return;
            _Stopping = true;
            _Thread = null;
            thread.Join(2 * Timeout);
        }

        public void Dispose()
        {
            Stop();
        }

        private void Run()
        {
            SmartcardTrace.Write("ReaderMonitor: watching for readers");
            List<string> known = null;
            while (!_Stopping)
            {
                var context = IntPtr.Zero;
                try
                {
                    // Windows stops the smart card service when the last reader is taken out: then this fails until
                    // a reader is plugged in again.
                    var ret = WinscardWrapper.SCardEstablishContext((uint) ScardScope.User, IntPtr.Zero, IntPtr.Zero, out context);
                    if (ret != 0) throw new SmartcardException(false, "ReaderMonitor.EstablishContext", ret);

                    if (known == null) known = ListReaders();
                    var states = new ScardReaderstate[1];
                    states[0].m_szReader = PnpNotification;
                    states[0].m_dwCurrentState = (uint) known.Count << 16; // the number of readers we know of
                    while (!_Stopping)
                    {
                        ret = WinscardWrapper.SCardGetStatusChange(context, Timeout, states, 1);
                        if (ret == ScardETimeout) continue;
                        if (ret != 0) throw new SmartcardException(false, "ReaderMonitor.GetStatusChange", ret);
                        states[0].m_dwCurrentState = states[0].m_dwEventState & ~(uint) ScardCardState.Changed;
                        Check(ref known);
                    }
                }
                catch (Exception ex)
                {
                    SmartcardTrace.Write($"ReaderMonitor: {ex.Message.Trim()}; trying again in 1 s");
                    if (known != null) Check(ref known); // e.g. the last reader was taken out
                    for (var i = 0; i < 2 && !_Stopping; i++) Thread.Sleep(Timeout);
                }
                finally
                {
                    if (context != IntPtr.Zero) WinscardWrapper.SCardReleaseContext(context);
                }
            }

            SmartcardTrace.Write("ReaderMonitor: stopped");
        }

        /// <summary>Lists the readers again and raises the event when the list changed.</summary>
        private void Check(ref List<string> known)
        {
            var now = ListReaders();
            if (now.SequenceEqual(known)) return;
            known = now;
            SmartcardTrace.Write($"ReaderMonitor: {now.Count} reader(s) now");
            var handler = ReadersChanged;
            if (handler == null) return;
            IReadOnlyList<string> readers = now.AsReadOnly();
            if (_Context == null)
            {
                handler(this, readers);
                return;
            }

            _Context.Post(_ =>
            {
                if (!_Stopping) handler(this, readers);
            }, null);
        }

        private static List<string> ListReaders()
        {
            try
            {
                return EidReader.EnumSmartCardReaders();
            }
            catch (SmartcardException)
            {
                return new List<string>(); // no readers (or no smart card service)
            }
        }
    }
}
