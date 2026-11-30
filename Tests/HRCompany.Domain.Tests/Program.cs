using HRCompany.Domain.Models;
using HRCompany.Domain.Services;

var passed = 0;
Run("workday changes reset to entry", RecalculatesEachWorkday);
Run("overnight punches stay on one workday", KeepsNightShiftTogether);
Run("flexible overnight exit belongs to the starting day", KeepsFlexibleNightShiftTogether);
Run("default shift recognizes a lone end punch", ClassifiesDefaultShiftExit);
Run("first punch just after midnight can be an entry", ClassifiesMidnightEntry);
Run("equal shift times do not make an overnight shift", EqualTimesAreNotOvernight);
Run("orphaned end-of-shift punch is classified as exit", ClassifiesOrphanExit);
Run("adding and removing events recalculates types", RecalculatesAfterChanges);
Run("null timestamps and equal timestamps are handled", HandlesNullAndEqualTimes);
Console.WriteLine($"{passed} attendance rule checks passed.");

void Run(string name, Action test)
{
    test();
    passed++;
    Console.WriteLine($"PASS {name}");
}

void RecalculatesEachWorkday()
{
    var records = new[]
    {
        Record(1, new DateTime(2026, 4, 1, 8, 0, 0)),
        Record(2, new DateTime(2026, 4, 1, 17, 0, 0)),
        Record(3, new DateTime(2026, 4, 2, 8, 0, 0)),
    };

    AttendanceTypeCalculator.Recalculate(records, DayRule());
    Equal(new bool?[] { false, true, false }, records.Select(x => x.Type));
}

void KeepsNightShiftTogether()
{
    var rule = new UserRule { TimeStart = TimeSpan.FromHours(22), TimeEnd = TimeSpan.FromHours(6) };
    var entry = Record(1, new DateTime(2026, 4, 1, 22, 0, 0));
    var exit = Record(2, new DateTime(2026, 4, 2, 6, 0, 0));

    AttendanceTypeCalculator.Recalculate(new[] { entry, exit }, rule);

    Equal(AttendanceTypeCalculator.GetWorkDate(entry.DateTime!.Value, rule),
        AttendanceTypeCalculator.GetWorkDate(exit.DateTime!.Value, rule));
    Equal(false, entry.Type);
    Equal(true, exit.Type);
}

void ClassifiesMidnightEntry()
{
    var rule = new UserRule { TimeStart = TimeSpan.FromHours(22), TimeEnd = TimeSpan.FromHours(6) };
    var entry = Record(1, new DateTime(2026, 4, 2, 0, 5, 0));
    var exit = Record(2, new DateTime(2026, 4, 2, 6, 0, 0));
    AttendanceTypeCalculator.Recalculate(new[] { entry, exit }, rule);
    Equal(false, entry.Type);
    Equal(true, exit.Type);
}

void KeepsFlexibleNightShiftTogether()
{
    var rule = new UserRule { TimeStart = TimeSpan.FromHours(22), TimeEnd = TimeSpan.FromHours(6) };
    var entry = Record(1, new DateTime(2026, 4, 1, 23, 0, 0));
    var exit = Record(2, new DateTime(2026, 4, 2, 7, 0, 0));
    AttendanceTypeCalculator.Recalculate(new[] { entry, exit }, rule);
    Equal(entry.DateTime!.Value.Date, AttendanceTypeCalculator.GetWorkDate(exit.DateTime!.Value, rule));
    Equal(true, exit.Type);
}

void ClassifiesDefaultShiftExit()
{
    var exit = Record(1, new DateTime(2026, 4, 1, 16, 0, 0));
    AttendanceTypeCalculator.Recalculate(new[] { exit }, null);
    Equal(true, exit.Type);
}

void EqualTimesAreNotOvernight()
{
    var time = TimeSpan.FromHours(8);
    var rule = new UserRule { TimeStart = time, TimeEnd = time };
    var punch = new DateTime(2026, 4, 2, 7, 0, 0);
    Equal(punch.Date, AttendanceTypeCalculator.GetWorkDate(punch, rule));
}

void ClassifiesOrphanExit()
{
    var record = Record(1, new DateTime(2026, 4, 1, 17, 0, 0));
    AttendanceTypeCalculator.Recalculate(new[] { record }, DayRule());
    Equal(true, record.Type);
}

void RecalculatesAfterChanges()
{
    var records = new List<InOutTime>
    {
        Record(1, new DateTime(2026, 4, 1, 8, 0, 0)),
        Record(2, new DateTime(2026, 4, 1, 17, 0, 0)),
    };
    var inserted = Record(3, new DateTime(2026, 4, 1, 18, 0, 0));
    records.Add(inserted);

    AttendanceTypeCalculator.Recalculate(records, DayRule());
    Equal(false, inserted.Type);

    records.Remove(inserted);
    AttendanceTypeCalculator.Recalculate(records, DayRule());
    Equal(new bool?[] { false, true }, records.Select(x => x.Type));
}

void HandlesNullAndEqualTimes()
{
    var records = new[]
    {
        Record(2, new DateTime(2026, 4, 1, 8, 0, 0)),
        Record(1, new DateTime(2026, 4, 1, 8, 0, 0)),
        new InOutTime { Id = 3, DateTime = null, Type = true },
    };

    AttendanceTypeCalculator.Recalculate(records, null);
    Equal(new bool?[] { true, false, true }, records.Select(x => x.Type));
}

InOutTime Record(long id, DateTime dateTime) => new() { Id = id, DateTime = dateTime };

UserRule DayRule() => new()
{
    TimeStart = TimeSpan.FromHours(8),
    TimeEnd = TimeSpan.FromHours(17),
};

void Equal<T>(T expected, T actual)
{
    if (expected is System.Collections.IEnumerable expectedValues && actual is System.Collections.IEnumerable actualValues &&
        expected is not string && actual is not string)
    {
        var expectedArray = expectedValues.Cast<object?>().ToArray();
        var actualArray = actualValues.Cast<object?>().ToArray();
        if (!expectedArray.SequenceEqual(actualArray))
            throw new InvalidOperationException($"Expected [{string.Join(", ", expectedArray)}], got [{string.Join(", ", actualArray)}].");
        return;
    }

    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new InvalidOperationException($"Expected {expected}, got {actual}.");
}
