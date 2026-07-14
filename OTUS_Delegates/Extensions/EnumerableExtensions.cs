namespace OTUS_Delegates.Extensions
{
    public static class EnumerableExtensions
    {
        public static T GetMax<T>(
            this IEnumerable<T> collection,
            Func<T, float> convertToNumber)
            where T : class
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));

            if (convertToNumber == null)
                throw new ArgumentNullException(nameof(convertToNumber));


            T? maxElement = null;
            float maxValue = float.MinValue;


            foreach (var item in collection)
            {
                float value = convertToNumber(item);

                if (value > maxValue)
                {
                    maxValue = value;
                    maxElement = item;
                }
            }


            return maxElement;
        }
    }
}
