import { useState } from "react";
import { Check, Plus, Trash2 } from "lucide-react";
import PageHeader from "../components/PageHeader";
import TableState from "../components/TableState";
import AcademicYearModal from "../components/AcademicYearModal";
import ConfirmModal from "../components/ConfirmModal";
import {
  deleteAcademicYear,
  getAcademicYears,
  setCurrentAcademicYear,
  type AcademicYearApi
} from "../api/services";
import { useAsync } from "../api/useAsync";
import { todayIso } from "../utils/format";
import { formatJalali } from "../utils/jalali";

function yearState(y: AcademicYearApi, today: string): { label: string; cls: string } {
  if (y.isCurrent) return { label: "جاری", cls: "ok" };
  if (y.endDate < today) return { label: "پایان‌یافته", cls: "" };
  if (y.startDate > today) return { label: "آینده", cls: "warn" };
  return { label: "غیرجاری", cls: "warn" };
}

export default function AcademicYearsPage() {
  const [version, setVersion] = useState(0);
  const years = useAsync(getAcademicYears, [version]);
  const [adding, setAdding] = useState(false);
  const [removing, setRemoving] = useState<AcademicYearApi | null>(null);
  const [busy, setBusy] = useState(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const today = todayIso();

  const reload = () => setVersion((v) => v + 1);

  const makeCurrent = async (year: AcademicYearApi) => {
    setActionError(null);
    try {
      await setCurrentAcademicYear(year.id);
      reload();
    } catch (err) {
      setActionError(err instanceof Error ? err.message : "تغییر سال جاری ناموفق بود.");
    }
  };

  const confirmDelete = async () => {
    if (!removing || busy) return;
    setBusy(true);
    setActionError(null);
    try {
      await deleteAcademicYear(removing.id);
      setRemoving(null);
      reload();
    } catch (err) {
      setActionError(err instanceof Error ? err.message : "حذف سال تحصیلی ناموفق بود.");
    } finally {
      setBusy(false);
    }
  };

  return (
    <>
      <PageHeader
        title="سال تحصیلی"
        subtitle="افزودن سال تحصیلی جدید و تعیین سال جاری"
        action={<button className="primary-btn compact" onClick={() => setAdding(true)}><Plus size={18} /> افزودن سال تحصیلی</button>}
      />

      {actionError && !removing && (
        <div className="form-error" role="alert" style={{ marginBottom: 14 }}>{actionError}</div>
      )}

      <section className="panel">
        <div className="table-wrap">
          <table>
            <thead><tr><th>#</th><th>عنوان</th><th>تاریخ شروع</th><th>تاریخ پایان</th><th>وضعیت</th><th>عملیات</th></tr></thead>
            <tbody>
              {years.loading ? (
                <TableState cols={6} text="در حال بارگذاری..." />
              ) : years.error ? (
                <TableState cols={6} text={years.error} error />
              ) : (years.data ?? []).length === 0 ? (
                <TableState cols={6} text="هنوز سال تحصیلی ثبت نشده است. با «افزودن سال تحصیلی» شروع کنید." />
              ) : (
                (years.data ?? []).map((y, i) => {
                  const state = yearState(y, today);
                  return (
                    <tr key={y.id}>
                      <td>{i + 1}</td>
                      <td>{y.title}</td>
                      <td>{formatJalali(y.startDate)}</td>
                      <td>{formatJalali(y.endDate)}</td>
                      <td><span className={`status ${state.cls}`}>{state.label}</span></td>
                      <td>
                        {y.isCurrent ? (
                          "-"
                        ) : (
                          <div className="row-actions">
                            <button className="mini-btn" title="جاری کردن" onClick={() => void makeCurrent(y)}><Check size={16} /></button>
                            <button
                              className="mini-btn danger"
                              title="حذف"
                              onClick={() => {
                                setActionError(null);
                                setRemoving(y);
                              }}
                            >
                              <Trash2 size={16} />
                            </button>
                          </div>
                        )}
                      </td>
                    </tr>
                  );
                })
              )}
            </tbody>
          </table>
        </div>
      </section>

      {adding && <AcademicYearModal existing={years.data ?? []} onClose={() => setAdding(false)} onSaved={reload} />}

      {removing && (
        <ConfirmModal
          title="حذف سال تحصیلی"
          text={`سال تحصیلی «${removing.title}» حذف شود؟`}
          confirmLabel="حذف سال تحصیلی"
          busy={busy}
          error={actionError}
          onConfirm={confirmDelete}
          onClose={() => setRemoving(null)}
        />
      )}
    </>
  );
}
