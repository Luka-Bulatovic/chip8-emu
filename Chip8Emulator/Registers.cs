using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chip8Emulator
{
    internal class Registers
    {
        public byte DelayTimer { get; set; }
        public byte SoundTimer { get; set; }
        public ushort PC { get; set; }
        public ushort I { get; set; }
        public byte[] V { get; set; }

        public Registers()
        {
            V = new byte[16];
        }
    }
}
