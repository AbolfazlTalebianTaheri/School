import { useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { CalendarCheck, Clock3, GraduationCap, Search, UserRoundX, Users } from "lucide-react";
import PageHeader from "../components/PageHeader";
import StatCard from "../components/StatCard";
import StatusBadge from "../components/StatusBadge";
import TableState from "../components/TableState";
import JalaliDatePicker from "../components/JalaliDatePicker";
import { CLASS_ABSENT, CLASS_LATE, CLASS_PRESENT, getClassAttendance, getMyClasses } from "../api/services";
import { useAsync } from "../api/useAsync";
import { getSession } from "../auth/auth";
import { faNumber, todayIso } from "../utils/format";
import { formatJalali } from "../utils/jalali";

/** داشبورد معلم: فقط کلاس‌ها و دانش‌آموزانی که مدیر به او داده است */
export default function TeacherDashboardPage() {
  const navigate = useNavigate();
  const userName = getSession()?.userName;
  const [date, setDate] = useState(todayIso());
  const [query, setQuery] = useState("");
  const [classId, setClassId] = useState("");

  const classes = useAsync(getMyClasses, []);
  const sheets = useAsync(async () => {
    const list = classes.data ?? [];
    return Promise.all(list.map(async (cls) => ({ cls, sheet: await getClassAttendance(cls.id, date) })));
  }, [classes.data, date]);

  const rows = useMemo(
    () =>
      (sheets.data ?? []).flatMap(({ cls, sheet }) =>
        sheet.rows.map((r) => ({
          key: `${cls.id}-${r.studentId}`,
          classId: cls.id,
          className: cls.className,
          lessonName: cls.lessonName,
          studentId: r.studentId,
          name: `${r.firstName} ${r.lastName}`,
          code: r.studentCode,
          status: r.status,
          delayMinutes: r.delayMinutes
        }))
      ),
    [sheets.data]
  );

  const loading = classes.loading || sheets.loading;
  const error = classes.error ?? sheets.error;
  const studentCount = new Set(rows.map((r) => r.studentId)).size;
  const absent = rows.filter((r) => r.status === CLASS_ABSENT).length;
  const late = rows.filter((r) => r.status === CLASS_LATE).length;
  const present = rows.filter((r) => r.status === CLASS_PRESENT).length;

  const filtered = rows.filter(
    (r) =>
      (!classId || String(r.classId) === classId) &&
      (!query.trim() || `${r.name} ${r.code}`.includes(query.trim()))
  );

  return (
    <>
      <PageHeader
        title={`سلام${userName ? `، ${userName}` : ""} 👋`}
        subtitle="کلاس‌ها و دانش‌آموزانی که مدیر به شما اختصاص داده است"
        action={
          <button className="primary-btn compact" onClick={() => navigate("/my-classes")}>
            <CalendarCheck size={18} /> ثبت حضور و غیاب
          </button>
        }
      />

      <div className="stats-grid">
        <StatCard title="کلاس‌های من" value={classes.loading ? "-" : faNumber((classes.data ?? []).length)} hint="اختصاص‌یافته توسط مدیر" icon={GraduationCap} tone="blue" />
        <StatCard title="دانش‌آموزان من" value={loading ? "-" : faNumber(studentCount)} hint="در همه‌ی کلاس‌ها" icon={Users} tone="green" />
        <StatCard title="غیبت‌ها" value={loading ? "-" : faNumber(absent)} hint={formatJalali(date)} icon={UserRoundX} tone="red" />
        <StatCard title="تاخیرها" value={loading ? "-" : faNumber(late)} hint={formatJalali(date)} icon={Clock3} tone="amber" />
      </div>

      <section className="panel">
        <div className="panel-head">
          <div>
            <h3>دانش‌آموزان کلاس‌های من</h3>
            <p>
              وضعیت حضور در {formatJalali(date)} — حاضر {faNumber(present)}، تاخیر {faNumber(late)}، غایب {faNumber(absent)}
            </p>
          </div>
        </div>

        <div className="filters-row">
          <div className="search-box">
            <Search size={18} />
            <input placeholder="جستجوی نام یا کد دانش‌آموز..." value={query} onChange={(e) => setQuery(e.target.value)} />
          </div>
          <select value={classId} onChange={(e) => setClassId(e.target.value)}>
            <option value="">همه‌ی کلاس‌ها</option>
            {(classes.data ?? []).map((c) => <option key={c.id} value={c.id}>{c.className} · {c.lessonName}</option>)}
          </select>
          <JalaliDatePicker value={date} max={todayIso()} onChange={setDate} />
        </div>

        <div className="table-wrap">
          <table>
            <thead><tr><th>#</th><th>نام</th><th>کد دانش‌آموزی</th><th>کلاس / درس</th><th>وضعیت</th></tr></thead>
            <tbody>
              {loading ? (
                <TableState cols={5} text="در حال بارگذاری..." />
              ) : error ? (
                <TableState cols={5} text={error} error />
              ) : filtered.length === 0 ? (
                <TableState cols={5} text={(classes.data ?? []).length === 0 ? "هنوز کلاسی به شما اختصاص داده نشده است" : "دانش‌آموزی یافت نشد"} />
              ) : (
                filtered.map((r, i) => (
                  <tr key={r.key}>
                    <td>{i + 1}</td>
                    <td className="student-cell"><div className="tiny-avatar">{r.name[0]}</div>{r.name}</td>
                    <td>{r.code}</td>
                    <td>{r.className} · {r.lessonName}</td>
                    <td>
                      {r.status === null ? (
                        "ثبت نشده"
                      ) : (
                        <StatusBadge status={r.status === CLASS_ABSENT ? "غایب" : r.status === CLASS_LATE ? "تاخیر" : "حاضر"} />
                      )}
                      {r.status === CLASS_LATE && r.delayMinutes ? ` ${r.delayMinutes} دقیقه` : ""}
                    </td>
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
