========================================================================
XboxMode Eyefinity Launcher (v0.0.0.1 - Proof of Concept)
========================================================================
A lightweight wrapper that lets AMD Software: Adrenalin Edition hook the 
Windows 11 Xbox Full Screen Experience (Win + F11) to automatically 
merge multi-monitor setups using AMD Eyefinity.

NOTE: This v0.0.0.1 build is a working proof of concept released as-is. 
Full C# source code is included so more experienced hands can take over, 
refine the exit behavior, and expand functionality.

------------------------------------------------------------------------
WHAT IS INCLUDED
------------------------------------------------------------------------
- XboxMode.exe : Ready-to-use launcher executable (v0.0.0.1)
- XboxMode.cs  : Full C# source code (for transparency and development)
- XboxMode.ico : Application icon
- README.txt   : Setup, usage, and build instructions

------------------------------------------------------------------------
SETUP INSTRUCTIONS
------------------------------------------------------------------------
1. Extract the Files
   Move "XboxMode.exe" to a permanent folder on your PC 
   (for example: C:\Tools\XboxMode.exe).

2. Add to AMD Adrenalin
   - Open "AMD Software: Adrenalin Edition".
   - Navigate to Gaming > Games.
   - Click the three dots (...) in the top-right corner and select 
     "Add a Game".
   - Browse to your folder and select "XboxMode.exe".
   - Click on the newly added "XboxMode" profile in Adrenalin and toggle 
     "Launch with AMD Eyefinity" to ON.

3. Pin to Taskbar (Optional)
   - Right-click "XboxMode.exe" in File Explorer and select 
     "Pin to taskbar" for one-click access.

------------------------------------------------------------------------
HOW TO USE
------------------------------------------------------------------------
- Entering Xbox Mode:
  Click "XboxMode.exe". Adrenalin will merge your displays via Eyefinity, 
  wait 3.5 seconds for the display reset to finish, press Win + F11 to 
  open Xbox Mode, and bring the Xbox interface to the foreground.

- Known Proof-of-Concept Limitation (v0.0.0.1):
  Exiting Xbox Mode does not yet automatically terminate Eyefinity. After 
  returning to the desktop, turn off Eyefinity manually in AMD Adrenalin 
  (Settings > Display > Discard) and end "XboxMode.exe" in Task Manager if 
  still running.

------------------------------------------------------------------------
BUILDING FROM SOURCE
------------------------------------------------------------------------
No third-party tools are required to compile XboxMode.cs on Windows 11. 
Open Terminal in the folder containing the files and run:

& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /win32icon:"XboxMode.ico" /out:XboxMode.exe XboxMode.cs
========================================================================
