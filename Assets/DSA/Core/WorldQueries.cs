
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

        }

        public Location? FindLocationById(int id)
        {
            return _world.Locations.GetValueOrDefault(id);
        }

        public IReadOnlyList<Connection> FindOutgoingConnections(int fromLocationId)
        {
            if (!_locationById.ContainsKey(fromLocationId))
            {
                return Array.Empty<Connection>();
            }
            return _world.Connections.GetValueOrDefault(fromLocationId);
        }

    }
}