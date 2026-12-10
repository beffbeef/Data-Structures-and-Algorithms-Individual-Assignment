using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    // Intentionally straightforward baseline. Correct for small worlds, but some
    // repeated queries scan all data. The assignment asks students to reason about
    // these operations before improving the representation.
    public sealed class WorldQueries
    {
        private readonly WorldData _world;
        
        private readonly Dictionary<int, Location> _locationById = new Dictionary<int, Location>();
         private readonly Dictionary<int, List<Connection>> _connectionsFromLocationId = new Dictionary<int, List<Connection>>();


        public WorldQueries(WorldData world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));

        //     _locationById = new Dictionary<int, Location>(_world.Locations.Count);
        // for (int i = 0; i < _world.Locations.Count; ++i)
        // {
        //     Location location = _world.Locations[i];
        //     _locationById.Add(location.Id, location); 
        // }

        // _connectionsFromLocationId = new Dictionary<int, List<Connection>>();
        // for (int i = 0; i < _world.Connections.Count; ++i)
        // {
        //     Connection connection = _world.Connections[i];
        //     if (!_connectionsFromLocationId.TryGetValue(connection.FromLocationId, out var list))
        //     {
        //         list = new List<Connection>();
        //         _connectionsFromLocationId.Add(connection.FromLocationId, list);
        //     }
        //     list.Add(connection);
        // }

        }

        public Location? FindLocationById(int id)
        {
            for (int i = 0; i < _world.Locations.Count; ++i)
            {
                Location location = _world.Locations[i];
                if (location.Id == id)
                {
                    return location;
                }
            }

            return null;
        }

        public IReadOnlyList<Connection> FindOutgoingConnections(int fromLocationId)
        {
            var result = new List<Connection>();
            for (int i = 0; i < _world.Connections.Count; ++i)
            {
                Connection connection = _world.Connections[i];
                if (connection.FromLocationId == fromLocationId)
                {
                    result.Add(connection);
                }
            }

            return result;
        }

    }
}