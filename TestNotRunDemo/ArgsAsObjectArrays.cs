using System.Collections;
using NUnit.Framework.Internal;

namespace TestNotRunDemo;

[TestFixtureSource(typeof(FixtureArgsAsObjectArrays), nameof(FixtureArgsAsObjectArrays.Values))]
public class ArgsAsObjectArrays
{
    private readonly object _fixtureParam;

    public ArgsAsObjectArrays(object fixtureParam)
    {
        _fixtureParam = fixtureParam;
    }

    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays1), nameof(TestCaseArgsAsObjectArrays1.Values))]
    public void TestCaseSource_ShouldPass1(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays1), nameof(TestCaseArgsAsObjectArrays1.Values))]
    public void TestCaseSource_ShouldFail1(object testCaseParam)
    {
        Assert.Fail();
    }

    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays2), nameof(TestCaseArgsAsObjectArrays2.Values))]
    public void TestCaseSource_ShouldPass2(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays2), nameof(TestCaseArgsAsObjectArrays1.Values))]
    public void TestCaseSource_ShouldFail2(object testCaseParam)
    {
        Assert.Fail();
    }

    [Test]
    public void ValueSource_ShouldPass1(
        [ValueSource(typeof(ValueArgsAsObjectArrays1), nameof(ValueArgsAsObjectArrays1.Values))]
        object t)
    {
        Assert.Pass();
    }

    [Test]
    public void ValueSource_ShouldFail1(
        [ValueSource(typeof(ValueArgsAsObjectArrays1), nameof(ValueArgsAsObjectArrays1.Values))]
        object t)
    {
        Assert.Fail();
    }

    [Test]
    public void ValueSource_ShouldPass2(
        [ValueSource(typeof(ValueArgsAsObjectArrays2), nameof(ValueArgsAsObjectArrays2.Values))]
        object t)
    {
        Assert.Pass();
    }

    [Test]
    public void ValueSource_ShouldFail2(
        [ValueSource(typeof(ValueArgsAsObjectArrays2), nameof(ValueArgsAsObjectArrays2.Values))]
        object t)
    {
        Assert.Fail();
    }
}

[TestFixtureSource(typeof(FixtureArgsAsObjectArrays))]
public class ArgsAsObjectArraysFromEnumerable
{
    private readonly object _fixtureParam;

    public ArgsAsObjectArraysFromEnumerable(object fixtureParam)
    {
        _fixtureParam = fixtureParam;
    }

    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays1))]
    public void TestCaseSource_ShouldPass1(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays1))]
    public void TestCaseSource_ShouldFail1(object testCaseParam)
    {
        Assert.Fail();
    }

    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays2))]
    public void TestCaseSource_ShouldPass2(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays2))]
    public void TestCaseSource_ShouldFail2(object testCaseParam)
    {
        Assert.Fail();
    }
}

[TestFixtureSource(typeof(FixtureArgsAsTestCaseData), nameof(FixtureArgsAsObjectArrays.Values))]
public class ArgsAsTestCaseData
{
    private readonly object _fixtureParam;

    public ArgsAsTestCaseData(object fixtureParam)
    {
        _fixtureParam = fixtureParam;
    }

    [TestCaseSource(typeof(TestCaseArgsAsTestCaseData1), nameof(TestCaseArgsAsTestCaseData1.Values))]
    public void TestCaseSource_ShouldPass1(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(TestCaseArgsAsTestCaseData1), nameof(TestCaseArgsAsTestCaseData1.Values))]
    public void TestCaseSource_ShouldFail1(object testCaseParam)
    {
        Assert.Fail();
    }

    [TestCaseSource(typeof(TestCaseArgsAsTestCaseData2), nameof(TestCaseArgsAsTestCaseData2.Values))]
    public void TestCaseSource_ShouldPass2(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(TestCaseArgsAsTestCaseData2), nameof(TestCaseArgsAsTestCaseData2.Values))]
    public void TestCaseSource_ShouldFail2(object testCaseParam)
    {
        Assert.Fail();
    }

    [Test]
    public void ValueSource_ShouldPass1(
        [ValueSource(typeof(ValueArgsAsTestCaseData1), nameof(ValueArgsAsTestCaseData1.Values))]
        object t)
    {
        Assert.Pass();
    }

    [Test]
    public void ValueSource_ShouldFail1(
        [ValueSource(typeof(ValueArgsAsTestCaseData1), nameof(ValueArgsAsTestCaseData1.Values))]
        object t)
    {
        Assert.Fail();
    }

    [Test]
    public void ValueSource_ShouldPass2(
        [ValueSource(typeof(ValueArgsAsTestCaseData2), nameof(ValueArgsAsTestCaseData2.Values))]
        object t)
    {
        Assert.Pass();
    }

    [Test]
    public void ValueSource_ShouldFail2(
        [ValueSource(typeof(ValueArgsAsTestCaseData2), nameof(ValueArgsAsTestCaseData2.Values))]
        object t)
    {
        Assert.Fail();
    }
}

