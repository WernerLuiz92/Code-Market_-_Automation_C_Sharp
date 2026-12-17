using static Spot;
using static Navigation;

class ShelfSpot : Spot {
    private Product product;
    private Spot checkout;
    private Spot garage;

    public TShelfSpot(
            int x,
            int y,
            string name,
            Direction facing,
            Product product,
            Spot checkout,
            Spot garage
        ) {
        this.x = x;
        this.y = y;
        Name = name;
        this.facing = facing;
        this.product = product;

        this.checkout = checkout;
        this.garage = garage;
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