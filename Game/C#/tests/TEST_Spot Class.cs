
TestSpot garage = new TestSpot(5, 3, "a Garagem", Direction.Right);
TestSpot register = new TestSpot(4, 2, "o Caixa", Direction.Down);
TestSpot checkout = new TestSpot(5, 2, "o Pacote", Direction.Down);

TestShelfSpot tomato = new TestShelfSpot(0, 3, "a prateleira de Tomates", Direction.Up, Product.Tomato);
TestShelfSpot pumpkin = new TestShelfSpot(1, 3, "a prateleira de Abóboras", Direction.Up, Product.Pumpkin);
TestShelfSpot bread = new TestShelfSpot(3, 3, "a prateleira de Pães", Direction.Up, Product.Bread);
TestShelfSpot soda = new TestShelfSpot(4, 3, "a geladeira de Refri", Direction.Up, Product.Soda);
TestShelfSpot milk = new TestShelfSpot(3, 2, "a geladeira de Leite", Direction.Down, Product.Milk);
TestShelfSpot beer = new TestShelfSpot(0, 3, "a geladeira de Cerveja", Direction.Down, Product.Beer);

garage.GoTo();
garage.AssertPos();
tomato.GoTo();
tomato.AssertPos();
pumpkin.GoTo();
pumpkin.AssertPos();
bread.GoTo();
bread.AssertPos();
soda.GoTo();
soda.AssertPos();
milk.GoTo();
milk.AssertPos();
beer.GoTo();
beer.AssertPos();

checkout.GoTo();
checkout.AssertPos();
ResetPos();

void ResetPos() {
    register.GoTo();
    register.AssertPos();
}

class TestSpot {
    private int x;
    private int y;
    private Direction facing;
    public string Name { get; set; }

    public TestSpot(int x, int y, string name, Direction facing) {
        this.x = x;
        this.y = y;
        Name = name;
        this.facing = facing;
    }

    public bool GoTo() {
        Console.WriteLine("O Robô está indo até " + this.Name + " em X " + this.x + " e Y " + this.y);
        if (this.MoveX(this.x) == false) {
            return false;
        }
    
        if (this.MoveY(this.y) == false) {
            return false;
        }
    
        robot.Turn(this.facing);
        return true;
    }

    public bool AssertPos() {
        if (robot.GetX() == this.x && robot.GetY() == this.y) {
            Console.WriteLine("[PASS]");
            return true;
        } else {
            Console.WriteLine("[FAIL]");
            return false;
        }
    }
    
    private bool MoveX(int targetX) {
        while (robot.GetX() != targetX) {
            int previousX = robot.GetX();
    
            if (previousX < targetX) {
                robot.Move(Direction.Right);
            } else {
                robot.Move(Direction.Left);
            }
    
            if (robot.GetX() == previousX) {
                return false;
            }
        }
    
        return true;
    }
    
    private bool MoveY(int targetY) {
        while (robot.GetY() != targetY) {
            int previousY = robot.GetY();
    
            if (previousY > targetY) {
                robot.Move(Direction.Down);
            } else {
                robot.Move(Direction.Up);
            }
    
            if (robot.GetY() == previousY) {
                return false;
            }
        }
    
        return true;
    }
}

class TestShelfSpot {
    private int x;
    private int y;
    private Direction facing;
    public string Name { get; set; }
    private Product product;

    public TestShelfSpot(int x, int y, string name, Direction facing, Product product) {
        this.x = x;
        this.y = y;
        Name = name;
        this.facing = facing;
        this.product = product;
    }

    public bool GoTo() {
        Console.WriteLine("O Robô está indo até " + this.Name + " em X " + this.x + " e Y " + this.y);
        if (this.MoveX(this.x) == false) {
            return false;
        }
    
        if (this.MoveY(this.y) == false) {
            return false;
        }
    
        robot.Turn(this.facing);
        return true;
    }

    public bool AssertPos() {
        if (robot.GetX() == this.x && robot.GetY() == this.y) {
            Console.WriteLine("[PASS]");
            return true;
        } else {
            Console.WriteLine("[FAIL]");
            return false;
        }
    }
    
    private bool MoveX(int targetX) {
        while (robot.GetX() != targetX) {
            int previousX = robot.GetX();
    
            if (previousX < targetX) {
                robot.Move(Direction.Right);
            } else {
                robot.Move(Direction.Left);
            }
    
            if (robot.GetX() == previousX) {
                return false;
            }
        }
    
        return true;
    }
    
    private bool MoveY(int targetY) {
        while (robot.GetY() != targetY) {
            int previousY = robot.GetY();
    
            if (previousY > targetY) {
                robot.Move(Direction.Down);
            } else {
                robot.Move(Direction.Up);
            }
    
            if (robot.GetY() == previousY) {
                return false;
            }
        }
    
        return true;
    }
}