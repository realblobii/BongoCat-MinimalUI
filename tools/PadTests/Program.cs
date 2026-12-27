using System;

int checks = 0;
void Expect(bool result, bool expected)
{
    checks++;
    if (result != expected) throw new Exception($"Failed check {checks}");
}
var pad = new PadState(true, new byte[] { 0, 1, 2, 5, 16, 17 }, new ushort[14]);
for (int i = 0; i < 14; i++)
{
    Expect(pad.Press(129, i, 1), false);
    Expect(pad.Press(1, i, 1), false);
    Expect(pad.Press(1, i, 0), false);
    Expect(pad.Press(1, i, 1), i != 10 && i != 11);
    Expect(pad.Press(1, i, 1), false);
    Expect(pad.Press(1, i, 0), false);
}
for (int i = 0; i < 6; i++)
{
    Expect(pad.Press(2, i, -32767), i >= 4);
    Expect(pad.Press(2, i, 32767), i >= 4);
    Expect(pad.Press(2, i, 0), false);
}
var analog = new PadState(false, new byte[] { 0, 1, 2, 3, 4, 5 }, new ushort[] { 0x13d, 0x13e });
foreach (int i in new[] { 2, 5 })
{
    Expect(analog.Press(130, i, -32767), false);
    Expect(analog.Press(2, i, 0), true);
    Expect(analog.Press(2, i, 32767), false);
    Expect(analog.Press(2, i, -18000), false);
    Expect(analog.Press(2, i, -32767), false);
    Expect(analog.Press(2, i, 32767), true);
}
Expect(analog.Press(1, 0, 1), false);
Expect(analog.Press(1, 1, 1), false);
Console.WriteLine($"{checks} controller checks passed.");
