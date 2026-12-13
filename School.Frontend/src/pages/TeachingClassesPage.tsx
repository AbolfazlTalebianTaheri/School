import { useMemo, useState } from "react";
import { Plus, Search, Trash2, Users } from "lucide-react";
import PageHeader from "../components/PageHeader";
import TableState from "../components/TableState";
import ConfirmModal from "../components/ConfirmModal";
import TeachingClassModal from "../components/TeachingClassModal";
import ClassStudentsModal from "../components/ClassStudentsModal";
import { deleteTeachingClass, getLessons, getTeachers, getTeachingClasses, type TeachingClassApi } from "../api/services";
import { useAsync } from "../api/useAsync";
import { faNumber, studentClass } from "../utils/format";

export default function TeachingClassesPage() {
  const [version, setVersion] = useState(0);
  const classes = useAsync(getTeachingClasses, [version]);
  const teachers = useAsync(getTeachers, []);
  const lessons = useAsync(getLessons, []);

  const [query, setQuery] = useState("");
  const [teacherFilter, setTeacherFilter] = useState("");
  const [creating, setCreating] = useState(false);
  const [managing, setManaging] = useState<TeachingClassApi | null>(null);
  const [removing, setRemoving] = useState<TeachingClassApi | null>(null);
  const [deleting, setDeleting] = useState(false);
  const [deleteError, setDeleteError] = useState<string | null>(null);

  const reload = () => setVersion((v) => v + 1);
  const all = classes.data ?? [];

  const filtered = useMemo(
    () =>
      all.filter(
        (c) =>
          (!teacherFilter || String(c.teacherId) === teacherFilter) &&
          (!query.trim() || `${c.className} ${c.lessonName} ${c.teacherName}`.includes(query.trim()))
      ),
    [all, teacherFilter, query]
  );

  const confirmDelete = async () => {
    if (!removing || deleting) return;
    setDeleting(true);
    setDeleteError(null);
    try {
      await deleteTeachingClass(removing.id);
      setRemoving(null);
      reload();
    } catch (err) {
      setDeleteError(err instanceof Error ? err.message : "حذف کلاس ناموفق بود.");
    } finally {
      setDeleting(false);
    }
  };

  return (
    <>
      <PageHeader
        title="کلاس‌های درسی"
        subtitle="کلاس را به معلم اختصاص دهید و دانش‌آموزانش را مشخص کنید"
        action={<button className="primary-btn compact" onClick={() => setCreating(true)}><Plus size={18} /> ایجاد کلاس</button>}
      />

      <section className="panel">
        <div className="filters-row">
          <div className="search-box">
            <Search size={18} />
            <input
              placeholder="جستجوی نام کلاس، درس یا معلم..."
              value={query}
              onChange={(e) => setQuery(e.target.value)}
            />
          </div>
          <select value={teacherFilter} onChange={(e) => setTeacherFilter(e.target.value)}>
            <option value="">همه‌ی معلم‌ها</option>
            {(teachers.data ?? []).map((t) => <option key={t.id} value={t.id}>{t.userName ?? `معلم ${t.id}`}</option>)}
          </select>
        </div>

        <div className="table-wrap">
          <table>
            <thead>
              <tr><th>#</th><th>نام کلاس</th><th>درس</th><th>پایه و رشته</th><th>معلم</th><th>دانش‌آموزان</th><th>عملیات</th></tr>
            </thead>
            <tbody>
              {classes.loading ? (
                <TableState cols={7} text="در حال بارگذاری..." />
              ) : classes.error ? (
                <TableState cols={7} text={classes.error} error />
              ) : filtered.length === 0 ? (
                <TableState cols={7} text={all.length === 0 ? "هنوز کلاسی ساخته نشده است. با «ایجاد کلاس» شروع کنید." : "کلاسی یافت نشد"} />
              ) : (
                filtered.map((c, i) => (
                  <tr key={c.id}>
                    <td>{i + 1}</td>
                    <td>{c.className}</td>
                    <td>{c.lessonName}</td>
                    <td>{studentClass(c)}</td>
                    <td>{c.teacherName || "-"}</td>
                    <td>{faNumber(c.studentCount)}</td>
                    <td>
                      <div className="row-actions">
                        <button className="mini-btn" title="مدیریت دانش‌آموزان" onClick={() => setManaging(c)}>
                          <Users size={16} />
                        </button>
                        <button
                          className="mini-btn danger"
                          title="حذف کلاس"
                          onClick={() => {
                            setDeleteError(null);
                            setRemoving(c);
                          }}
                        >
                          <Trash2 size={16} />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </section>

      {creating && (
        <TeachingClassModal
          teachers={teachers.data ?? []}
          lessons={lessons.data ?? []}
          onClose={() => setCreating(false)}
          onCreated={reload}
        />
      )}

      {managing && (
        <ClassStudentsModal teachingClass={managing} onClose={() => setManaging(null)} onChanged={reload} />
      )}

      {removing && (
        <ConfirmModal
          title="حذف کلاس"
          text={`کلاس «${removing.className}» (${removing.lessonName}) حذف شود؟`}
          confirmLabel="حذف کلاس"
          busy={deleting}
          error={deleteError}
          onConfirm={confirmDelete}
          onClose={() => setRemoving(null)}
        />
      )}
    </>
  );
}
