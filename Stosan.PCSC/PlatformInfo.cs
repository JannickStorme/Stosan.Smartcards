using System.Runtime.Versioning;

// The P/Invoke calls go to winscard.dll, so this library only works on Windows for now.
// (Linux has the same API in pcsc-lite, but with other type sizes: DWORD is 64-bit there.)
[assembly: SupportedOSPlatform("windows")]
