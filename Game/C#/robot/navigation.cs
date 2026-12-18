// file robot/Navigation

static class Navigation {
    public static string Name { get; set; }

    public static bool GoTo(int x, int y, Direction facing) {
        Console.WriteLine("O Robô está indo até X " + x + " e Y " + y);
    
        bool reachedX = MoveX(x);
    
        if (MoveY(y) == false) {
            return false;
        }
    
        if (!reachedX && !MoveX(x)) {
            return false;
        }
    
        robot.Turn(facing);
        return true;
    }

    private static bool MoveX(int targetX) {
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
    
    private static bool MoveY(int targetY) {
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

    public static bool AssertPos(int x, int y) {
        if (robot.GetX() == x && robot.GetY() == y) {
            Console.WriteLine("[PASS]");
            return true;
        } else {
            Console.WriteLine("[FAIL]");
            return false;
        }
    }
}