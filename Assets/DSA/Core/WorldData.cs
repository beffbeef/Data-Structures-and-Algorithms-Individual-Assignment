using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    public sealed class WorldData
    {
        
        
        private readonly Location[] _locations;
        private readonly Connection[] _connections;
        
        private readonly Dictionary<int, Location> _locationsById = new Dictionary<int, Location>();
        private readonly Dictionary<int,List<Connection>> _outgoingConnections = new Dictionary<int,List<Connection>>();

        public WorldData(IEnumerable<Location> locations, IEnumerable<Connection> connections)
        {
            if (locations == null) throw new ArgumentNullException(nameof(locations));
            if (connections == null) throw new ArgumentNullException(nameof(connections));
            _locations = new List<Location>(locations).ToArray(); 
            _connections = new List<Connection>(connections).ToArray();

            foreach (Location location in _locations)
            {
                _locationsById.Add(location.Id, location);
            }

            foreach (Connection connection in _connections)
            {
                if (!_outgoingConnections.ContainsKey(connection.FromLocationId))
                {
                    _outgoingConnections.Add(connection.FromLocationId, new  List<Connection>());
                }
                
                _outgoingConnections[connection.FromLocationId].Add(connection);
            }
            
        }
        public IReadOnlyList<Location> Locations => _locations;
        public IReadOnlyList<Connection> Connections => _connections;
        public IReadOnlyDictionary<int,Location> LocationsById => _locationsById;
        public IReadOnlyDictionary<int, List<Connection>> OutgoingConnections => _outgoingConnections;
    }
}
