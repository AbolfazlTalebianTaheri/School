import { useEffect, useState } from "react";
import { BrowserRouter, Route, Routes } from "react-router-dom";
import { ThemeProvider } from "./theme/ThemeContext";
import LoginPage from "./pages/LoginPage";
import DashboardPage from "./pages/DashboardPage";
import ParentPortalPage from "./pages/ParentPortalPage";
import TeacherDashboardPage from "./pages/TeacherDashboardPage";
import AcademicYearsPage from "./pages/AcademicYearsPage";
import { getSession } from "./auth/auth";
import StudentsPage from "./pages/StudentsPage";
import AttendancePage from "./pages/AttendancePage";
import DelaysPage from "./pages/DelaysPage";
import AbsencesPage from "./pages/AbsencesPage";
import ClassesPage from "./pages/ClassesPage";
import ReportsPage from "./pages/ReportsPage";
import UsersPage from "./pages/UsersPage";
import LessonsPage from "./pages/LessonsPage";
import SettingsPage from "./pages/SettingsPage";
import TeachingClassesPage from "./pages/TeachingClassesPage";
import MyClassesPage from "./pages/MyClassesPage";
import ClassAttendancePage from "./pages/ClassAttendancePage";
import AdminLayout from "./layouts/AdminLayout";
import RequireAuth, { HomeRedirect, PublicOnly } from "./auth/RequireAuth";
import { ensureSession } from "./api/http";

/** داشبورد هر نقش: والد = پنل دانش‌آموز، معلم = دانش‌آموزان کلاس‌هایش، بقیه = داشبورد کامل */
function DashboardRoute() {
  const role = getSession()?.role;
  if (role === "Parent") return <ParentPortalPage />;
  if (role === "Teacher") return <TeacherDashboardPage />;
  return <DashboardPage />;
}

export default function App() {
  // اگر توکن منقضی شده ولی کوکی رفرش‌توکن معتبر است، قبل از نمایش صفحه‌ها بی‌صدا وارد می‌شود
  const [ready, setReady] = useState(false);

  useEffect(() => {
    void ensureSession().finally(() => setReady(true));
  }, []);

  if (!ready) {
    return (
      <ThemeProvider>
        <div className="boot-screen">در حال بارگذاری...</div>
      </ThemeProvider>
    );
  }

  return (
    <ThemeProvider>
      <BrowserRouter>
        <Routes>
          <Route element={<PublicOnly />}>
            <Route path="/login" element={<LoginPage />} />
          </Route>

          <Route element={<RequireAuth />}>
            <Route element={<AdminLayout />}>
              <Route element={<RequireAuth feature="dashboard" />}>
                <Route path="/dashboard" element={<DashboardRoute />} />
              </Route>
              <Route element={<RequireAuth feature="students" />}>
                <Route path="/students" element={<StudentsPage />} />
              </Route>
              <Route element={<RequireAuth feature="attendance" />}>
                <Route path="/attendance" element={<AttendancePage />} />
              </Route>
              <Route element={<RequireAuth feature="delays" />}>
                <Route path="/delays" element={<DelaysPage />} />
              </Route>
              <Route element={<RequireAuth feature="absences" />}>
                <Route path="/absences" element={<AbsencesPage />} />
              </Route>
              <Route element={<RequireAuth feature="classes" />}>
                <Route path="/classes" element={<ClassesPage />} />
              </Route>
              <Route element={<RequireAuth feature="reports" />}>
                <Route path="/reports" element={<ReportsPage />} />
              </Route>
              <Route element={<RequireAuth feature="users" />}>
                <Route path="/users" element={<UsersPage />} />
              </Route>
              <Route element={<RequireAuth feature="lessons" />}>
                <Route path="/lessons" element={<LessonsPage />} />
              </Route>
              <Route element={<RequireAuth feature="teachingClasses" />}>
                <Route path="/teaching-classes" element={<TeachingClassesPage />} />
              </Route>
              <Route element={<RequireAuth feature="myClasses" />}>
                <Route path="/my-classes" element={<MyClassesPage />} />
                <Route path="/my-classes/:id" element={<ClassAttendancePage />} />
              </Route>
              <Route element={<RequireAuth feature="academicYears" />}>
                <Route path="/academic-years" element={<AcademicYearsPage />} />
              </Route>
              <Route element={<RequireAuth feature="settings" />}>
                <Route path="/settings" element={<SettingsPage />} />
              </Route>
            </Route>
          </Route>

          <Route path="*" element={<HomeRedirect />} />
        </Routes>
      </BrowserRouter>
    </ThemeProvider>
  );
}
