using System;
using System.Threading;

namespace Stosan.Smartcard
{
    /// <summary>
    ///     Watches one reader and raises <see cref="CardInserted" /> and <see cref="CardRemoved" />.
    ///     Uses SCardGetStatusChange on a background thread with its own context. When the monitor is made on a thread
    ///     with a SynchronizationContext (a WinForms form), the events are raised on that thread, so a form can update
    ///     its controls directly. A card that is already in the reader at <see cref="Start" /> raises CardInserted.
    /// </summary>
    public sealed class CardMonitor : IDisposable
    {
        private const int Timeout = 500; // ms; how quickly Stop is noticed
        private const int ScardETimeout = unchecked((int) 0x8010000A);

        private readonly SynchronizationContext _Context = SynchronizationContext.Current;
        private volatile bool _Stopping;
        private Thread _Thread;

        public CardMonitor(string readerName)
        {
            if (string.IsNullOrEmpty(readerName)) throw new ArgumentException("A reader name is needed", nameof(readerName));
            ReaderName = readerName;
        }

        public string ReaderName { get; }

        /// <summary>A card was put in the reader (or was already there at Start). The argument is the reader name.</summary>
        public event EventHandler<string> CardInserted;

        /// <summary>The card was taken out of the reader. The argument is the reader name.</summary>
        public event EventHandler<string> CardRemoved;

        public void Start()
        {
            if (_Thread != null) return;
            _Stopping = false;
            _Thread = new Thread(Run) {IsBackground = true, Name = "CardMonitor " + ReaderName};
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
            SmartcardTrace.Write($"Monitor: watching {ReaderName}");
            bool? present = null;
            while (!_Stopping)
            {
                var context = IntPtr.Zero;
                try
                {
                    var ret = WinscardWrapper.SCardEstablishContext((uint) ScardScope.User, IntPtr.Zero, IntPtr.Zero, out context);
                    if (ret != 0) throw new SmartcardException(false, "Monitor.EstablishContext", ret);

                    var states = new ScardReaderstate[1];
                    states[0].m_szReader = ReaderName;
                    states[0].m_dwCurrentState = (uint) ScardCardState.Unaware;
                    while (!_Stopping)
                    {
                        ret = WinscardWrapper.SCardGetStatusChange(context, Timeout, states, 1);
                        if (ret == ScardETimeout) continue;
                        if (ret != 0) throw new SmartcardException(false, "Monitor.GetStatusChange", ret);

                        var state = states[0].m_dwEventState;
                        states[0].m_dwCurrentState = state & ~(uint) ScardCardState.Changed;
                        var now = (state & (uint) ScardCardState.Present) != 0;
                        if (now == present) continue;

                        // At the start nothing is reported for an empty reader: there was nothing to remove.
                        var first = present == null;
                        present = now;
                        if (now) Raise(CardInserted, "card inserted");
                        else if (!first) Raise(CardRemoved, "card removed");
                    }
                }
                catch (Exception ex)
                {
                    // Reader unplugged, smart card service restarted, ...: try again in a while.
                    SmartcardTrace.Write($"Monitor: {ex.Message}; trying again in 2 s");
                    if (present == true) Raise(CardRemoved, "card gone (reader error)");
                    present = null;
                    for (var i = 0; i < 4 && !_Stopping; i++) Thread.Sleep(Timeout);
                }
                finally
                {
                    if (context != IntPtr.Zero) WinscardWrapper.SCardReleaseContext(context);
                }
            }

            SmartcardTrace.Write($"Monitor: stopped watching {ReaderName}");
        }

        private void Raise(EventHandler<string> handler, string what)
        {
            SmartcardTrace.Write($"Monitor: {what} ({ReaderName})");
            if (handler == null) return;
            if (_Context == null)
            {
                handler(this, ReaderName);
                return;
            }

            _Context.Post(_ =>
            {
                if (!_Stopping) handler(this, ReaderName);
            }, null);
        }
    }
}
