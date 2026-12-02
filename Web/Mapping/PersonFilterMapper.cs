namespace Web.Mapping
{
    public static class PersonFilterMapper
    {
        public static Dictionary<string, string> MapFilters(
            Dictionary<int, List<string>>? columnFilters)
        {
            var columnMap = new Dictionary<int, string>
            {
                { 0, "id" },
                { 1, "firstName" },
                { 2, "lastName" },
                { 3, "age" },
                { 4, "gender" },
                { 5, "dateOfBirth" },
                { 6, "address" },
                { 7, "documentId" }
            };

            var filters = new Dictionary<string, string>();

            if (columnFilters == null)
                return filters;

            foreach (var filter in columnFilters)
            {
                if (!columnMap.TryGetValue(filter.Key, out var columnName))
                    continue;

                if (filter.Value == null || filter.Value.Count == 0)
                    continue;

                var value = string.Join(",", filter.Value);

                if (!string.IsNullOrWhiteSpace(value))
                    filters[columnName] = value;
            }

            return filters;
        }
    }
}