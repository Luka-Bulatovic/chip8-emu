using Chip8Emulator;

CPU emu = new CPU();
emu.LoadROM("roms/3-corax+.ch8");
emu.Run();
