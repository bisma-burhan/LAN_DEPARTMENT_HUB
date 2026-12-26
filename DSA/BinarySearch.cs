
using LAN_Department_Hub.MODELS;

namespace LAN_Department_Hub.DSA
{
    public static class BinarySearch
    {
        public static int SearchResourceByTitle(
            IReadOnlyList<Resource> resources,
            string title)
        {
            if (resources == null ||
                string.IsNullOrWhiteSpace(title))
            {
                return -1;
            }

            int left = 0;
            int right = resources.Count - 1;

            string searchTitle = title.Trim();

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                string currentTitle =
                    (resources[mid].Title ?? "").Trim();

                int comparison = string.Compare(
                    currentTitle,
                    searchTitle,
                    StringComparison.OrdinalIgnoreCase);

                if (comparison == 0)
                    return mid;

                if (comparison < 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return -1;
        }
    }
}
