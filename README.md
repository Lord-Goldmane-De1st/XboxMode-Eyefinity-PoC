# 🎮 XboxMode Eyefinity Launcher (V0.0.0.1 — Proof of Concept)

A lightweight C# wrapper that lets **AMD Software: Adrenalin Edition** hook the **Windows 11 Full Screen Experience (`Win + F11`)** to automatically merge multi-monitor setups using **AMD Eyefinity**.

> **NOTE:** This is a **`V0.0.0.1`** proof-of-concept release provided **as-is**. It is shared openly so more experienced hands, modders, Microsoft/Xbox, or AMD can take over, refine the exit hook/teardown behavior, and expand functionality. You are explicitly permitted and encouraged to fork, modify, and redistribute this project.

---

## 🎥 Video Showcase
https://youtu.be

---

## 📦 What's Included
- **`XboxMode.exe`** — Ready-to-run launcher executable (`V0.0.0.1`)
- **`XboxMode.cs`** — Full C# source code (for transparency and development)
- **`XboxMode.ico`** — Custom launcher icon
- **`XboxMode-README.txt`** — Setup, usage, and build instructions

---

## 🚀 Setup Instructions

1. **Extract the Files:**
   - Extract `XboxMode.exe` to a permanent folder on your PC (for example: `C:\Tools\XboxMode\`).

2. **Add to AMD Adrenalin:**
   - Open **AMD Software: Adrenalin Edition**.
   - Navigate to **Gaming → Games**.
   - Click the three dots (**`...`**) in the top-right corner and select **"Add a Game"**.
   - Browse to and select **`XboxMode.exe`**.
   - Click on the newly added profile in Adrenalin and toggle **"Launch with AMD Eyefinity"** to **On**.

3. **Pin to Taskbar (Recommended):**
   - Right-click **`XboxMode.exe`** in File Explorer and select **"Pin to taskbar"** for one-click launch and easy closing on exit.

---

## 🕹️ How to Use & Known PoC Limitations

- **Launch:** Click **`XboxMode.exe`**. Adrenalin will merge your displays via Eyefinity, and Windows will enter Xbox Full Screen Experience (`Win + F11`).
- **Exit:** Press **`Win + F11`** to exit Xbox Mode.
- **Known Proof of Concept Limitation (`V0.0.0.1`):**
  - Exiting Xbox Mode does **not** yet automatically close `XboxMode.exe` or terminate Eyefinity. After exiting Xbox Mode, close the pinned **`XboxMode.exe`** window from your taskbar (or open **AMD Software: Adrenalin Edition → Settings → Display** and click **"Discard Eyefinity"**) to return to your standard extended desktop.

---

## 🛠️ Building From Source

No third-party tools are required to compile `XboxMode.cs` on Windows 11. Open **Windows Terminal** in the folder containing the files and run:

```cmd
"C:\Windows\Microsoft.NET\Framework64\v4.\(0.30319\csc.\)exe" /target:winexe /win32icon:"XboxMode.ico" /out:XboxMode.exe XboxMode.cs
```
