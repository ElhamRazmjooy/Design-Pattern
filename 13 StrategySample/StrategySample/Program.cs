using StrategySample.Entities;

var users = new User[]
{
    new() { Id = 1, FirstName = "Elham", LastName = "Razmjoo", Credit = 5000 },
    new() { Id = 2, FirstName = "Babak", LastName = "Kiani", Credit = 6000 },
    new() { Id = 3, FirstName = "Nazi", LastName = "Karimi", Credit = 5000 }
};
Console.WriteLine("before sort");
foreach (var item in users)
{
    item.DisplayInfo();
}
Console.WriteLine("after sort");
Array.Sort(users, new UserById_Comparer());
foreach (var item in users)
{
    item.DisplayInfo();
}
Console.WriteLine("after sort");
Array.Sort(users, new UserByCredit_Comparer());
foreach (var item in users)
{
    item.DisplayInfo();
}

Console.ReadKey();

public class UserByCredit_Comparer : IComparer<User>
{
    public int Compare(User? x, User? y)
    {
        if (x.Credit != y.Credit)
        {
            if (x.Credit < y.Credit)
                return -1;
            else return 1;
        }
        else return 0;
    }
}
public class UserById_Comparer : IComparer<User>
{
    public int Compare(User? x, User? y)
    {
        if (x.Id != y.Id)
        {
            if (x.Id < y.Id) return -1;
            else return 1;
        }
        else return 0;
    }
}