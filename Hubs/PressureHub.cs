using Microsoft.AspNetCore.SignalR;
using Arena.RealTime;

namespace Arena.Hubs
{
    public class PressureHub : Hub
    {
        private readonly RoomManager _roomManager;

        public PressureHub(RoomManager roomManager)
        {
            _roomManager = roomManager;
        }

        public async Task JoinLobby(string roomCode, string username, string profession)
        {
            if (_roomManager.JoinRoom(roomCode, Context.ConnectionId, username, profession))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, roomCode);
                var room = _roomManager.GetRoom(roomCode);
                await Clients.Group(roomCode).SendAsync("RoomUpdated", room);
            }
            else
            {
                await Clients.Caller.SendAsync("Error", "Room not found or full.");
            }
        }

        public async Task StartScenario(string roomCode, string title, string description, List<string> roles)
        {
            var room = _roomManager.GetRoom(roomCode);
            if (room != null && room.Phase == "Lobby")
            {
                room.Phase = "Active";
                room.ScenarioTitle = title;
                room.ScenarioDescription = description;

                // Assign the custom AI-generated roles to each player
                for (int i = 0; i < room.Players.Count; i++)
                {
                    // Safety fallback just in case the AI generated too few roles
                    room.Players[i].AssignedRole = i < roles.Count ? roles[i] : "Observer";
                }

                await Clients.Group(roomCode).SendAsync("RoomUpdated", room);
            }
        }

        // Moves EVERYONE to the loading screen
        public async Task TriggerEvaluationPhase(string roomCode)
        {
            var room = _roomManager.GetRoom(roomCode);
            if (room != null)
            {
                room.Phase = "Evaluating";
                await Clients.Group(roomCode).SendAsync("RoomUpdated", room);
            }
        }

        // Shows EVERYONE the final result
        public async Task BroadcastEvaluation(string roomCode, string evaluationResult)
        {
            var room = _roomManager.GetRoom(roomCode);
            if (room != null)
            {
                room.Phase = "Result";
                await Clients.Group(roomCode).SendAsync("ReceiveEvaluation", evaluationResult);
            }
        }

        // (Keep your existing SendLiveMessage and OnDisconnectedAsync methods below this!)

        public async Task SendLiveMessage(string roomCode, string message)
        {
            var room = _roomManager.GetRoom(roomCode);
            var player = room?.Players.FirstOrDefault(p => p.ConnectionId == Context.ConnectionId);

            if (room != null && player != null && room.Phase == "Active")
            {
                var chatMsg = new RoomMessage
                {
                    Username = player.Username,
                    Role = player.AssignedRole,
                    Text = message
                };

                room.ChatTranscript.Add(chatMsg);

                // Broadcast the message instantly to everyone in the room!
                await Clients.Group(roomCode).SendAsync("ReceiveMessage", chatMsg);
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _roomManager.LeaveRoom(Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
    }
}