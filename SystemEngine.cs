using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using Microsoft.Win32;

namespace GameBoosterPro
{
    public class HardwareProfile
    {
        public string CpuName = "Detectando CPU...";
        public int CpuCores = Environment.ProcessorCount;
        public int CpuThreads = Environment.ProcessorCount;
        public int CpuMaxMhz = 0;

        public string GpuName = "Detectando GPU...";
        public string GpuDriver = "N/A";
        public long GpuVramMb = 0;
        public int MonitorRefreshHz = 60;
        public int MonitorMaxSupportedHz = 60;
        public string MonitorResolution = "1920x1080";

        public long RamTotalGb = 0;
        public int RamSpeedMhz = 0;
        public int RamModules = 0;

        public string OsName = "Windows";
        public string OsBuild = "";

        public string NetworkAdapter = "Ethernet / Rede";
        public string ActivePowerPlanName = "Desconhecido";
        public string ActivePowerPlanGuid = "";

        public List<DiskInfoItem> Disks = new List<DiskInfoItem>();
        public List<PowerPlanItem> PowerPlans = new List<PowerPlanItem>();

        public bool IsAmdCpu { get { return CpuName != null && CpuName.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0; } }
        public bool IsIntelCpu { get { return CpuName != null && CpuName.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0; } }
        public bool IsAmdGpu { get { return GpuName != null && (GpuName.IndexOf("Radeon", StringComparison.OrdinalIgnoreCase) >= 0 || GpuName.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0); } }
        public bool IsNvidiaGpu { get { return GpuName != null && (GpuName.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0 || GpuName.IndexOf("GeForce", StringComparison.OrdinalIgnoreCase) >= 0 || GpuName.IndexOf("RTX", StringComparison.OrdinalIgnoreCase) >= 0 || GpuName.IndexOf("GTX", StringComparison.OrdinalIgnoreCase) >= 0); } }
        public bool IsIntelGpu { get { return GpuName != null && GpuName.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0; } }
        public bool IsLowThreadCpu { get { return CpuThreads <= 6; } }
        public bool IsHybridIntelCpu
        {
            get
            {
                if (!IsIntelCpu || CpuName == null) return false;
                return CpuName.IndexOf("12th", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("13th", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("14th", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("Ultra", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("-12", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("-13", StringComparison.OrdinalIgnoreCase) >= 0
                    || CpuName.IndexOf("-14", StringComparison.OrdinalIgnoreCase) >= 0;
            }
        }
        public string GpuVendorLabel
        {
            get
            {
                if (IsNvidiaGpu) return "NVIDIA";
                if (IsAmdGpu) return "AMD Radeon";
                if (IsIntelGpu) return "Intel Graphics";
                return "GPU";
            }
        }
        public string CpuVendorLabel
        {
            get
            {
                if (IsAmdCpu) return "AMD Ryzen";
                if (IsIntelCpu) return "Intel Core";
                return "CPU";
            }
        }
    }

    public class DiskInfoItem
    {
        public string DriveLetter;
        public string Label;
        public double TotalGb;
        public double FreeGb;
        public double UsedPercent;
    }

    public class PowerPlanItem
    {
        public string Guid;
        public string Name;
        public bool IsActive;
    }

    public class AppSettings
    {
        public bool StartWithWindows = false;
        public bool AutoBoostCs2Priority = true;
        public bool ForceHighPerfPowerPlan = true;
        public bool ClearRamOnBoost = true;
        public bool FlushDnsOnBoost = true;
        public bool KillBloatOnBoost = true;

        private static string ConfigPath
        {
            get
            {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GameBoosterPro");
                return Path.Combine(dir, "config.ini");
            }
        }

        public static AppSettings Load()
        {
            AppSettings s = new AppSettings();
            try
            {
                // Sync StartWithWindows with actual Registry
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (rk != null) s.StartWithWindows = rk.GetValue("PCBoosterPro") != null;
                }

                if (File.Exists(ConfigPath))
                {
                    string[] lines = File.ReadAllLines(ConfigPath);
                    foreach (string line in lines)
                    {
                        int idx = line.IndexOf('=');
                        if (idx <= 0) continue;
                        string k = line.Substring(0, idx).Trim();
                        string v = line.Substring(idx + 1).Trim();
                        bool bv = (v == "1" || v.Equals("true", StringComparison.OrdinalIgnoreCase));
                        if (k == "AutoBoostCs2Priority") s.AutoBoostCs2Priority = bv;
                        else if (k == "ForceHighPerfPowerPlan") s.ForceHighPerfPowerPlan = bv;
                        else if (k == "ClearRamOnBoost") s.ClearRamOnBoost = bv;
                        else if (k == "FlushDnsOnBoost") s.FlushDnsOnBoost = bv;
                        else if (k == "KillBloatOnBoost") s.KillBloatOnBoost = bv;
                    }
                }
            }
            catch { }
            return s;
        }

        public void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(ConfigPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("AutoBoostCs2Priority=" + (AutoBoostCs2Priority ? "1" : "0"));
                sb.AppendLine("ForceHighPerfPowerPlan=" + (ForceHighPerfPowerPlan ? "1" : "0"));
                sb.AppendLine("ClearRamOnBoost=" + (ClearRamOnBoost ? "1" : "0"));
                sb.AppendLine("FlushDnsOnBoost=" + (FlushDnsOnBoost ? "1" : "0"));
                sb.AppendLine("KillBloatOnBoost=" + (KillBloatOnBoost ? "1" : "0"));
                File.WriteAllText(ConfigPath, sb.ToString(), Encoding.UTF8);

                // Apply startup registry
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (rk != null)
                    {
                        if (StartWithWindows)
                        {
                            string exe = Process.GetCurrentProcess().MainModule.FileName;
                            rk.SetValue("PCBoosterPro", "\"" + exe + "\"");
                        }
                        else
                        {
                            if (rk.GetValue("PCBoosterPro") != null)
                                rk.DeleteValue("PCBoosterPro", false);
                        }
                    }
                }
            }
            catch { }
        }
    }

    public class CleanTargetItem
    {
        public string Id;
        public string Category; // "Temp", "Cache", "Leftover"
        public string Name;
        public string Description;
        public List<string> Paths = new List<string>();
        public long SizeBytes;
        public int FileCount;
        public bool Selected = true;
        public bool RequiresAdmin = false;
        public bool IsSpecialAction = false; // e.g., RecycleBin, FlushDns, RegistryKey, BrokenShortcut
        public string RegistrySubKey;
        public bool IsHklm = false;
    }

    public class StartupEntryItem
    {
        public string Name;
        public string Command;
        public string Source; // "HKCU", "HKLM", "StartupFolder"
        public bool CanDelete;
    }

    public class DetectedGameItem
    {
        public string Name;
        public string ExePath;
        public bool HighPerfGpuEnabled;
    }

    public static class SystemEngine
    {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern uint SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint dwFlags);

        [DllImport("psapi.dll")]
        public static extern int EmptyWorkingSet(IntPtr hwProc);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        private struct DEVMODE
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmDeviceName;
            public short dmSpecVersion;
            public short dmDriverVersion;
            public short dmSize;
            public short dmDriverExtra;
            public int dmFields;
            public int dmPositionX;
            public int dmPositionY;
            public int dmDisplayOrientation;
            public int dmDisplayFixedOutput;
            public short dmColor;
            public short dmDuplex;
            public short dmYResolution;
            public short dmTTOption;
            public short dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmFormName;
            public short dmLogPixels;
            public int dmBitsPerPel;
            public int dmPelsWidth;
            public int dmPelsHeight;
            public int dmDisplayFlags;
            public int dmDisplayFrequency;
            public int dmICMMethod;
            public int dmICMIntent;
            public int dmMediaType;
            public int dmDitherType;
            public int dmReserved1;
            public int dmReserved2;
            public int dmPanningWidth;
            public int dmPanningHeight;
        }

        [DllImport("user32.dll", CharSet = CharSet.Ansi)]
        private static extern bool EnumDisplaySettings(string lpszDeviceName, int iModeNum, ref DEVMODE lpDevMode);

        private const int ENUM_CURRENT_SETTINGS = -1;

