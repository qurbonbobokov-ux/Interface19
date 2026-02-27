using Interface;

//Car car = new Car(0);
//
//Console.Write("Enter amount of gasoline to refuel: ");
//int amount = int.Parse(Console.ReadLine());
//
//bool result = car.Refuel(amount);
//
//if (result)
//{
//    Console.WriteLine("Refueling successful.");
//}
//else
//{
//    Console.WriteLine("Refueling failed.");
//}
//car.Drive();



//Task2

//Console.Write("Enter dog name: ");
//string dogName = Console.ReadLine();
//
//Dog dog = new Dog();
//dog.SetName(dogName);
//
//Console.WriteLine("Dog name: " + dog.GetName());
//dog.Eat();



//Task3



Book book = new Book();

book.SetTitle("The Power of the Habbit");
book.SetAuthor("F. Scott Fitzgerald");

book.Read();
book.Borrow();
book.ReturnBook();