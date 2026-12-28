# DP AimWalk v0.1

An experimental aim-while-moving gameplay mod for Deadly Premonition: The Director's Cut.

## Build Instructions

Requirements:
- GNU Binutils (as and objcopy)
- Windows PowerShell and .NET Framework

Run the following commands in a Linux or WSL environment:

```bash
as --32 AimWalkHook.S -o AimWalkHook.o
objcopy -O binary -j .text AimWalkHook.o AimWalkHook.bin
sha256sum AimWalkHook.bin
```

Expected SHA-256 of AimWalkHook.bin:

```
75c99b6b10a0afaf418dc7a7b7f97c2b6679a2e04706042a29ea7637c16fad3a
```

The C# installer is compiled at runtime by PowerShell using Add-Type.

## Security

The mod modifies the running game's memory. It does not permanently modify DP.exe and performs no network requests.

All source code is provided for inspection. Runtime memory modification may trigger antivirus detections.

## Nexus Mods

https://www.nexusmods.com/deadlypremonition/mods/19

## Credits

Huedas (orgastein on Nexus Mods).
Developed with AI-assisted programming using ChatGPT.
