using NetworkSerialization;
using Microsoft.AspNetCore.SignalR;

public class GameHub : Hub
{
    private static int nextPlayerId = 0;
    private static Queue<int> availablePlayerIds = new Queue<int>();
    private static Players lobbyPlayers = new Players();

    private readonly PickupSpawnerService _pickupSpawner;
    private static bool pickupSpawningRunning = false;

    public GameHub(PickupSpawnerService pickupSpawner)
    {
        _pickupSpawner = pickupSpawner;
    }

    public async Task RegisterPlayer(string connectionId)
    {
        int playerId = availablePlayerIds.Count > 0 ? availablePlayerIds.Dequeue() : nextPlayerId++;

        Vector2D spawnPosition = Helpers.GenerateSpawnPosition();
        Player newPlayer = lobbyPlayers.RegisterPlayer(playerId, connectionId, spawnPosition);

        await Clients.Caller.SendAsync("InitPlayer", playerId, spawnPosition.x, spawnPosition.y, SerializableColor.ToJson(newPlayer.color));
        foreach (var player in lobbyPlayers.players) {
            if (player.connectionId == connectionId) 
                continue;
            await Clients.Caller.SendAsync("RegisterNew", player.Serialize());
        }

        await Clients.Caller.SendAsync("ActivePickups", _pickupSpawner.GetSerializedActivePickups());
        await Clients.Others.SendAsync("RegisterNew", newPlayer.Serialize());

        Console.WriteLine($"Connection with {playerId} (CID: {connectionId}) was established. Position generated: {spawnPosition}");

        if (!pickupSpawningRunning)
        {
            _pickupSpawner.Start(() => lobbyPlayers.players.Count);
            pickupSpawningRunning = true;
            Console.WriteLine("First player joined. Pickup spawner started.");
        }
    }

    public override async Task OnDisconnectedAsync(System.Exception exception)
    {
        var connectionId = Context.ConnectionId;
        Player? player = lobbyPlayers.GetPlayerByConnId(connectionId);

        if (player != null)
        {
            availablePlayerIds.Enqueue(player.playerId);
            lobbyPlayers.RemovePlayer(player.playerId);
            Console.WriteLine($"Player {player.playerId} left.");
            await Clients.All.SendAsync("PlayerLeft", player.playerId);
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task UpdatePlayerPosition(float x, float y)
    {
        var connectionId = Context.ConnectionId;
        Player? player = lobbyPlayers.GetPlayerByConnId(connectionId);
        if (player != null)
        {
            player.position.SetPosition(x, y);
            await Clients.Others.SendAsync("PlayerMoved", player.playerId, x, y);
            //Console.WriteLine($"Updated position of player {player.playerId} to [{x}, {y}]");
        }
    }

    public async Task PickupCollected(int pickupId)
    {
        var connectionId = Context.ConnectionId;
        Console.WriteLine($"Pickup collected request received by {connectionId} for pickup {pickupId}");
        Player? player = lobbyPlayers.GetPlayerByConnId(connectionId);
        if (player == null) {
            Console.WriteLine($"Player with CID {connectionId} is null.");
            return;
        }

        player.score++;
        _pickupSpawner.PickupCollected(pickupId);

        await Clients.All.SendAsync("DespawnPickup", pickupId);
        await Clients.All.SendAsync("Points", player.playerId, player.score);
    }

    public async Task Ping(long clientTimestamp)
    {
        long serverTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        await Clients.Caller.SendAsync("Pong", clientTimestamp, serverTime);
    }
}