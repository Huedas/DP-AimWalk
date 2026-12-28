DP AimWalk v0.1 (Experimental)
Deadly Premonition: The Director's Cut — Windows PC
Author: Huedas

ABOUT
DP AimWalk is an experimental runtime movement patch intended to let York
move with WASD while aiming or firing in situations where the original game
restricts movement. It supplements native movement rather than replacing
the camera or weapon handler. It is not a full combat overhaul.

REQUIREMENTS
- A legally obtained Windows PC copy of Deadly Premonition: The Director's Cut.
- Windows PowerShell with Add-Type and the standard .NET/Windows APIs.
- Keyboard and mouse; controller support has not been implemented.
- The exact DP.exe build with SHA-256:
  DDDB03DF288A7B3D1E8C326D31ED0266AD86703B4B6BDBD8E12D6658B1B9305F
  Other builds are not supported; the script refuses mismatched executables.
- No ASI/DLL loader or third-party runtime package is included or required
  by the patch itself. Compatibility with other mods is not guaranteed.

INSTALL AND USE
1. Extract the entire archive into a folder of your choice.
2. Start the game normally and load a safe gameplay area.
3. Alt-Tab to Windows and double-click Enable_AimWalk.cmd.
4. Confirm the script reports "Enabled", then return to the game.
5. Use WASD while aiming, or WASD with your normal firing input.
6. To remove the patch, Alt-Tab and run Disable_AimWalk.cmd, or exit and
   restart the game. Re-enable after each new game process if desired.

HOW IT WORKS
The included PowerShell script compiles the C# installer locally. It checks
the executable hash, image base and target bytes, then installs an x86
runtime hook in the running DP process. The hook supplements horizontal
movement in observed aiming states. States 20–25 receive assistance only
while the left mouse button is held; states 26/27 were identified by tracing.
The game executable and save files are not intentionally written by this patch.
The batch files use PowerShell's process-scoped ExecutionPolicy Bypass
to launch the script; they do not change the machine-wide policy.
The patch performs no network requests. Source and matching assembled
payload are included for inspection.

LIMITATIONS AND SAFETY
This is a research prototype, not a production-ready or universally compatible
mod. Untested weapons and related aiming states may behave differently.
Stationary animations, foot sliding, collision problems, inconsistent movement,
and crashes are possible. Test away from walls and enemies and save first.
If something goes wrong, disable the patch or restart the game immediately.
Do not bypass the executable or hook-byte checks. Other versions and mods
that alter the same code may be incompatible.
Because this patch writes to another running process, security software may
flag it. Review the included source and do not disable security protections
just to run the mod.
The supplied assembly payload was independently rebuilt and matched the
included binary byte-for-byte; this is not a guarantee of runtime safety.

FILES
AimWalk.ps1          PowerShell entry point
AimWalkInstaller.cs  C# runtime patch installer
AimWalkHook.S        x86 assembly source
AimWalkHook.bin      Assembled hook payload
Enable_AimWalk.cmd   Enable for the current running game
Disable_AimWalk.cmd  Restore original call in the current running game

CREDITS
Independent fan modification, not affiliated with the game's creators.
The game and its trademarks belong to their respective owners.
No game executable, localization files, DPfix, or third-party mod is distributed.
Source is included for transparency; no separate open-source license is
declared in this version. Obtain the author's permission before redistribution.
