Spot garage = new Spot(7, 3, "a Garagem", Direction.Right);
Spot register = new Spot(5, 2, "o Caixa", Direction.Down);
Spot checkout = new Spot(6, 2, "o Pacote", Direction.Down);

ShelfSpot tomato = new ShelfSpot(0, 3, "a prateleira de Tomates", Direction.Up, Product.Tomato);
ShelfSpot pumpkin = new ShelfSpot(1, 3, "a prateleira de Abóboras", Direction.Up, Product.Pumpkin);
ShelfSpot bread = new ShelfSpot(5, 3, "a prateleira de Pães", Direction.Up, Product.Bread);
ShelfSpot soda = new ShelfSpot(2, 3, "a geladeira de Refri", Direction.Up, Product.Soda);
ShelfSpot milk = new ShelfSpot(4, 3, "a geladeira de Leite", Direction.Up, Product.Milk);
ShelfSpot beer = new ShelfSpot(3, 3, "a geladeira de Cerveja", Direction.Up, Product.Beer);

void ResetPos() {
    register.GoTo();
}

if (!register.AssertPos()) {
    ResetPos();
}

while (true) {
    Main();
}

void Main() {
    Order order = robot.TakeOrder();
    while (order == null) {   
        // esperando um cliente
        order = robot.TakeOrder();
    }

    bool isAlcoholAllow = true;
    bool isCigarAllow = true;
    
    Customer customer = robot.GetCustomer();
    if (customer != null && !customer.IsAdult()) {
        Console.WriteLine("A child at the register: cross off alcohol and cigarettes");
        isAlcoholAllow = false;
        isCigarAllow = false;
    }

    int hour = store.GetHour();
    bool night = hour >= 22 || hour < 6;
    
    if (night) {
        isAlcoholAllow = false;
    }

    if (order.GetCount(Product.Tomato) != 0) {
        if (order.GetRemaining(Product.Tomato) == 0) {
            order.Remove(Product.Tomato);
        } else {
            tomato.PickOrderProduct(order);
            ResetPos();
        }
    }

    if (order.GetCount(Product.Pumpkin) != 0) {
        if (order.GetRemaining(Product.Pumpkin) == 0) {
            order.Remove(Product.Pumpkin);
        } else {
            pumpkin.PickOrderProduct(order);
            ResetPos();
        }
    }

    if (order.GetCount(Product.Bread) != 0) {
        if (order.GetRemaining(Product.Bread) == 0) {
            order.Remove(Product.Bread);
        } else {
            bread.PickOrderProduct(order);
            ResetPos();
        }
    }

    if (order.GetCount(Product.Soda) != 0) {
        if (order.GetRemaining(Product.Soda) == 0) {
            order.Remove(Product.Soda);
        } else {
            soda.PickOrderProduct(order);
            ResetPos();
        }
    }

    if (order.GetCount(Product.Beer) != 0) {
        if (order.GetRemaining(Product.Beer) == 0) {
            order.Remove(Product.Beer);
        } else if (!isAlcoholAllow) {
            Console.WriteLine("Removendo " + Product.Beer.ToString() + " do pedido pois não é permitido!");
            order.Remove(Product.Beer);
        } else {
            beer.PickOrderProduct(order);
            ResetPos();
        }
    }
    
    if (order.GetCount(Product.Milk) != 0) {
        if (order.GetRemaining(Product.Milk) == 0) {
            order.Remove(Product.Milk);
        } else {
            milk.PickOrderProduct(order);
            ResetPos();
        }
    }
    ResetPos();
}

class Spot {
    private int x;
    private int y;
    private Direction facing;
    public string Name { get; set; }

    public Spot(int x, int y, string name, Direction facing) {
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

class ShelfSpot {
    private int x;
    private int y;
    private Direction facing;
    public string Name { get; set; }
    private Product product;
    private Spot checkout;
    private Spot garage;

    public ShelfSpot(int x, int y, string name, Direction facing, Product product) {
        this.x = x;
        this.y = y;
        Name = name;
        this.facing = facing;
        this.product = product;

        this.checkout = new Spot(6, 2, "o Pacote", Direction.Down);
        this.garage = new Spot(7, 3, "a Garagem", Direction.Right);
    }

    public bool PickOrderProduct(Order order) {
        this.GoTo();
        while (robot.GetLoad() != order.GetRemaining(this.product)) {
            if (robot.GetShelf().IsEmpty()) {
                if (robot.GetLoad() != 0) {
                    this.PutProductsInBag();
                }
                this.OrderProducts(robot.GetCapacity());
            }
            Console.WriteLine("Pegando um(a) " + this.product.ToString());
            robot.Pick(this.product);
        }
    
        if (robot.GetLoad() != 0) {
            this.PutProductsInBag();
        }
        return true;
    }

    private void PutProductsInBag() {
        this.checkout.GoTo();
        while (robot.GetLoad() > 0) {
            Console.WriteLine("Colocando um(a) " + product.ToString() + " na sacola.");
            robot.PutInBag(this.product);
        }
    }

    private void OrderProducts(int qty) {
        List<Product> list = robot.GetList();

        Console.WriteLine("Encomendando " + qty + " " + this.product.ToString() + " do fornecedor.");
        while (list.Count < qty) {
            list.Add(this.product);
        }
    
        while (store.CallDelivery(list) == false){
            Console.WriteLine("Aguardando o caminhão...");
        }

        store.CallDelivery(list);
        list.Clear();
    
        // Go to the Garage
        this.garage.GoTo();
    
        // Pega os tomates do caminhão
        while (store.GetRemaining(this.product) != 0) {
            robot.Pick(this.product);
        }
    
        this.GoTo();
    
        // Coloca os produtos na prateleira
        while (robot.GetLoad() != 0) {
            robot.PutOnShelf(this.product);
        }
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