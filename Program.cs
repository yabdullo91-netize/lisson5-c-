//task1--------------------------------------------------------
// int FindMid(int a, int b, int c)
// {
//     if (a>b&&a<c||a<b&&a>c)
//     {
//         return a;
//     }
//     else if(b>a&&b<c||b<a&&b>c)
//     {
//         return b;
//     }
//     else
//     {
//         return c;
//     }
// }    
// int a=Convert.ToInt32(Console.ReadLine());
// int b=Convert.ToInt32(Console.ReadLine());
// int c=Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(FindMid(a,b,c));  
//task2-----------------------------------------------------
// void FindMid(int a, int b)
// {
//     if (a>=0&&b>=0)
//     {
//      System.Console.WriteLine("true"); 
//     }
//     else if(a<=0&&b<=0)
//     {
//         System.Console.WriteLine("true"); 
//     }
//     else
//     {
//         System.Console.WriteLine("false"); 
//     }
// }    
// int a=Convert.ToInt32(Console.ReadLine());
// int b=Convert.ToInt32(Console.ReadLine());
// FindMid(a,b); 
//task3---------------------------------------------------------
// string number = Console.ReadLine(); 
// int mid = number.Length / 2; 
// if (number.Length % 2 == 0)
// {
//     Console.WriteLine(number[mid - 1]);
// }
// else
// {
//     Console.WriteLine(number[mid]);
// }
//task4-----------------------------------------------------*--

// bool IsPalindrom(int start, int end, string text)
// {
//     if (text[start] != text[end])
//     {
//         return false;
//     }

//     if (start >= end)
//     {
//         return true;
//     }

//     return IsPalindrom(start + 1, end - 1, text);
// }

// string text = Console.ReadLine();
// bool isPalindrom = IsPalindrom(0, text.Length - 1, text);

// if (isPalindrom == true)
// {
//     System.Console.WriteLine("The string is Palindrome.");
// }
// else
// {
//     System.Console.WriteLine("The string is not Palindrome.");
// }

//task5---------------------------------------------------------
