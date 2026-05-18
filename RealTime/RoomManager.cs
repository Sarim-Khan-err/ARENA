using System.Collections.Concurrent;

namespace Arena.RealTime
{
    public class RoomManager
    {
        // Thread-safe dictionary to hold all active live rooms
        private readonly ConcurrentDictionary<string, PressureRoomState> _activeRooms = new();

        public string CreateRoom()
        {
            // Generate a random 4-letter room code (e.g., "XK9P")
            string roomCode = Path.GetRandomFileName().Replace(".", "").Substring(0, 4).ToUpper();
            _activeRooms.TryAdd(roomCode, new PressureRoomState { RoomCode = roomCode });
            return roomCode;
        }

        public PressureRoomState? GetRoom(string roomCode)
        {
            _activeRooms.TryGetValue(roomCode.ToUpper(), out var room);
            return room;
        }

        public bool JoinRoom(string roomCode, string connectionId, string username, string profession)
        {
            var room = GetRoom(roomCode);
            if (room == null || room.Phase != "Lobby" || room.Players.Count >= 5) return false;

            if (!room.Players.Any(p => p.ConnectionId == connectionId))
            {
                // If the room is empty, this person is the Host!
                bool isFirstPlayer = room.Players.Count == 0;

                room.Players.Add(new RoomPlayer
                {
                    ConnectionId = connectionId,
                    Username = username,
                    Profession = profession,
                    IsHost = isFirstPlayer
                });
            }
            return true;
        }

        public void LeaveRoom(string connectionId)
        {
            foreach (var room in _activeRooms.Values)
            {
                var player = room.Players.FirstOrDefault(p => p.ConnectionId == connectionId);
                if (player != null)
                {
                    room.Players.Remove(player);
                    // If room is empty, delete it
                    if (!room.Players.Any())
                    {
                        _activeRooms.TryRemove(room.RoomCode, out _);
                    }
                }
            }
        }
    }
}