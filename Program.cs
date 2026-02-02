using HTDarsi15;
//Task1
// Account acc = new Account(100);
// acc.Deposit(20);
// Console.WriteLine(acc.GetHisob());

//Task2
// Account heikki = new Account(1000.0, "Heikki's account");
// Account personal = new Account(0.0,"Personal account");

// heikki.Withdraw(100.0);
// personal.Deposit(100);
// System.Console.WriteLine(heikki.ToString());
// System.Console.WriteLine(personal.ToString());

//Task3
// Dog dog=new Dog("Bolta", "Kalta", 3);
// dog.ToStrin();

//Task4
// Product product=new Product("Banan", 1.1, 13);
// product.PrintProduct();

//Task5
Counter counter = new Counter(5);

Console.WriteLine(counter.PrintValue());

counter.Decrement();
Console.WriteLine(counter.PrintValue()); 

counter.Decrement();
Console.WriteLine(counter.PrintValue()); 

counter.Reset();
Console.WriteLine(counter.PrintValue()); 

counter.Decrement();
Console.WriteLine(counter.PrintValue());