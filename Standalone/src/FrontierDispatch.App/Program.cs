using System;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using FrontierDispatch.Core;

if (args.Length > 0 && args[0] == "--baseline")
{
    Console.WriteLine(GC.GetAllocatedBytesForCurrentThread());
    RunBaseline();
    return;
}

// Small sanity-check application.
// This is separate from the larger performance workload below.
WorldData world = SampleWorldFactory.CreateSmall();
var queries = new WorldQueries(world);


Console.WriteLine("Frontier Dispatch - assignment starter");
Console.WriteLine($"Small demo locations: {world.LocationDictionary.Count}");
Console.WriteLine($"Find 734: {queries.FindLocationById(734)?.Name ?? "missing"}");
Console.WriteLine();
Console.WriteLine("Run with --baseline to record the supplied baseline workload.");
var finder = new DijkstraRouteFinder(WorldDatasetFactory.CreateMedium());

    int ID1;
    int ID2;
    if(int.TryParse(Console.ReadLine(),out ID1)&& int.TryParse(Console.ReadLine(), out ID2))
    {
        Console.WriteLine("Finding path between " + ID1 + " and " + ID2);
        var result = finder.FindRoute(ID1, ID2);
        if (result.Found)
        {
            foreach (var r in result.LocationIds)
            {
                Console.WriteLine(r);
            }
            Console.WriteLine("cost: " + result.TotalCost);
        Console.WriteLine("Expanded nodes: " + result.ExpandedCount);
        }
    else
    {
        Console.WriteLine("Cant find path");
    }
       
    }
    else
    {
        Console.WriteLine("Enter a number");
    }
   




static void RunBaseline()
{
    long oldBytes = GC.GetAllocatedBytesForCurrentThread();
    // Build the dataset before timing the repeated runtime queries.
    // This baseline therefore measures query work, not world construction.
    var sw2 = Stopwatch.StartNew();
    WorldData world = WorldDatasetFactory.CreateMedium();
    var queries = new WorldQueries(world);
    sw2.Stop();

    Console.WriteLine($"Building Elapsed: {sw2.ElapsedMilliseconds} ms");

    // The checksum provides a stable sanity check that the workload still
    // produces equivalent results after implementation changes.
    int checksum = 0;

    const int iterations = 5000;

    var sw = Stopwatch.StartNew();

    
    
    for (int i = 0; i < iterations; ++i)
    {
        // Deterministically visit many different location IDs rather than
        // repeatedly querying the same location.
        int id = (i * 997) % world.Locations.Count;

        Location? location = queries.FindLocationById(id);
        checksum += location?.Id ?? 0;
        checksum += queries.FindOutgoingConnections(id).Count;
    }

    sw.Stop();
    long newBytes = GC.GetAllocatedBytesForCurrentThread();
    

    Console.WriteLine("Baseline world-query workload");
    Console.WriteLine($"Locations: {world.Locations.Count}");
    Console.WriteLine($"{oldBytes}, {newBytes}");
    Console.WriteLine($"Bytes used: {newBytes-oldBytes}");
    Console.WriteLine($"Connections: {world.Connections.Count}");
    Console.WriteLine($"Iterations: {iterations}");
    Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
    Console.WriteLine($"Checksum: {checksum}");
  
    Console.WriteLine("Absolute time varies by machine. Keep this result for before/after comparison.");
}
