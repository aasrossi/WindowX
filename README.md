# WindowX
<p align="right">Latest Version: 1.0 | Build: 12282026</p>

---

This is a Windows utility that lets you **resize and position any window** to exact dimensions and screen locations with a single shortcut or click. Built in C# with Windows Forms, it rebuilds the classic **Sizer 4.0** feature set for modern Windows — without needing native hook DLLs.

## Historical Tidbit

As an avid gamer I find it very difficult to understand why some games like Fallout76 do not allow users to make their game screen conform to specific monitor sizes outside the realm of their defaults. It is very annoying and Fallout76 isn't the only game which does this. So on my search for the perfect fix I found a program called [Sizer 4.0](https://www.brianapps.net/sizer4/). I loved every aspect of this program, but I really wanted to control the source in case Sizer went by way of RocketDock in the near future; so I made this clone in an effort to have code I can modify indefinitely. I am tired on waiting for developers who do not communicate. There is way too much burn out in this industry.

<br>

## Screenshots

### WindowX UI

<img width="642" height="507" alt="image" src="https://github.com/user-attachments/assets/75c4664a-e3e7-40ab-9c75-ded1115b8c5e" />

<img width="536" height="375" alt="image" src="https://github.com/user-attachments/assets/eed47b76-da4d-42eb-a554-cc88ad9ed6bf" />

<br><br>


## Why Use WindowX?

- **Exact window sizes, every time:** Stop dragging window edges by hand. Snap any app to an exact pixel size, left/right split, fullscreen, or custom spot on your screen in one click.

- **No weird Windows 11 gaps:** Windows 11 adds invisible shadow borders around windows that throw off normal resizers. WindowX automatically accounts for those borders so your windows line up flush and pixel-accurate.

- **Works with your existing Sizer 4 setup:** Already have a `sizer.xml` file from Sizer 4? WindowX reads it right out of the box and saves its own settings in the same clean format.

- **No invasive hook DLLs:** Built purely in C# WinForms—no injected native hook DLLs, no heavy background bloat, and no telemetry.

---

## How It Works (The Simple Version)

WindowX sits quietly in your **Windows system tray** until you need it:

- **Summon it anywhere:** Press `Ctrl + Win + Z` (or click the tray icon) to pop open your list of saved window sizes and positions.

- **Pick a preset (or hit its hotkey):** Click the size you want—or press its custom global hotkey—and your active window instantly jumps to that exact size and spot on whichever monitor it is currently on.

- **Run C# macros when you want more power:** Need custom window logic? WindowX includes built-in C# macro scripting so you can automate layouts without freezing the app.

---

## Key Features

- **Custom size & position presets:** Define monitor-relative or exact custom coordinates, formulas, and left, right, or fullscreen snaps.

- **Global hotkeys:** Open the quick popup anytime with `Ctrl + Win + Z`, or assign optional hotkeys directly to your favorite presets.

- **Monitor-aware & pixel-accurate:** Uses `MonitorFromWindow` and DWM extended-frame bounds to keep windows on their current monitor and exclude Windows 11's invisible shadow borders.

- **Sizer 4.0 compatibility:** Persists configuration in `sizer.xml` and reads existing Sizer 4 configuration files.

- **Built-in C# macro scripting:** Powered by Roslyn (`Microsoft.CodeAnalysis.CSharp.Scripting`) with UI protection so scripts run smoothly without locking up the interface.

- **Clean system tray menu:** Lightweight tray host with a streamlined 6-item popup menu that stays out of your way until you call it.

---

## Requirements

- **Operating System:** Windows 10 or Windows 11 (64-bit)

- **Build Tools (to build from source):** Visual Studio 2022 (or newer) with the **.NET desktop development** workload installed

---

## How to Build in Visual Studio

### Step 1: Install Visual Studio

1. Download and install **Visual Studio 2022** (the free **Community** edition works great).

2. During installation (or via the **Visual Studio Installer**), check the box for **.NET desktop development** and finish the install.

### Step 2: Open the Project

1. Download this repository (click the green **Code** button on GitHub → **Download ZIP**, then extract it) or clone it with Git.

2. Open the extracted folder and double-click `WindowX.sln` (or open Visual Studio first and go to **File → Open → Project/Solution** and select `WindowX.sln`).

3. Wait a few seconds for Visual Studio to automatically restore the required NuGet packages (such as `Microsoft.CodeAnalysis.CSharp.Scripting`). If it does not happen automatically, right-click the solution in **Solution Explorer** and click **Restore NuGet Packages**.


### Step 3: Build and Run

1. In the top toolbar, change the configuration dropdown from **Debug** to **Release**.

2. Click **Build → Build Solution** in the top menu (or press `Ctrl + Shift + B`).

3. Check the **Output** window at the bottom to confirm the build succeeded with `0 failed`.

4. To run WindowX right away, press **F5** (or click the green **Start** button). To run the compiled `.exe` directly without Visual Studio, open your project's `bin\Release\` folder and launch `WindowX.exe`.

---

### Optional: Publish a Portable Folder

1. In **Solution Explorer**, right-click the **WindowX** project and click **Publish**.

2. Choose **Folder** as the target, pick your output location, and click **Publish**.

3. Copy the entire published folder wherever you want to run WindowX—keep `WindowX.exe` together with its `.dll` files.

---

### Build from the Command Line (Alternative)

If you prefer using a terminal instead of Visual Studio, open PowerShell in the repository folder and run:

```powershell
dotnet build -c Release
```
