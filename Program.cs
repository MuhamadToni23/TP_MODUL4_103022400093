
using System;
using TP_MODUL4_103022400093;

KodePos kodePos = new KodePos();

Console.WriteLine(kodePos.getKodePos("Batununggal"));
Console.WriteLine(value: kodePos.getKodePos("Maleer"));

DoorMachine door = new DoorMachine();
door.BukaPintu();
door.KunciPintu();
