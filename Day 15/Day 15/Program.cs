namespace Day_15;


class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Task1-----------------------------");
        Assignment.Task1();
        Console.WriteLine("----------------------------------");
        Console.WriteLine("Task2-----------------------------");
        Assignment.Task2();
        Console.WriteLine("----------------------------------");
        Console.WriteLine("Task3-----------------------------");
        Assignment.Task3();
        Console.WriteLine("----------------------------------");
         //Console.WriteLine("Task4-----------------------------");
         //Assignment.Task4();
         //Console.WriteLine("----------------------------------");
         //Console.WriteLine("Task5-----------------------------");
         //Assignment.Task5();
         //Console.WriteLine("----------------------------------");

    }
}

//     static async Task Main(string[] args)
//     {
//         // #region ConcurrentDictionary
//         // ConcurrentDictionary<string,int>productCount=new ConcurrentDictionary<string, int>();
//         // string[] products=["product1","product1","product4","product2","product3","product1","product5"];
//         // Parallel.ForEach(products, product =>productCount.AddOrUpdate(product,1,(_,count)=>count+1));
//         // foreach(KeyValuePair<string,int> product in productCount)
//         // {
//         //     Console.WriteLine($"{product.Key} : {product.Value}");
//         // }
//         // #endregion
//         // #region ConcurrentQueue
//         // ConcurrentQueue<string> queue=new ConcurrentQueue<string>();
//         // Parallel.For(0,10,i=>queue.Enqueue($"item{i}"));
//         // Parallel.ForEach(queue, item => Console.WriteLine(item));
//         // while(queue.TryDequeue(out string? item))
//         // {
//         //     Console.WriteLine($"Dequeued: {item}");
//         // }
//         // #endregion
//         // #region ConcurrentBag
//         // ConcurrentBag<int> bag=new ConcurrentBag<int>();
//         // Parallel.For(0,10,i=>bag.Add(i));
//         // Parallel.ForEach(bag, item => Console.WriteLine(item));
//         // #endregion
//         // #region Blocking Collection
//         // BlockingCollection<int> blockingCollection=new BlockingCollection<int>(2);//-> Capacity to hold 2 items at a time and block remaining


//         // Task producer=Task.Run(()=>
//         // {
//         //     for(int i=0;i<10;i++)
//         //     {
//         //         Console.WriteLine($"Producing: {i}");
//         //         Thread.Sleep(100);
//         //         blockingCollection.Add(i);
//         //     }
//         //     blockingCollection.CompleteAdding();
//         // });

//         // Task consumer=Task.Run(()=>
//         // {
//         //     foreach(int item in blockingCollection.GetConsumingEnumerable())
//         //     {
//         //         Console.WriteLine($"Consuming: {item}");
//         //         Task.Delay(140).Wait();
//         //         Console.WriteLine($"Completed: {item}");
//         //     }
//         // });
//         // await Task.WhenAll(producer,consumer);

//         // #endregion

//         // #region CustomSort
//         // List<Employee> employees=[
//         //     new ("John",50000),
//         //     new ("Alice",60000),
//         //     new ("Bob",55000),
//         //     new ("Eve",70000)
//         // ];

//         // employees.Sort();

//         // employees.ForEach(e=>Console.WriteLine($"{e.Name} : {e.Salary}"));

//         // employees.Sort(new NameComparer());
//         // employees.ForEach(e=>Console.WriteLine($"{e.Name} : {e.Salary}"));

//         //  #endregion

//     //     List<Student> Students=[
//     //         new ("John",'A',85),
//     //         new ("Alice",'B',90),
//     //         new ("Bob",'A',75),
//     //         new ("Eve",'C',95)
//     //     ];
//     //     Students.Sort((s2,s1)=>s1.Section.CompareTo(s2.Section));
//     //     // Students
//     //     // .OrderBy(s=>s.Section)
//     //     // .ThenByDescending(s=>s.Mark)
//     //     // .ThenBy(s=>s.Name);
//     //     foreach(Student s in Students)
//     //     {
//     //         Console.WriteLine($"{s.Name} : {s.Section} : {s.Mark}");
//     //     }
//     //     Console.WriteLine("Hello, World!");
//     // }
//     // record Employee(string Name, decimal Salary):IComparable<Employee>
//     // {
//     //       public int CompareTo(Employee? other)
//     //       {
//     //         if(other==null) return 1;
//     //         return this.Salary.CompareTo(other.Salary);
//     //       }
//     // }
//     // record Student(string Name,char Section, int Mark);
//     // class NameComparer:IComparer<Employee>
//     // {
//     //     public int Compare(Employee? x, Employee? y)
//     //     {
//     //         return string.Compare(x?.Name, y?.Name);
//     //     }
//     // }
//     //    Console.WriteLine(Max(10,20));

//     //    var ProductRepo=new Repository<Product>();
//     int []numbers=[1,2,3,4,5,6,7];
//     Span<int> middle=numbers.AsSpan(1,3);

//     #region Memory<T>
//     byte[] data=new byte[8];
//     Memory<byte> firstHalf=data.AsMemory(0,4);
//     await FillAsync(firstHalf,8);

//     #endregion

//     }
//     private async void FillAsync (Memory<byte> firstHalf,byte Value)
//     {
//         await Task.Delay(1000);
//         firstHalf.Span.Fill(Value);
//     }
//     private static T Max<T>(T a,T b) where T:IComparable<T>
//     {
//         return a.CompareTo(b)>0?a:b;
//     }
// }


// interface IEntity
// {
//     int Id{get;set;}
//     string Name{get;set;}
// }
// class Product:IEntity
// {
//     public int Id { get; set; }
//     public string Name { get; set; }="New Product";
// }
// class Repository<T> where T:class,IEntity,new()
// {
//     private List<T> entities=new List<T>();
//     public void Add(T entity)
//     {
//         entities.Add(entity);
//     }
//     public IEnumerable<T> GetAll()
//     {
//         return entities;
//     }
// // }