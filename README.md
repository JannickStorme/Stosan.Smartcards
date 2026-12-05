# Stosan.Smartcards

Read the Belgian electronic identity card (eID) from .NET, **without the eID middleware**.

The library talks to the card directly through PC/SC (`winscard.dll`, part of Windows) with
APDU commands. Nothing has to be installed besides a card reader: no eID software, no 32-bit
DLLs, no PKCS#11 module.

**Remote Desktop and terminal servers.** Because the library only uses the PC/SC API, it also works
in a Remote Desktop (RDP) or terminal server session: Windows redirects the smart card API to the card
reader on the user's own PC, so nothing has to be installed on the server. That is why it was written:
the eID middleware of the time did not work on a terminal server. The original version was used that
way. The newer parts have not been tested over RDP yet; if the reader monitor misses a redirected
reader, the demo app's "Load readers" button lists it.

## What it reads

All of this works without a PIN:

- **Identity**: name, first names, birth date and place, nationality, national number, card
  number, validity, document type, special status and the other fields of the identity file.
  The birth date (with its month in Dutch, French or German) and the validity are also given as
  `DateTime` (`DateOfBirth`, `ValidFrom`, `ValidUntil`), with `IsExpired`.
- **Address**: street, zip code, municipality.
- **Photo** (JPEG), checked against the hash in the identity file (SHA-1, SHA-256 or SHA-384).
- **National Register signatures**: the identity and address files are signed by the National
  Register (RRN). The library checks both signatures offline with the RRN certificate on the card
  (RSA or ECDSA), and checks that certificate against the Belgium Root CA.
- **Certificates**: authentication, signature, Citizen CA, Root CA and RRN, as `X509Certificate2`.
- **Card data**: applet version, life cycle, OS versions (GET CARD DATA).
- **PIN tries left**, asked in a way that does not lower the counter (it depends on the applet
  version; see `EidReader.ReadPinStatus`).

The code follows the specifications for applets 1.1, 1.7 and 1.8; it has been tested on an
applet 1.7 card. There is deliberately no code to verify or
change the PIN, or to sign: three wrong PINs block the card, and a signature is legally binding.
Leave that to the official software.

## Projects

| Folder | What |
| --- | --- |
| `Stosan.PCSC` | The library `Stosan.Smartcard` (C#, .NET 10 and .NET Standard 2.0): PC/SC, APDUs and the eID classes in `Stosan.Smartcard.EID` |
| `Stosan.Smartcard.Tests` | Unit tests (xUnit) |
| `EidReader` | A demo app (VB.NET, WinForms, .NET 10 and .NET Framework 4.8) that shows everything the library reads |
| `Documentation` | Links to the official card documentation |

## Using the library

Install the NuGet package:

```
dotnet add package Stosan.Smartcard
```

```csharp
using Stosan.Smartcard.EID;

var readerName = EidReader.EnumSmartCardReaders()[0];
var identity = new EidReader(readerName).ReadIdentity();
if (identity == null) return; // no card, or not a Belgian eID

Console.WriteLine($"{identity.FirstName} {identity.Surname}, {identity.Address?.Municipality}");
Console.WriteLine($"Photo matches hash: {identity.PhotoVerified}");
Console.WriteLine($"Signed by the National Register: {identity.Signature.IdentityValid}");
Console.WriteLine($"Valid until {identity.ValidUntil:d}, expired: {identity.IsExpired}");
```

Other calls on `EidReader`: `ReadCardInfo()`, `ReadPinStatus()` and `ReadCertificates()`. Each has an
`...Async` version with a `CancellationToken`, e.g. `await reader.ReadIdentityAsync()`; cancelling stops
between two files.

To save what was read: `IdentityExport.ToJson(identity)` (all fields, ISO dates) and
`IdentityExport.ToVCard(identity)` (a vCard 3.0 contact with name, birthday, address and photo, without
the national number). The photo itself is a JPEG in `identity.Photo`.

To react when a card is inserted or removed:

```csharp
using Stosan.Smartcard;

var monitor = new CardMonitor(readerName);
monitor.CardInserted += (s, reader) => { /* read the card */ };
monitor.CardRemoved += (s, reader) => { /* clear the screen */ };
monitor.Start();
```

`ReaderMonitor` does the same for readers: its `ReadersChanged` event fires when a reader is plugged in
or taken out. Made on a WinForms thread, both monitors raise their events on that thread.

## The demo app

`EidReader` reads the card as soon as it is inserted (it can be turned off) and clears the window
when the card is removed. The reader list follows readers that are plugged in or taken out. The Card
panel shows the end of validity (orange in the last 90 days, red when expired), the extra fields, the
photo and signature checks, the card data, the PIN tries and the certificates; a certificate opens in
the Windows certificate window. "Export..." saves the photo (JPEG), the data (JSON) or a contact
(vCard).

## Logging

Set `SmartcardTrace.Enabled = true` to log every step through `System.Diagnostics.Trace`. Card data
is left out: responses are logged as their length and status word only. Set
`SmartcardTrace.IncludeCardData = true` to log the data too, for debugging.

The demo app writes its log to `%LOCALAPPDATA%\Stosan\EidReader\eidreader.log` ("Open log" link,
bottom left). Start it with `--trace-data` to include card data.

## Frameworks

The library is built twice:

- `net10.0` for .NET 10 and later;
- `netstandard2.0` for .NET Framework 4.6.1 and later (tested on 4.8) and older .NET (Core) versions.

A project picks the right one by itself. The few APIs that .NET Standard 2.0 lacks (certificate
loading, ECDSA signatures in DER format, a chain with its own root) are in `Compat.cs`.

The demo app is built for .NET 10 (folder `net10.0-windows`) and for .NET Framework 4.8
(folder `net48`). .NET Framework 4.8 is part of Windows, so that build runs without installing anything.

## Building

Needs the .NET 10 SDK and Windows.

```
dotnet build Stosan.Smartcards.slnx
dotnet test Stosan.Smartcard.Tests
```

The tests use made-up card files and certificates, no card or reader. They run on .NET 10 and on
.NET Framework 4.8, so both builds of the library are tested.

While it reads, the library holds a PC/SC transaction on the card, so other applications (Windows,
a browser with eID) cannot send commands in between. Some card readers now and then fail a transmit
with an I/O error in the middle of a long read, sometimes a few in a row; the library then waits a
little, connects again and reads the file once more (at most five tries).

## History

This is an old project: I wrote it around 2015 for .NET Framework, when there was no .NET library
to be found that read the eID without the middleware, and the middleware did not work on our
terminal server. In 2026 it was modernised with the help of
[Claude Code](https://claude.com/claude-code), Anthropic's AI coding assistant: ported to .NET 10
and .NET Standard 2.0, cleaned up, and extended with the card data, PIN tries, certificates,
National Register signature checks, automatic reading, export and unit tests.

## License

MIT, see [LICENSE](https://github.com/JannickStorme/Stosan.Smartcards/blob/main/LICENSE). The PC/SC layer is based on the smartcard library of Gerhard H. Schalk
and stays under his BSD license; LICENSE lists the files it covers.
