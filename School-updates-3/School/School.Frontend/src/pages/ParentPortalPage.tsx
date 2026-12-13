import { useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { BarChart3, Clock3, LogOut, UserRoundX, CalendarCheck } from "lucide-react";
import PageHeader from "../components/PageHeader";
import StatCard from "../components/StatCard";
import StatusBadge from "../components/StatusBadge";
import TableState from "../components/TableState";
import {
  CLASS_ABSENT,
  CLASS_LATE,
  CLASS_PRESENT,
  getMonthReport,
  getMyStudentClassAttendance,
  getStudents,
  getTodayAttendance,
  studentStatus
} from "../api/services";
import { signOut } from "../api/http";
import { useAsync } from "../api/useAsync";
import { BELLS, faNumber, fullName, studentClass, todayJalali } from "../utils/format";
import { faDigits, formatJalali, jalaliToday, JALALI_MONTHS, monthDays } from "../utils/jalali";

/** پنل والدین: فقط اطلاعات دانش‌آموزِ کد ملیِ واردشده (سرور هم همین را فیلتر می‌کند) */
export default function ParentPortalPage() {
  const navigate = useNavigate();
  const now = jalaliToday();
  const [year, setYear] = useState(now.y);
  const [month, setMonth] = useState(now.m);

  const students = useAsync(getStudents, []);
  const today = useAsync(getTodayAttendance, []);
  const report = useAsync(() => getMonthReport(year, month), [year, month]);
  // حضور و غیابی که معلم‌ها در کلاس‌های درسی ثبت کرده‌اند
  const classRecords = useAsync(() => {
    const days = monthDays(year, month);
    return getMyStudentClassAttendance(days[0], days[days.length - 1]);
  }, [year, month]);

  const student = students.data?.[0];
  const todayStatus = student ? studentStatus(student.studentCode, today.data) : null;

  const records = useMemo(() => {
    const absents = (report.data?.absents ?? []).map(({ date }) => ({
      key: `a-${date}`,
      date,
      type: "غایب" as const,
      detail: "غیبت ثبت‌شده"
    }));
    const delays = (report.data?.delays ?? []).map(({ date, delay }, i) => {
      const bell = BELLS.find((b) => b.value === Number(delay.class_Bell))?.label ?? "";
      const lesson = delay.lesson?.lessonName ? ` · ${delay.lesson.lessonName}` : "";
      return {
        key: `d-${date}-${delay.class_Bell}-${i}`,
        date,
        type: "تاخیر" as const,
        detail: `${bell}${lesson} — ${delay.delayMinutes} دقیقه`
      };
    });
    return [...absents, ...delays].sort((a, b) => b.date.localeCompare(a.date));
  }, [report.data]);

  const classRows = classRecords.data ?? [];
  const classCounts = {
    present: classRows.filter((r) => r.status === CLASS_PRESENT).length,
    late: classRows.filter((r) => r.status === CLASS_LATE).length,
    absent: classRows.filter((r) => r.status === CLASS_ABSENT).length
  };

  const registeredDays = report.data?.registeredDays.length ?? 0;
  const absenceCount = report.data?.absents.length ?? 0;
  const delayCount = report.data?.delays.length ?? 0;
  const rate = registeredDays > 0 ? Math.round(((registeredDays - absenceCount) / registeredDays) * 100) : null;
  const loading = report.loading;
  const years = [now.y, now.y - 1, now.y - 2];

  const logout = () => {
    void signOut().finally(() => navigate("/login", { replace: true }));
  };

  return (
    <>
      <PageHeader
        title="پنل دانش‌آموز"
        subtitle="حضور، غیبت و تاخیر دانش‌آموز شما"
        action={
          <button className="secondary-btn" onClick={logout}>
            <LogOut size={18} /> خروج از حساب
          </button>
        }
      />

      <section className="panel portal-card">
        {students.loading ? (
          <div className="table-state">در حال بارگذاری...</div>
        ) : students.error ? (
          <div className="table-state error">{students.error}</div>
        ) : !student ? (
          <div className="table-state">اطلاعاتی برای این حساب پیدا نشد.</div>
        ) : (
          <>
            <div className="portal-student">
              <div className="avatar">{fullName(student)[0]}</div>
              <div>
                <h3>{fullName(student)}</h3>
                <p>کد دانش‌آموزی: {student.studentCode}</p>
              </div>
            </div>
            <div className="portal-meta">
              <div>
                <small>کلاس</small>
                <strong>{studentClass(student)}</strong>
              </div>
              <div>
                <small>وضعیت امروز ({todayJalali()})</small>
                {todayStatus ? <StatusBadge status={todayStatus} /> : <strong>ثبت نشده</strong>}
              </div>
            </div>
          </>
        )}
      </section>

      <div className="filters-row panel">
        <select value={year} onChange={(e) => setYear(Number(e.target.value))}>
          {years.map((y) => <option key={y} value={y}>سال {faDigits(y)}</option>)}
        </select>
        <select value={month} onChange={(e) => setMonth(Number(e.target.value))}>
          {JALALI_MONTHS.map((name, i) => <option key={name} value={i + 1}>{name}</option>)}
        </select>
      </div>

      <div className="stats-grid">
        <StatCard title="روزهای ثبت‌شده" value={loading ? "-" : faNumber(registeredDays)} hint={JALALI_MONTHS[month - 1]} icon={CalendarCheck} tone="blue" />
        <StatCard title="غیبت‌ها" value={loading ? "-" : faNumber(absenceCount)} hint={JALALI_MONTHS[month - 1]} icon={UserRoundX} tone="red" />
        <StatCard title="تاخیرها" value={loading ? "-" : faNumber(delayCount)} hint={JALALI_MONTHS[month - 1]} icon={Clock3} tone="amber" />
        <StatCard title="نرخ حضور" value={loading || rate === null ? "-" : `${faNumber(rate)}٪`} hint={JALALI_MONTHS[month - 1]} icon={BarChart3} tone="green" />
      </div>

      <section className="panel">
        <div className="panel-head">
          <div>
            <h3>سوابق حضور و غیاب</h3>
            <p>غیبت‌ها و تاخیرهای {JALALI_MONTHS[month - 1]}</p>
          </div>
        </div>
        <div className="table-wrap">
          <table>
            <thead><tr><th>#</th><th>تاریخ</th><th>وضعیت</th><th>جزئیات</th></tr></thead>
            <tbody>
              {report.loading ? (
                <TableState cols={4} text="در حال بارگذاری..." />
              ) : report.error ? (
                <TableState cols={4} text={report.error} error />
              ) : records.length === 0 ? (
                <TableState cols={4} text="در این ماه غیبت یا تاخیری ثبت نشده است" />
              ) : (
                records.map((r, i) => (
                  <tr key={r.key}>
                    <td>{i + 1}</td>
                    <td>{formatJalali(r.date)}</td>
                    <td><StatusBadge status={r.type} /></td>
                    <td>{r.detail}</td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </section>
      <section className="panel">
        <div className="panel-head">
          <div>
            <h3>حضور و غیاب کلاس‌ها</h3>
            <p>وضعیتی که معلم‌ها در هر درس برای دانش‌آموز شما ثبت کرده‌اند — {JALALI_MONTHS[month - 1]}</p>
          </div>
        </div>

        <div className="roster-message">
          <div className="roster-counts">
            <span className="count ok">حاضر {faNumber(classCounts.present)}</span>
            <span className="count warn">تاخیر {faNumber(classCounts.late)}</span>
            <span className="count bad">غایب {faNumber(classCounts.absent)}</span>
          </div>
        </div>

        <div className="table-wrap">
          <table>
            <thead><tr><th>#</th><th>تاریخ</th><th>کلاس / درس</th><th>وضعیت</th><th>جزئیات</th></tr></thead>
            <tbody>
              {classRecords.loading ? (
                <TableState cols={5} text="در حال بارگذاری..." />
              ) : classRecords.error ? (
                <TableState cols={5} text={classRecords.error} error />
              ) : classRows.length === 0 ? (
                <TableState cols={5} text="در این ماه حضور و غیاب کلاسی ثبت نشده است" />
              ) : (
                classRows.map((r, i) => (
                  <tr key={`${r.date}-${r.className}-${i}`}>
                    <td>{i + 1}</td>
                    <td>{formatJalali(r.date)}</td>
                    <td>{r.className} · {r.lessonName}</td>
                    <td>
                      <StatusBadge status={r.status === CLASS_ABSENT ? "غایب" : r.status === CLASS_LATE ? "تاخیر" : "حاضر"} />
                    </td>
                    <td>{r.status === CLASS_LATE && r.delayMinutes ? `${r.delayMinutes} دقیقه تاخیر` : "-"}</td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </section>
    </>
  );
}
