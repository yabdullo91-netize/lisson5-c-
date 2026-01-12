// task8------------------------------------------------------
// int a=0,b=0;
// char alomat;
// a=Convert.ToInt32(Console.ReadLine());
// alomat=Convert.ToChar(Console.ReadLine());
// b=Convert.ToInt32(Console.ReadLine());
// int sum=0;
// if (alomat == '+')
// {
//     sum=a+b;
// }
// else if (alomat == '-')
// {
//     sum=a-b;
// }
// else if (alomat == '*')
// {
//     sum=a*b;
// }
// else if (alomat == '/')
// {
//     sum=a/b;
// }
// System.Console.WriteLine(sum);
//task7----------------------------------------------------------
// int from =Convert.ToInt32(Console.ReadLine());
// int to =Convert.ToInt32(Console.ReadLine());
// for (int i = from; i < to; i++)
// {
//     for (int j = 1; j < 10; j++)
//     {
//         System.Console.WriteLine($"{i}*{j}={i*j}");
//     }
// }
//task4--------------------------------------------------------------
// int a=Convert.ToInt32(Console.ReadLine());
// int [] array=new int[a];
// for (int i = 0; i < a; i++)
// {
//     array[i]=Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i <a; i+=2)
// {
//     System.Console.WriteLine(array[i]);
// }
//task4-----------------------------------------------------------------
// int sum (int a,int b)
// {
//     if (b == 0)
//     {
//         return 1;
//     }
//     return a*sum(a,b-1);
// }
// int a=Convert.ToInt32(Console.ReadLine());
// int b=Convert.ToInt32(Console.ReadLine());
// int c=sum(a,b);
// System.Console.WriteLine($"{c}");
//task4----------------------------------------------------------------
// int a=Convert.ToInt32(Console.ReadLine());
// if (a >= 90)
// {
//     System.Console.WriteLine("A");
// }
// else if (a <= 89 && a >= 80)
// {
//     System.Console.WriteLine("B");
// }
// else if(a <= 79 && a >= 70)
// {
//     System.Console.WriteLine("C");
// }
// else if(a <= 69 && a >= 60)
// {
//     System.Console.WriteLine("D");
// }
// else if(a <= 59 && a >= 0)
// {
//     System.Console.WriteLine("F");
// }
//task3---------------------------------------------------------
// int a=Convert.ToInt32(Console.ReadLine());
// int [] array=new int[a];
// for (int i = 0; i < a; i++)
// {
//     array[i]=Convert.ToInt32(Console.ReadLine());
// }
// int neg =0;
// int pos =0;
// int zero =0;
// int even =0;
// int odd =0;
// int max =array[0];
// int min =array[0];
// int sum =0;
// for (int i = 0; i <a; i++)
// {
//     if(array[i]<0)neg++;
//     if(array[i]>0)pos++;
//     if(array[i]==0)zero++;
//     if(array[i]%2==0)even++;
//     if(array[i]%2!=0)odd++;
//     if(array[i]>max)max=array[i];
//     if(array[i]<min)min=array[i];
//     sum+=array[i];

// }
// System.Console.WriteLine(neg);
// System.Console.WriteLine(pos);
// System.Console.WriteLine(zero);
// System.Console.WriteLine(even);
// System.Console.WriteLine(odd);
// System.Console.WriteLine(max);
// System.Console.WriteLine(min);
// System.Console.WriteLine(sum);
//task10--------------------------------------------------------
// using System.Data;

// string fib(int a,int f1=0,int f2=1)
// {
//     if(a<=2){return f1+" ";}
//     int c=f2;
//     f2+=f1;
//     f1=c;
//     return f1+" "+fib(a-1,f1,f2);
// }
// int a=Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(fib(a));
//task6-----------------------------------------------------------
// int a=Convert.ToInt32(Console.ReadLine());
// int [] array=new int[a];
// for (int i = 0; i < a; i++)
// {
//     array[i]=Convert.ToInt32(Console.ReadLine());
// }

// for (int i = 0; i < a; i++)
// {    int cnt=0;
//     for (int j = 0; j < a; j++)
//     {
//         if(array[i]==array[j]){
//         cnt++;
//         }
//     }
//      if (cnt > 1)
//     {
//         Console.Write(array[i] + " ");
//     }
// }

