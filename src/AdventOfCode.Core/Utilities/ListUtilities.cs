namespace AdventOfCode.Core.Utilities;

public static class CollectionExtensions
{
    extension<T>(IEnumerable<T> collection) where T : notnull
    {
        public Dictionary<T, int> GetFrequencies() => collection.CountBy(x => x).ToDictionary();
    }
}
