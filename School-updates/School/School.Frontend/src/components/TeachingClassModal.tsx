import { useEffect, useMemo, useRef, useState } from "react";
import { BookOpen, GraduationCap, LayoutList, UserCog, X } from "lucide-react";
import {
  createTeachingClass,
  SELECTION_ALL,
  SELECTION_CODES,
  SELECTION_NONE,
  type LessonApi,
  type TeacherApi
} from "../api/services";
import { parseStudentCodes, studentClass } from "../utils/format";

type Props = {
  teachers: TeacherApi[];
  lessons: LessonApi[];
  onClose: () => void;
  onCreated: () => void;
};

type Errors = Partial<Record<"name" | "teacher" | "lesson" | "codes", string>>;

const CHOICES = [
  { value: SELECTION_ALL, title: "همه‌ی دانش‌آموزان", hint: "همه‌ی هم‌پایه و هم‌رشته‌ی درس انتخاب‌شده" },
  { value: SELECTION_CODES, title: "فقط کدهای مشخص", hint: "فقط دانش‌آموزانی که کدشان را وارد می‌کنید" },
  { value: SELECTION_NONE, title: "بدون دانش‌آموز", hint: "بعداً از «مدیریت دانش‌آموزان» اضافه می‌کنم" }
];

export default function TeachingClassModal({ teachers, lessons, onClose, onCreated }: Props) {
  const [name, setName] = useState("");
  const [teacherId, setTeacherId] = useState("");
  const [lessonId, setLessonId] = useState("");
  const [selection, setSelection] = useState(SELECTION_ALL);
  const [codesText, setCodesText] = useState("");
  const [errors, setErrors] = useState<Errors>({});
  const [serverError, setServerError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);
  const nameRef = useRef<HTMLInputElement>(null);

  const parsed = useMemo(() => parseStudentCodes(codesText), [codesText]);
  const lesson = lessons.find((l) => String(l.id) === lessonId);

  useEffect(() => {
    nameRef.current?.focus();
  }, []);

  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      if (e.key === "Escape" && !saving) onClose();
    };
    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, [onClose, saving]);

  const validate = (): Errors => {
    const e: Errors = {};
    const clean = name.replace(/\s+/g, " ").trim();

    if (!clean) e.name = "نام کلاس را وارد کنید.";
    else if (clean.length < 2 || clean.length > 100) e.name = "نام کلاس باید بین ۲ تا ۱۰۰ حرف باشد.";
    if (!teacherId) e.teacher = "معلم را انتخاب کنید.";
    if (!lessonId) e.lesson = "درس را انتخاب کنید.";

    if (selection === SELECTION_CODES) {
      if (parsed.codes.length === 0) e.codes = "حداقل یک کد دانش‌آموزی ۶ رقمی وارد کنید.";
      else if (parsed.invalid.length > 0) e.codes = `کد نامعتبر: ${parsed.invalid.slice(0, 5).join("، ")}`;
    }
    return e;
  };

  const submit = async () => {
    if (saving) return;
    setServerError(null);

    const found = validate();
    setErrors(found);
    if (Object.keys(found).length > 0) return;

    setSaving(true);
    try {
      await createTeachingClass({
        className: name.replace(/\s+/g, " ").trim(),
        teacherId: Number(teacherId),
        lessonId: Number(lessonId),
        studentSelection: selection,
        studentCodes: selection === SELECTION_CODES ? parsed.codes : []
      });
      onCreated();
      onClose();
    } catch (err) {
      setServerError(err instanceof Error ? err.message : "ایجاد کلاس ناموفق بود.");
    } finally {
      setSaving(false);
    }
  };

  return (
    <div
      className="modal-backdrop"
      onMouseDown={(e) => {
        if (e.target === e.currentTarget && !saving) onClose();
      }}
    >
      <form
        className="modal modal-lg"
        role="dialog"
        aria-modal="true"
        aria-labelledby="teaching-class-title"
        noValidate
        onSubmit={(e) => {
          e.preventDefault();
          void submit();
        }}
      >
        <div className="modal-head">
          <div className="modal-icon"><LayoutList size={22} /></div>
          <div>
            <h3 id="teaching-class-title">ایجاد کلاس درسی</h3>
            <p>کلاس را به یک معلم اختصاص دهید و دانش‌آموزانش را مشخص کنید</p>
          </div>
          <button type="button" className="icon-btn" onClick={onClose} disabled={saving} aria-label="بستن">
            <X size={18} />
          </button>
        </div>

        <div className="modal-body">
          <label className={`modal-field modal-full${errors.name ? " invalid" : ""}`}>
            نام کلاس
            <div>
              <GraduationCap size={18} />
              <input
                ref={nameRef}
                placeholder="مثلاً ریاضی ۱ - دهم شبکه (گروه الف)"
                value={name}
                maxLength={100}
                onChange={(e) => setName(e.target.value)}
              />
            </div>
            {errors.name && <small className="err">{errors.name}</small>}
          </label>

          <label className={`modal-field${errors.teacher ? " invalid" : ""}`}>
            معلم
            <div>
              <UserCog size={18} />
              <select value={teacherId} onChange={(e) => setTeacherId(e.target.value)}>
                <option value="">{teachers.length ? "انتخاب معلم" : "هنوز معلمی ثبت نشده"}</option>
                {teachers.map((t) => <option key={t.id} value={t.id}>{t.userName ?? `معلم ${t.id}`}</option>)}
              </select>
            </div>
            {errors.teacher && <small className="err">{errors.teacher}</small>}
          </label>

          <label className={`modal-field${errors.lesson ? " invalid" : ""}`}>
            درس
            <div>
              <BookOpen size={18} />
              <select value={lessonId} onChange={(e) => setLessonId(e.target.value)}>
                <option value="">{lessons.length ? "انتخاب درس" : "هنوز درسی ثبت نشده"}</option>
                {lessons.map((l) => <option key={l.id} value={l.id}>{l.lessonName} — {studentClass(l)}</option>)}
              </select>
            </div>
            {errors.lesson && <small className="err">{errors.lesson}</small>}
          </label>

          <div className="modal-field modal-full">
            دانش‌آموزان کلاس
            <div className="choice-group">
              {CHOICES.map((c) => (
                <button
                  type="button"
                  key={c.value}
                  className={`choice${selection === c.value ? " active" : ""}`}
                  onClick={() => setSelection(c.value)}
                >
                  <strong>{c.title}</strong>
                  <small>{c.hint}</small>
                </button>
              ))}
            </div>
            {selection === SELECTION_ALL && lesson && (
              <small className="hint">همه‌ی دانش‌آموزان «{studentClass(lesson)}» به کلاس اضافه می‌شوند.</small>
            )}
          </div>

          {selection === SELECTION_CODES && (
            <label className={`modal-field modal-full${errors.codes ? " invalid" : ""}`}>
              کد دانش‌آموزی‌ها (۶ رقمی)
              <textarea
                className="codes-area"
                rows={4}
                placeholder="هر کد را با فاصله، ویرگول یا خط جدید جدا کنید؛ مثلاً 402315 402316 402317"
                value={codesText}
                onChange={(e) => setCodesText(e.target.value)}
              />
              <small className={errors.codes || parsed.invalid.length ? "err" : "hint"}>
                {errors.codes ?? `${parsed.codes.length} کد معتبر${parsed.invalid.length ? ` — ${parsed.invalid.length} کد نامعتبر` : ""}`}
              </small>
            </label>
          )}

          {serverError && <div className="form-error modal-full" role="alert">{serverError}</div>}
        </div>

        <div className="modal-foot">
          <button type="submit" className="primary-btn" disabled={saving}>
            {saving ? "در حال ایجاد..." : "ایجاد کلاس"}
          </button>
          <button type="button" className="secondary-btn" onClick={onClose} disabled={saving}>انصراف</button>
        </div>
      </form>
    </div>
  );
}
