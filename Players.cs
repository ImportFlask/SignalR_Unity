using Newtonsoft.Json;
using NetworkSerialization;

using static Color;

[Serializable]
public class Player
{
    [JsonProperty("score")]
    public int score { get; set; }

    [JsonProperty("playerId")]
    public int playerId { get; set; }

    [JsonIgnore]
    public string connectionId { get; set; }

    [JsonProperty("color")]
    public SerializableColor color { get; set; }

    [JsonProperty("position")]
    public SerializableVector2 position { get; set; }

    public string Serialize()
    {
        return JsonConvert.SerializeObject(this);
    }
}

[Serializable]
[JsonObject(MemberSerialization.OptIn)]
public class Players
{
    [JsonProperty("players")]
    public List<Player> players { get; set; } = new List<Player>();

    private static readonly Random random = new Random();

    public Player RegisterPlayer(int player_id, string conn_id, SerializableVector2 position)
    {
        Color color = GetUniqueColor();
        Console.WriteLine($"Color: {color.ToString()}");
        var player = new Player {
            playerId = player_id,
            connectionId = conn_id,
            color = (SerializableColor)color,
            position = position
        };
        players.Add(player);
        return player;
    }

    public void SetPlayerColor(int player_id, Color color)
    {
        var player = players.FirstOrDefault(p => p.playerId == player_id);
        if (player != null)
        {
            player.color = color;
        }
    }

    public Player? GetPlayer(int player_id)
    {
        return players.FirstOrDefault(p => p.playerId == player_id);
    }

    public Player? GetPlayerByConnId(string conn_id)
    {
        return players.FirstOrDefault(p => p.connectionId == conn_id, null);
    }

    public Color GetPlayerColor(int player_id)
    {
        return players.FirstOrDefault(p => p.playerId == player_id)?.color ?? Color.White;
    }

    public bool RemovePlayer(int player_id)
    {
        var player = players.FirstOrDefault(p => p.playerId == player_id);
        return player != null && players.Remove(player);
    }

    public Color GetUniqueColor()
    {
        Color color;
        do
        {
            color = Color.GetRandom();
        } while (players.Any(p => p.color.Equals(color)));
        return color;
    }

    public void AddScoreToPlayer(int player_id, int amount)
    {
        var player = players.FirstOrDefault(p => p.playerId == player_id);
        if (player != null)
        {
            player.score += amount;
        }
    }

    public int GetPlayerScore(int player_id)
    {
        return players.FirstOrDefault(p => p.playerId == player_id)?.score ?? 0;
    }

    public string Serialize()
    {
        return JsonConvert.SerializeObject(this);
    }
}