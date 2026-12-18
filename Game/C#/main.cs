using Spot;
using ShelfSpot;
using Navigation;

Spot garage = new Spot(7, 3, "a Garagem", Direction.Right);
Spot register = new Spot(5, 2, "o Caixa", Direction.Down);
Spot checkout = new Spot(6, 2, "o Pacote", Direction.Down);

ShelfSpot tomato = new ShelfSpot(0, 3, "a prateleira de Tomate", Direction.Up, Product.Tomato, checkout, garage);
ShelfSpot pumpkin = new ShelfSpot(1, 3, "a prateleira de Abóbora", Direction.Up, Product.Pumpkin, checkout, garage);
ShelfSpot bread = new ShelfSpot(5, 3, "a prateleira de Pão", Direction.Up, Product.Bread, checkout, garage);
ShelfSpot soda = new ShelfSpot(2, 3, "a geladeira de Refri", Direction.Up, Product.Soda, checkout, garage);
ShelfSpot milk = new ShelfSpot(4, 3, "a geladeira de Leite", Direction.Up, Product.Milk, checkout, garage);
ShelfSpot beer = new ShelfSpot(3, 3, "a geladeira de Cerveja", Direction.Up, Product.Beer, checkout, garage);
ShelfSpot cigar = new ShelfSpot(0, 2, "a prateleira de Cigarro", Direction.Down, Product.Cigarettes, checkout, garage);
ShelfSpot chocolate = new ShelfSpot(1, 2, "o expositor de Chocolate", Direction.Down, Product.Chocolate, checkout, garage);
ShelfSpot fertilizer = new ShelfSpot(7, 2, "a bancada de Fertilizante", Direction.Down, Product.Fertilizer, checkout, garage);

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

    // Alterar para usar a lista do Pedido, assim não precisa ficar verificando produto por produto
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

    if (order.GetCount(Product.Milk) != 0) {
        if (order.GetRemaining(Product.Milk) == 0) {
            order.Remove(Product.Milk);
        } else {
            milk.PickOrderProduct(order);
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