[TestFixtureSource(typeof(FixtureArgsAsTestCaseData))]
public class ArgsAsTestCaseDataFromEnumerable
{
    private readonly object _fixtureParam;

    public ArgsAsTestCaseDataFromEnumerable(object fixtureParam)
    {
        _fixtureParam = fixtureParam;
    }

    [TestCaseSource(typeof(TestCaseArgsAsTestCaseData1))]
    public void TestCaseSource_ShouldPass1(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(TestCaseArgsAsTestCaseData1))]
    public void TestCaseSource_ShouldFail1(object testCaseParam)
    {
        Assert.Fail();
    }

    [TestCaseSource(typeof(TestCaseArgsAsTestCaseData2))]
    public void TestCaseSource_ShouldPass2(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(TestCaseArgsAsTestCaseData2))]
    public void TestCaseSource_ShouldFail2(object testCaseParam)
    {
        Assert.Fail();
    }
}

[TestFixtureSource(typeof(PrimitiveFixtureArgsAsObjectArrays), nameof(PrimitiveFixtureArgsAsObjectArrays.Values))]
public class PrimitiveArgsAsObjectArrays
{
    private readonly object _fixtureParam;

    public PrimitiveArgsAsObjectArrays(object fixtureParam)
    {
        _fixtureParam = fixtureParam;
    }

    [TestCaseSource(typeof(PrimitiveTestCaseArgsAsObjectArrays1), nameof(PrimitiveTestCaseArgsAsObjectArrays1.Values))]
    public void TestCaseSource_ShouldPass1(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(PrimitiveTestCaseArgsAsObjectArrays1), nameof(PrimitiveTestCaseArgsAsObjectArrays1.Values))]
    public void TestCaseSource_ShouldFail1(object testCaseParam)
    {
        Assert.Fail();
    }

    [TestCaseSource(typeof(PrimitiveTestCaseArgsAsObjectArrays2), nameof(PrimitiveTestCaseArgsAsObjectArrays2.Values))]
    public void TestCaseSource_ShouldPass2(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(PrimitiveTestCaseArgsAsObjectArrays2), nameof(PrimitiveTestCaseArgsAsObjectArrays1.Values))]
    public void TestCaseSource_ShouldFail2(object testCaseParam)
    {
        Assert.Fail();
    }

    [Test]
    public void ValueSource_ShouldPass1(
        [ValueSource(typeof(PrimitiveValueArgsAsObjectArrays1), nameof(PrimitiveValueArgsAsObjectArrays1.Values))]
        object t)
    {
        Assert.Pass();
    }

    [Test]
    public void ValueSource_ShouldFail1(
        [ValueSource(typeof(PrimitiveValueArgsAsObjectArrays1), nameof(PrimitiveValueArgsAsObjectArrays1.Values))]
        object t)
    {
        Assert.Fail();
    }

    [Test]
    public void ValueSource_ShouldPass2(
        [ValueSource(typeof(PrimitiveValueArgsAsObjectArrays2), nameof(PrimitiveValueArgsAsObjectArrays2.Values))]
        object t)
    {
        Assert.Pass();
    }

    [Test]
    public void ValueSource_ShouldFail2(
        [ValueSource(typeof(PrimitiveValueArgsAsObjectArrays2), nameof(PrimitiveValueArgsAsObjectArrays2.Values))]
        object t)
    {
        Assert.Fail();
    }
}

[TestFixtureSource(typeof(FixtureArgsAsObjectArrays), nameof(FixtureArgsAsObjectArrays.Values))]
public class OnlyFixtureArgsAsObjectArrays
{
    private readonly object _fixtureParam;

    public OnlyFixtureArgsAsObjectArrays(object fixtureParam)
    {
        _fixtureParam = fixtureParam;
    }

    [Test]
    public void TestCaseSource_ShouldPass1()
    {
        Assert.Pass();
    }