        public static void DetectMonitorRefreshRates(out int currentHz, out int maxSupportedHz, out int width, out int height)
        {
            currentHz = 60;
            maxSupportedHz = 60;
            width = 1920;
            height = 1080;
            try
            {
                DEVMODE cur = new DEVMODE();
                cur.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
                if (EnumDisplaySettings(null, ENUM_CURRENT_SETTINGS, ref cur))
                {
                    if (cur.dmDisplayFrequency > 0) currentHz = cur.dmDisplayFrequency;
                    if (cur.dmPelsWidth > 0) width = cur.dmPelsWidth;
                    if (cur.dmPelsHeight > 0) height = cur.dmPelsHeight;
                    maxSupportedHz = currentHz;
                }

                DEVMODE mode = new DEVMODE();
                mode.dmSize = (short)Marshal.SizeOf(typeof(DEVMODE));
                int i = 0;
                while (EnumDisplaySettings(null, i, ref mode))
                {
                    if (mode.dmPelsWidth == width && mode.dmPelsHeight == height && mode.dmDisplayFrequency > maxSupportedHz)
                    {
                        maxSupportedHz = mode.dmDisplayFrequency;
                    }
                    i++;
                    if (i > 500) break;
                }
            }
            catch { }
        }

        private const uint SHERB_NOCONFIRMATION = 0x00000001;
        private const uint SHERB_NOPROGRESSUI = 0x00000002;
        private const uint SHERB_NOSOUND = 0x00000004;

        public static bool IsAdministrator()
        {
            try
            {
                WindowsIdentity id = WindowsIdentity.GetCurrent();
                WindowsPrincipal principal = new WindowsPrincipal(id);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch { return false; }
        }

        public static bool RestartAsAdmin()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = Process.GetCurrentProcess().MainModule.FileName;
                psi.UseShellExecute = true;
                psi.Verb = "runas";
                Process.Start(psi);
                return true;
            }
            catch { return false; }
        }

