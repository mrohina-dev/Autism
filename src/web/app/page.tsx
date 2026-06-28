import {
  Activity,
  BrainCircuit,
  CalendarDays,
  CheckCircle2,
  ClipboardList,
  MessageSquareText,
  Search,
  ShieldCheck,
  Stethoscope,
  Users
} from "lucide-react";
import { MetricCard } from "@/components/MetricCard";

const tasks = [
  "ثبت مشاهده رفتاری امروز",
  "مرور تمرین ارتباط چشمی",
  "تکمیل فرم پیگیری هفتگی"
];

const patients = [
  { name: "آرمان", status: "نیازمند بازبینی برنامه", score: "72%" },
  { name: "نیلا", status: "جلسه امروز ساعت ۱۵:۳۰", score: "64%" },
  { name: "رها", status: "تمرین خانگی تکمیل شده", score: "81%" }
];

const navItems = [
  { label: "داشبورد", icon: Activity },
  { label: "پرونده‌ها", icon: ClipboardList },
  { label: "نوبت‌ها", icon: CalendarDays },
  { label: "درمانگران", icon: Stethoscope },
  { label: "AI Assistant", icon: MessageSquareText },
  { label: "امنیت", icon: ShieldCheck }
];

export default function Home() {
  return (
    <main className="min-h-screen bg-surface">
      <div className="grid min-h-screen grid-cols-1 lg:grid-cols-[260px_1fr]">
        <aside className="border-l border-slate-200 bg-panel px-5 py-6">
          <div className="flex items-center gap-3">
            <div className="flex h-10 w-10 items-center justify-center rounded-ui bg-primary text-white">
              <BrainCircuit aria-hidden size={22} />
            </div>
            <div>
              <h1 className="text-lg font-semibold text-ink">Autisem</h1>
              <p className="text-sm text-slate-600">Clinical AI SaaS</p>
            </div>
          </div>

          <nav className="mt-8 space-y-1" aria-label="ناوبری اصلی">
            {navItems.map(({ label, icon: Icon }) => (
              <button
                key={label}
                className="flex w-full items-center gap-3 rounded-ui px-3 py-2 text-right text-sm text-slate-700 hover:bg-slate-100"
                type="button"
                title={label}
              >
                <Icon aria-hidden size={18} />
                <span>{label}</span>
              </button>
            ))}
          </nav>
        </aside>

        <section className="px-5 py-6 md:px-8">
          <header className="flex flex-col gap-4 border-b border-slate-200 pb-5 md:flex-row md:items-center md:justify-between">
            <div>
              <p className="text-sm text-slate-600">مرکز تخصصی رشد و ارتباط</p>
              <h2 className="mt-1 text-2xl font-semibold text-ink">داشبورد مراقبت هوشمند</h2>
            </div>
            <div className="flex items-center gap-2 rounded-ui border border-slate-200 bg-panel px-3 py-2">
              <Search aria-hidden size={18} className="text-slate-500" />
              <input
                className="w-64 max-w-full border-0 bg-transparent text-sm outline-none"
                placeholder="جستجوی پرونده، تمرین یا گزارش"
                aria-label="جستجو"
              />
            </div>
          </header>

          <div className="mt-6 grid gap-4 md:grid-cols-2 xl:grid-cols-4">
            <MetricCard label="پرونده‌های فعال" value="۱۲۸" detail="۱۴ پرونده نیازمند پیگیری" />
            <MetricCard label="تکمیل تمرین خانگی" value="۷۶٪" detail="رشد ۹٪ نسبت به هفته قبل" />
            <MetricCard label="نوبت‌های امروز" value="۲۴" detail="۳ جلسه آنلاین" />
            <MetricCard label="هشدارهای AI" value="۸" detail="همه نیازمند تایید درمانگر" />
          </div>

          <div className="mt-6 grid gap-5 xl:grid-cols-[1.1fr_0.9fr]">
            <section className="rounded-ui border border-slate-200 bg-panel p-5 shadow-sm">
              <div className="flex items-center justify-between gap-3">
                <div>
                  <h3 className="text-lg font-semibold text-ink">نمای درمانگر</h3>
                  <p className="text-sm text-slate-600">اولویت‌بندی مراجعین بر اساس روند و ریسک</p>
                </div>
                <button className="rounded-ui bg-primary px-3 py-2 text-sm font-medium text-white" type="button">
                  گزارش جدید
                </button>
              </div>

              <div className="mt-5 divide-y divide-slate-200">
                {patients.map((patient) => (
                  <div key={patient.name} className="grid gap-3 py-4 md:grid-cols-[1fr_160px] md:items-center">
                    <div>
                      <p className="font-medium text-ink">{patient.name}</p>
                      <p className="mt-1 text-sm text-slate-600">{patient.status}</p>
                    </div>
                    <div className="flex items-center gap-3">
                      <div className="h-2 flex-1 rounded-full bg-slate-100">
                        <div className="h-2 rounded-full bg-success" style={{ width: patient.score }} />
                      </div>
                      <span className="w-10 text-sm font-medium text-ink">{patient.score}</span>
                    </div>
                  </div>
                ))}
              </div>
            </section>

            <section className="rounded-ui border border-slate-200 bg-panel p-5 shadow-sm">
              <div className="flex items-center gap-3">
                <MessageSquareText aria-hidden className="text-secondary" size={22} />
                <div>
                  <h3 className="text-lg font-semibold text-ink">AI Assistant</h3>
                  <p className="text-sm text-slate-600">پاسخ‌ها آموزشی هستند و برای تصمیم درمانی تایید متخصص لازم است.</p>
                </div>
              </div>

              <div className="mt-5 rounded-ui bg-slate-50 p-4 text-sm leading-7 text-slate-700">
                برای کاهش اضطراب هنگام تغییر فعالیت، یک برنامه دیداری ساده و هشدار ملایم پنج دقیقه قبل از جابه‌جایی پیشنهاد می‌شود.
              </div>

              <div className="mt-4 flex gap-2">
                <input
                  className="min-w-0 flex-1 rounded-ui border border-slate-200 px-3 py-2 text-sm"
                  placeholder="سوال والد یا درمانگر"
                  aria-label="پیام برای دستیار هوشمند"
                />
                <button className="rounded-ui bg-secondary px-3 py-2 text-sm font-medium text-white" type="button">
                  ارسال
                </button>
              </div>
            </section>
          </div>

          <section className="mt-6 rounded-ui border border-slate-200 bg-panel p-5 shadow-sm">
            <div className="flex items-center gap-3">
              <Users aria-hidden className="text-primary" size={22} />
              <div>
                <h3 className="text-lg font-semibold text-ink">برنامه امروز خانواده</h3>
                <p className="text-sm text-slate-600">کارهای کوتاه، قابل پیش‌بینی و قابل پیگیری</p>
              </div>
            </div>
            <div className="mt-4 grid gap-3 md:grid-cols-3">
              {tasks.map((task) => (
                <div key={task} className="flex items-center gap-3 rounded-ui border border-slate-200 p-3">
                  <CheckCircle2 aria-hidden className="text-success" size={20} />
                  <span className="text-sm text-ink">{task}</span>
                </div>
              ))}
            </div>
          </section>
        </section>
      </div>
    </main>
  );
}