    [Test]
    public void TestCaseSource_ShouldFail1()
    {
        Assert.Fail();
    }
}

[TestFixture]
public class OnlyTestArgsAsObjectArrays
{
    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays1), nameof(TestCaseArgsAsObjectArrays1.Values))]
    public void TestCaseSource_ShouldPass1(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays1), nameof(TestCaseArgsAsObjectArrays1.Values))]
    public void TestCaseSource_ShouldFail1(object testCaseParam)
    {
        Assert.Fail();
    }

    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays2), nameof(TestCaseArgsAsObjectArrays2.Values))]
    public void TestCaseSource_ShouldPass2(object testCaseParam)
    {
        Assert.Pass();
    }

    [TestCaseSource(typeof(TestCaseArgsAsObjectArrays2), nameof(TestCaseArgsAsObjectArrays1.Values))]
    public void TestCaseSource_ShouldFail2(object testCaseParam)
    {
        Assert.Fail();
    }

    [Test]
    public void ValueSource_ShouldPass1(
        [ValueSource(typeof(ValueArgsAsObjectArrays1), nameof(ValueArgsAsObjectArrays1.Values))]
        object t)
    {
        Assert.Pass();
    }

    [Test]
    public void ValueSource_ShouldFail1(
        [ValueSource(typeof(ValueArgsAsObjectArrays1), nameof(ValueArgsAsObjectArrays1.Values))]
        object t)
    {
        Assert.Fail();
    }

    [Test]
    public void ValueSource_ShouldPass2(
        [ValueSource(typeof(ValueArgsAsObjectArrays2), nameof(ValueArgsAsObjectArrays2.Values))]
        object t)
    {
        Assert.Pass();
    }

    [Test]
    public void ValueSource_ShouldFail2(
        [ValueSource(typeof(ValueArgsAsObjectArrays2), nameof(ValueArgsAsObjectArrays2.Values))]
        object t)
    {
        Assert.Fail();
    }
}

[TestFixture]
public class ArgsAsObjectArraysCombinatorial
{
    [Test, Combinatorial]
    public void ValueSource_ShouldPass1(
        [ValueSource(typeof(FixtureArgsAsObjectArrays), nameof(FixtureArgsAsObjectArrays.Values))]
        object fixtureParam,
        [ValueSource(typeof(ValueArgsAsObjectArrays1), nameof(ValueArgsAsObjectArrays1.Values))]
        object t)
    {
        Assert.Pass();
    }

    [Test, Combinatorial]
    public void ValueSource_ShouldFail1(
        [ValueSource(typeof(FixtureArgsAsObjectArrays), nameof(FixtureArgsAsObjectArrays.Values))]
        object fixtureParam,
        [ValueSource(typeof(ValueArgsAsObjectArrays1), nameof(ValueArgsAsObjectArrays1.Values))]
        object t)
    {
        Assert.Fail();
    }

    [Test, Combinatorial]
    public void ValueSource_ShouldPass2(
        [ValueSource(typeof(FixtureArgsAsObjectArrays), nameof(FixtureArgsAsObjectArrays.Values))]
        object fixtureParam,
        [ValueSource(typeof(ValueArgsAsObjectArrays2), nameof(ValueArgsAsObjectArrays2.Values))]
        object t)
    {
        Assert.Pass();
    }

    [Test, Combinatorial]
    public void ValueSource_ShouldFail2(
        [ValueSource(typeof(FixtureArgsAsObjectArrays), nameof(FixtureArgsAsObjectArrays.Values))]
        object fixtureParam,
        [ValueSource(typeof(ValueArgsAsObjectArrays2), nameof(ValueArgsAsObjectArrays2.Values))]
        object t)
    {
        Assert.Fail();
    }
}

