using System;
using System.Numerics;

namespace Library.Warmup;

public static class BookTasks
{
    /// <summary>
    /// check if a given id is a power of 2
    /// </summary>
    /// <param name="bookingId">given id to evaluate</param>
    /// <returns>true if given id is a positive power of 2, otherwise false</returns>
    public static bool IsPowerOfTwo(int bookingId)
    {
        return BitOperations.IsPow2(bookingId);
    }


    /// <summary>
    /// reverse the given valid book title
    /// </summary>
    /// <param name="title">title to reverse</param>
    /// <returns>reversed title</returns>
    public static string ReverseTitle(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        var characters = new char[title.Length];

        for (int i = 0; i < title.Length; i++)
        {
            characters[i] = title[title.Length - 1 - i];
        }

        return new string(characters);
    }

    /// <summary>
    /// replicate and concate a given title at given times
    /// </summary>
    /// <param name="title">title to replicate</param>
    /// <param name="count">replicate time</param>
    /// <returns>singel string with replicated title</returns>
    public static string ReplicateTitle(string title, int count)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);


        return string.Concat(Enumerable.Repeat(title, count));
    }


    /// <summary>
    /// get list of odd ids from a list
    /// </summary>
    /// <param name="ids">list of booking ids</param>
    /// <returns>list of odd ids</returns>
    public static List<int> GetOddIds(List<int> ids)
    {
        ArgumentNullException.ThrowIfNull(ids);

        var oddIds = new List<int>();

        foreach (var id in ids)
        {
            if (id > 0 && id % 2 != 0)
                oddIds.Add(id);
        }

        return oddIds;
    }


    /// <summary>
    /// print odd ids between 0-100
    /// </summary>
    public static void PrintOddBookIds()
    {
        var ids = Enumerable.Range(0, 101).ToList();

        var oddIds = GetOddIds(ids);

        foreach (var id in oddIds)
        {
            Console.WriteLine(id);
        }
    }
}
