import { useMemo, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { ArrowRight, CheckCheck, Save } from "lucide-react";
import PageHeader from "../components/PageHeader";
import JalaliDatePicker from "../components/JalaliDatePicker";
import {
  CLASS_ABSENT,
  CLASS_LATE,
  CLASS_PRESENT,
  getClassAttendance,
  saveClassAttendance,
  type ClassAttendanceItem,
  type ClassAttendanceRow
} from "../api/services";
import { useAsync } from "../api/useAsync";
import { faNumber, todayIso, toLatinDigits } from "../utils/format";

type Edit = { status: number; minutes: string };

const STATUS_BUTTONS = [
  { value: CLASS_PRESENT, label: "حاضر", tone: "ok" },
  { value: CLASS_LATE, label: "تاخیر", tone: "warn" },
  { value: CLASS_ABSENT, label: "غایب", tone: "bad" }
] as const;

export default function ClassAttendancePage() {
  const navigate = useNavigate();
  const classId = Number(useParams().id);

  const [date, setDate] = useState(todayIso());
  const [version, setVersion] = useState(0);
  const sheet = useAsync(() => getClassAttendance(classId, date), [classId, date, version]);

  const [edits, setEdits] = useState<Record<number, Edit>>({});
  const [saving, setSaving] = useState(false);
  const [message, setMessage] = useState<{ text: string; error: boolean } | null>(null);

  const rows = sheet.data?.rows ?? [];

  /** مقدار فعلی هر دانش‌آموز: ویرایش‌نشده = مقدار ذخیره‌شده در سرور */
  const effective = (row: ClassAttendanceRow): { status: number | null; minutes: string } => {
    const edit = edits[row.studentId];
    if (edit) return edit;
    return { status: row.status, minutes: row.delayMinutes ? String(row.delayMinutes) : "" };
  };

  const counts = useMemo(() => {
    const c = { present: 0, late: 0, absent: 0, unmarked: 0 };
    rows.forEach((r) => {
      const status = (edits[r.studentId]?.status ?? r.status);
      if (status === CLASS_PRESENT) c.present++;
      else if (status === CLASS_LATE) c.late++;
      else if (status === CLASS_ABSENT) c.absent++;
      else c.unmarked++;
    });
    return c;
  }, [rows, edits]);

  const touch = () => setMessage(null);

  const setStatus = (row: ClassAttendanceRow, status: number) => {
    touch();
    setEdits((prev) => {
      const next = { ...prev };
      const current = effective(row);
      const minutes = status === CLASS_LATE ? current.minutes : "";
      if (row.status === status && status !== CLASS_LATE) delete next[row.studentId]; // برگشت به مقدار ذخیره‌شده
      else next[row.studentId] = { status, minutes };
      return next;
    });
  };

  const setMinutes = (row: ClassAttendanceRow, text: string) => {
    touch();
    const minutes = toLatinDigits(text).replace(/\D/g, "").slice(0, 3);
    setEdits((prev) => ({ ...prev, [row.studentId]: { status: CLASS_LATE, minutes } }));
  };

  const markAllPresent = () => {
    touch();
    setEdits(() => {
      const next: Record<number, Edit> = {};
      rows.forEach((r) => {
        if (r.status !== CLASS_PRESENT) next[r.studentId] = { status: CLASS_PRESENT, minutes: "" };
      });
      return next;
    });
  };

  const changeDate = (iso: string) => {
    setDate(iso);
    setEdits({});
    setMessage(null);
  };

  const dirty = Object.keys(edits).length > 0;

  const save = async () => {
    if (saving || !dirty) return;

    const items: ClassAttendanceItem[] = [];
    const incomplete: string[] = [];

    rows.forEach((r) => {
      const e = effective(r);
      if (e.status === null) return;
      if (e.status === CLASS_LATE) {
        const minutes = Number(e.minutes);
        if (!(minutes >= 1 && minutes <= 240)) {
          incomplete.push(`${r.firstName} ${r.lastName}`);
          return;
        }
        items.push({ studentId: r.studentId, status: e.status, delayMinutes: minutes });
      } else {
        items.push({ studentId: r.studentId, status: e.status });
      }
    });

    if (incomplete.length > 0) {
      setMessage({
        text: `برای «${incomplete[0]}»${incomplete.length > 1 ? ` و ${incomplete.length - 1} نفر دیگر` : ""} دقیقه‌ی تاخیر (۱ تا ۲۴۰) را وارد کنید.`,
        error: true
      });
      return;
    }
    if (items.length === 0) {
      setMessage({ text: "برای حداقل یک دانش‌آموز وضعیت را انتخاب کنید.", error: true });
      return;
    }

    setSaving(true);
    setMessage(null);
    try {
      await saveClassAttendance(classId, date, items);
      setEdits({});
      setVersion((v) => v + 1);
      setMessage({ text: "حضور و غیاب کلاس با موفقیت ذخیره شد.", error: false });
    } catch (err) {
      setMessage({ text: err instanceof Error ? err.message : "ذخیره ناموفق بود.", error: true });
    } finally {
      setSaving(false);
    }
  };

  return (
    <>
      <PageHeader
        title={sheet.data ? `حضور و غیاب — ${sheet.data.className}` : "ثبت حضور و غیاب کلاس"}
        subtitle={sheet.data ? `درس ${sheet.data.lessonName}` : "لیست دانش‌آموزان کلاس"}
        action={
          <button className="secondary-btn" onClick={() => navigate("/my-classes")}>
            <ArrowRight size={18} /> کلاس‌های من
          </button>
        }
      />

      <section className="panel roster-panel">
        <div className="roster-toolbar">
          <JalaliDatePicker value={date} max={todayIso()} onChange={changeDate} />
          <div className="roster-counts">
            <span className="count ok">حاضر {faNumber(counts.present)}</span>
            <span className="count warn">تاخیر {faNumber(counts.late)}</span>
            <span className="count bad">غایب {faNumber(counts.absent)}</span>
            <span className="count">ثبت‌نشده {faNumber(counts.unmarked)}</span>
          </div>
          <button className="secondary-btn" onClick={markAllPresent} disabled={rows.length === 0 || saving}>
            <CheckCheck size={18} /> همه حاضر
          </button>
        </div>

        {message && (
          <div className="roster-message">
            <div className={message.error ? "form-error" : "form-success"} role="alert">{message.text}</div>
          </div>
        )}

        <div className="class-roster">
          {sheet.loading ? (
            <div className="table-state">در حال بارگذاری...</div>
          ) : sheet.error ? (
            <div className="table-state error">{sheet.error}</div>
          ) : rows.length === 0 ? (
            <div className="table-state">هنوز دانش‌آموزی به این کلاس اضافه نشده است. از مدیر بخواهید دانش‌آموزان را اضافه کند.</div>
          ) : (
            rows.map((r, i) => {
              const e = effective(r);
              return (
                <div className="roster-row" key={r.studentId}>
                  <div className="roster-who">
                    <span className="roster-no">{faNumber(i + 1)}</span>
                    <div className="tiny-avatar">{r.lastName[0] ?? r.firstName[0]}</div>
                    <div>
                      <strong>{r.firstName} {r.lastName}</strong>
                      <small>کد دانش‌آموزی: {r.studentCode}</small>
                    </div>
                  </div>

                  <div className="roster-seg">
                    {STATUS_BUTTONS.map((b) => (
                      <button
                        key={b.value}
                        type="button"
                        className={`seg ${b.tone}${e.status === b.value ? " active" : ""}`}
                        onClick={() => setStatus(r, b.value)}
                      >
                        {b.label}
                      </button>
                    ))}
                  </div>

                  {e.status === CLASS_LATE ? (
                    <input
                      className="roster-minutes"
                      inputMode="numeric"
                      placeholder="دقیقه تاخیر"
                      value={e.minutes}
                      onChange={(ev) => setMinutes(r, ev.target.value)}
                      aria-label="دقیقه تاخیر"
                    />
                  ) : (
                    <span className="roster-minutes-spacer" />
                  )}
                </div>
              );
            })
          )}
        </div>
      </section>

      <div className="roster-savebar">
        <span>
          {dirty ? `${faNumber(Object.keys(edits).length)} تغییر ذخیره‌نشده` : "همه‌ی تغییرات ذخیره شده است"}
        </span>
        <button className="primary-btn compact" onClick={save} disabled={saving || !dirty}>
          <Save size={18} /> {saving ? "در حال ذخیره..." : "ذخیره حضور و غیاب"}
        </button>
      </div>
    </>
  );
}