public class FixtureArgsAsObjectArrays : IEnumerable
{
    public static readonly object[] Values =
    [
        new[] {new FixtureArg(1)},
        new[] {new FixtureArg(2)}
    ];

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class TestCaseArgsAsObjectArrays1 : IEnumerable
{
    public static readonly object[] Values =
    {
        new[] {new TestArg(3)},
        new[] {new TestArg(4)}
    };

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class TestCaseArgsAsObjectArrays2 : IEnumerable
{
    public static readonly object[] Values =
    {
        new[] {new TestArg(5)},
        new[] {new TestArg(6)}
    };

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class ValueArgsAsObjectArrays1
{
    public static readonly object[] Values =
    {
        new TestArg(7),
        new TestArg(8)
    };
}

public class ValueArgsAsObjectArrays2
{
    public static readonly object[] Values =
    {
        new TestArg(9),
        new TestArg(10)
    };
}

public class FixtureArgsAsTestCaseData : IEnumerable
{
    public static IEnumerable Values
    {
        get
        {
            yield return new TestCaseData(new FixtureArg(11));
            yield return new TestCaseData(new FixtureArg(12));
        }
    }

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class TestCaseArgsAsTestCaseData1 : IEnumerable
{
    public static IEnumerable Values
    {
        get
        {
            yield return new TestCaseData(new FixtureArg(13));
            yield return new TestCaseData(new FixtureArg(14));
        }
    }

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class TestCaseArgsAsTestCaseData2 : IEnumerable
{
    public static IEnumerable Values
    {
        get
        {
            yield return new TestCaseData(new FixtureArg(15));
            yield return new TestCaseData(new FixtureArg(16));
        }
    }

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class ValueArgsAsTestCaseData1
{
    public static IEnumerable Values
    {
        get
        {
            yield return new TestCaseData(new TestArg(17));
            yield return new TestCaseData(new TestArg(18));
        }
    }
}

public class ValueArgsAsTestCaseData2
{
    public static IEnumerable Values
    {
        get
        {
            yield return new TestCaseData(new TestArg(19));
            yield return new TestCaseData(new TestArg(20));
        }
    }
}

public class PrimitiveFixtureArgsAsObjectArrays : IEnumerable
{
    public static readonly object[] Values =
    [
        new[] {21},
        new[] {22}
    ];

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class PrimitiveTestCaseArgsAsObjectArrays1 : IEnumerable
{
    public static readonly object[] Values =
    {
        new[] {23},
        new[] {24}
    };

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class PrimitiveTestCaseArgsAsObjectArrays2 : IEnumerable
{
    public static readonly object[] Values =
    {
        new[] {25},
        new[] {26}
    };

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class PrimitiveValueArgsAsObjectArrays1
{
    public static readonly object[] Values =
    {
        27,
        28
    };
}

public class PrimitiveValueArgsAsObjectArrays2
{
    public static readonly object[] Values =
    {
        29,
        30
    };
}

public class PrimitiveFixtureArgsAsTestCaseData : IEnumerable
{
    public static IEnumerable Values
    {
        get
        {
            yield return new TestCaseData(31);
            yield return new TestCaseData(32);
        }
    }

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class PrimitiveTestCaseArgsAsTestCaseData1 : IEnumerable
{
    public static IEnumerable Values
    {
        get
        {
            yield return new TestCaseData(33);
            yield return new TestCaseData(34);
        }
    }

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class PrimitiveTestCaseArgsAsTestCaseData2 : IEnumerable
{
    public static IEnumerable Values
    {
        get
        {
            yield return new TestCaseData(35);
            yield return new TestCaseData(36);
        }
    }

    public IEnumerator GetEnumerator()
    {
        foreach (var value in Values)
        {
            yield return value;
        }
    }
}

public class PrimitiveValueArgsAsTestCaseData1
{
    public static IEnumerable Values
    {
        get
        {
            yield return new TestCaseData(new TestArg(17));
            yield return new TestCaseData(new TestArg(18));
        }
    }
}

public class PrimitiveValueArgsAsTestCaseData2
{
    public static IEnumerable Values
    {
        get
        {
            yield return new TestCaseData(new TestArg(19));
            yield return new TestCaseData(new TestArg(20));
        }
    }
}

public class FixtureArg : IEquatable<FixtureArg>
{
    private readonly int _id;

    public FixtureArg(int id)
    {
        _id = id;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((FixtureArg) obj);
    }

    public bool Equals(FixtureArg? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return _id == other._id;
    }

    public override int GetHashCode()
    {
        return _id;
    }

    public static bool operator ==(FixtureArg? left, FixtureArg? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(FixtureArg? left, FixtureArg? right)
    {
        return !Equals(left, right);
    }
}

public class TestArg
{
    private readonly int _id;

    public TestArg(int id)
    {
        _id = id;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((TestArg) obj);
    }

    protected bool Equals(TestArg other)
    {
        return _id == other._id;
    }

    public override int GetHashCode()
    {
        return _id;
    }

    public static bool operator ==(TestArg? left, TestArg? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(TestArg? left, TestArg? right)
    {
        return !Equals(left, right);
    }
}
