#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif

// The P/Invoke calls go to winscard.dll, so this library only works on Windows for now.
// (Linux has the same API in pcsc-lite, but with other type sizes: DWORD is 64-bit there.)
#if NET5_0_OR_GREATER
[assembly: SupportedOSPlatform("windows")]
#endif
