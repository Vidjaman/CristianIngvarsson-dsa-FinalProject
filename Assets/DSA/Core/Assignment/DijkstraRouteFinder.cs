using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http.Headers;

namespace FrontierDispatch.Core
{
    // Assignment Phase 4.

    /// <summary>
    /// Finds minimum-total-cost routes through a Frontier Dispatch world
    /// using Dijkstra's shortest-path algorithm.
    ///
    /// This class is intentionally incomplete in the assignment starter.
    /// It should eventually use the student's prepared world representation
    /// and MinPriorityQueue implementation.
    /// </summary>
    public sealed class DijkstraRouteFinder
    {
        private readonly WorldData _world;

        /// <summary>
        /// Constructor. Creates a route finder operating on the supplied world.
        /// </summary>
        public DijkstraRouteFinder(WorldData world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));
        }

        /// <summary>
        /// Finds a minimum-total-travel-cost route from the start location
        /// to the goal location.
        ///
        /// A successful RouteResult should contain the route as location IDs,
        /// including both the start and goal locations.
        /// </summary>
        public RouteResult FindRoute(int startLocationId, int goalLocationId)
        {
            // TODO: implement Dijkstra using your prepared world representation
            // and MinPriorityQueue<T>.

            MinPriorityQueue<int> frontier = new MinPriorityQueue<int>();
            Dictionary<int, int> cameFrom=new Dictionary<int, int>();
            Dictionary<int, int> bestCost = new Dictionary<int, int>();
            WorldQueries queries = new WorldQueries(_world);
            int expandedLocations = 0;

            if (startLocationId == goalLocationId)
                return new RouteResult(true, new List<int>() { startLocationId},0,0);

            frontier.Enqueue(startLocationId, 0);
            bestCost[startLocationId] = 0;
            while (frontier.Count > 0)
            {
                int current = frontier.Dequeue();
                expandedLocations++;
                
                if(current == goalLocationId)
                {
                    List<int> result = new List<int>();
                    result.Add(goalLocationId);
                    int currentEnd=goalLocationId;
                    while (currentEnd != startLocationId)
                    {
                        
                        currentEnd = cameFrom[currentEnd];
                        result.Add(currentEnd);

                    }
                    result.Reverse();
                    return new RouteResult(true, result, bestCost[goalLocationId], expandedLocations);
                }
                foreach(Connection connection in queries.FindOutgoingConnections(current))
                {
                    int candidate = bestCost[current] + connection.TravelCost;
                    if (!bestCost.ContainsKey(connection.ToLocationId)||candidate < bestCost[connection.ToLocationId])
                    {
                        cameFrom[connection.ToLocationId] = current;
                        bestCost[connection.ToLocationId] = candidate;
                        frontier.Enqueue(connection.ToLocationId, candidate);
                    }
                }
            }
            return new RouteResult(false, new List<int>(), 0, 0);
        }
    }
}
