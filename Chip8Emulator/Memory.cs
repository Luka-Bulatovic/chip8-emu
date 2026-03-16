using Chip8Emulator.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chip8Emulator
{
    
    internal class Memory
    {
        private byte[] _memoryData;
        private ushort _fontStartAddress = 0x050;
        public ushort FirstAvailableAddress { get; private set; } = 0x200;
        public Stack Stack { get; private set; }

        public Memory(IFont font)
        {
            _memoryData = new byte[4096];
            Stack = new Stack();

            LoadFont(font);
        }

        private void LoadFont(IFont font)
        {
            byte[] fontData = font.GetBytes();

            for(ushort i = 0; i < fontData.Length; i++)
                _memoryData[_fontStartAddress + i] = fontData[i];
        }

        public byte GetByte(ushort address)
        {
            return _memoryData[address];
        }

        public void SetByte(ushort address, byte value)
        {
            _memoryData[address] = value;
        }

        public byte[] GetBytes(ushort startAddress, byte count)
        {
            return _memoryData
                .Skip(startAddress)
                .Take(count)
                .ToArray();
        }
    }
}
