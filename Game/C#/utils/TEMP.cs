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

tomato.GoTo();
Shelf shelf = robot.GetShelf();
int cap = shelf.GetCapacity();
int load = shelf.GetCount();
if (shelf != null) {
    Console.WriteLine(cap - load);   // Shelf{Tomato 2/4}
}