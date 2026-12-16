package main

func main() {
    // Trabalha sem parar, cliente após cliente.
    for {
        // Recebe o pedido do cliente no caixa (nil se não houver).
        order := robot.TakeOrder()
        for order == nil { // espera por um cliente
            order = robot.TakeOrder()
        }
        // Enquanto faltarem tomates na sacola:
        for order.GetRemaining(Tomato) != 0 {
            robot.Move(Up)         // para a bancada
            robot.Move(Left)
            robot.Pick(Tomato)     // pega um tomate
            robot.Move(Right)      // para a casa de embalar
            robot.Move(Right) 
            robot.Move(Down)       // de frente para a sacola
            robot.PutInBag(Tomato) // para dentro da sacola
            robot.Move(Left)       // atrás da tela
            robot.Turn(Down)       // de frente para o caixa
        }
        // Risca o que não temos: o cliente paga pela sacola.
        order.RemoveRemaining()
    }
}