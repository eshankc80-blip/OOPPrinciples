namespace OOPPrinciples
{
    public class ElectronicsStore
    {
        private List<ElectronicDevice> devices = new List<ElectronicDevice>();

        public void AddDevice(ElectronicDevice device)
        {
            devices.Add(device);
            Console.WriteLine($"Added: {device.Brand}");
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            if (devices.Remove(device))
            {
                Console.WriteLine($"Removed: {device.Brand}");
            }
            else
            {
                Console.WriteLine($"Device not found: {device.Brand}");
            }
        }

        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("--- All devices ---");
            foreach (ElectronicDevice device in devices)
            {
                device.ShowInfo();

                // Downcast to call child-specific methods
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone phone)
                {
                    phone.EnableCamera();
                }
            }
        }
    }
}