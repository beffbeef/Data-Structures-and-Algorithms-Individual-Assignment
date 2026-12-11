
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
        

        public WorldQueries(WorldData world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));

        }

        public Location? FindLocationById(int id)
        {
            return _world.LocationsById.TryGetValue(id, out var  location) ? location : null;  
        }

        public IReadOnlyList<Connection> FindOutgoingConnections(int fromLocationId)
        {
            
            return _world.OutgoingConnections.TryGetValue(fromLocationId, out var list)
                ? list
                : Array.Empty<Connection>();
            
            
        }

    }
}