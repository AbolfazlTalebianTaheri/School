using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.Authorization
{
    public class SchoolPermissions
    {
        public static class Student
        {
            public const string Get = "Student.Get";
            public const string Create = "Student.Create";
            public const string Update = "Student.Update";
            public const string Delete = "Student.Delete";
        }
        public static class TeachingClass
        {
            public const string Get = "TeachingClass.Get";
            public const string Create = "TeachingClass.Create";
            public const string Update = "TeachingClass.Update";
            public const string Delete = "TeachingClass.Delete";
            public const string Manage = "TeachingClass.Manage";
        }
        public static class Attendance
        {
            public const string Get = "Attendance.Get";
            public const string Create = "Attendance.Create";
            public const string Update = "Attendance.Update";
        }
        public static class User
        {
            public const string Get = "User.Get";
            public const string Create = "User.Create";
            public const string Update = "User.Update";
            public const string Delete = "User.Delete";
        }
    }
}
