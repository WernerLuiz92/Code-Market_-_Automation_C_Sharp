using Spot;

Spot garage = new Spot(7, 3, "a Garagem", Direction.Right);

garage.GoTo();
garage.AssertPos();