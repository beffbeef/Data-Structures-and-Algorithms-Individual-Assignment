using System;
using System.Collections.Generic;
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
        private readonly WorldQueries _queries;

        /// <summary>
        /// Constructor. Creates a route finder operating on the supplied world.
        /// </summary>
        public DijkstraRouteFinder(WorldData world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));
            _queries = new WorldQueries(_world);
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
            
            if (_queries.FindLocationById(startLocationId) == null ||
                _queries.FindLocationById(goalLocationId) == null)
            {
                return new RouteResult(false, new List<int>(), 0, 0);
            }
            
            
            var bestCost = new Dictionary<int, int>();   
            var previous = new Dictionary<int, int>();   
            var finished = new HashSet<int>();           
            var queue = new MinPriorityQueue<int>();     
            int expandedCount = 0;

            bestCost[startLocationId] = 0 ;            
            queue.Enqueue(startLocationId, 0); 
            
            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                if (!finished.Add(current))    
                {
                    continue;                  
                }

                expandedCount++;

                if (current == startLocationId)           
                {
                    var path = new List<int>();
                    int step = goalLocationId;
                    path.Add(step);

                    while (step != startLocationId)
                    {
                        step = previous[step];     
                        path.Add(step);
                    }

                    path.Reverse();                

                    return new RouteResult(true, path, bestCost[goalLocationId], expandedCount);
                }

                foreach (Connection connection in _queries.FindOutgoingConnections(current))
                {
                    int newCost = bestCost[current] + connection.TravelCost;
                    int destination = connection.ToLocationId;

                    if (!bestCost.TryGetValue(destination, out int oldCost) || newCost < oldCost)
                    {
                        bestCost[destination] = newCost;
                        previous[destination] = current;      
                        queue.Enqueue(destination, newCost);  
                    }
                }
            }
          
            return new RouteResult(false, new List<int>(), 0, expandedCount);
            
            
            
        }
    }
}