        public static string RunCommandOutput(string fileName, string args, int timeoutMs)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(fileName, args);
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                using (Process p = Process.Start(psi))
                {
                    string output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(timeoutMs);
                    return output;
                }
            }
            catch { return ""; }
        }

        public static bool RunCommandSilent(string fileName, string args, int timeoutMs)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(fileName, args);
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                using (Process p = Process.Start(psi))
                {
                    p.WaitForExit(timeoutMs);
                    return p.ExitCode == 0;
                }
            }
            catch { return false; }
        }

        public static string FormatBytes(long bytes)
        {
            if (bytes < 0) bytes = 0;
            if (bytes >= 1024L * 1024L * 1024L)
                return string.Format("{0:F2} GB", (double)bytes / (1024.0 * 1024.0 * 1024.0));
            if (bytes >= 1024L * 1024L)
                return string.Format("{0:F1} MB", (double)bytes / (1024.0 * 1024.0));
            if (bytes >= 1024L)
                return string.Format("{0:F0} KB", (double)bytes / 1024.0);
            return string.Format("{0} B", bytes);
        }

        // ================= HARDWARE DETECTION =================
        public static HardwareProfile DetectHardware()
        {
            HardwareProfile hw = new HardwareProfile();

            // CPU
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name, NumberOfCores, NumberOfLogicalProcessors, MaxClockSpeed FROM Win32_Processor"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        hw.CpuName = Convert.ToString(obj["Name"]).Trim();
                        hw.CpuCores = Convert.ToInt32(obj["NumberOfCores"]);
                        hw.CpuThreads = Convert.ToInt32(obj["NumberOfLogicalProcessors"]);
                        hw.CpuMaxMhz = Convert.ToInt32(obj["MaxClockSpeed"]);
                        break;
                    }
                }
            }
            catch
            {
                try
                {
                    using (RegistryKey rk = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0"))
                    {
                        if (rk != null) hw.CpuName = Convert.ToString(rk.GetValue("ProcessorNameString")).Trim();
                    }
                }
                catch { }
            }

            // GPU
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Name, DriverVersion, AdapterRAM, CurrentRefreshRate, CurrentHorizontalResolution, CurrentVerticalResolution FROM Win32_VideoController"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        string name = Convert.ToString(obj["Name"]);
                        if (string.IsNullOrEmpty(name)) continue;
                        hw.GpuName = name.Trim();
                        hw.GpuDriver = Convert.ToString(obj["DriverVersion"]);
                        try { hw.MonitorRefreshHz = Convert.ToInt32(obj["CurrentRefreshRate"]); } catch { }
                        try
                        {
                            int w = Convert.ToInt32(obj["CurrentHorizontalResolution"]);
                            int h = Convert.ToInt32(obj["CurrentVerticalResolution"]);
                            if (w > 0 && h > 0) hw.MonitorResolution = w + "x" + h;
                        }
                        catch { }
                        try
                        {
                            long ram = Convert.ToInt64(obj["AdapterRAM"]);
                            hw.GpuVramMb = ram / (1024 * 1024);
                        }
                        catch { }
                        break;
                    }
                }
            }
            catch { }

            // Detect real current & maximum supported monitor refresh rate via Win32
            int curHz, maxHz, monW, monH;
            DetectMonitorRefreshRates(out curHz, out maxHz, out monW, out monH);
            if (curHz > 0) hw.MonitorRefreshHz = curHz;
            hw.MonitorMaxSupportedHz = Math.Max(hw.MonitorRefreshHz, maxHz);
            if (monW > 0 && monH > 0) hw.MonitorResolution = monW + "x" + monH;

            // Check accurate 64-bit VRAM from Registry if 32-bit WMI capped at 4GB
            try
            {
                using (RegistryKey rk = Registry.LocalMachine.OpenSubKey(@"SYSTEM\ControlSet001\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}\0000"))
                {
                    if (rk != null)
                    {
                        object qw = rk.GetValue("HardwareInformation.qwMemorySize");
                        if (qw != null)
                        {
                            long realBytes = Convert.ToInt64(qw);
                            if (realBytes > 0) hw.GpuVramMb = realBytes / (1024 * 1024);
                        }
                    }
                }
            }
            catch { }

            // RAM
            try
            {
                long totalBytes = 0;
                int speed = 0;
                int count = 0;
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Capacity, Speed FROM Win32_PhysicalMemory"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        totalBytes += Convert.ToInt64(obj["Capacity"]);
                        int sp = 0;
                        try { sp = Convert.ToInt32(obj["Speed"]); } catch { }
                        if (sp > speed) speed = sp;
                        count++;
                    }
                }
                if (totalBytes > 0) hw.RamTotalGb = totalBytes / (1024L * 1024L * 1024L);
                hw.RamSpeedMhz = speed;
                hw.RamModules = count;
            }
            catch { }

            // OS
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Caption, BuildNumber FROM Win32_OperatingSystem"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        hw.OsName = Convert.ToString(obj["Caption"]).Trim();
                        hw.OsBuild = Convert.ToString(obj["BuildNumber"]).Trim();
                        break;
                    }
                }
            }
            catch { }

            // Network
            try
            {
                using (ManagementObjectSearcher s = new ManagementObjectSearcher("SELECT Description FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled = True"))
                {
                    foreach (ManagementObject obj in s.Get())
                    {
                        string d = Convert.ToString(obj["Description"]);
                        if (!string.IsNullOrEmpty(d))
                        {
                            hw.NetworkAdapter = d.Trim();
                            break;
                        }
                    }
                }
            }
            catch { }

            // Disks
            try
            {
                foreach (DriveInfo d in DriveInfo.GetDrives())
                {
                    if (d.IsReady && d.DriveType == DriveType.Fixed)
                    {
                        double total = (double)d.TotalSize / (1024.0 * 1024.0 * 1024.0);
                        double free = (double)d.AvailableFreeSpace / (1024.0 * 1024.0 * 1024.0);
                        double usedPct = total > 0 ? ((total - free) / total) * 100.0 : 0;
                        hw.Disks.Add(new DiskInfoItem
                        {
                            DriveLetter = d.Name.TrimEnd('\\'),
                            Label = string.IsNullOrEmpty(d.VolumeLabel) ? "Disco Local" : d.VolumeLabel,
                            TotalGb = total,
                            FreeGb = free,
                            UsedPercent = usedPct
                        });
                    }
                }
            }
            catch { }

            // Power Plans
            hw.PowerPlans = GetPowerPlans();
            foreach (PowerPlanItem pp in hw.PowerPlans)
            {
                if (pp.IsActive)
                {
                    hw.ActivePowerPlanGuid = pp.Guid;
                    hw.ActivePowerPlanName = pp.Name;
                    break;
                }
            }

            return hw;
        }

        public static List<PowerPlanItem> GetPowerPlans()
        {
            List<PowerPlanItem> list = new List<PowerPlanItem>();
            try
            {
                string output = RunCommandOutput("powercfg", "/list", 3000);
                string[] lines = output.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string line in lines)
                {
                    int idxColon = line.IndexOf(':');
                    int idxOpen = line.IndexOf('(');
                    int idxClose = line.LastIndexOf(')');
                    if (idxColon > 0 && idxOpen > idxColon && idxClose > idxOpen)
                    {
                        string guidPart = line.Substring(idxColon + 1, idxOpen - idxColon - 1).Trim();
                        string namePart = line.Substring(idxOpen + 1, idxClose - idxOpen - 1).Trim();
                        bool isActive = line.Trim().EndsWith("*");
                        if (guidPart.Length >= 32)
                        {
                            list.Add(new PowerPlanItem { Guid = guidPart, Name = namePart, IsActive = isActive });
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        public static bool SetActivePowerPlan(string guid)
        {
            if (string.IsNullOrEmpty(guid)) return false;
            return RunCommandSilent("powercfg", "/setactive " + guid, 2500);
        }

        public static string ActivateBestPowerPlan()
        {
            List<PowerPlanItem> plans = GetPowerPlans();
            // Priority order: AMD Ryzen High Performance -> Bitsum Highest -> Ultimate -> High Performance
            string[] preferred = new string[] {
                "AMD Ryzen",
                "High Performance",
                "Alto desempenho",
                "Bitsum",
                "Desempenho Máximo",
                "Ultimate"
            };

            // First try AMD Ryzen High Performance specifically
            foreach (PowerPlanItem p in plans)
            {
                if (p.Name.IndexOf("Ryzen", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    (p.Name.IndexOf("High", StringComparison.OrdinalIgnoreCase) >= 0 || p.Name.IndexOf("Alto", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    if (SetActivePowerPlan(p.Guid)) return p.Name;
                }
            }

            foreach (string kw in preferred)
            {
                foreach (PowerPlanItem p in plans)
                {
                    if (p.Name.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0 &&
                        p.Name.IndexOf("Balanced", StringComparison.OrdinalIgnoreCase) < 0 &&
                        p.Name.IndexOf("Equilibrado", StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        if (SetActivePowerPlan(p.Guid)) return p.Name;
                    }
                }
            }
            // Fallback standard High Performance GUID
            if (SetActivePowerPlan("8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c")) return "Alto Desempenho";
            return "";
        }

        [DllImport("powrprof.dll")]
        private static extern uint PowerGetActiveScheme(IntPtr UserRootPowerKey, out IntPtr ActivePolicyGuid);

        [DllImport("powrprof.dll")]
        private static extern uint PowerReadACValueIndex(IntPtr RootPowerKey, ref Guid SchemeGuid, ref Guid SubGroupOfPowerSettingsGuid, ref Guid PowerSettingGuid, out uint AcValueIndex);

        [DllImport("powrprof.dll")]
        private static extern uint PowerWriteACValueIndex(IntPtr RootPowerKey, ref Guid SchemeGuid, ref Guid SubGroupOfPowerSettingsGuid, ref Guid PowerSettingGuid, uint AcValueIndex);

        [DllImport("powrprof.dll")]
        private static extern uint PowerSetActiveScheme(IntPtr UserRootPowerKey, ref Guid SchemeGuid);

        [DllImport("kernel32.dll")]
        private static extern IntPtr LocalFree(IntPtr hMem);

        private static readonly Guid GUID_SUB_PROCESSOR = new Guid("54533251-82be-4824-96c1-47b60b740d00");
        private static readonly Guid GUID_PROCTHROTTLEMIN = new Guid("893dee8e-2bef-41e0-89c6-b55d0929964c");
        private static readonly Guid GUID_CPMINCORES = new Guid("0cc5b647-c1df-4637-891a-dec35c318583");
        private static readonly Guid GUID_SUB_PCIEXPRESS = new Guid("501a4d13-42af-4429-9fd1-a8218c268e20");
        private static readonly Guid GUID_PCI_ASPM = new Guid("ee12f906-d277-404b-b6da-e5fa1a576df5");

        private static bool GetActivePowerSchemeGuid(out Guid schemeGuid)
        {
            schemeGuid = Guid.Empty;
            IntPtr pGuid = IntPtr.Zero;
            try
            {
                if (PowerGetActiveScheme(IntPtr.Zero, out pGuid) == 0 && pGuid != IntPtr.Zero)
                {
                    schemeGuid = (Guid)Marshal.PtrToStructure(pGuid, typeof(Guid));
                    return true;
                }
            }
            catch { }
            finally
            {
                if (pGuid != IntPtr.Zero) LocalFree(pGuid);
            }
            return false;
        }

        private static int ReadActiveAcPowerSetting(Guid subGroup, Guid setting)
        {
            Guid scheme;
            if (!GetActivePowerSchemeGuid(out scheme)) return -1;
            uint val = 0;
            if (PowerReadACValueIndex(IntPtr.Zero, ref scheme, ref subGroup, ref setting, out val) == 0)
                return (int)val;
            return -1;
        }

        private static bool WriteActiveAcPowerSetting(Guid subGroup, Guid setting, uint value)
        {
            Guid scheme;
            if (!GetActivePowerSchemeGuid(out scheme)) return false;
            uint r1 = PowerWriteACValueIndex(IntPtr.Zero, ref scheme, ref subGroup, ref setting, value);
            if (r1 == 0)
            {
                PowerSetActiveScheme(IntPtr.Zero, ref scheme);
                return true;
            }
            return false;
        }

        // ================= HARDWARE SPECIFIC TWEAKS (UNIVERSAL AMD/INTEL/NVIDIA) =================
        public static bool IsCoreParkingDisabled()
        {
            int cpMin = ReadActiveAcPowerSetting(GUID_SUB_PROCESSOR, GUID_CPMINCORES);
            int procMin = ReadActiveAcPowerSetting(GUID_SUB_PROCESSOR, GUID_PROCTHROTTLEMIN);
            if (cpMin >= 0 && procMin >= 0) return (cpMin >= 100 && procMin >= 100);
            if (procMin >= 0) return procMin >= 100;
            return cpMin >= 100;
        }

        public static bool SetCoreParkingDisabled(bool disable)
        {
            uint val = disable ? 100u : 5u;
            bool ok1 = WriteActiveAcPowerSetting(GUID_SUB_PROCESSOR, GUID_CPMINCORES, val);
            bool ok2 = WriteActiveAcPowerSetting(GUID_SUB_PROCESSOR, GUID_PROCTHROTTLEMIN, val);
            if (!ok1 || !ok2)
            {
                string sVal = disable ? "100" : "5";
                RunCommandSilent("powercfg", "/setacvalueindex scheme_current sub_processor CPMINCORES " + sVal, 2500);
                RunCommandSilent("powercfg", "/setacvalueindex scheme_current sub_processor PROCTHROTTLEMIN " + sVal, 2500);
                RunCommandSilent("powercfg", "/setactive scheme_current", 2500);
            }
            return IsCoreParkingDisabled() == disable;
        }

        public static bool ApplyRyzenNoCoreParking()
        {
            return SetCoreParkingDisabled(true);
        }

        public static bool IsPciePowerSavingOff()
        {
            int val = ReadActiveAcPowerSetting(GUID_SUB_PCIEXPRESS, GUID_PCI_ASPM);
            return val == 0;
        }

        public static bool SetPciePowerSavingOff(bool disableSaving)
        {
            // 0 = Off (max performance), 1 = Moderate power savings
            uint val = disableSaving ? 0u : 1u;
            bool ok = WriteActiveAcPowerSetting(GUID_SUB_PCIEXPRESS, GUID_PCI_ASPM, val);
            if (!ok)
            {
                string sVal = disableSaving ? "0" : "1";
                RunCommandSilent("powercfg", "/setacvalueindex scheme_current 501a4d13-42af-4429-9fd1-a8218c268e20 ee12f906-d277-404b-b6da-e5fa1a576df5 " + sVal, 2500);
                RunCommandSilent("powercfg", "/setactive scheme_current", 2500);
            }
            return IsPciePowerSavingOff() == disableSaving;
        }

        public static bool ApplyPciePowerSavingOff()
        {
            return SetPciePowerSavingOff(true);
        }

        public static bool IsHagsEnabled()
        {
            return GetRegDwordEquals(Registry.LocalMachine, @"SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", 2);
        }

        public static bool SetHagsEnabled(bool enable)
        {
            return SetRegDword(Registry.LocalMachine, @"SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", enable ? 2 : 1);
        }

        public static bool IsMpoDisabled()
        {
            try
            {
                using (RegistryKey rk = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\Dwm", false))
                {
                    if (rk != null)
                    {
                        object v = rk.GetValue("OverlayTestMode");
                        return v != null && Convert.ToInt32(v) == 5;
                    }
                }
            }
            catch { }
            return false;
        }

        public static bool SetMpoDisabled(bool disable)
        {
            try
            {
                using (RegistryKey rk = Registry.LocalMachine.CreateSubKey(@"SOFTWARE\Microsoft\Windows\Dwm"))
                {
                    if (rk == null) return false;
                    if (disable)
                        rk.SetValue("OverlayTestMode", 5, RegistryValueKind.DWord);
                    else
                        rk.DeleteValue("OverlayTestMode", false);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool RunSsdTrim(string driveLetter)
        {
            string letter = driveLetter.Replace(":", "").Trim();
            return RunCommandSilent("powershell", "-NoProfile -Command \"Optimize-Volume -DriveLetter " + letter + " -ReTrim -Verbose\"", 15000);
        }

        // ================= WINDOWS OPTIMIZER =================
        public static bool GetRegDwordEquals(RegistryKey root, string subKey, string name, int expected)
        {
            try
            {
                using (RegistryKey rk = root.OpenSubKey(subKey, false))
                {
                    if (rk == null) return false;
                    object val = rk.GetValue(name);
                    if (val == null) return false;
                    return Convert.ToInt32(val) == expected;
                }
            }
            catch { return false; }
        }

        public static bool SetRegDword(RegistryKey root, string subKey, string name, int value)
        {
            try
            {
                using (RegistryKey rk = root.CreateSubKey(subKey))
                {
                    if (rk == null) return false;
                    rk.SetValue(name, value, RegistryValueKind.DWord);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool SetRegString(RegistryKey root, string subKey, string name, string value)
        {
            try
            {
                using (RegistryKey rk = root.CreateSubKey(subKey))
                {
                    if (rk == null) return false;
                    rk.SetValue(name, value, RegistryValueKind.String);
                    return true;
                }
            }
            catch { return false; }
        }

        public static bool IsGameModeEnabled()
        {
            return GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\GameBar", "AutoGameModeEnabled", 1);
        }

        public static bool IsGameDvrDisabled()
        {
            return GetRegDwordEquals(Registry.CurrentUser, @"System\GameConfigStore", "GameDVR_Enabled", 0);
        }

        public static bool IsBackgroundAppsDisabled()
        {
            return GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 1);
        }

        public static bool IsTransparencyDisabled()
        {
            return GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 0);
        }

        public static bool IsTelemetryReduced()
        {
            return GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", 0) &&
                   GetRegDwordEquals(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 0);
        }

        public static bool IsMenuDelayFast()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", false))
                {
                    if (rk == null) return false;
                    string v = Convert.ToString(rk.GetValue("MenuShowDelay"));
                    int ms;
                    return int.TryParse(v, out ms) && ms <= 50;
                }
            }
            catch { return false; }
        }

        public static bool IsMouseAccelDisabled()
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Control Panel\Mouse", false))
                {
                    if (rk == null) return false;
                    return Convert.ToString(rk.GetValue("MouseSpeed")) == "0";
                }
            }
            catch { return false; }
        }

        public static bool IsMmcssOptimized()
        {
            return GetRegDwordEquals(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "SystemResponsiveness", 0) &&
                   GetRegDwordEquals(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "GPU Priority", 8);
        }

        public static bool ApplyWinTweak(string id, bool enable)
        {
            switch (id)
            {
                case "gamemode":
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\GameBar", "AllowAutoGameMode", enable ? 1 : 0);
                    return SetRegDword(Registry.CurrentUser, @"Software\Microsoft\GameBar", "AutoGameModeEnabled", enable ? 1 : 0);

                case "gamedvr":
                    SetRegDword(Registry.CurrentUser, @"System\GameConfigStore", "GameDVR_Enabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\GameBar", "UseNexusForGameBarEnabled", enable ? 0 : 1);
                    return true;

                case "bgapps":
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", enable ? 1 : 0);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Search", "BackgroundAppGlobalToggle", enable ? 0 : 1);
                    return true;

                case "visuals":
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", enable ? 0 : 1);
                    SetRegString(Registry.CurrentUser, @"Control Panel\Desktop", "MenuShowDelay", enable ? "10" : "400");
                    return true;

                case "telemetry":
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo", "Enabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338389Enabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", enable ? 0 : 1);
                    SetRegDword(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SoftLandingEnabled", enable ? 0 : 1);
                    if (IsAdministrator())
                    {
                        SetRegDword(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", enable ? 0 : 1);
                    }
                    return true;

                case "mouse1to1":
                    SetRegString(Registry.CurrentUser, @"Control Panel\Mouse", "MouseSpeed", enable ? "0" : "1");
                    SetRegString(Registry.CurrentUser, @"Control Panel\Mouse", "MouseThreshold1", enable ? "0" : "6");
                    SetRegString(Registry.CurrentUser, @"Control Panel\Mouse", "MouseThreshold2", enable ? "0" : "10");
                    return true;

                case "network":
                    RunCommandSilent("ipconfig", "/flushdns", 2000);
                    if (IsAdministrator())
                    {
                        SetRegDword(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "NetworkThrottlingIndex", enable ? unchecked((int)0xffffffff) : 10);
                        SetRegDword(Registry.LocalMachine, @"SOFTWARE\Policies\Microsoft\Windows\DeliveryOptimization", "DODownloadMode", enable ? 0 : 1);
                    }
                    return true;

                case "mmcss":
                    if (!IsAdministrator()) return false;
                    SetRegDword(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "SystemResponsiveness", enable ? 0 : 20);
                    SetRegDword(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "GPU Priority", enable ? 8 : 2);
                    SetRegDword(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "Priority", enable ? 6 : 2);
                    SetRegString(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "Scheduling Category", enable ? "High" : "Medium");
                    SetRegString(Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "SFIO Priority", enable ? "High" : "Normal");
                    return true;

                case "mpo":
                    if (!IsAdministrator()) return false;
                    return SetMpoDisabled(enable);
            }
            return false;
        }

        // ================= GAME OPTIMIZATION =================
        public static List<DetectedGameItem> DetectInstalledGames()
        {
            List<DetectedGameItem> games = new List<DetectedGameItem>();
            Dictionary<string, string> candidates = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            // Known game executables across common Steam/Epic/Riot paths
            string[] roots = new string[] {
                @"C:\Program Files (x86)\Steam\steamapps\common",
                @"C:\Program Files\Steam\steamapps\common",
                @"D:\SteamLibrary\steamapps\common",
                @"D:\Jogos",
                @"E:\SteamLibrary\steamapps\common",
                @"E:\Jogos",
                @"C:\Riot Games"
            };

            string[][] knownGames = new string[][] {
                new string[] { "Counter-Strike 2", @"Counter-Strike Global Offensive\game\bin\win64\cs2.exe" },
                new string[] { "VALORANT", @"VALORANT\live\ShooterGame\Binaries\Win64\VALORANT-Win64-Shipping.exe" },
                new string[] { "GTA V", @"Grand Theft Auto V\GTA5.exe" },
                new string[] { "Apex Legends", @"Apex Legends\r5apex.exe" },
                new string[] { "Dota 2", @"dota 2 beta\game\bin\win64\dota2.exe" },
                new string[] { "PUBG", @"PUBG\TslGame\Binaries\Win64\TslGame.exe" },
                new string[] { "Rust", @"Rust\RustClient.exe" },
                new string[] { "Rainbow Six Siege", @"Tom Clancy's Rainbow Six Siege\RainbowSix.exe" },
                new string[] { "Rocket League", @"rocketleague\Binaries\Win64\RocketLeague.exe" },
                new string[] { "Red Dead Redemption 2", @"Red Dead Redemption 2\RDR2.exe" },
                new string[] { "Cyberpunk 2077", @"Cyberpunk 2077\bin\x64\Cyberpunk2077.exe" }
            };

            foreach (string r in roots)
            {
                if (!Directory.Exists(r)) continue;
                foreach (string[] kg in knownGames)
                {
                    string full = Path.Combine(r, kg[1]);
                    if (File.Exists(full) && !candidates.ContainsKey(full))
                    {
                        candidates[full] = kg[0];
                    }
                }
            }

            // Also include any games already registered in UserGpuPreferences
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences", false))
                {
                    if (rk != null)
                    {
                        foreach (string valName in rk.GetValueNames())
                        {
                            if (valName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && File.Exists(valName) && !candidates.ContainsKey(valName))
                            {
                                candidates[valName] = Path.GetFileNameWithoutExtension(valName);
                            }
                        }
                    }
                }
            }
            catch { }

            // Check GPU preference status for each
            using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences", false))
            {
                foreach (KeyValuePair<string, string> kv in candidates)
                {
                    bool hp = false;
                    if (rk != null)
                    {
                        string v = Convert.ToString(rk.GetValue(kv.Key));
                        if (v != null && v.IndexOf("GpuPreference=2", StringComparison.OrdinalIgnoreCase) >= 0) hp = true;
                    }
                    games.Add(new DetectedGameItem { Name = kv.Value, ExePath = kv.Key, HighPerfGpuEnabled = hp });
                }
            }

            return games;
        }

        public static bool SetGameHighPerfGpu(string exePath, bool enable)
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\DirectX\UserGpuPreferences"))
                {
                    if (rk == null) return false;
                    if (enable)
                        rk.SetValue(exePath, "GpuPreference=2;", RegistryValueKind.String);
                    else
                        rk.DeleteValue(exePath, false);
                    return true;
                }
            }
            catch { return false; }
        }

        // ================= CS2 PRO CONFIG ENGINE =================
        public static string FindCs2CfgDirectory()
        {
            string[] candidates = new string[] {
                @"C:\Program Files (x86)\Steam\steamapps\common\Counter-Strike Global Offensive\game\csgo\cfg",
                @"C:\Program Files\Steam\steamapps\common\Counter-Strike Global Offensive\game\csgo\cfg",
                @"D:\SteamLibrary\steamapps\common\Counter-Strike Global Offensive\game\csgo\cfg",
                @"E:\SteamLibrary\steamapps\common\Counter-Strike Global Offensive\game\csgo\cfg"
            };
            foreach (string c in candidates)
            {
                if (Directory.Exists(c)) return c;
            }
            return candidates[0];
        }

        public static string GetRecommendedCs2LaunchOptions(HardwareProfile hw)
        {
            int cores = (hw != null && hw.CpuCores >= 2) ? hw.CpuCores : Environment.ProcessorCount;
            int threadsParam = Math.Min(17, cores + 1);
            return string.Format("-novid -nojoy -threads {0} +exec autoexec.cfg", threadsParam);
        }

        public static string GenerateCs2Autoexec(int profileIndex, HardwareProfile hw)
        {
            int monitorHz = (hw != null && hw.MonitorMaxSupportedHz >= 60) ? hw.MonitorMaxSupportedHz : 100;
            string hwLabel = (hw != null && !string.IsNullOrEmpty(hw.CpuName))
                ? (hw.CpuName + " + " + hw.GpuName)
                : "Hardware Detectado";

            int fpsCap = 0;
            string profileTitle = "COMPETITIVO MAX FPS (" + hwLabel + ")";
            int netBuf = 0;
            int hudTele = 2;

            if (profileIndex == 1)
            {
                profileTitle = "ZERO STUTTER & 1% LOW ESTAVEL (Frame Pacing " + monitorHz + "Hz)";
                fpsCap = Math.Max(180, monitorHz * 2);
                netBuf = 0;
            }
            else if (profileIndex == 2)
            {
                profileTitle = "COMPETITIVO EQUILIBRADO (Visibilidade + Performance)";
                fpsCap = 0;
                netBuf = 0;
                hudTele = 1;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("// ========================================================");
            sb.AppendLine("// PC BOOSTER PRO v2.0 - CS2 AUTOEXEC (UNIVERSAL)");
            sb.AppendLine("// Perfil: " + profileTitle);
            sb.AppendLine("// Gerado em: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
            sb.AppendLine("// ========================================================");
            sb.AppendLine("");
            sb.AppendLine("// --- FPS e Gerenciamento de CPU/GPU ---");
            sb.AppendLine("fps_max " + fpsCap + "                               // " + (fpsCap == 0 ? "FPS destravado na partida (menor input lag)" : "Trava estavel (2x Hz do monitor) para maximizar 1% Low FPS"));
            sb.AppendLine("fps_max_ui 120                          // Limita menu em 120 FPS (menos calor e consumo de GPU)");
            sb.AppendLine("fps_max_tools 120                       // Limita ferramentas/workshop");
            sb.AppendLine("");
            sb.AppendLine("// --- Latencia de Input & Frame Pacing (Source 2) ---");
            sb.AppendLine("engine_low_latency_sleep_after_client_tick true // Sincroniza entrega de frames apos client tick");
            sb.AppendLine("r_fullscreen_gamma 2.2                  // Brilho/visibilidade padrao competitiva");
            sb.AppendLine("");
            sb.AppendLine("// --- Interface Panorama & Telemetria (Ganho real em 1% Low) ---");
            sb.AppendLine("cl_allow_animated_avatars false         // Remove travamentos ao abrir TAB");
            sb.AppendLine("cl_teamcounter_playercount_large 1      // Mostra numero de jogadores vivos em vez de mini-avatares");
            sb.AppendLine("r_show_build_info false                 // Remove marca d'agua da build");
            sb.AppendLine("cl_hud_telemetry_frametime_show " + hudTele + "       // Mostra FPS e frametime apenas se houver problema/sempre");
            sb.AppendLine("cl_hud_telemetry_ping_show " + hudTele + "            // Monitoramento de ping");
            sb.AppendLine("cl_hud_telemetry_net_misdelivery_show 2 // Alerta se houver perda/jitter de pacotes");
            sb.AppendLine("hud_scaling 0.85                        // HUD limpo com maior visao periferica");
            sb.AppendLine("");
            sb.AppendLine("// --- Rede & Subtick (Otimizado para Fibra 1Gbps Cabeada) ---");
            sb.AppendLine("rate 786432                             // Banda maxima oficial CS2");
            sb.AppendLine("cl_net_buffer_ticks " + netBuf + "                   // 0 = menor atraso de interpolacao (ideal para cabo estavel)");
            sb.AppendLine("mm_dedicated_search_maxping 50          // Evita servidores com ping alto");
            sb.AppendLine("");
            sb.AppendLine("// --- Audio Competitivo (Clareza maxima de passos) ---");
            sb.AppendLine("speaker_config 2                        // Estereo limpo para fone de ouvido");
            sb.AppendLine("snd_headphone_eq 1                      // Equalizacao Natural (destaca passos e granadas)");
            sb.AppendLine("snd_spatialize_lerp 0.5                 // Equilibrio de isolamento L/R para localizacao precisa");
            sb.AppendLine("snd_steamaudio_enable_perspective_correction true // Audio 3D preciso");
            sb.AppendLine("snd_mute_losefocus false                // Continua ouvindo partida ao dar Alt+Tab");
            sb.AppendLine("snd_menumusic_volume 0                  // Remove musica de menu");
            sb.AppendLine("snd_roundstart_volume 0                 // Remove musica de inicio de round");
            sb.AppendLine("snd_roundend_volume 0                   // Remove musica de fim de round");
            sb.AppendLine("snd_tensecondwarning_volume 0.15        // Aviso discreto de 10 segundos da C4");
            sb.AppendLine("");
            sb.AppendLine("// --- Mira, Visibilidade & Qualidade de Vida ---");
            sb.AppendLine("cl_autohelp false                       // Remove dicas pop-up");
            sb.AppendLine("gameinstructor_enable false             // Desativa instrutor de jogo");
            sb.AppendLine("r_drawtracers_firstperson true          // Tracantes proprios para controle de spray");
            sb.AppendLine("cl_radar_always_centered false          // Radar mostra mais area do mapa");
            sb.AppendLine("cl_radar_scale 0.4                      // Zoom ideal para ver todo o mapa");
            sb.AppendLine("");
            sb.AppendLine("host_writeconfig");
            sb.AppendLine("echo \"==========================================================\"");
            sb.AppendLine("echo \">> PC BOOSTER PRO v2.0 - CS2 AUTOEXEC CARREGADA! <<\"");
            sb.AppendLine("echo \"==========================================================\"");
            return sb.ToString();
        }

        public static bool SaveCs2Autoexec(string content, out string savedPath, out string backupPath)
        {
            string cfgDir = FindCs2CfgDirectory();
            savedPath = Path.Combine(cfgDir, "autoexec.cfg");
            backupPath = "";
            try
            {
                if (!Directory.Exists(cfgDir)) Directory.CreateDirectory(cfgDir);
                if (File.Exists(savedPath))
                {
                    backupPath = Path.Combine(cfgDir, "autoexec.backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".cfg");
                    File.Copy(savedPath, backupPath, true);
                }
                File.WriteAllText(savedPath, content, new UTF8Encoding(false));
                return true;
            }
            catch { return false; }
        }

        // ================= DEEP CLEANER: TEMP, CACHES & LEFTOVERS =================
        private static void MeasureDirectory(string path, ref long totalBytes, ref int totalFiles, int maxDepth)
        {
            if (maxDepth <= 0 || string.IsNullOrEmpty(path) || !Directory.Exists(path)) return;
            try
            {
                foreach (string f in Directory.GetFiles(path))
                {
                    try
                    {
                        FileInfo fi = new FileInfo(f);
                        totalBytes += fi.Length;
                        totalFiles++;
                    }
                    catch { }
                }
                foreach (string d in Directory.GetDirectories(path))
                {
                    MeasureDirectory(d, ref totalBytes, ref totalFiles, maxDepth - 1);
                }
            }
            catch { }
        }

        public static List<CleanTargetItem> ScanTempAndCacheTargets()
        {
            List<CleanTargetItem> targets = new List<CleanTargetItem>();
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string progData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

            // --- TEMPORARY FILES ---
            AddMeasuredTarget(targets, "temp_user", "Temp", "Arquivos Temporários do Usuário (%TEMP%)",
                "Arquivos temporários de instaladores e apps.", new string[] { Path.GetTempPath() }, false, true);

            AddMeasuredTarget(targets, "temp_win", "Temp", "Temporários do Windows (Windows\\Temp)",
                "Arquivos temporários do sistema operacional.", new string[] { Path.Combine(winDir, "Temp") }, true, true);

            AddMeasuredTarget(targets, "temp_dumps", "Temp", "Crash Dumps & Relatórios de Erro (WER)",
                "Arquivos de despejo de travamentos antigos.", new string[] {
                    Path.Combine(local, "CrashDumps"),
                    Path.Combine(local, @"Microsoft\Windows\WER"),
                    Path.Combine(progData, @"Microsoft\Windows\WER\ReportQueue"),
                    Path.Combine(progData, @"Microsoft\Windows\WER\ReportArchive")
                }, false, true);

            AddMeasuredTarget(targets, "temp_winupdate", "Temp", "Cache de Downloads do Windows Update",
                "Pacotes antigos já instalados em SoftwareDistribution.", new string[] { Path.Combine(winDir, @"SoftwareDistribution\Download") }, true, false);

            AddMeasuredTarget(targets, "temp_prefetch", "Temp", "Prefetch Antigo do Windows",
                "Registros antigos de carregamento de aplicativos.", new string[] { Path.Combine(winDir, "Prefetch") }, true, false);

            // Recycle Bin (special)
            CleanTargetItem recycle = new CleanTargetItem
            {
                Id = "temp_recycle",
                Category = "Temp",
                Name = "Lixeira do Windows",
                Description = "Esvazia arquivos excluídos que ainda ocupam espaço nos discos.",
                IsSpecialAction = true,
                Selected = false
            };
            targets.Add(recycle);

            // --- CACHES ---
            AddMeasuredTarget(targets, "cache_gpu_amd", "Cache", "Cache de Shaders DirectX, AMD & NVIDIA (DxCache/GLCache/NV_Cache)",
                "Remove shaders corrompidos ou antigos de placas AMD, NVIDIA e Intel que causam stutters.", new string[] {
                    Path.Combine(local, "D3DSCache"),
                    Path.Combine(local, @"AMD\DxCache"),
                    Path.Combine(local, @"AMD\GLCache"),
                    Path.Combine(local, @"AMD\VkCache"),
                    Path.Combine(local, @"NVIDIA\DXCache"),
                    Path.Combine(local, @"NVIDIA\GLCache"),
                    Path.Combine(local, @"NVIDIA Corporation\NV_Cache"),
                    Path.Combine(progData, @"NVIDIA Corporation\NV_Cache")
                }, false, true);

            AddMeasuredTarget(targets, "cache_browsers", "Cache", "Cache de Navegadores (Chrome, Edge, Brave, Opera, Firefox)",
                "Limpa apenas cache de mídia/scripts. Senhas, favoritos e login ficam intactos!", new string[] {
                    Path.Combine(local, @"Google\Chrome\User Data\Default\Cache\Cache_Data"),
                    Path.Combine(local, @"Google\Chrome\User Data\Default\Code Cache"),
                    Path.Combine(local, @"Google\Chrome\User Data\Default\GPUCache"),
                    Path.Combine(local, @"Microsoft\Edge\User Data\Default\Cache\Cache_Data"),
                    Path.Combine(local, @"Microsoft\Edge\User Data\Default\Code Cache"),
                    Path.Combine(local, @"Microsoft\Edge\User Data\Default\GPUCache"),
                    Path.Combine(local, @"BraveSoftware\Brave-Browser\User Data\Default\Cache\Cache_Data"),
                    Path.Combine(local, @"BraveSoftware\Brave-Browser\User Data\Default\Code Cache"),
                    Path.Combine(roaming, @"Opera Software\Opera GX Stable\Cache\Cache_Data"),
                    Path.Combine(roaming, @"Opera Software\Opera Stable\Cache\Cache_Data")
                }, false, true);

            AddMeasuredTarget(targets, "cache_discord", "Cache", "Cache do Discord",
                "Imagens, GIFs e arquivos em cache do Discord (não desloga sua conta).", new string[] {
                    Path.Combine(roaming, @"discord\Cache\Cache_Data"),
                    Path.Combine(roaming, @"discord\Code Cache"),
                    Path.Combine(roaming, @"discord\GPUCache")
                }, false, true);

            AddMeasuredTarget(targets, "cache_launchers", "Cache", "Cache de Launchers (Steam, Epic Games, EA)",
                "Cache web da loja/overlay do Steam e Epic Games.", new string[] {
                    Path.Combine(local, @"Steam\htmlcache\Cache\Cache_Data"),
                    Path.Combine(local, @"Steam\htmlcache\Code Cache"),
                    @"C:\Program Files (x86)\Steam\appcache\httpcache",
                    Path.Combine(local, @"EpicGamesLauncher\Saved\webcache"),
                    Path.Combine(local, @"EpicGamesLauncher\Saved\webcache_4430"),
                    Path.Combine(local, @"EpicGamesLauncher\Saved\webcache_4147")
                }, false, true);

            AddMeasuredTarget(targets, "cache_thumbs", "Cache", "Cache de Miniaturas do Windows Explorer",
                "Recria miniaturas corrompidas e libera espaço em LocalAppData.", new string[] {
                    Path.Combine(local, @"Microsoft\Windows\Explorer")
                }, false, false);

            CleanTargetItem dns = new CleanTargetItem
            {
                Id = "cache_dns",
                Category = "Cache",
                Name = "Cache de Resolução DNS (ipconfig /flushdns)",
                Description = "Renova rotas de rede e limpa entradas DNS obsoletas.",
                IsSpecialAction = true,
                Selected = true
            };
            targets.Add(dns);

            return targets;
        }

        private static void AddMeasuredTarget(List<CleanTargetItem> list, string id, string cat, string name, string desc, string[] dirs, bool reqAdmin, bool defSelected)
        {
            CleanTargetItem item = new CleanTargetItem
            {
                Id = id,
                Category = cat,
                Name = name,
                Description = desc,
                RequiresAdmin = reqAdmin,
                Selected = defSelected
            };
            long bytes = 0;
            int files = 0;
            foreach (string d in dirs)
            {
                if (Directory.Exists(d))
                {
                    item.Paths.Add(d);
                    if (id == "cache_thumbs")
                    {
                        try
                        {
                            foreach (string f in Directory.GetFiles(d, "thumbcache_*.db"))
                            {
                                bytes += new FileInfo(f).Length;
                                files++;
                            }
                        }
                        catch { }
                    }
                    else
                    {
                        MeasureDirectory(d, ref bytes, ref files, 6);
                    }
                }
            }
            item.SizeBytes = bytes;
            item.FileCount = files;
            list.Add(item);
        }

        // ================= DEEP LEFTOVER SCANNER (RESÍDUOS DE APPS DESINSTALADOS) =================
        public static List<CleanTargetItem> ScanUninstalledAppLeftovers()
        {
            List<CleanTargetItem> leftovers = new List<CleanTargetItem>();

            // 1. Collect all currently installed app names & publishers & running processes
            HashSet<string> installedTokens = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Strict whitelist of critical OS, hardware, runtime, and common active ecosystems
            string[] systemWhitelist = new string[] {
                "Microsoft", "Windows", "WindowsApps", "Packages", "Temp", "Programs", "ConnectedDevicesPlatform",
                "Comms", "D3DSCache", "Publishers", "PeerDistRepub", "ElevatedDiagnostics", "CrashDumps",
                "AMD", "ATI", "NVIDIA", "NVIDIA Corporation", "Intel", "Realtek", "Radeon", "Vulkan",
                "Google", "Mozilla", "BraveSoftware", "Opera Software", "Vivaldi",
                "Steam", "Valve", "EpicGamesLauncher", "Epic", "EA Desktop", "Electronic Arts", "Origin", "Ubisoft", "Battle.net", "Riot Games",
                "Discord", "Spotify", "WhatsApp", "Telegram Desktop", "OBS", "obs-studio", "GameBoosterPro",
                "Antigravity", "Cursor", "Code", "Visual Studio", "JetBrains", "GitHub", "npm", "pip", "Python", "Node", "NuGet",
                "dotnet", "Package Cache", "Assembly", "Common Files", "Reference Assemblies", "WindowsPowerShell",
                "WinRAR", "7-Zip", "Adobe", "Java", "Oracle", "Sun", "Logitech", "LGHUB", "Razer", "Corsair", "MSI", "ASUS", "Gigabyte", "ASRock",
                "OpenAL", "DirectX", "Khronos", "CEF", "SquirrelTemp", "CrashRpt", "IconCache", "FontCache", "Identities", "Low", "VirtualStore",
                "Application Data", "History", "Start Menu", "Templates", "SendTo", "Recent", "Links", "Favorites", "NetHood", "PrintHood",
                "Regid.1991-06.com.microsoft", "USOPrivate", "USOShared", "ssh", "gnupg", "gemini", "agents", "cache", "local", "config"
            };
            foreach (string w in systemWhitelist) installedTokens.Add(w);

            // Read Uninstall Registry entries (also detect broken uninstall keys!)
            string[] uninstallKeys = new string[] {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
            };

            ScanUninstallRegistry(Registry.LocalMachine, uninstallKeys[0], installedTokens, leftovers, true);
            ScanUninstallRegistry(Registry.LocalMachine, uninstallKeys[1], installedTokens, leftovers, true);
            ScanUninstallRegistry(Registry.CurrentUser, uninstallKeys[0], installedTokens, leftovers, false);

            // Add Program Files folder names to installedTokens
            string[] pfDirs = new string[] {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)
            };
            foreach (string pf in pfDirs)
            {
                try
                {
                    if (!Directory.Exists(pf)) continue;
                    foreach (string d in Directory.GetDirectories(pf))
                    {
                        string dn = Path.GetFileName(d);
                        AddNameTokens(installedTokens, dn);
                    }
                }
                catch { }
            }

            // Add running process names
            try
            {
                foreach (Process p in Process.GetProcesses())
                {
                    try { AddNameTokens(installedTokens, p.ProcessName); } catch { }
                }
            }
            catch { }

            // 2. Scan AppData\Local, AppData\Roaming and ProgramData for orphan folders
            string[] scanRoots = new string[] {
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)
            };

            DateTime recentCutoff = DateTime.Now.AddDays(-7); // Don't flag folders actively modified in the last 7 days

            foreach (string root in scanRoots)
            {
                if (!Directory.Exists(root)) continue;
                bool isProgData = root.IndexOf("ProgramData", StringComparison.OrdinalIgnoreCase) >= 0;
                try
                {
                    foreach (string dir in Directory.GetDirectories(root))
                    {
                        try
                        {
                            DirectoryInfo di = new DirectoryInfo(dir);
                            string name = di.Name;
                            if (name.StartsWith(".") || name.StartsWith("{") || name.StartsWith("Microsoft") || name.StartsWith("Windows")) continue;
                            if ((di.Attributes & FileAttributes.Hidden) != 0 || (di.Attributes & FileAttributes.System) != 0) continue;

                            // Check if matches any installed app or whitelist
                            if (IsTokenKnown(installedTokens, name)) continue;

                            // Check if modified very recently (active portable app)
                            if (di.LastWriteTime > recentCutoff) continue;

                            // Measure folder
                            long sz = 0;
                            int fc = 0;
                            MeasureDirectory(dir, ref sz, ref fc, 5);

                            // Flag as likely leftover (either empty orphan folder or unassociated old folder)
                            string reason = (fc == 0) ? "Pasta vazia órfã" : "Resíduo de app não instalado";
                            CleanTargetItem item = new CleanTargetItem
                            {
                                Id = "leftover_dir_" + dir.GetHashCode(),
                                Category = "Leftover",
                                Name = name + " (" + (isProgData ? "ProgramData" : (root.IndexOf("Roaming", StringComparison.OrdinalIgnoreCase) >= 0 ? "AppData\\Roaming" : "AppData\\Local")) + ")",
                                Description = reason + " • " + dir + " • Último uso: " + di.LastWriteTime.ToString("dd/MM/yyyy"),
                                SizeBytes = sz,
                                FileCount = fc,
                                Selected = false, // Require explicit user confirmation for safety!
                                RequiresAdmin = isProgData
                            };
                            item.Paths.Add(dir);
                            leftovers.Add(item);
                        }
                        catch { }
                    }
                }
                catch { }
            }

            // 3. Scan broken shortcuts (.lnk) on Desktop & Start Menu
            string[] lnkDirs = new string[] {
                Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Start Menu\Programs")
            };
            foreach (string ld in lnkDirs)
            {
                ScanBrokenShortcuts(ld, leftovers, 3);
            }

            // Sort leftovers by size descending
            leftovers.Sort(delegate(CleanTargetItem a, CleanTargetItem b) {
                return b.SizeBytes.CompareTo(a.SizeBytes);
            });

            return leftovers;
        }

        private static void ScanUninstallRegistry(RegistryKey root, string subPath, HashSet<string> tokens, List<CleanTargetItem> leftovers, bool isHklm)
        {
            try
            {
                using (RegistryKey rk = root.OpenSubKey(subPath, false))
                {
                    if (rk == null) return;
                    foreach (string skName in rk.GetSubKeyNames())
                    {
                        try
                        {
                            using (RegistryKey sub = rk.OpenSubKey(skName, false))
                            {
                                if (sub == null) continue;
                                string dispName = Convert.ToString(sub.GetValue("DisplayName"));
                                string pub = Convert.ToString(sub.GetValue("Publisher"));
                                string loc = Convert.ToString(sub.GetValue("InstallLocation"));
                                string uninst = Convert.ToString(sub.GetValue("UninstallString"));

                                if (!string.IsNullOrEmpty(dispName)) AddNameTokens(tokens, dispName);
                                if (!string.IsNullOrEmpty(pub)) AddNameTokens(tokens, pub);
                                if (!string.IsNullOrEmpty(loc))
                                {
                                    string trimmed = loc.Trim('"', ' ', '\\');
                                    if (!string.IsNullOrEmpty(trimmed))
                                    {
                                        AddNameTokens(tokens, Path.GetFileName(trimmed));
                                        // Check if InstallLocation no longer exists (orphan uninstall entry!)
                                        if (!string.IsNullOrEmpty(dispName) && trimmed.Length > 4 && trimmed.Contains(@":\") && !Directory.Exists(trimmed))
                                        {
                                            // Double-check UninstallString exe also doesn't exist
                                            bool uninstMissing = true;
                                            if (!string.IsNullOrEmpty(uninst))
                                            {
                                                string exeCheck = ExtractExePath(uninst);
                                                if (!string.IsNullOrEmpty(exeCheck) && File.Exists(exeCheck)) uninstMissing = false;
                                                if (uninst.IndexOf("msiexec", StringComparison.OrdinalIgnoreCase) >= 0) uninstMissing = false;
                                            }
                                            if (uninstMissing)
                                            {
                                                leftovers.Add(new CleanTargetItem
                                                {
                                                    Id = "leftover_reg_" + skName,
                                                    Category = "Leftover",
                                                    Name = "[Registro Órfão] " + dispName,
                                                    Description = "Entrada de desinstalação cujo diretório não existe mais: " + trimmed,
                                                    IsSpecialAction = true,
                                                    RegistrySubKey = subPath + "\\" + skName,
                                                    IsHklm = isHklm,
                                                    RequiresAdmin = isHklm,
                                                    Selected = true
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch { }
                    }
                }
            }
            catch { }
        }

        private static string ExtractExePath(string cmd)
        {
            if (string.IsNullOrEmpty(cmd)) return "";
            cmd = cmd.Trim();
            if (cmd.StartsWith("\""))
            {
                int end = cmd.IndexOf('"', 1);
                if (end > 1) return cmd.Substring(1, end - 1);
            }
            int exeIdx = cmd.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
            if (exeIdx > 0) return cmd.Substring(0, exeIdx + 4).Trim('"');
            return "";
        }

        private static void ScanBrokenShortcuts(string dir, List<CleanTargetItem> leftovers, int depth)
        {
            if (depth <= 0 || !Directory.Exists(dir)) return;
            try
            {
                foreach (string f in Directory.GetFiles(dir, "*.lnk"))
                {
                    try
                    {
                        // Resolve target via WScript.Shell COM late binding (no extra DLL needed)
                        Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                        if (shellType == null) return;
                        object shell = Activator.CreateInstance(shellType);
                        object shortcut = shellType.InvokeMember("CreateShortcut", System.Reflection.BindingFlags.InvokeMethod, null, shell, new object[] { f });
                        string target = Convert.ToString(shortcut.GetType().InvokeMember("TargetPath", System.Reflection.BindingFlags.GetProperty, null, shortcut, null));
                        if (!string.IsNullOrEmpty(target) && target.Contains(@":\") && !File.Exists(target) && !Directory.Exists(target))
                        {
                            // Avoid flagging Windows Installer advertised shortcuts
                            if (target.IndexOf("Installer", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                            CleanTargetItem item = new CleanTargetItem
                            {
                                Id = "leftover_lnk_" + f.GetHashCode(),
                                Category = "Leftover",
                                Name = "[Atalho Quebrado] " + Path.GetFileName(f),
                                Description = "Aponta para arquivo removido: " + target,
                                SizeBytes = new FileInfo(f).Length,
                                FileCount = 1,
                                IsSpecialAction = true,
                                Selected = true
                            };
                            item.Paths.Add(f);
                            leftovers.Add(item);
                        }
                    }
                    catch { }
                }
                foreach (string sub in Directory.GetDirectories(dir))
                {
                    ScanBrokenShortcuts(sub, leftovers, depth - 1);
                }
            }
            catch { }
        }

        private static void AddNameTokens(HashSet<string> tokens, string raw)
        {
            if (string.IsNullOrEmpty(raw)) return;
            tokens.Add(raw.Trim());
            string[] parts = raw.Split(new char[] { ' ', '-', '_', '.', '(', ')', '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string p in parts)
            {
                if (p.Length >= 3) tokens.Add(p);
            }
        }

        private static bool IsTokenKnown(HashSet<string> tokens, string folderName)
        {
            if (tokens.Contains(folderName)) return true;
            string clean = folderName.Replace(" ", "").Replace("-", "").Replace("_", "");
            foreach (string t in tokens)
            {
                if (t.Length < 4) continue;
                if (folderName.IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0) return true;
                if (t.IndexOf(folderName, StringComparison.OrdinalIgnoreCase) >= 0 && folderName.Length >= 4) return true;
                if (clean.Length >= 4 && t.Replace(" ", "").Equals(clean, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        public static long ExecuteCleanItems(List<CleanTargetItem> items, out int deletedFiles, out int deletedItems)
        {
            long freedBytes = 0;
            deletedFiles = 0;
            deletedItems = 0;

            foreach (CleanTargetItem item in items)
            {
                if (!item.Selected) continue;

                try
                {
                    if (item.Id == "temp_recycle")
                    {
                        SHEmptyRecycleBin(IntPtr.Zero, null, SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);
                        deletedItems++;
                        continue;
                    }

                    if (item.Id == "cache_dns")
                    {
                        RunCommandSilent("ipconfig", "/flushdns", 2000);
                        deletedItems++;
                        continue;
                    }

                    if (!string.IsNullOrEmpty(item.RegistrySubKey))
                    {
                        try
                        {
                            RegistryKey root = item.IsHklm ? Registry.LocalMachine : Registry.CurrentUser;
                            int lastSlash = item.RegistrySubKey.LastIndexOf('\\');
                            if (lastSlash > 0)
                            {
                                string parent = item.RegistrySubKey.Substring(0, lastSlash);
                                string child = item.RegistrySubKey.Substring(lastSlash + 1);
                                using (RegistryKey pk = root.OpenSubKey(parent, true))
                                {
                                    if (pk != null)
                                    {
                                        pk.DeleteSubKeyTree(child, false);
                                        deletedItems++;
                                    }
                                }
                            }
                        }
                        catch { }
                        continue;
                    }

                    if (item.Id.StartsWith("leftover_lnk_"))
                    {
                        foreach (string p in item.Paths)
                        {
                            try
                            {
                                if (File.Exists(p))
                                {
                                    freedBytes += new FileInfo(p).Length;
                                    File.Delete(p);
                                    deletedFiles++;
                                    deletedItems++;
                                }
                            }
                            catch { }
                        }
                        continue;
                    }

                    if (item.Id.StartsWith("leftover_dir_"))
                    {
                        foreach (string p in item.Paths)
                        {
                            if (Directory.Exists(p))
                            {
                                long fBytes = 0; int fCount = 0;
                                DeleteDirectoryContents(p, ref fBytes, ref fCount, true);
                                freedBytes += fBytes;
                                deletedFiles += fCount;
                                try { Directory.Delete(p, true); deletedItems++; } catch { }
                            }
                        }
                        continue;
                    }

                    // Normal Temp / Cache directory cleanup (keep root folder, delete contents)
                    foreach (string p in item.Paths)
                    {
                        if (!Directory.Exists(p)) continue;
                        if (item.Id == "cache_thumbs")
                        {
                            foreach (string f in Directory.GetFiles(p, "thumbcache_*.db"))
                            {
                                try
                                {
                                    long sz = new FileInfo(f).Length;
                                    File.Delete(f);
                                    freedBytes += sz;
                                    deletedFiles++;
                                }
                                catch { }
                            }
                        }
                        else
                        {
                            long fBytes = 0; int fCount = 0;
                            DeleteDirectoryContents(p, ref fBytes, ref fCount, false);
                            freedBytes += fBytes;
                            deletedFiles += fCount;
                        }
                    }
                    deletedItems++;
                }
                catch { }
            }

            return freedBytes;
        }

        private static void DeleteDirectoryContents(string dir, ref long freedBytes, ref int deletedFiles, bool deleteSubDirs)
        {
            try
            {
                foreach (string f in Directory.GetFiles(dir))
                {
                    try
                    {
                        FileInfo fi = new FileInfo(f);
                        long sz = fi.Length;
                        fi.Attributes = FileAttributes.Normal;
                        fi.Delete();
                        freedBytes += sz;
                        deletedFiles++;
                    }
                    catch { }
                }
                foreach (string sub in Directory.GetDirectories(dir))
                {
                    DeleteDirectoryContents(sub, ref freedBytes, ref deletedFiles, true);
                    if (deleteSubDirs)
                    {
                        try { Directory.Delete(sub, false); } catch { }
                    }
                }
            }
            catch { }
        }

        // ================= STARTUP MANAGER =================
        public static List<StartupEntryItem> GetStartupEntries()
        {
            List<StartupEntryItem> list = new List<StartupEntryItem>();
            ReadStartupReg(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Run", "Usuário (HKCU)", true, list);
            ReadStartupReg(Registry.LocalMachine, @"Software\Microsoft\Windows\CurrentVersion\Run", "Sistema (HKLM)", IsAdministrator(), list);
            try
            {
                string startupFolder = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                if (Directory.Exists(startupFolder))
                {
                    foreach (string f in Directory.GetFiles(startupFolder))
                    {
                        if (Path.GetFileName(f).Equals("desktop.ini", StringComparison.OrdinalIgnoreCase)) continue;
                        list.Add(new StartupEntryItem
                        {
                            Name = Path.GetFileNameWithoutExtension(f),
                            Command = f,
                            Source = "Pasta Inicializar",
                            CanDelete = true
                        });
                    }
                }
            }
            catch { }
            return list;
        }

        private static void ReadStartupReg(RegistryKey root, string path, string label, bool canDel, List<StartupEntryItem> list)
        {
            try
            {
                using (RegistryKey rk = root.OpenSubKey(path, false))
                {
                    if (rk == null) return;
                    foreach (string name in rk.GetValueNames())
                    {
                        list.Add(new StartupEntryItem
                        {
                            Name = name,
                            Command = Convert.ToString(rk.GetValue(name)),
                            Source = label,
                            CanDelete = canDel
                        });
                    }
                }
            }
            catch { }
        }

        public static bool RemoveStartupEntry(StartupEntryItem entry)
        {
            try
            {
                if (entry.Source == "Pasta Inicializar")
                {
                    if (File.Exists(entry.Command)) { File.Delete(entry.Command); return true; }
                    return false;
                }
                RegistryKey root = entry.Source.Contains("HKLM") ? Registry.LocalMachine : Registry.CurrentUser;
                using (RegistryKey rk = root.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (rk != null)
                    {
                        rk.DeleteValue(entry.Name, false);
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }
    }
}
