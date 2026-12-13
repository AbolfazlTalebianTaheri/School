import { useEffect, useMemo, useRef, useState } from "react";
import { CalendarRange, Tag, X } from "lucide-react";
import JalaliDatePicker from "./JalaliDatePicker";
import { createAcademicYear, type AcademicYearApi } from "../api/services";
import { faDigits, formatJalali, isoToJalali, jalaliToday, monthDays } from "../utils/jalali";

type Props = {
  existing: AcademicYearApi[];
  onClose: () => void;
  onSaved: () => void;
};

/** پیشنهاد پیش‌فرض: ۱ مهر تا ۳۱ شهریور سال بعد (سال تحصیلی بعدی) */
function defaultRange() {
  const t = jalaliToday();
  const startYear = t.m >= 7 ? t.y + 1 : t.y;
  const endDays = monthDays(startYear + 1, 6);
  return { start: monthDays(startYear, 7)[0], end: endDays[endDays.length - 1] };
}

const suggestTitle = (startIso: string, endIso: string) =>
  `${faDigits(isoToJalali(startIso).y)} - ${faDigits(isoToJalali(endIso).y)}`;

export default function AcademicYearModal({ existing, onClose, onSaved }: Props) {
  const initial = useMemo(defaultRange, []);
  const [start, setStart] = useState(initial.start);
  const [end, setEnd] = useState(initial.end);
  const [title, setTitle] = useState(() => suggestTitle(initial.start, initial.end));
  const [titleTouched, setTitleTouched] = useState(false);
  const [makeCurrent, setMakeCurrent] = useState(existing.length === 0);
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);
  const titleRef = useRef<HTMLInputElement>(null);

  useEffect(() => {
    titleRef.current?.focus();
  }, []);

  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      if (e.key === "Escape" && !saving) onClose();
    };
    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, [onClose, saving]);

  const changeStart = (iso: string) => {
    setStart(iso);
    if (!titleTouched) setTitle(suggestTitle(iso, end));
  };
  const changeEnd = (iso: string) => {
    setEnd(iso);
    if (!titleTouched) setTitle(suggestTitle(start, iso));
  };

  const submit = async () => {
    if (saving) return;
    setError(null);

    const clean = title.trim();
    if (clean.length < 3 || clean.length > 20) return setError("عنوان سال تحصیلی باید بین ۳ تا ۲۰ حرف باشد.");
    if (end <= start) return setError("تاریخ پایان باید بعد از تاریخ شروع باشد.");

    const clash = existing.find((y) => start <= y.endDate && end >= y.startDate);
    if (clash) return setError(`بازه‌ی این سال با «${clash.title}» (${formatJalali(clash.startDate)} تا ${formatJalali(clash.endDate)}) هم‌پوشانی دارد.`);
    if (existing.some((y) => y.title === clean)) return setError("سال تحصیلی با این عنوان قبلاً ثبت شده است.");

    setSaving(true);
    try {
      await createAcademicYear({ title: clean, startDate: start, endDate: end, makeCurrent });
      onSaved();
      onClose();
    } catch (err) {
      setError(err instanceof Error ? err.message : "ثبت سال تحصیلی ناموفق بود.");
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
        className="modal"
        role="dialog"
        aria-modal="true"
        aria-labelledby="year-title"
        noValidate
        onSubmit={(e) => {
          e.preventDefault();
          void submit();
        }}
      >
        <div className="modal-head">
          <div className="modal-icon"><CalendarRange size={22} /></div>
          <div>
            <h3 id="year-title">افزودن سال تحصیلی</h3>
            <p>عنوان و بازه‌ی تاریخ سال تحصیلی جدید</p>
          </div>
          <button type="button" className="icon-btn" onClick={onClose} disabled={saving} aria-label="بستن">
            <X size={18} />
          </button>
        </div>

        <div className="modal-body">
          <label className="modal-field modal-full">
            عنوان سال تحصیلی
            <div>
              <Tag size={18} />
              <input
                ref={titleRef}
                value={title}
                maxLength={20}
                placeholder="مثلاً ۱۴۰۶ - ۱۴۰۷"
                onChange={(e) => {
                  setTitle(e.target.value);
                  setTitleTouched(true);
                }}
              />
            </div>
          </label>

          <div className="modal-field">
            تاریخ شروع
            <JalaliDatePicker value={start} onChange={changeStart} yearsAhead={4} />
          </div>
          <div className="modal-field">
            تاریخ پایان
            <JalaliDatePicker value={end} onChange={changeEnd} yearsAhead={5} />
          </div>

          <label className="modal-check modal-full">
            <input type="checkbox" checked={makeCurrent} onChange={(e) => setMakeCurrent(e.target.checked)} />
            این سال، سال تحصیلی جاری شود
          </label>

          {error && <div className="form-error modal-full" role="alert">{error}</div>}
        </div>

        <div className="modal-foot">
          <button type="submit" className="primary-btn" disabled={saving}>{saving ? "در حال ثبت..." : "ثبت سال تحصیلی"}</button>
          <button type="button" className="secondary-btn" onClick={onClose} disabled={saving}>انصراف</button>
        </div>
      </form>
    </div>
  );
}
