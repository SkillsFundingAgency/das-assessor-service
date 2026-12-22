using System;

namespace SFA.DAS.AssessorService.Web.Constants
{
    public static class SortOrder
    {
        public const string Asc = "Asc";
        public const string Desc = "Desc";

        public static string Normalize(string sortDirection)
        {
            return string.Equals(sortDirection, Desc, StringComparison.OrdinalIgnoreCase)
                ? Desc
                : Asc;
        }
    }
}