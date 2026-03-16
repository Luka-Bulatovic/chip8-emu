using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chip8Emulator
{
    internal class Display
    {
        public const byte Width = 64;
        public const byte Height = 32;

        private bool[,] _display;

        public Display()
        {
            _display = new bool[Height, Width];
        }

        public bool DrawSprite(byte[] spriteBytes, byte x, byte y)
        {
            bool flippedOnPixel = false;
            for (byte i = 0; i < spriteBytes.Length; i++)
            {
                if (y + i >= Height)
                    break;

                for (byte j = 0; j < 8; j++)
                {
                    if (x + j >= Width)
                        break;

                    if ((spriteBytes[i] & (1 << (7-j))) != 0)
                    {
                        if (_display[y+i, x+j])
                            flippedOnPixel = true;
                        
                        _display[y + i, x + j] = !_display[y + i, x + j];
                    }
                }
            }

            return flippedOnPixel;
        }

        public void Clear()
        {
            for (int i = 0; i < Height; i++)
                for(int j = 0; j < Width; j++)
                    _display[i, j] = false;
        }

        public void Draw()
        {
            Console.Clear();
            
            StringBuilder sb = new StringBuilder();
            
            for(int i = 0; i < Height; i++)
            {
                for(int j = 0; j < Width; j++)
                {
                    sb.Append(_display[i, j] ? '█' : ' ');
                }

                sb.AppendLine();
            }

            Console.WriteLine(sb.ToString());
        }
    }
}
