int garageX = 2;
int garageY = 3;

int tomatoShelfX = 1;
int tomatoShelfY = 3;

int pumpkinShelfX = 1;
int pumpkinShelfY = 2;

int registerX = 2;
int registerY = 2;

int checkoutX = 3;
int checkoutY = 2;

void Garage() {
    GoTo(garageX, garageY, Direction.Up);
}

void TomatoShelf() {
    GoTo(tomatoShelfX, tomatoShelfY, Direction.Left);
}

void PumpkinShelf() {
    GoTo(pumpkinShelfX, pumpkinShelfY, Direction.Left);
}

void Register() {
    GoTo(registerX, registerY, Direction.Down);
}

void Checkout() {
    GoTo(checkoutX, checkoutY, Direction.Down);
}

void ResetPos() {
    GoTo(2, 2, Direction.Down);
}

Console.WriteLine("A Garagem fica em X: " + garageX + " e Y: " + garageY);
Garage();
PrintPositionResult(garageX, garageY);
ResetPos();
Console.WriteLine("--NEXT--");

Console.WriteLine("A Prateleira de Tomates fica em X: " + tomatoShelfX + " e Y: " + tomatoShelfY);
TomatoShelf();
PrintPositionResult(tomatoShelfX, tomatoShelfY);
ResetPos();
Console.WriteLine("--NEXT--");

Console.WriteLine("A Prateleira de Abóboras fica em X: " + pumpkinShelfX + " e Y: " + pumpkinShelfY);
PumpkinShelf();
PrintPositionResult(pumpkinShelfX, pumpkinShelfY);
ResetPos();
Console.WriteLine("--NEXT--");

Console.WriteLine("O Caixa fica em X: " + registerX + " e Y: " + registerY);
Register();
PrintPositionResult(registerX, registerY);
ResetPos();
Console.WriteLine("--NEXT--");

Console.WriteLine("O Checkout fica em X: " + checkoutX + " e Y: " + checkoutY);
Checkout();
PrintPositionResult(checkoutX, checkoutY);
ResetPos();
Console.WriteLine("--END--");

bool IsAtPosition(int expectedX, int expectedY) {
    if (robot.GetX() != expectedX) {
        return false;
    }

    if (robot.GetY() != expectedY) {
        return false;
    }

    return true;
}

void PrintPositionResult(int expectedX, int expectedY) {
    if (IsAtPosition(expectedX, expectedY)) {
        Console.WriteLine("[PASS]");
    } else {
        Console.WriteLine("[FAIL]");
    }
}

bool GoTo(int targetX, int targetY, Direction facing) {
    if (MoveX(targetX) == false) {
        return false;
    }

    if (MoveY(targetY) == false) {
        return false;
    }

    robot.Turn(facing);
    return true;
}

bool MoveX(int targetX) {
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

bool MoveY(int targetY) {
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