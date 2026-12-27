using System;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;
using BongoCat.OSSpecific;

public partial class MinimalUI
{
    // Nonblocking read-only joystick access. No exclusive grab or input injection.
    [DllImport("libc", EntryPoint = "open", SetLastError = true)]
    static extern int OpenPad(string path, int flags);
    [DllImport("libc", EntryPoint = "close")]
    static extern int ClosePad(int fd);
    [DllImport("libc", EntryPoint = "read", SetLastError = true)]
    static extern IntPtr ReadPad(int fd, [Out] byte[] data, UIntPtr bytes);
    [DllImport("libc", EntryPoint = "ioctl")]
    static extern int AxisMap(int fd, uint request, [Out] byte[] data);
    [DllImport("libc", EntryPoint = "ioctl")]
    static extern int ButtonMap(int fd, uint request, [Out] ushort[] data);

    int joystick = -1;
    float retryAt;
    PadState state;
    readonly byte[] events = new byte[512];
    static volatile bool ownsGamepad;

    // Leave mouse and keyboard handling intact. Suppress the native unfiltered
    // gamepad queue only while our reader owns the input path.
    static void FilterNativePad(ref bool __1)
    {
        if (ownsGamepad) __1 = true;
    }

    void BindController()
    {
        HarmonyInstance.Patch(HarmonyLib.AccessTools.Method(typeof(global::GlobalKeyHook.LinuxKeyHook), "ProcessInput"),
            prefix: new HarmonyLib.HarmonyMethod(typeof(MinimalUI), nameof(FilterNativePad)));
    }

    void FindPad()
    {
        retryAt = Time.realtimeSinceStartup + 2;
        // Prefer physical hardware over Steam Input's virtual mirror.
        for (int pass = 0; pass < 2; pass++)
        for (int i = 0; i < 16; i++)
        {
            string sys = "/sys/class/input/js" + i + "/device/";
            if (!File.Exists(sys + "name")) continue;
            try
            {
                bool mirror = File.ReadAllText(sys + "phys").Trim().Length == 0;
                if (mirror != (pass == 1)) continue;
                bool powerA = File.ReadAllText(sys + "id/vendor").Trim() == "20d6" &&
                    File.ReadAllText(sys + "id/product").Trim() == "a713";
                string path = "/dev/input/js" + i;
                int fd = OpenPad(path, 0x800 | 0x80000); // O_NONBLOCK | O_CLOEXEC
                if (fd < 0) continue;
                var axes = new byte[64];
                var buttons = new ushort[512];
                if (AxisMap(fd, 0x80406a32, axes) < 0 || ButtonMap(fd, 0x84006a34, buttons) < 0)
                {
                    ClosePad(fd);
                    continue;
                }
                state = new PadState(powerA, axes, buttons);
                joystick = fd;
                ownsGamepad = true;
                LoggerInstance.Msg("Controller connected: " + path + (powerA ? " (PowerA Switch)" : " (Linux joystick)"));
                return;
            }
            catch (IOException) { } // Device unplugged during enumeration.
            catch (UnauthorizedAccessException) { }
        }
    }

    void DisconnectPad()
    {
        ownsGamepad = false;
        if (joystick >= 0) ClosePad(joystick);
        joystick = -1;
        state = null;
    }

    public override void OnDeinitializeMelon() => DisconnectPad();

    public override void OnUpdate()
    {
        if (opt == null || !opt.Enabled || !opt.ControllerTaps)
        {
            if (joystick >= 0) DisconnectPad();
            return;
        }
        if (joystick < 0 && Time.realtimeSinceStartup >= retryAt) FindPad();
        if (joystick < 0) return;
        long bytes = ReadPad(joystick, events, (UIntPtr)events.Length).ToInt64();
        if (bytes <= 0)
        {
            int error = Marshal.GetLastWin32Error();
            if (bytes == 0 || (error != 11 && error != 4)) DisconnectPad();
            return;
        }
        int presses = 0;
        for (int i = 0; i + 7 < bytes; i += 8)
        {
            short value = (short)(events[i + 4] | events[i + 5] << 8);
            if (state.Press(events[i + 6], events[i + 7], value)) presses++;
        }
        var hook = BongoCat.OSSpecific.GlobalKeyHook.Instance;
        if (presses > 0 && hook) hook.OnKeyPressed?.Invoke(presses);
    }
}
