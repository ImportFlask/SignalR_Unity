public struct Vector2D
{
    public float x;
    public float y;

    public Vector2D(float x, float y)
    {
        this.x = x;
        this.y = y;
    }

    public void SetPosition(float x, float y) {
        this.x = x;
        this.y = y;
    }
    public override string ToString()
    {
        return $"Vector2D({this.x}, {this.y})";
    }
}
