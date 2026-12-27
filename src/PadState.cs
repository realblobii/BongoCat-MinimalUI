// Decode Linux joydev edges. Initialization reports current state, never a tap.
internal sealed class PadState
{
    readonly bool powerA;
    readonly byte[] axes;
    readonly ushort[] buttons;
    readonly bool[] held = new bool[256];
    readonly int[] direction = new int[64];
    readonly bool[] trigger = new bool[64];
    readonly bool analog;

    public PadState(bool powerA, byte[] axes, ushort[] buttons)
    {
        this.powerA = powerA;
        this.axes = axes;
        this.buttons = buttons;
        // Require separate RX/RY sticks before interpreting Z/RZ as triggers.
        // The PowerA Switch pad instead uses Z/RZ for the right stick.
        analog = !powerA && System.Array.IndexOf(axes, (byte)3) >= 0 &&
            System.Array.IndexOf(axes, (byte)4) >= 0;
    }

    public bool Press(int type, int index, short value)
    {
        bool init = (type & 128) != 0;
        switch (type & 127)
        {
            case 1:
                // PowerA 20d6:a713 has digital ZL/ZR at 6/7 and L3/R3 at 10/11.
                if (powerA ? index == 10 || index == 11 :
                    buttons[index] == 0x13d || buttons[index] == 0x13e) return false;
                bool wasDown = held[index];
                held[index] = value != 0;
                return !init && !wasDown && held[index];
            case 2 when index < axes.Length:
                int axis = axes[index];
                if (axis == 16 || axis == 17)
                {
                    int old = direction[index];
                    direction[index] = System.Math.Sign((int)value);
                    return !init && direction[index] != 0 && direction[index] != old;
                }
                if (!analog || (axis != 2 && axis != 5)) return false;
                // joydev maps trigger travel to -32767..32767. Hysteresis
                // prevents small changes during a held squeeze from repeating.
                bool previous = trigger[index];
                if (value >= -16384) trigger[index] = true;
                else if (value <= -24576) trigger[index] = false;
                return !init && !previous && trigger[index];
            default:
                return false;
        }
    }
}
