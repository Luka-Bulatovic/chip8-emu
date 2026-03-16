using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chip8Emulator
{
    internal class CPU
    {
        Registers _registers;
        Memory _memory;
        Display _display;

        const int CYCLES_PER_SECOND = 700;
        const double TIME_PER_CYCLE = 1.0 / CYCLES_PER_SECOND;
        const double TIME_PER_TIMER_TICK = 1.0 / 60.0;

        public CPU()
        {
            _registers = new Registers();
            _memory = new Memory(new Font());
            _display = new Display();

            _registers.PC = _memory.FirstAvailableAddress;
        }

        private void UpdateTimers()
        {
            if (_registers.DelayTimer > 0)
                _registers.DelayTimer -= 1;

            if (_registers.SoundTimer > 0)
                _registers.SoundTimer -= 1;
        }

        public void Run()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();

            double previousTime = stopwatch.Elapsed.TotalSeconds;
            double accumulator = 0.0;
            double timerAccumulator = 0.0;

            bool running = true;

            while (running)
            {
                double currentTime = stopwatch.Elapsed.TotalSeconds;
                double deltaTime = currentTime - previousTime;
                previousTime = currentTime;

                accumulator += deltaTime;
                timerAccumulator += deltaTime;

                // Run CPU cycles at 700Hz
                while (accumulator >= TIME_PER_CYCLE) // While loop because multiple cycles can accumulate?
                {
                    ExecuteNextInstruction();  // Instruction execution
                    accumulator -= TIME_PER_CYCLE;
                }

                // Update timers at 60Hz, also draw display at 60fps
                while(timerAccumulator >= TIME_PER_TIMER_TICK)
                {
                    UpdateTimers();
                    timerAccumulator -= TIME_PER_TIMER_TICK;

                    _display.Draw();
                }

                // Sleep a tiny bit to reduce CPU usage
                Thread.Sleep(1);
            }
        }

        private void ExecuteNextInstruction()
        {
            Instruction instruction = FetchInstruction();

            DecodeAndExecute(instruction);
        }

        private Instruction FetchInstruction()
        {
            byte upperByte = _memory.GetByte(_registers.PC++);
            byte lowerByte = _memory.GetByte(_registers.PC++);
            return new Instruction(upperByte, lowerByte);
        }

        private void DecodeAndExecute(Instruction instruction)
        {
            if (instruction.Value == 0x00E0) // Clear screen
            {
                _display.Clear();
            }
            else if (instruction.H == 1) // Jump
            {
                _registers.PC = instruction.NNN;
            }
            else if (instruction.H == 2) // Enter subroutine
            {
                _memory.Stack.Push(_registers.PC);
                _registers.PC = instruction.NNN;
            }
            else if (instruction.Value == 0x00EE) // Exit subroutine
            {
                _registers.PC = _memory.Stack.Pop();
            }
            else if (instruction.H == 6)
            {
                _registers.V[instruction.X] = instruction.NN;
            }
            else if (instruction.H == 7)
            {
                _registers.V[instruction.X] += instruction.NN;
            }
            else if (instruction.H == 0x0A)
            {
                _registers.I = instruction.NNN;
            }
            else if (instruction.H == 0x0D)
            {
                byte x = (byte)(_registers.V[instruction.X] % Display.Width);
                byte y = (byte)(_registers.V[instruction.Y] % Display.Height);

                var spriteBytes = _memory.GetBytes(_registers.I, instruction.N);

                _registers.V[0xF] = 0;
                bool flippedOnPixel = _display.DrawSprite(spriteBytes, x, y);
                if (flippedOnPixel)
                    _registers.V[0xF] = 1;
            }
            else if (instruction.H == 3) // Skip next instruction if VX == NN
            {
                if (_registers.V[instruction.X] == instruction.NN)
                    _registers.PC += 2;
            }
            else if (instruction.H == 4) // Skip next instruction if VX != NN
            {
                if (_registers.V[instruction.X] != instruction.NN)
                    _registers.PC += 2;
            }
            else if (instruction.H == 5 && instruction.N == 0) // Skip next instruction if VX == VY
            {
                if(_registers.V[instruction.X] == _registers.V[instruction.Y])
                    _registers.PC += 2;
            }
            else if (instruction.H == 9 && instruction.N == 0) // Skip next instruction if VX != VY
            {
                if (_registers.V[instruction.X] != _registers.V[instruction.Y])
                    _registers.PC += 2;
            }
            else if(instruction.H == 8) // Arithmetic and logical instructions
            {
                switch (instruction.N)
                {
                    case 0:
                        _registers.V[instruction.X] = _registers.V[instruction.Y];
                        break;
                    case 1:
                        _registers.V[instruction.X] |= _registers.V[instruction.Y];
                        break;
                    case 2:
                        _registers.V[instruction.X] &= _registers.V[instruction.Y];
                        break;
                    case 3:
                        _registers.V[instruction.X] ^= _registers.V[instruction.Y];
                        break;
                    case 4:
                        if (_registers.V[instruction.X] + _registers.V[instruction.Y] > 255)
                            _registers.V[0xF] = 1; // Set carry flag
                        else
                            _registers.V[0xF] = 0;

                        _registers.V[instruction.X] += _registers.V[instruction.Y];
                        break;
                    case 5:
                        if (_registers.V[instruction.X] < _registers.V[instruction.Y])
                            _registers.V[0xF] = 0; // Clear carry flag if we "underflow"
                        else
                            _registers.V[0xF] = 1;

                        // TODO: Check what happens with carry flag if they are equal?

                        _registers.V[instruction.X] -= _registers.V[instruction.Y];
                        break;
                    case 6:
                        // TODO: Set VX to VY before shift? Make this configurable for different interpreters
                        _registers.V[0xF] = (byte)(_registers.V[instruction.X] & 0x1); // Store least significant bit in VF before shift
                        _registers.V[instruction.X] >>= 1;
                        break;
                    case 0xE:
                        // TODO: Set VX to VY before shift? Make this configurable for different interpreters
                        _registers.V[0xF] = (byte)((_registers.V[instruction.X] & 0x80) >> 7); // Store most significant bit in VF before shift
                        _registers.V[instruction.X] <<= 1;
                        break;
                }
            }
            else
            {
                throw new NotImplementedException($"Instruction {instruction.Value:X4} not implemented yet!");
            }
        }

        public void LoadROM(string fileName)
        {
            byte[] bytes = File.ReadAllBytes(fileName);

            ushort currAddr = _memory.FirstAvailableAddress;
            _registers.PC = currAddr; // Set PC to starting address

            for (int i = 0; i < bytes.Length; i++)
                _memory.SetByte(currAddr++, bytes[i]);
        }
    }
}
