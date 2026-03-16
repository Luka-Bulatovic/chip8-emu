using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chip8Emulator
{
    internal class Instruction
    {
        public ushort Value { get; private set; }
        public byte H { get; private set; } // first 4-bit part
        public byte X { get; private set; } // second 4-bit part
        public byte Y { get; private set; } // third 4-bit part
        public byte N { get; private set; } // fourth 4-bit part
        public byte NN { get; private set; } // last 2 4-bit parts (lower byte)
        public ushort NNN { get; private set; } // last 3 4-bit parts
        
        public Instruction(byte upperByte, byte lowerByte)
        {
            Value = (ushort)(upperByte << 8 | lowerByte);
            H = (byte)((Value & 0xF000) >> 12);
            X = (byte)((Value & 0x0F00) >> 8);
            Y = (byte)((Value & 0x00F0) >> 4);
            N = (byte)(Value & 0x000F);
            NN = (byte)(Value & 0x00FF);
            NNN = (ushort)(Value & 0x0FFF);
        }
    }
}
