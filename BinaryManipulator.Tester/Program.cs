using System.Text;

namespace BinaryManipulator.Tester;

static class Program
{
    static void Main(string[] args)
    {
        string path = "test.bin";
        
        var writer = new Writer(path, Encoding.UTF8);
        
        // write a player's position
        writer.Write(-51);
        writer.Write(64252);
        writer.Write(643);
        
        // write the player's name
        writer.Write("Doom Guy");
        
        writer.Close();



        var reader = new Reader(path, Encoding.UTF8);
        
        var x = reader.ReadInt32();
        var y = reader.ReadInt32();
        var z = reader.ReadInt32();
        var name = reader.ReadString();

        reader.Close();

        Console.WriteLine("\nPlayer {0} found at <{1}, {2}, {3}>", name, x, y, z);
    }
}