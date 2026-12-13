namespace School.Api.Constants
{
    public static class AcademicYearUriConstants
    {
        public const string Controller = "academic-years";

        public const string GetAll = Controller;
        public const string Create = Controller;
        public const string SetCurrent = $"{Controller}/{{id}}/current";
        public const string Delete = $"{Controller}/{{id}}";
    }
}
