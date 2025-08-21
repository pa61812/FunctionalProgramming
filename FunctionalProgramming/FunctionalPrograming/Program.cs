// See https://aka.ms/new-console-template for more information

using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using FunctionalPrograming.services;

var builder = Host.CreateApplicationBuilder(args);

// 讀取 appsettings.json（可選）
builder.Configuration.AddJsonFile("appsettings.json", optional: true);

// 註冊服務與介面
builder.Services.AddTransient<IPractiseServises, PractiseServises>();

// 加入 Console 日誌
builder.Services.AddLogging(options =>
{
    options.AddConsole();
});

using var host = builder.Build();

// 使用服務 & 日誌
var logger = host.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("應用程式啟動中...");

var practiseServises = host.Services.GetRequiredService<IPractiseServises>();


bool validInput = false;
while (!validInput)
{
Console.WriteLine("Check Test");

    var test = Console.ReadLine();

    switch (test.ToLower())
    {
        case "twosums":
            twoSumsFunction();
            validInput=true;
            break;
        case "checkmarks":
            checkmarksFunction();
            validInput = true;
            break;
        case "topkelements":
            topKElements();
            validInput = true;
            break;
        case "mergearraydesc":
            MergeArrayDESC();
            validInput = true;
            break;
        default:
            Console.WriteLine("You can choose one");
            Console.WriteLine("TwoSums");
            Console.WriteLine("CheckMarks");
            Console.WriteLine("TopKElements");
            Console.WriteLine("MergeArrayDESC");
            break;
    }
}


void twoSumsFunction()
{
    Console.WriteLine("Type five numbers be array, and then press Enter");
    int[] nums = new int[5];
    int num = 0;
    for (int i = 0; i < nums.Length; i++)
    {
        Console.WriteLine(i + 1 + " number");
        var check = Console.ReadLine();
        if (int.TryParse(check, out int x))
        {
            num = Convert.ToInt32(check);
            if (num <= 0)
            {
                Console.WriteLine("Can not be 0");
                i--;
                continue;
            }
            nums[i] = num;
        }
        else
        {
            Console.WriteLine("Is not a number");
            i--;
        }
    }


    Console.WriteLine("Type a number be a total, and then press Enter");
    int? total = null;

    while (total == null)
    {
        var check = Console.ReadLine();
        if (int.TryParse(check, out int x))
        {
            total = Convert.ToInt32(check);
        }
        else
        {
            Console.WriteLine("Is not a number");
        }
    }

    var result = practiseServises.TwoSum(nums, Convert.ToInt32(total));

    Console.WriteLine(result);
}

void checkmarksFunction()
{
    Console.WriteLine("Write a sentence and chek marks");
    var check = Console.ReadLine();
    var result = practiseServises.CheckMark(check);
    Console.WriteLine(result);
}
void topKElements()
{
    Console.WriteLine("Type five strings be array, and then press Enter");
    string[] strings = new string[5];

    for (int i = 0; i < strings.Length; i++)
    {
        Console.WriteLine(i + 1 + " world");
        var read = Console.ReadLine();
        strings[i] = read;

    }

    var result = practiseServises.TopKElements(strings);

    Console.WriteLine(result);
}

void MergeArrayDESC()
{
    Console.WriteLine("Type five numbers be array1, and then press Enter");
    int[] nums1 = new int[5];
    int num = 0;
    for (int i = 0; i < nums1.Length; i++)
    {
        Console.WriteLine(i + 1 + " number");
        var check = Console.ReadLine();
        if (int.TryParse(check, out int x))
        {
            num = Convert.ToInt32(check);
            if (num <= 0)
            {
                Console.WriteLine("Can not be 0");
                i--;
                continue;
            }
            nums1[i] = num;
        }
        else
        {
            Console.WriteLine("Is not a number");
            i--;
        }
    }

    Console.WriteLine("Type five numbers be array2, and then press Enter");
    int[] nums2 = new int[5];
    num = 0;
    for (int i = 0; i < nums2.Length; i++)
    {
        Console.WriteLine(i + 1 + " number");
        var check = Console.ReadLine();
        if (int.TryParse(check, out int x))
        {
            num = Convert.ToInt32(check);
            if (num <= 0)
            {
                Console.WriteLine("Can not be 0");
                i--;
                continue;
            }
            nums2[i] = num;
        }
        else
        {
            Console.WriteLine("Is not a number");
            i--;
        }
    }



    var result = practiseServises.MergeAndSort(nums1, nums2);

    Console.WriteLine(result);
}