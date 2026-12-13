import { useEffect, useState } from "react";
import { CheckCircle2, Trash2, UserPlus, Users, X } from "lucide-react";
import {
  addStudentsToClass,
  getClassStudents,
  removeStudentFromClass,
  SELECTION_ALL,
  SELECTION_CODES,
  type TeachingClassApi
} from "../api/services";
import { useAsync } from "../api/useAsync";
import { parseStudentCodes, studentClass } from "../utils/format";

type Props = {
  teachingClass: TeachingClassApi;
  onClose: () => void;
  /** بعد از هر تغییر، لیست کلاس‌ها دوباره خوانده شود (تعداد دانش‌آموزان) */
  onChanged: () => void;
};

export default function ClassStudentsModal({ teachingClass, onClose, onChanged }: Props) {
  const [version, setVersion] = useState(0);
  const students = useAsync(() => getClassStudents(teachingClass.id), [version]);

  const [codesText, setCodesText] = useState("");
  const [busy, setBusy] = useState(false);
  const [message, setMessage] = useState<{ text: string; error: boolean } | null>(null);

  const parsed = parseStudentCodes(codesText);
  const list = students.data ?? [];

  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      if (e.key === "Escape" && !busy) onClose();
    };
    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, [busy, onClose]);

  const run = async (action: () => Promise<string>) => {
    if (busy) return;
    setBusy(true);
    setMessage(null);
    try {
      const text = await action();
      setMessage({ text, error: false });
      setVersion((v) => v + 1);
      onChanged();
    } catch (err) {
      setMessage({ text: err instanceof Error ? err.message : "عملیات ناموفق بود.", error: true });
    } finally {
      setBusy(false);
    }
  };

  const addByCodes = () => {
    if (parsed.codes.length === 0) {
      setMessage({ text: "حداقل یک کد دانش‌آموزی ۶ رقمی وارد کنید.", error: true });
      return;
    }
    if (parsed.invalid.length > 0) {
      setMessage({ text: `کد نامعتبر: ${parsed.invalid.slice(0, 5).join("، ")}`, error: true });
      return;
    }
    void run(async () => {
      const added = await addStudentsToClass(teachingClass.id, SELECTION_CODES, parsed.codes);
      setCodesText("");
      return added > 0 ? `${added} دانش‌آموز اضافه شد.` : "همه‌ی این دانش‌آموزان قبلاً عضو کلاس بودند.";
    });
  };

  const addAll = () =>
    void run(async () => {
      const added = await addStudentsToClass(teachingClass.id, SELECTION_ALL, []);
      return added > 0 ? `${added} دانش‌آموز اضافه شد.` : "همه‌ی دانش‌آموزان این پایه قبلاً عضو کلاس بودند.";
    });

  const remove = (studentId: number) =>
    void run(async () => {
      await removeStudentFromClass(teachingClass.id, studentId);
      return "دانش‌آموز از کلاس حذف شد.";
    });

  return (
    <div
      className="modal-backdrop"
      onMouseDown={(e) => {
        if (e.target === e.currentTarget && !busy) onClose();
      }}
    >
      <div className="modal modal-lg" role="dialog" aria-modal="true" aria-labelledby="class-students-title">
        <div className="modal-head">
          <div className="modal-icon"><Users size={22} /></div>
          <div>
            <h3 id="class-students-title">دانش‌آموزان «{teachingClass.className}»</h3>
            <p>{teachingClass.lessonName} — {studentClass(teachingClass)}</p>
          </div>
          <button type="button" className="icon-btn" onClick={onClose} disabled={busy} aria-label="بستن">
            <X size={18} />
          </button>
        </div>

        <div className="modal-body one-col">
          <div className="modal-field">
            افزودن با کد دانش‌آموزی
            <textarea
              className="codes-area"
              rows={3}
              placeholder="کدهای ۶ رقمی را با فاصله، ویرگول یا خط جدید جدا کنید"
              value={codesText}
              onChange={(e) => setCodesText(e.target.value)}
            />
            <small className={parsed.invalid.length ? "err" : "hint"}>
              {parsed.codes.length} کد معتبر{parsed.invalid.length ? ` — ${parsed.invalid.length} کد نامعتبر` : ""}
            </small>
          </div>

          <div className="modal-actions-row">
            <button type="button" className="primary-btn compact" onClick={addByCodes} disabled={busy}>
              <UserPlus size={18} /> افزودن کدها
            </button>
            <button type="button" className="secondary-btn" onClick={addAll} disabled={busy}>
              افزودن همه‌ی دانش‌آموزان این پایه
            </button>
          </div>

          {message && (
            <div className={`${message.error ? "form-error" : "form-success"} modal-added`} role="alert">
              {!message.error && <CheckCircle2 size={16} />}
              <span>{message.text}</span>
            </div>
          )}

          <div className="roster-title">
            <strong>اعضای کلاس</strong>
            <span>{students.loading ? "..." : `${list.length} دانش‌آموز`}</span>
          </div>

          <div className="member-list">
            {students.loading ? (
              <div className="table-state">در حال بارگذاری...</div>
            ) : students.error ? (
              <div className="table-state error">{students.error}</div>
            ) : list.length === 0 ? (
              <div className="table-state">هنوز دانش‌آموزی به این کلاس اضافه نشده است</div>
            ) : (
              list.map((s) => (
                <div className="member-row" key={s.studentId}>
                  <div className="tiny-avatar">{s.lastName[0] ?? s.firstName[0]}</div>
                  <div className="member-name">
                    <strong>{s.firstName} {s.lastName}</strong>
                    <small>کد دانش‌آموزی: {s.studentCode}</small>
                  </div>
                  <button
                    className="mini-btn danger"
                    title="حذف از کلاس"
                    onClick={() => remove(s.studentId)}
                    disabled={busy}
                  >
                    <Trash2 size={16} />
                  </button>
                </div>
              ))
            )}
          </div>
        </div>

        <div className="modal-foot">
          <button type="button" className="secondary-btn" onClick={onClose} disabled={busy}>بستن</button>
        </div>
      </div>
    </div>
  );
}
