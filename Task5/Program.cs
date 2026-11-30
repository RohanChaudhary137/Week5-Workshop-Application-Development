using System;

class Program
{
    static void Main(string[] args)
    {
        // Create ElectronicsStore object
        ElectronicsStore store = new ElectronicsStore();

        // Create Laptop and Smartphone objects
        Laptop laptop = new Laptop("Dell", 85000);

        Smartphone smartphone = new Smartphone("Samsung", 45000);

        // Add devices to store
        store.AddDevice(laptop);
        store.AddDevice(smartphone);

        Console.WriteLine();

        // Display all device details
        Console.WriteLine("===== ELECTRONICS STORE DETAILS =====");

        store.ShowAllDeviceDetails();
    }
}