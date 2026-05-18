namespace Arena.RealTime
{
    public class RoomPlayer
    {
        public string ConnectionId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Profession { get; set; } = string.Empty; // Added Profession
        public bool IsHost { get; set; } // Added Host flag
        public string AssignedRole { get; set; } = "Unassigned";
        public bool IsReady { get; set; }
    }
}
