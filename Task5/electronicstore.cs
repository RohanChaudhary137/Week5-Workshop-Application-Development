using System;
using System.Collections.Generic;

class ElectronicsStore
{
    private List<ElectronicDevice> devices =
        new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine("Device added successfully.");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
        Console.WriteLine("Device removed successfully.");
    }

    public void ShowAllDeviceDetails()
    {
        foreach (ElectronicDevice device in devices)
        {
            Console.WriteLine("--------------------");

            device.ShowInfo();

            // Downcasting
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone smartphone)
            {
                smartphone.EnableCamera();
            }
        }
    }
}