namespace Arena.RealTime
{
    public class PressureRoomState
    {
        public string RoomCode { get; set; } = string.Empty;
        public string ScenarioTitle { get; set; } = "Pending...";
        public string ScenarioDescription { get; set; } = string.Empty; // -> ADD THIS LINE
        public string Phase { get; set; } = "Lobby";
        public List<RoomPlayer> Players { get; set; } = new();
        public List<RoomMessage> ChatTranscript { get; set; } = new();
        public int TimeRemaining { get; set; } = 300;
    }
}
