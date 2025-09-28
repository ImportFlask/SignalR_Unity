public class Helpers
{
    private static Vector2D spawnAreaCenter = new Vector2D(-0.21f, 0.35f);
    private static Vector2D spawnAreaSize = new Vector2D(193.41f, 90.48f);

    public static Vector2D GenerateSpawnPosition()
    {
        Random rand = new Random();

        float spawnX = (float)(rand.NextDouble() * spawnAreaSize.x);
        float spawnY = (float)(rand.NextDouble() * spawnAreaSize.y);

        spawnX -= spawnAreaSize.x / 2;
        spawnY -= spawnAreaSize.y / 2;

        return new Vector2D(spawnX + spawnAreaCenter.x, spawnY + spawnAreaCenter.y);
    }
}
