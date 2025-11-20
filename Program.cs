
using System.Management;

Dictionary<string, string[]> commandsDict = new Dictionary<string, string[]>();

// string[] commands = {
//     "Win32_Processor":["Name","Manufacturer","MaxClockSpeed","NumberOfCores","NumberOfLogicalProcessors"],
//     "Win32_PhysicalMemory",
//     "Win32_DiskDrive",
//     "Win32_NetworkAdapterConfiguration WHERE IPEnabled = True",
//     "Win32_OperatingSystem",
// };

commandsDict.Add("Win32_Processor", new string[] {
    "Name",
    "Manufacturer",
    "MaxClockSpeed",
    "NumberOfCores",
    "LoadPercentage",
         });
commandsDict.Add("Win32_DiskDrive", new string[] {
    "Model",
    "Size",
     });
commandsDict.Add("Win32_PhysicalMemory", new string[] {
    "Manufacturer",
    "Capacity",
    "Speed",
    "DeviceLocator",
     });
commandsDict.Add("Win32_OperatingSystem", new string[] {
    "CSName",
    "Caption",
    "FreePhysicalMemory",
    "InstallDate",
    "SystemDrive",
    "OSArchitecture",
     });

foreach (var command in commandsDict)
{


    var searcher = new ManagementObjectSearcher($"SELECT * FROM {command.Key}");

    var properties = new List<string>();
    foreach (ManagementObject obj in searcher.Get())
    {
        foreach (var property in obj.Properties)
        {
            if (command.Value.Contains(property.Name))
            {
                properties.Add(property.Name + ": " + property.Value);
            }
        }
    }
    int width = properties.Max(p => p.Length) + 4;

    red();
    Console.Write("┌" + new string('─', width) + "┐\n");
    Console.Write("│");
    cyan();
    Console.Write(" " + command.Key.Split("Win32_")[1]);
    red();
    Console.Write((" │").PadLeft(width - command.Key.Length + 6) + "\n");


    foreach (var _line in properties)
    {

        red();
        Console.Write("│");

        var lines = _line.Split(':');

        yellow();
        Console.Write("-" + (lines[0] + ":"));

        green();
        Console.Write(lines[1].PadRight((width - 3) - lines[0].Length));

        red();
        Console.Write(" │" + "\n");
    }
    red();
    Console.Write("└" + new string('─', width) + "┘\n");
}

Console.ResetColor();
Console.WriteLine("Hit 'Enter' to exit.");
var input = Console.ReadLine();



void cyan()
{
    Console.ForegroundColor = ConsoleColor.Cyan;
}
void yellow()
{
    Console.ForegroundColor = ConsoleColor.Yellow;
}
void green()
{
    Console.ForegroundColor = ConsoleColor.Green;
}
void red()
{
    Console.ForegroundColor = ConsoleColor.Red;
}