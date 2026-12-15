using NUnit.Framework;

namespace Lab1Shergin.Tests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    //QuickSort 

    [Test]
    public void QuickSort_SortedArray()
    {
        int[] array = { 1, 2, 3, 4, 5 };
        Lab1.QuickSort(array, 0, array.Length - 1);
        Assert.That(array, Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
    }

    [Test]
    public void QuickSort_ReverseArray()
    {
        int[] array = { 5, 4, 3, 2, 1 };
        Lab1.QuickSort(array, 0, array.Length - 1);
        Assert.That(array, Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));
    }

    [Test]
    public void QuickSort_Duplicates()
    {
        int[] array = { 3, 1, 2, 3, 1, 2 };
        Lab1.QuickSort(array, 0, array.Length - 1);
        Assert.That(array, Is.EqualTo(new[] { 1, 1, 2, 2, 3, 3 }));
    }

    [Test]
    public void QuickSort_NegativeNumbers()
    {
        int[] array = { -1, 2, -9, 10, 11, 0, 43, 32, 100 };
        Lab1.QuickSort(array, 0, array.Length - 1);
        Assert.That(array, Is.EqualTo(new[] { -9, -1, 0, 2, 10, 11, 32, 43, 100 }));
    }

    // CheckPalid 

    [Test]
    public void CheckPalid_EvenPalindrome()
    {

        Assert.That(Lab1.CheckPalid("abba"), Is.True);
    }

    [Test]
    public void CheckPalid_OddPalindrome()
    {

        Assert.That(Lab1.CheckPalid("radar"), Is.True);
    }

    [Test]
    public void CheckPalid_NotPalindrome()
    {

        Assert.That(Lab1.CheckPalid("hello"), Is.False);
    }

    [Test]
    public void CheckPalid_EmptyString()
    {

        Assert.That(Lab1.CheckPalid(""), Is.True);
    }

    //Factorial 

    [Test]
    public void Factorial_Negative()
    {

        Assert.That(Lab1.Factorial(-5), Is.EqualTo(-1));
    }
    [Test]
    public void Factorial_Zero()
    {

        Assert.That(Lab1.Factorial(0), Is.EqualTo(1));
    }

    [Test]
    public void Factorial_One()
    {

        Assert.That(Lab1.Factorial(1), Is.EqualTo(1));
    }

    [Test]
    public void Factorial_Five()
    {
        Assert.That(Lab1.Factorial(5), Is.EqualTo(120));
    }

    [Test]
    public void Factorial_Ten()
    {
        Assert.That(Lab1.Factorial(10), Is.EqualTo(3628800));
    }

    //Fib 

    [Test]
    public void Fib_Zero()
    {
        Assert.That(Lab1.Fib(0), Is.EqualTo(0));
    }

    [Test]
    public void Fib_One()
    {
        Assert.That(Lab1.Fib(1), Is.EqualTo(1));
    }

    [Test]
    public void Fib_Seven()
    {
        Assert.That(Lab1.Fib(7), Is.EqualTo(13));
    }

    [Test]
    public void Fib_Ten()
    {
        Assert.That(Lab1.Fib(10), Is.EqualTo(55));
    }
    [Test]
    public void Fib_Negative()
    {
        Assert.That(Lab1.Fib(-10), Is.EqualTo(-1));
    }

    // SearchSubstring 

    [Test]
    public void SearchSubstring_AtStart()
    {

        Assert.That(Lab1.SearchSubstring("hello world", "hello"), Is.EqualTo(0));
    }

    [Test]
    public void SearchSubstring_InMiddle()
    {

        Assert.That(Lab1.SearchSubstring("hello world", "world"), Is.EqualTo(6));
    }

    [Test]
    public void SearchSubstring_NotFound()
    {

        Assert.That(Lab1.SearchSubstring("hello world", "xyz"), Is.EqualTo(-1));
    }

    [Test]
    public void SearchSubstring_PatternLonger()
    {
        Assert.That(Lab1.SearchSubstring("hi", "hello"), Is.EqualTo(-1));
    }

    // CheckPrime 

    [Test]
    public void CheckPrime_Two()
    {
        Assert.That(Lab1.CheckPrime(2), Is.True);
    }

    [Test]
    public void CheckPrime_Seventeen()
    {
        Assert.That(Lab1.CheckPrime(17), Is.True);
    }

    [Test]
    public void CheckPrime_Four()
    {
        Assert.That(Lab1.CheckPrime(4), Is.False);
    }

    [Test]
    public void CheckPrime_OneHundred()
    {
        Assert.That(Lab1.CheckPrime(100), Is.False);
    }

    //inversNum 

    [Test]
    public void InversNum_Positive()
    {
        Assert.That(Lab1.inversNum(123), Is.EqualTo(321));
    }

    [Test]
    public void InversNum_Negative()
    {
        Assert.That(Lab1.inversNum(-123), Is.EqualTo(-321));
    }

    [Test]
    public void InversNum_Zero()
    {
        Assert.That(Lab1.inversNum(0), Is.EqualTo(0));
    }

    [Test]
    public void InversNum_Overflow()
    {
        Assert.That(Lab1.inversNum(1534236469), Is.EqualTo(0));
    }

    // ToRoman 

    [Test]
    public void ToRoman_One()
    {
        Assert.That(Lab1.ToRoman(1), Is.EqualTo("I"));
    }

    [Test]
    public void ToRoman_Four()
    {

        Assert.That(Lab1.ToRoman(4), Is.EqualTo("IV"));
    }

    [Test]
    public void ToRoman_999()
    {
        Assert.That(Lab1.ToRoman(999), Is.EqualTo("CMXCIX"));
    }

    [Test]
    public void ToRoman_OutOfRange()
    {
        Assert.That(Lab1.ToRoman(4000), Is.EqualTo("Error"));
        Assert.That(Lab1.ToRoman(0), Is.EqualTo("Error"));
        Assert.That(Lab1.ToRoman(-5), Is.EqualTo("Error"));
    }
}