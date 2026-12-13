import { useNavigate } from "react-router-dom";
import { ClipboardCheck, GraduationCap, Users } from "lucide-react";
import PageHeader from "../components/PageHeader";
import { getMyClasses } from "../api/services";
import { useAsync } from "../api/useAsync";
import { CLASS_DEFS } from "../data/classes";
import { classKeyOf, faNumber, studentClass } from "../utils/format";

export default function MyClassesPage() {
  const navigate = useNavigate();
  const classes = useAsync(getMyClasses, []);
  const list = classes.data ?? [];

  return (
    <>
      <PageHeader
        title="کلاس‌های من"
        subtitle="کلاس‌هایی که مدیر به شما اختصاص داده است؛ برای ثبت حضور و غیاب یکی را انتخاب کنید"
      />

      {classes.loading ? (
        <div className="panel"><div className="table-state">در حال بارگذاری...</div></div>
      ) : classes.error ? (
        <div className="panel"><div className="table-state error">{classes.error}</div></div>
      ) : list.length === 0 ? (
        <div className="panel"><div className="table-state">هنوز کلاسی به شما اختصاص داده نشده است.</div></div>
      ) : (
        <div className="class-grid">
          {list.map((c) => {
            const color = CLASS_DEFS.find((d) => d.key === classKeyOf(c))?.color ?? "blue";
            return (
              <article className="class-card" key={c.id}>
                <div className={`class-icon ${color}`}><GraduationCap /></div>
                <h3>{c.className}</h3>
                <p>{c.lessonName} — {studentClass(c)}</p>
                <div className="class-meta">
                  <Users size={17} />
                  <span>{faNumber(c.studentCount)} دانش‌آموز</span>
                </div>
                <button className="primary-btn compact" onClick={() => navigate(`/my-classes/${c.id}`)}>
                  <ClipboardCheck size={18} /> ثبت حضور و غیاب
                </button>
              </article>
            );
          })}
        </div>
      )}
    </>
  );
}
