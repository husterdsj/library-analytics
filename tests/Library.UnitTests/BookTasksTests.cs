using System;
using Library.Warmup;

namespace Library.UnitTests;

public class BookTasksTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(1024, true)]
    [InlineData(0, false)]
    [InlineData(5, false)]
    [InlineData(10, false)]
    [InlineData(-8, false)]
    [InlineData(int.MinValue, false)]
    [InlineData(int.MaxValue, false)]
    public void IsPowerOfTwo_ReturnExpectedResult(int bookingId, bool expected)
    {
        var result = BookTasks.IsPowerOfTwo(bookingId);

        Assert.Equal(expected, result);
    }


    [Theory]
    [InlineData("Moby Dick", "kciD yboM")]
    [InlineData("Harry Potter 2026", "6202 rettoP yrraH")]
    [InlineData("A ", " A")]
    [InlineData("Run!", "!nuR")]
    [InlineData("Tyresö", "öseryT")]
    public void ReverseTitle_ValidTitle_ReturnReversed(string title, string expected)
    {
        var result = BookTasks.ReverseTitle(title);

        Assert.Equal(result, expected);
    }

    [Fact]
    public void ReverseTitle_TitleIsNull_ThrowsArgumentNullException()
    {
        // Given
        string title = null!;

        // When
        var exception = Assert.Throws<ArgumentNullException>(
        () => BookTasks.ReverseTitle(title));

        // Then
        Assert.Equal("title", exception.ParamName);
    }


    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    public void ReverseTitle_TitleEmpty_ThrowsArgumentNullException(string title)
    {
        var exception = Assert.Throws<ArgumentException>(
        () => BookTasks.ReverseTitle(title));

        Assert.Equal("title", exception.ParamName);
    }

    [Theory]
    [InlineData("Read", 3, "ReadReadRead")]
    [InlineData("1990", 4, "1990199019901990")]
    [InlineData("Moby Dick", 2, "Moby DickMoby Dick")]
    public void ReplicateTitle_PositiveCount_ReturnReplicated(string title, int count, string expected)
    {
        var result = BookTasks.ReplicateTitle(title, count);

        Assert.Equal(result, expected);
    }


    [Fact]
    public void ReplicateTitle_TitleNull_ThrowsArgumentNullException()
    {
        // Given
        string title = null!;
        var count = 5;

        // When
        var exception = Assert.Throws<ArgumentNullException>(
        () => BookTasks.ReplicateTitle(title, count));

        // Then
        Assert.Equal("title", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    public void ReplicateTitle_TitleIsEmptyOrWhitespace_ThrowsArgumentException(
    string title)
    {
        int count = 3;

        var exception = Assert.Throws<ArgumentException>(
            () => BookTasks.ReplicateTitle(title, count));

        Assert.Equal("title", exception.ParamName);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void RepeatTitle_WhenCountIsNegative_ThrowsArgumentOutOfRangeException(
    int count)
    {
        string title = "Read";

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => BookTasks.ReplicateTitle(title, count));

        Assert.Equal("count", exception.ParamName);
    }


    [Theory]
    [InlineData(new int[] { 0, 1, 2, 3, 4, 5 }, new int[] { 1, 3, 5 })]
    [InlineData(new int[] { -3, -1, 0, 1, 3 }, new int[] { 1, 3 })]
    [InlineData(new int[] { 0, 2, 4, 6 }, new int[] { })]
    [InlineData(new int[] { 1, 3, 5, 7 }, new int[] { 1, 3, 5, 7 })]
    [InlineData(new int[] { }, new int[] { })]
    [InlineData(new int[] { 7, 2, 3, 7, 1 }, new int[] { 7, 3, 7, 1 })]
    [InlineData(new int[] { int.MinValue, int.MaxValue }, new int[] { int.MaxValue })]
    public void GetOddIds_ValidIds_ReturnPositiveOddIds(
    int[] ids, int[] expected)
    {
        var result = BookTasks.GetOddIds(ids.ToList());

        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetOddIds_NullList_ThrowsArgumentNullException()
    {
        // Given
        List<int> ids = null!;

        // When
        var exception = Assert.Throws<ArgumentNullException>(
               () => BookTasks.GetOddIds(ids));

        // Then
        Assert.Equal("ids", exception.ParamName);
    }

    [Fact]
    public void TestName()
    {
        // Given
        var ids = Enumerable.Range(0, 101).ToList();

        var expected = Enumerable.Range(0, 50).Select(x => x * 2 + 1).ToList();

        // When
        var result = BookTasks.GetOddIds(ids);

        // Then
        Assert.Equal(50, result.Count);
        Assert.Equal(result, expected);
    }
}


