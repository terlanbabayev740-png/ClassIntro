using ClassIntro2;

Train train = new Train();
train.Name = "Gəncə sürət qatarı";
train.prise = 12340043.12;
train.Color = "Brown";
train.VagonNumber = 8;
train.HorsePower = 2000;
train.Year = new DateOnly(2019, 2, 20);

MethodsVagonNumber methods = new MethodsVagonNumber();
Console.WriteLine(methods .ChangeVagon(train.VagonNumber));

     