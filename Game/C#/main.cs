using Spot;
using Navigation;

Spot garage = new Spot(7, 3, "a Garagem", Direction.Right);
Spot register = new Spot(5, 2, "o Caixa", Direction.Down);
Spot checkout = new Spot(6, 2, "o Pacote", Direction.Down);

TShelfSpot tomato = new TShelfSpot(0, 3, "a prateleira de Tomates", Direction.Up, Product.Tomato);
TShelfSpot pumpkin = new TShelfSpot(1, 3, "a prateleira de Abóboras", Direction.Up, Product.Pumpkin);
TShelfSpot bread = new TShelfSpot(5, 3, "a prateleira de Pães", Direction.Up, Product.Bread);
TShelfSpot soda = new TShelfSpot(2, 3, "a geladeira de Refri", Direction.Up, Product.Soda);
TShelfSpot milk = new TShelfSpot(4, 3, "a geladeira de Leite", Direction.Up, Product.Milk);
TShelfSpot beer = new TShelfSpot(3, 3, "a geladeira de Cerveja", Direction.Up, Product.Beer);
TShelfSpot cigar = new TShelfSpot(0, 2, "a prateleira de Cigarro", Direction.Down, Product.Cigarettes);
TShelfSpot chocolate = new TShelfSpot(2, 1, "a expositor de Chocolates", Direction.Left, Product.Chocolate);
TShelfSpot fertilizer = new TShelfSpot(7, 2, "a bancada de Fertilizante", Direction.Down, Product.Fertilizer);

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
    
    if (order.GetCount(Product.Cigarettes) != 0) {
        if (order.GetRemaining(Product.Cigarettes) == 0) {
            order.Remove(Product.Cigarettes);
        } else if (!isCigarAllow) {
            Console.WriteLine("Removendo " + Product.Cigarettes.ToString() + " do pedido pois não é permitido!");
            order.Remove(Product.Cigarettes);
        } else {
            cigar.PickOrderProduct(order);
            ResetPos();
        }
    }
    
    if (order.GetCount(Product.Chocolate) != 0) {
        if (order.GetRemaining(Product.Chocolate) == 0) {
            order.Remove(Product.Chocolate);
        } else {
            chocolate.PickOrderProduct(order);
            ResetPos();
        }
    }
    
    if (order.GetCount(Product.Fertilizer) != 0) {
        if (order.GetRemaining(Product.Fertilizer) == 0) {
            order.Remove(Product.Fertilizer);
        } else {
            fertilizer.PickOrderProduct(order);
            ResetPos();
        }
    }

    ResetPos();
}

class TShelfSpot {
    
    private int x;
    private int y;
    private Direction facing;
    public string Name { get; set; }
    private Product product;
    private Spot checkout;
    private Spot garage;

    public TShelfSpot(int x, int y, string name, Direction facing, Product product) {
        this.x = x;
        this.y = y;
        Name = name;
        this.facing = facing;
        this.product = product;

        this.checkout = new Spot(6, 2, "o Pacote", Direction.Down);
        this.garage = new Spot(7, 3, "a Garagem", Direction.Right);
    }

    public bool PickOrderProduct(Order order) {
        Navigation.GoTo(this.x, this.y, this.facing);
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
 
        list.Clear();
    
        // Go to the Garage
        this.garage.GoTo();
    
        // Pega os tomates do caminhão
        while (store.GetRemaining(this.product) != 0) {
            robot.Pick(this.product);
        }
    
        Navigation.GoTo(this.x, this.y, this.facing);
    
        // Coloca os produtos na prateleira
        while (robot.GetLoad() != 0) {
            robot.PutOnShelf(this.product);
        }
    }
}