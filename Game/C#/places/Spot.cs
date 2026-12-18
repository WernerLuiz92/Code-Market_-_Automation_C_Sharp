// file places/Spot

using static Navigation;

class Spot {
    protected int x;
    protected int y;
    protected Direction facing;
    public string Name { get; set; }

    public Spot(int x, int y, string name, Direction facing) {
        this.x = x;
        this.y = y;
        Name = name;
        this.facing = facing;
    }

    public bool GoTo() {
        return Navigation.GoTo(this.x, this.y, this.facing);
    }

    public bool AssertPos() {
        return Navigation.AssertPos(this.x, this.y);
    }
}