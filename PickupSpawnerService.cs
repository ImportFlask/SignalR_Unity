using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

public class PickupSpawnerService
{
    private readonly IHubContext<GameHub> _hubContext;
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(5);
    private readonly Dictionary<int, Vector2D> activePickups = new();
    private readonly Queue<int> availablePickupIds = new();
    private int nextPickupId = 0;
    private bool running = false;

    private Func<int> GetPlayerCount;

    public PickupSpawnerService(IHubContext<GameHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public void Start(Func<int> getPlayerCountCallback)
    {
        if (running) return;

        GetPlayerCount = getPlayerCountCallback;
        running = true;
        Task.Run(async () =>
        {
            while (running)
            {
                int count = GetPlayerCount?.Invoke() ?? 0;

                if (activePickups.Count >= 1000)
                {
                    //Console.WriteLine("[Spawner] Pickup limit reached, skipping spawn.");
                }
                else
                {
                    int toSpawn = count * 2;
                    //Console.WriteLine($"[Spawner] Spawning {toSpawn} pickups for {count} players.");

                    for (int i = 0; i < toSpawn; i++)
                    {
                        Vector2D pos = Helpers.GenerateSpawnPosition();
                        int pickupId = GetNextPickupId();
                        activePickups[pickupId] = pos;

                        await _hubContext.Clients.All.SendAsync("SpawnPickup", pos.x, pos.y, pickupId);
                        //Console.WriteLine($"[Spawner] Pickup spawned: {pickupId} at {pos.x}, {pos.y}");
                    }
                }

                await Task.Delay(_interval);
            }
        });
    }

    public void PickupCollected(int pickupId)
    {
        if (activePickups.ContainsKey(pickupId))
        {
            activePickups.Remove(pickupId);
            availablePickupIds.Enqueue(pickupId);
        }
    }

    public List<object> GetSerializedActivePickups()
    {
        return activePickups.Select(p => new {
            x = p.Value.x,
            y = p.Value.y,
            id = p.Key
        }).Cast<object>().ToList();
    }

    private int GetNextPickupId()
    {
        return availablePickupIds.Count > 0 ? availablePickupIds.Dequeue() : nextPickupId++;
    }
}
