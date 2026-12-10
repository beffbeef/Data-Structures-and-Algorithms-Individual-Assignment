using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace FrontierDispatch.Core
{
    public sealed class WorldData
    {
        private readonly Dictionary<int, Location> _locations;
        private readonly Dictionary<int,List<Connection>> _connections;

        public WorldData(IEnumerable<Location> locations, IEnumerable<Connection> connections)
        {
            if (locations == null) throw new ArgumentNullException(nameof(locations));
            if (connections == null) throw new ArgumentNullException(nameof(connections));

            foreach (Location location in locations)
            {
                _locations.Add(location.Id, location);
            }

            foreach (Connection connection in connections)
            {
                if (!_connections.ContainsKey(connection.FromLocationId))
                {
                    _connections.Add(connection.FromLocationId, new());
                }
                
                _connections[connection.FromLocationId].Add(connection);
            }
            
        }

        public IReadOnlyDictionary<int,Location> Locations => _locations;
        public IReadOnlyDictionary<int, List<Connection>> Connections => _connections;
    }
}
