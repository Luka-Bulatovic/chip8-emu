using Chip8Emulator;

CPU emu = new CPU();
emu.LoadROM("2-ibm-logo.ch8");
emu.Run();
