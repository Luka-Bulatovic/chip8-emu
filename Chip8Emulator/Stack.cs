using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chip8Emulator
{
    internal class Stack
    {
        Stack<ushort> _stack; // Chip-8 emu stores memory addresses (2-bytes) on stack for subroutine calls

        public Stack()
        {
            _stack = new Stack<ushort>();
        }

        public void Push(ushort value)
        {
            _stack.Push(value);
        }

        public ushort Top() 
        {
            return _stack.Peek();
        }

        public ushort Pop() 
        {
            return _stack.Pop();
        }
    }
}
