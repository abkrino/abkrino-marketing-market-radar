// ============================================================================
// برنامج عبقرينو لأدوات التسويق وتحليل السوق (abkrino-marketing-market-radar.exe v1.0.0)
// Built by ABKRINO (Eng. Mahmoud Mansour — AI & Automation Solutions Architect)
// Architecture: 100% Offline-First ("بدون كارت فكة") • Eco-Lite Native WPF (.NET 4.x)
// License: MIT Open-Source License • https://www.abkrino.app/store.html
// ============================================================================
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

[assembly: AssemblyTitle("برنامج عبقرينو لأدوات التسويق وتحليل السوق")]
[assembly: AssemblyDescription("ABKRINO Free Offline-First Windows Desktop Suite (.EXE): Competitor Analysis, Market Segmentation, Value Proposition, Ad Unit Economics (CAC/LTV), Ansoff, OKRs & Pitch Brief.")]
[assembly: AssemblyCompany("ABKRINO")]
[assembly: AssemblyProduct("abkrino-marketing-market-radar")]
[assembly: AssemblyCopyright("Copyright © 2026 ABKRINO — MIT License")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace AbkrinoFreeSuite
{
    public class FieldDef
    {
        public string Key;
        public string Label;
        public string Type;
        public string DefaultVal;
        public FieldDef(string k, string l, string t, string d) { Key = k; Label = l; Type = t; DefaultVal = d; }
    }

    public class ToolDef
    {
        public string Id;
        public string Badge;
        public string TitleAr;
        public string TitleEn;
        public string HowToUse;
        public string WhenToUse;
        public string ExampleAr;
        public string CalcType;
        public FieldDef[] Fields;
        public string[] Steps;

        public ToolDef(string id, string badge, string titleAr, string titleEn, string how, string when, string ex, string calc, FieldDef[] fields, string[] steps)
        {
            Id = id; Badge = badge; TitleAr = titleAr; TitleEn = titleEn;
            HowToUse = how; WhenToUse = when; ExampleAr = ex; CalcType = calc;
            Fields = fields; Steps = steps;
        }
    }

    public class DiagnosticReport
    {
        public string ToolTitleAr;
        public string GeneratedAt;
        public List<string> Metrics = new List<string>();
        public string RootDiagnosis;
        public List<string> ActionSteps = new List<string>();
        public string HealthBadge;
        public string PlainSummaryForAbkrino;
    }

    public static class Palette
    {
        public static Brush Hex(string hex)
        {
            var b = (SolidColorBrush)(new BrushConverter().ConvertFromString(hex));
            b.Freeze();
            return b;
        }
        public static readonly Brush BgDeep = Hex("#06111A");
        public static readonly Brush BgSidebar = Hex("#081723");
        public static readonly Brush BgCard = Hex("#0C2030");
        public static readonly Brush BgCardElevated = Hex("#10293D");
        public static readonly Brush BgInput = Hex("#051018");
        public static readonly Brush BgReport = Hex("#081D2B");
        public static readonly Brush BorderSubtle = Hex("#1C384E");
        public static readonly Brush Accent = Hex("#38BDF8");
        public static readonly Brush AccentSoft = Hex("#0B2434");
        public static readonly Brush Teal = Hex("#2FD6BD");
        public static readonly Brush Amber = Hex("#F4A340");
        public static readonly Brush TextPrimary = Hex("#F1F7FB");
        public static readonly Brush TextSecondary = Hex("#9FB8C8");
        public static readonly Brush TextDark = Hex("#05121B");
    }

    public static class ReportCalculator
    {
        public static double ParseNum(string raw, double fallback)
        {
            if (string.IsNullOrWhiteSpace(raw)) return fallback;
            var sb = new StringBuilder();
            foreach (char c in raw)
            {
                if (c >= '٠' && c <= '٩') sb.Append((char)('0' + (c - '٠')));
                else if ((c >= '0' && c <= '9') || c == '.' || c == '-') sb.Append(c);
            }
            double v;
            if (double.TryParse(sb.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return v;
            return fallback;
        }

        public static string Fmt(double n)
        {
            return Math.Round(n).ToString("N0", CultureInfo.InvariantCulture);
        }

        public static DiagnosticReport Compute(ToolDef tool, Dictionary<string, string> inp)
        {
            var rep = new DiagnosticReport();
            rep.ToolTitleAr = tool.TitleAr;
            rep.GeneratedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            rep.ActionSteps.AddRange(tool.Steps);
            string ct = tool.CalcType;

            if (ct == "break_even")
            {
                double fc = Math.Max(100, ParseNum(Get(inp, "fixed_costs_egp"), 21000));
                double pr = Math.Max(5, ParseNum(Get(inp, "unit_price_egp"), 400));
                double uc = Math.Max(0, ParseNum(Get(inp, "unit_cost_egp"), 260));
                double margin = Math.Max(1, pr - uc);
                double marginPct = (margin / pr) * 100.0;
                int units = (int)Math.Ceiling(fc / margin);
                double rev = units * pr;
                double daily = units / 26.0;
                rep.HealthBadge = marginPct >= 30 ? "هامش ربح صحي وقابل للتوسع" : "هامش حساس يحتاج ضبط الهالك والتسعير";
                rep.Metrics.Add("هامش الربح الصافي في الفاتورة/القطعة: " + Fmt(margin) + " ج.م (" + marginPct.ToString("0.0") + "%)");
                rep.Metrics.Add("نقطة التعادل الشهرية لتغطية كل المصاريف: " + Fmt(units) + " فاتورة (مبيعات " + Fmt(rev) + " ج.م)");
                rep.Metrics.Add("التارجت اليومي الآمن (على 26 يوم عمل): " + daily.ToString("0.0") + " فاتورة يومياً");
                rep.RootDiagnosis = "أي فاتورة بعد الفاتورة رقم (" + Fmt(units) + ") في الشهر هي صافي ربح حلال يدخل خزنتك؛ وأي عجز درج أو هالك خامات غير مسجل بيرفع نقطة التعادل عليك في الخفاء بدون ما تحس!";
            }
            else if (ct == "roi_calc")
            {
                double inv = Math.Max(100, ParseNum(Get(inp, "investment_egp"), 5900));
                double gain = Math.Max(100, ParseNum(Get(inp, "monthly_saved_or_gained_egp"), 4500));
                int days = Math.Max(3, (int)Math.Round((inv / gain) * 30.0));
                double netYr = (gain * 12.0) - inv;
                double roiPct = (netYr / inv) * 100.0;
                rep.HealthBadge = days <= 60 ? "استرداد سريع جداً وعائد مرتفع" : "عائد استثماري موجب ومستقر";
                rep.Metrics.Add("فترة استرداد تكلفة الاستثمار بالكامل: خلال " + days + " يوم تشغيل فقط!");
                rep.Metrics.Add("صافي الوفر والمكسب في السنة الأولى بعد خصم التكلفة: +" + Fmt(netYr) + " ج.م");
                rep.Metrics.Add("نسبة العائد السنوي على الاستثمار (ROI): " + Fmt(roiPct) + "%");
                rep.RootDiagnosis = "تأجيل القرار شهر واحد معناه نزيف مستمر قدره (" + Fmt(gain) + " ج.م)، بينما الخطوة بترجّع تمنها بالكامل في (" + days + " يوم) وبتفضل شغالة لحسابك طول السنة.";
            }
            else if (ct == "budget_cashflow")
            {
                double cin = Math.Max(0, ParseNum(Get(inp, "cash_in_egp"), 85000));
                double cout = Math.Max(100, ParseNum(Get(inp, "cash_out_egp"), 78000));
                double ar = Math.Max(0, ParseNum(Get(inp, "overdue_ar_egp"), 45000));
                double res = Math.Max(0, ParseNum(Get(inp, "cash_reserve_egp"), 40000));
                double netCf = cin - cout;
                double runwayMo = cout > 0 ? (res / cout) : 0;
                rep.HealthBadge = netCf >= 0 ? "تدفق نقدي موجب (+)" : "تحذير: عجز سيولة نقدية (-)";
                rep.Metrics.Add("صافي التدفق النقدي الشهري الفعلي (Cash In - Cash Out): " + (netCf >= 0 ? "+" : "") + Fmt(netCf) + " ج.م/شهرياً");
                rep.Metrics.Add("سيولة معطلة في مديونيات العملاء بالخارج: " + Fmt(ar) + " ج.م (تحصيل 50% منها يضخ +" + Fmt(ar * 0.5) + " ج.م فوراً)");
                rep.Metrics.Add("معامل أمان الخزنة الحالي (Cash Runway): يكفي تغطية " + runwayMo.ToString("0.1") + " شهر تشغيل");
                rep.RootDiagnosis = netCf < 0
                    ? "الشركة بتصرف كاش أسرع من اللي بيتحصّل! الحل الفوري مش الاقتراض، بل تحصيل المديونيات المتأخرة (" + Fmt(ar) + " ج.م) وربط التوريد الجديد بجدول سداد منضبط."
                    : "التدفق النقدي موجب، وأكبر رافعة لمضاعفة أمان الخزنة هي استرداد المديونيات المتأخرة (" + Fmt(ar) + " ج.م) بجدول متابعة آلي مهذب.";
            }
            else if (ct == "customer_journey")
            {
                double msgs = Math.Max(5, ParseNum(Get(inp, "daily_msgs"), 70));
                double delay = Math.Max(1, ParseNum(Get(inp, "reply_delay_min"), 45));
                double ord = Math.Max(30, ParseNum(Get(inp, "avg_order_egp"), 250));
                double lostRate = delay <= 5 ? 0.08 : (delay <= 30 ? 0.22 : 0.38);
                int recDay = Math.Max(1, (int)Math.Round(msgs * 0.15 * lostRate));
                double recMo = recDay * ord * 26.0;
                rep.HealthBadge = delay > 15 ? "تنبيه: تسريب رسائل مرتفع بسبب التأخير" : "سرعة استجابة جيدة قابلة للأتمتة";
                rep.Metrics.Add("زمن التأخير الحالي في الرد: " + Fmt(delay) + " دقيقة (نسبة برود الرسائل المقدرة ~" + Fmt(lostRate * 100) + "%)");
                rep.Metrics.Add("بيعات إضافية يمكن إنقاذها بالرد الفوري (<10 ثوانٍ): ~" + recDay + " بيعة يومياً");
                rep.Metrics.Add("صافي ربح شهري مسترد من نفس رسائلك الحالية بدون إعلان إضافي: +" + Fmt(recMo) + " ج.م/شهرياً");
                rep.RootDiagnosis = "قبل ما تزود جنيه واحد في الإعلانات الممولة: عندك حوالي (" + Fmt(recMo) + " ج.م شهرياً) بتضيع في فجوة الـ " + Fmt(delay) + " دقيقة تأخير لأن العميل المصري بيبعت لـ 3 صفحات واللي بيرد الأول بالأسعار والتفاصيل بياخد البيعة!";
            }
            else if (ct == "unit_economics")
            {
                double sp = Math.Max(100, ParseNum(Get(inp, "ad_spend_egp"), 6000));
                double won = Math.Max(1, ParseNum(Get(inp, "customers_won"), 30));
                double ltv = Math.Max(30, ParseNum(Get(inp, "net_profit_per_customer_egp"), 550));
                double cac = sp / won;
                double ratio = ltv / Math.Max(1, cac);
                double netCamp = (won * ltv) - sp;
                rep.HealthBadge = ratio >= 3.0 ? "حملة رابحة جداً (جاهزة للتكبير)" : (ratio >= 1.7 ? "حملة رابحة تحتاج رفع الإغلاق" : "خطر حرق إعلانات!");
                rep.Metrics.Add("تكلفة اكتساب العميل الفعلي الواحد (CAC): " + Fmt(cac) + " ج.م");
                rep.Metrics.Add("معامل كفاءة الإعلان (LTV : CAC): " + ratio.ToString("0.00") + "x (المعيار الصحي ≥ 3.0x)");
                rep.Metrics.Add("صافي ربح الحملة بعد استرداد ميزانية الإعلانات: " + (netCamp >= 0 ? "+" : "") + Fmt(netCamp) + " ج.م");
                rep.RootDiagnosis = "أسرع طريقة لمضاعفة عائد إعلاناتك من " + ratio.ToString("0.0") + "x إلى فوق 3.5x بدون زيادة الميزانية هي الرد التلقائي في أول 10 ثوانٍ وإعادة البيع لنفس العملاء على واتساب بتكلفة إعلان صفر.";
            }
            else if (ct == "gap_analysis")
            {
                double cur = Math.Max(0, ParseNum(Get(inp, "current_monthly_egp"), 20000));
                double trg = Math.Max(cur + 500, ParseNum(Get(inp, "target_monthly_egp"), 50000));
                double pps = Math.Max(20, ParseNum(Get(inp, "profit_per_sale_egp"), 500));
                double gap = trg - cur;
                int moSales = (int)Math.Ceiling(gap / pps);
                double daySales = moSales / 26.0;
                rep.HealthBadge = "خطة سد الفجوة محسوبة بدقة";
                rep.Metrics.Add("الفجوة المالية الشهرية المطلوب سدها: " + Fmt(gap) + " ج.م/شهرياً");
                rep.Metrics.Add("إجمالي البيعات الإضافية المطلوبة شهرياً: " + Fmt(moSales) + " بيعة");
                rep.Metrics.Add("التارجت اليومي الهادئ لسد الفجوة (26 يوم): +" + daySales.ToString("0.1") + " بيعة إضافية يومياً فقط!");
                rep.RootDiagnosis = "لما فككنا فجوة الـ (" + Fmt(gap) + " ج.م) طلعت محتاجة (+" + daySales.ToString("0.1") + " بيعة في اليوم بس) — وده رقم واقعي جداً أول ما نمنع ضياع الرسائل وننظم متابعة العملاء المترددين.";
            }
            else if (ct == "fishbone")
            {
                double leak = Math.Max(0, ParseNum(Get(inp, "monthly_leak_egp"), 9500));
                string prob = Get(inp, "problem");
                string pCause = Get(inp, "people_cause");
                string sCause = Get(inp, "process_cause");
                rep.HealthBadge = leak >= 5000 ? "نزيف تشغيلي يحتاج تدخل فوري" : "فرصة تحسين تشغيلي مباشر";
                rep.Metrics.Add("المشكلة المرصودة: " + prob);
                rep.Metrics.Add("السبب البشري: " + pCause + " | نقطة العمى: " + sCause);
                rep.Metrics.Add("تكلفة ترك المشكلة بدون حل: ~" + Fmt(leak) + " ج.م شهرياً (" + Fmt(leak * 12) + " ج.م سنوياً!)");
                rep.RootDiagnosis = "تشخيص عظمة السمكة يؤكد أن الخلل ليس في قلة المجهود، بل في الاعتماد على التسجيل اليدوي الذي يصنع نقطة عمى تسرّب (" + Fmt(leak * 12) + " ج.م سنوياً) في الخفاء.";
            }
            else if (ct == "risk_matrix")
            {
                int l = Math.Min(5, Math.Max(1, (int)ParseNum(Get(inp, "likelihood_1_5"), 4)));
                int im = Math.Min(5, Math.Max(1, (int)ParseNum(Get(inp, "impact_1_5"), 5)));
                double loss = Math.Max(0, ParseNum(Get(inp, "loss_if_hit_egp"), 12000));
                int score = l * im;
                string lvl = score >= 15 ? "خطر أحمر حرج (أولوية قصوى)" : (score >= 8 ? "خطر برتقالي متوسط" : "خطر منخفض تحت السيطرة");
                rep.HealthBadge = lvl + " — " + score + "/25";
                rep.Metrics.Add("الخطر محل الفحص: " + Get(inp, "risk_name"));
                rep.Metrics.Add("درجة الخطورة المركبة (الاحتمال " + l + " × الأثر " + im + "): " + score + " من 25 (" + lvl + ")");
                rep.Metrics.Add("الخسارة المتوقعة في الواقعة الواحدة: " + Fmt(loss) + " ج.م");
                rep.RootDiagnosis = "أي خطر درجته (" + score + "/25) لا يجوز تأجيل خطة بديله؛ تشغيل أنظمة Offline-First ونسخ احتياطي يومي مشفر يمنع شلل الشغل ويحميك من خسارة الـ (" + Fmt(loss) + " ج.م).";
            }
            else if (ct == "operations_plan")
            {
                int pos = Math.Max(1, (int)ParseNum(Get(inp, "pos_count"), 1));
                int invs = Math.Max(5, (int)ParseNum(Get(inp, "daily_invoices"), 140));
                double hrs = Math.Max(0.5, ParseNum(Get(inp, "hours_wasted_day"), 2));
                double moHrs = hrs * 26.0;
                rep.HealthBadge = "وفر تشغيلي مباشر (" + Fmt(moHrs) + " ساعة/شهر)";
                rep.Metrics.Add("حجم المعاملات: " + pos + " نقطة بيع × " + Fmt(invs) + " فاتورة يومياً (~" + Fmt(invs * 26 * pos) + " فاتورة/شهر)");
                rep.Metrics.Add("الوقت المهدر في التقفيل والجرد اليدوي: " + Fmt(moHrs) + " ساعة عمل كل شهر!");
                rep.Metrics.Add("المعيار المطلوب: سرعة فاتورة 0ms أوفلاين بالكامل بدون تأثر بقطع الإنترنت");
                rep.RootDiagnosis = "استرداد (" + Fmt(moHrs) + " ساعة شهرياً) مع منع غلطة حساب أو عجز درج واحد يومياً يغطي تكلفة أتمتة الكاشير والمخزن بالكامل في أسابيع قليلة.";
            }
            else if (ct == "balanced_scorecard")
            {
                double s1 = Math.Min(10, Math.Max(1, ParseNum(Get(inp, "fin_score"), 5)));
                double s2 = Math.Min(10, Math.Max(1, ParseNum(Get(inp, "cust_score"), 7)));
                double s3 = Math.Min(10, Math.Max(1, ParseNum(Get(inp, "ops_score"), 4)));
                double s4 = Math.Min(10, Math.Max(1, ParseNum(Get(inp, "team_score"), 3)));
                int pct = (int)Math.Round(((s1 + s2 + s3 + s4) / 40.0) * 100.0);
                string weakest = "الاعتماد على سيستم بدل الأفراد";
                double minV = s4;
                if (s1 < minV) { minV = s1; weakest = "وضوح الحسابات والسيولة اللحظية"; }
                if (s2 < minV) { minV = s2; weakest = "سرعة خدمة العملاء والمتابعة"; }
                if (s3 < minV) { minV = s3; weakest = "انضباط المخزن والتشغيل"; }
                rep.HealthBadge = "مؤشر صحة الشركة: " + pct + "%";
                rep.Metrics.Add("النتيجة الإجمالية لصحة واستقرار الشركة: " + pct + "% (الماليات " + s1 + "/10 • العملاء " + s2 + "/10 • التشغيل " + s3 + "/10 • السيستم " + s4 + "/10)");
                rep.Metrics.Add("الحلقة الأضعف التي تعطل نمو الشركة حالياً: " + weakest + " (" + minV + "/10)");
                rep.Metrics.Add("هدف الـ 30 يوم القادم: رفع الحلقة الأضعف إلى 8/10 ليتخطى المؤشر العام " + Math.Min(98, pct + 15) + "%");
                rep.RootDiagnosis = "قوة أي شركة تُقاس بأضعف حلقة فيها؛ وعلاج (" + weakest + ") هذا الشهر هو أسرع رافعة ترفع الأرباح وتخفف الحمل اليومي من على كتف المؤسس.";
            }
            else if (ct == "market_segmentation")
            {
                double low = Math.Max(50, ParseNum(Get(inp, "low_budget_egp"), 600));
                double vip = Math.Max(low * 2, ParseNum(Get(inp, "vip_budget_egp"), 6500));
                double mid = Math.Round((low + vip) * 0.45 / 50.0) * 50.0;
                int clients = Math.Max(3, (int)ParseNum(Get(inp, "monthly_clients"), 20));
                int cLow = (int)Math.Round(clients * 0.30);
                int cMid = (int)Math.Round(clients * 0.50);
                int cVip = Math.Max(1, clients - cLow - cMid);
                double totalRev = (cLow * low) + (cMid * mid) + (cVip * vip);
                rep.HealthBadge = "تسعير ثلاثي متوازن يعظّم الإيراد";
                rep.Metrics.Add("هيكل الباقات المقترح: باقة بداية (" + Fmt(low) + " ج.م) • باقة أساسية وسطى (" + Fmt(mid) + " ج.م) • باقة VIP (" + Fmt(vip) + " ج.م)");
                rep.Metrics.Add("التوزيع الطبيعي لـ " + clients + " عميل: " + cLow + " بداية + " + cMid + " أساسية + " + cVip + " VIP");
                rep.Metrics.Add("إجمالي الإيراد الشهري المتوقع من نفس عدد العملاء: " + Fmt(totalRev) + " ج.م/شهرياً");
                rep.RootDiagnosis = "تقسيم العرض لـ 3 شرائح بيمنع ضياع العميل المتردد (بيدخل في باقة الـ " + Fmt(low) + " ج.م) وفي نفس الوقت بيعظّم العائد من العميل الجاهز بدون حرق أسعارك.";
            }
            else if (ct == "scamper")
            {
                double avg = Math.Max(20, ParseNum(Get(inp, "avg_price"), 550));
                double ords = Math.Max(5, ParseNum(Get(inp, "monthly_orders"), 90));
                double newAvg = Math.Round(avg * 1.32);
                double extraMo = (newAvg - avg) * ords;
                rep.HealthBadge = "فرصة رفع متوسط الفاتورة +32%";
                rep.Metrics.Add("العرض الحالي: " + Get(inp, "current_offer") + " (متوسط فاتورة " + Fmt(avg) + " ج.م)");
                rep.Metrics.Add("متوسط الفاتورة المستهدف بعد دمج باقة SCAMPER وحل شكوى العميل: " + Fmt(newAvg) + " ج.م");
                rep.Metrics.Add("الزيادة الشهرية المتوقعة من نفس عدد الزباين الحاليين: +" + Fmt(extraMo) + " ج.م/شهرياً");
                rep.RootDiagnosis = "علاج شكوى (" + Get(inp, "customer_complaint") + ") مع تقديم باقة مدمجة جاهزة يرفع متوسط الفاتورة فوراً بدون تكلفة إعلانات إضافية.";
            }
            else if (ct == "bcg")
            {
                double dead = Math.Max(0, ParseNum(Get(inp, "dead_stock_egp"), 35000));
                int skus = Math.Max(10, (int)ParseNum(Get(inp, "sku_count"), 450));
                double freedCash = dead * 0.75;
                rep.HealthBadge = "تحرير كاش فوري +" + Fmt(freedCash) + " ج.م";
                rep.Metrics.Add("الأصناف النجمية سريعة الدوران: " + Get(inp, "star_item") + " (تمثل ~" + Math.Max(5, skus / 5) + " صنف يقود 80% من السيولة)");
                rep.Metrics.Add("سيولة مجمدة في بضاعة راكدة حالياً: " + Fmt(dead) + " ج.م");
                rep.Metrics.Add("الكاش القابل للتحرير السريع خلال 21 يوم بعروض الدمج: +" + Fmt(freedCash) + " ج.م");
                rep.RootDiagnosis = "الفلوس المحبوسة في الأصناف الراكدة (" + Fmt(dead) + " ج.م) بتاكل مساحتك وسيولتك؛ تصفيتها وضخها في الأصناف النجمية يضاعف سرعة دوران رأس المال.";
            }
            else
            {
                rep.HealthBadge = "تشخيص تنفيذي مكتمل وجاهز للتطبيق";
                foreach (var f in tool.Fields)
                {
                    string val = Get(inp, f.Key);
                    if (!string.IsNullOrWhiteSpace(val))
                        rep.Metrics.Add(f.Label + ": " + val);
                }
                if (ct == "pestel")
                {
                    double shock = ParseNum(Get(inp, "cost_shock"), 20);
                    rep.Metrics.Add("أثر صدمة التكاليف (" + shock + "%): يتطلب تحديث تسعير الإحلال فوراً لحماية رأس المال العامل");
                }
                else if (ct == "porters_five")
                {
                    double sp = ParseNum(Get(inp, "supplier_pressure"), 7);
                    double rv = ParseNum(Get(inp, "rivalry_score"), 8);
                    rep.Metrics.Add("مؤشر الضغط التنافسي الإجمالي: " + Fmt((sp + rv) * 5) + "% — يتطلب التميز بالالتزام والخدمة لا بحرق السعر");
                }
                else if (ct == "okrs")
                {
                    double kr = Math.Max(1, ParseNum(Get(inp, "kr1_target"), 15));
                    double tm = Math.Max(1, ParseNum(Get(inp, "team_size"), 3));
                    rep.Metrics.Add("نصيب كل فرد في الفريق أسبوعياً: " + (kr / tm).ToString("0.0") + " نتيجة قياسية كل أسبوع (إجمالي " + Fmt(kr * 12) + " في الـ 90 يوم)");
                }
                rep.RootDiagnosis = "بناءً على مدخلات (" + tool.TitleAr + ")، أقصر طريق لتحويل هذه الخطة إلى مكسب حقيقي في الخزنة هو ربطها بمسار تشغيل يومي واضح يُقاس بالأرقام كل أسبوع بدون تشتت.";
            }

            rep.PlainSummaryForAbkrino =
                "[تقرير " + tool.TitleAr + " — " + rep.GeneratedAt + "]\n" +
                "• الحالة: " + rep.HealthBadge + "\n" +
                "• المؤشرات:\n  - " + string.Join("\n  - ", rep.Metrics) + "\n" +
                "• التشخيص الجذري: " + rep.RootDiagnosis + "\n" +
                "• خطة العمل:\n  1) " + string.Join("\n  2) ", rep.ActionSteps.ToArray());

            return rep;
        }

        private static string Get(Dictionary<string, string> d, string k)
        {
            string v;
            return (d != null && d.TryGetValue(k, out v)) ? (v ?? "").Trim() : "";
        }
    }

    public class MainWindow : Window
    {
        private readonly ToolDef[] _tools;
        private ToolDef _currentTool;
        private DiagnosticReport _latestReport;
        private readonly Dictionary<string, TextBox> _inputBoxes = new Dictionary<string, TextBox>();
        private readonly List<Border> _sidebarCards = new List<Border>();

        private TextBlock _lblToolBadge;
        private TextBlock _lblToolTitle;
        private TextBlock _lblHowToUse;
        private TextBlock _lblWhenToUse;
        private TextBlock _lblExample;
        private StackPanel _fieldsHost;
        private Border _reportPanel;
        private TextBlock _lblReportBadge;
        private StackPanel _reportMetricsHost;
        private TextBlock _lblReportDiag;
        private StackPanel _reportStepsHost;
        private TextBlock _statusText;
        private ScrollViewer _mainScroll;

        public MainWindow(ToolDef[] tools)
        {
            _tools = tools;
            Title = "برنامج عبقرينو لأدوات التسويق وتحليل السوق — ABKRINO Offline-First Suite v1.0.0";
            Width = 1280;
            Height = 820;
            MinWidth = 960;
            MinHeight = 660;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FlowDirection = FlowDirection.RightToLeft;
            Background = Palette.BgDeep;
            FontFamily = new FontFamily("Segoe UI, Tahoma, Arial");

            try
            {
                var exePath = Process.GetCurrentProcess().MainModule.FileName;
                Icon = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(
                    System.Drawing.Icon.ExtractAssociatedIcon(exePath).Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
            }
            catch { }

            BuildLayout();
            SelectTool(0, true);
        }

        private void BuildLayout()
        {
            var root = new Grid { Background = Palette.BgDeep };
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // 1. Top Header Bar
            var header = new Border
            {
                Background = Palette.BgSidebar,
                BorderBrush = Palette.BorderSubtle,
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(22, 14, 22, 14)
            };
            var hGrid = new Grid();
            hGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            hGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var titleStack = new StackPanel();
            var pillRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
            pillRow.Children.Add(MakePill("⚡ 100% OFFLINE-FIRST • بدون كارت فكة", Palette.AccentSoft, Palette.Accent));
            pillRow.Children.Add(MakePill("أدوات الحزمة: " + _tools.Length + " أداة تشخيصية", Palette.BgCard, Palette.Teal));
            titleStack.Children.Add(pillRow);

            titleStack.Children.Add(new TextBlock
            {
                Text = "برنامج عبقرينو لأدوات التسويق وتحليل السوق",
                FontSize = 21,
                FontWeight = FontWeights.Bold,
                Foreground = Palette.TextPrimary
            });
            titleStack.Children.Add(new TextBlock
            {
                Text = "7 أدوات لتحليل المنافسين وتجزئة السوق وبناء العرض وخطة الإعلانات (CAC/LTV) والـ OKRs — 100% أوفلاين",
                FontSize = 12.5,
                Foreground = Palette.TextSecondary,
                Margin = new Thickness(0, 2, 0, 0)
            });
            Grid.SetColumn(titleStack, 0);
            hGrid.Children.Add(titleStack);

            var brandBtn = MakeActionButton("🌐 متجر أنظمة ABKRINO", Palette.BgCardElevated, Palette.TextPrimary, (s, e) =>
            {
                try { Process.Start(new ProcessStartInfo("https://www.abkrino.app/store.html?tab=free") { UseShellExecute = true }); } catch { }
            });
            brandBtn.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(brandBtn, 1);
            hGrid.Children.Add(brandBtn);
            header.Child = hGrid;
            Grid.SetRow(header, 0);
            root.Children.Add(header);

            // 2. Body Split: Sidebar (Tools List) + Main Workspace (Guide -> Inputs -> Full Report)
            var body = new Grid();
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(330) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var sideBorder = new Border
            {
                Background = Palette.BgSidebar,
                BorderBrush = Palette.BorderSubtle,
                BorderThickness = new Thickness(0, 0, 1, 0),
                Padding = new Thickness(14)
            };
            var sideScroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            var sideStack = new StackPanel();
            sideStack.Children.Add(new TextBlock
            {
                Text = "اختر الأداة المطلوبة (" + _tools.Length + "):",
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                Foreground = Palette.TextSecondary,
                Margin = new Thickness(4, 2, 4, 10)
            });

            for (int i = 0; i < _tools.Length; i++)
            {
                int idx = i;
                var t = _tools[i];
                var card = new Border
                {
                    Background = Palette.BgCard,
                    BorderBrush = Palette.BorderSubtle,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(12, 10, 12, 10),
                    Margin = new Thickness(0, 0, 0, 8),
                    Cursor = Cursors.Hand
                };
                var cs = new StackPanel();
                cs.Children.Add(new TextBlock
                {
                    Text = (i + 1) + ". " + t.TitleAr,
                    FontSize = 13.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = Palette.TextPrimary,
                    TextWrapping = TextWrapping.Wrap
                });
                cs.Children.Add(new TextBlock
                {
                    Text = "✦ " + t.Badge,
                    FontSize = 11.5,
                    Foreground = Palette.Accent,
                    Margin = new Thickness(0, 4, 0, 0)
                });
                card.Child = cs;
                card.MouseLeftButtonUp += (s, e) => SelectTool(idx, false);
                _sidebarCards.Add(card);
                sideStack.Children.Add(card);
            }
            sideScroll.Content = sideStack;
            sideBorder.Child = sideScroll;
            Grid.SetColumn(sideBorder, 0);
            body.Children.Add(sideBorder);

            // Main Workspace Scroll
            _mainScroll = new ScrollViewer { Background = Palette.BgDeep, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(18, 12, 18, 18) };
            var wsStack = new StackPanel { Margin = new Thickness(16, 10, 16, 18) };

            // Tool Header
            _lblToolBadge = new TextBlock { FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Palette.Accent, Margin = new Thickness(0, 0, 0, 4) };
            _lblToolTitle = new TextBlock { FontSize = 22, FontWeight = FontWeights.Bold, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 14) };
            wsStack.Children.Add(_lblToolBadge);
            wsStack.Children.Add(_lblToolTitle);

            // MANDATORY SECTION 1: Comprehensive Practical Egyptian Guide BEFORE Usage
            var guideCard = new Border
            {
                Background = Palette.BgCard,
                BorderBrush = Palette.BorderSubtle,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(18, 14, 18, 14),
                Margin = new Thickness(0, 0, 0, 16)
            };
            var gStack = new StackPanel();
            gStack.Children.Add(new TextBlock
            {
                Text = "📘 دليل فهم واستخدام الأداة قبل الإدخال (بالمصري الدغري):",
                FontSize = 14.5,
                FontWeight = FontWeights.Bold,
                Foreground = Palette.Teal,
                Margin = new Thickness(0, 0, 0, 10)
            });

            var gGrid = new Grid();
            gGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            _lblHowToUse = new TextBlock { FontSize = 12.5, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap, LineHeight = 20 };
            _lblWhenToUse = new TextBlock { FontSize = 12.5, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap, LineHeight = 20 };
            _lblExample = new TextBlock { FontSize = 12.5, Foreground = Palette.TextPrimary, TextWrapping = TextWrapping.Wrap, LineHeight = 20 };

            var b1 = MakeGuideSubBox("🛠️ بتستخدم إزاي؟", _lblHowToUse);
            var b2 = MakeGuideSubBox("🎯 بتستخدم في إيه وأمتى؟", _lblWhenToUse);
            var b3 = MakeGuideSubBox("💡 مثال عملي سريع من السوق:", _lblExample);
            Grid.SetColumn(b1, 0);
            Grid.SetColumn(b2, 1);
            Grid.SetColumn(b3, 2);
            gGrid.Children.Add(b1);
            gGrid.Children.Add(b2);
            gGrid.Children.Add(b3);
            gStack.Children.Add(gGrid);
            guideCard.Child = gStack;
            wsStack.Children.Add(guideCard);

            // SECTION 2: Input Fields & Calculate CTA
            var inputCard = new Border
            {
                Background = Palette.BgCard,
                BorderBrush = Palette.BorderSubtle,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(18, 16, 18, 16),
                Margin = new Thickness(0, 0, 0, 16)
            };
            var inStack = new StackPanel();
            var inHeader = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            inHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            inHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            inHeader.Children.Add(new TextBlock
            {
                Text = "✍️ أدخل أرقام وبيانات نشاطك (يدعم الأرقام العربي والإنجليزي):",
                FontSize = 14.5,
                FontWeight = FontWeights.Bold,
                Foreground = Palette.TextPrimary,
                VerticalAlignment = VerticalAlignment.Center
            });
            var btnSample = MakeActionButton("⚡ تعبئة مثال عملي سريع", Palette.BgCardElevated, Palette.Amber, (s, e) => FillSampleInputs());
            Grid.SetColumn(btnSample, 1);
            inHeader.Children.Add(btnSample);
            inStack.Children.Add(inHeader);

            _fieldsHost = new StackPanel();
            inStack.Children.Add(_fieldsHost);

            var btnCalc = MakeActionButton("📊 احسب وطلّع التقرير التشخيصي الشامل الآن", Palette.Teal, Palette.TextDark, (s, e) => RunCalculation());
            btnCalc.FontSize = 15;
            btnCalc.Padding = new Thickness(18, 11, 18, 11);
            btnCalc.Margin = new Thickness(0, 8, 0, 0);
            btnCalc.HorizontalAlignment = HorizontalAlignment.Stretch;
            inStack.Children.Add(btnCalc);

            inputCard.Child = inStack;
            wsStack.Children.Add(inputCard);

            // MANDATORY SECTION 3: Comprehensive Diagnostic Report + PDF Export + Send to Abkrino
            _reportPanel = new Border
            {
                Background = Palette.BgReport,
                BorderBrush = Palette.Teal,
                BorderThickness = new Thickness(1.5),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(18, 16, 18, 16),
                Visibility = Visibility.Collapsed
            };
            var repStack = new StackPanel();
            var repTop = new Grid { Margin = new Thickness(0, 0, 0, 10) };
            repTop.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            repTop.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            repTop.Children.Add(new TextBlock
            {
                Text = "📋 التقرير التشخيصي الشامل وخطة العمل الموصى بها:",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = Palette.Teal,
                VerticalAlignment = VerticalAlignment.Center
            });
            _lblReportBadge = new TextBlock
            {
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = Palette.Amber,
                Background = Palette.AccentSoft,
                Padding = new Thickness(10, 4, 10, 4)
            };
            Grid.SetColumn(_lblReportBadge, 1);
            repTop.Children.Add(_lblReportBadge);
            repStack.Children.Add(repTop);

            _reportMetricsHost = new StackPanel { Margin = new Thickness(0, 0, 0, 12) };
            repStack.Children.Add(_reportMetricsHost);

            repStack.Children.Add(new TextBlock
            {
                Text = "🔍 التشخيص الجذري لحالة نشاطك:",
                FontSize = 13.5,
                FontWeight = FontWeights.Bold,
                Foreground = Palette.Amber,
                Margin = new Thickness(0, 2, 0, 4)
            });
            _lblReportDiag = new TextBlock
            {
                FontSize = 13.5,
                Foreground = Palette.TextPrimary,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 22,
                Margin = new Thickness(0, 0, 0, 12)
            };
            repStack.Children.Add(_lblReportDiag);

            repStack.Children.Add(new TextBlock
            {
                Text = "✅ خطة العمل التنفيذية الموصى بها (3 خطوات):",
                FontSize = 13.5,
                FontWeight = FontWeights.Bold,
                Foreground = Palette.Teal,
                Margin = new Thickness(0, 0, 0, 6)
            });
            _reportStepsHost = new StackPanel { Margin = new Thickness(0, 0, 0, 14) };
            repStack.Children.Add(_reportStepsHost);

            var actionsBar = new WrapPanel { Orientation = Orientation.Horizontal };
            var btnPdf = MakeActionButton("🖨️ حفظ / طباعة التقرير PDF", Palette.Amber, Palette.TextDark, (s, e) => ExportOrPrintPdf());
            btnPdf.Margin = new Thickness(0, 0, 10, 6);
            var btnCopyAbk = MakeActionButton("🤖 نسخ وإرسال التقرير لعبقرينو", Palette.BgCardElevated, Palette.Teal, (s, e) => SendToAbkrino());
            btnCopyAbk.Margin = new Thickness(0, 0, 10, 6);
            actionsBar.Children.Add(btnPdf);
            actionsBar.Children.Add(btnCopyAbk);
            repStack.Children.Add(actionsBar);

            _reportPanel.Child = repStack;
            wsStack.Children.Add(_reportPanel);

            _mainScroll.Content = wsStack;
            Grid.SetColumn(_mainScroll, 1);
            body.Children.Add(_mainScroll);

            Grid.SetRow(body, 1);
            root.Children.Add(body);

            // 3. Footer Status Bar
            var footer = new Border
            {
                Background = Palette.BgSidebar,
                BorderBrush = Palette.BorderSubtle,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(18, 7, 18, 7)
            };
            _statusText = new TextBlock
            {
                Text = "⚡ يعمل 100% أوفلاين على جهازك (0 MB سحب إنترنت) • معمارية Eco-Lite للأجهزة الخفيفة • ABKRINO Open-Source MIT v1.0.0",
                FontSize = 11.5,
                Foreground = Palette.TextSecondary
            };
            footer.Child = _statusText;
            Grid.SetRow(footer, 2);
            root.Children.Add(footer);

            Content = root;
        }

        private Border MakeGuideSubBox(string heading, TextBlock bodyLabel)
        {
            var b = new Border
            {
                Background = Palette.BgInput,
                BorderBrush = Palette.BorderSubtle,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(11, 9, 11, 9),
                Margin = new Thickness(4, 0, 4, 0)
            };
            var sp = new StackPanel();
            sp.Children.Add(new TextBlock
            {
                Text = heading,
                FontSize = 12.5,
                FontWeight = FontWeights.Bold,
                Foreground = Palette.Amber,
                Margin = new Thickness(0, 0, 0, 5)
            });
            sp.Children.Add(bodyLabel);
            b.Child = sp;
            return b;
        }

        private Border MakePill(string text, Brush bg, Brush fg)
        {
            return new Border
            {
                Background = bg,
                CornerRadius = new CornerRadius(999),
                Padding = new Thickness(10, 3, 10, 3),
                Margin = new Thickness(0, 0, 8, 0),
                Child = new TextBlock { Text = text, FontSize = 11, FontWeight = FontWeights.Bold, Foreground = fg }
            };
        }

        private Button MakeActionButton(string text, Brush bg, Brush fg, RoutedEventHandler onClick)
        {
            var btn = new Button
            {
                Content = text,
                Background = bg,
                Foreground = fg,
                BorderBrush = Palette.BorderSubtle,
                BorderThickness = new Thickness(1),
                FontWeight = FontWeights.Bold,
                FontSize = 13,
                Padding = new Thickness(14, 8, 14, 8),
                Cursor = Cursors.Hand
            };
            var tpl = new ControlTemplate(typeof(Button));
            var bd = new FrameworkElementFactory(typeof(Border));
            bd.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            bd.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            bd.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
            bd.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Button.PaddingProperty));
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;
            btn.Template = tpl;
            btn.Click += onClick;
            return btn;
        }

        public void SelectTool(int idx, bool autoRunSample)
        {
            if (idx < 0 || idx >= _tools.Length) return;
            _currentTool = _tools[idx];

            for (int i = 0; i < _sidebarCards.Count; i++)
            {
                _sidebarCards[i].BorderBrush = (i == idx) ? Palette.Accent : Palette.BorderSubtle;
                _sidebarCards[i].BorderThickness = new Thickness((i == idx) ? 1.8 : 1.0);
                _sidebarCards[i].Background = (i == idx) ? Palette.BgCardElevated : Palette.BgCard;
            }

            _lblToolBadge.Text = "✦ " + _currentTool.Badge + "  |  " + _currentTool.TitleEn;
            _lblToolTitle.Text = _currentTool.TitleAr;
            _lblHowToUse.Text = _currentTool.HowToUse;
            _lblWhenToUse.Text = _currentTool.WhenToUse;
            _lblExample.Text = _currentTool.ExampleAr;

            _fieldsHost.Children.Clear();
            _inputBoxes.Clear();

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            for (int i = 0; i < _currentTool.Fields.Length; i++)
            {
                var f = _currentTool.Fields[i];
                int row = i / 2;
                int col = i % 2;
                while (grid.RowDefinitions.Count <= row)
                    grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                var cell = new StackPanel { Margin = new Thickness(5, 0, 5, 10) };
                cell.Children.Add(new TextBlock
                {
                    Text = f.Label,
                    FontSize = 12.5,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Palette.TextSecondary,
                    Margin = new Thickness(0, 0, 0, 4),
                    TextWrapping = TextWrapping.Wrap
                });
                var tb = new TextBox
                {
                    Text = autoRunSample ? f.DefaultVal : "",
                    Background = Palette.BgInput,
                    Foreground = Palette.TextPrimary,
                    CaretBrush = Palette.Teal,
                    BorderBrush = Palette.BorderSubtle,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(10, 7, 10, 7),
                    FontSize = 13.5
                };
                _inputBoxes[f.Key] = tb;
                cell.Children.Add(tb);

                if (_currentTool.Fields.Length % 2 == 1 && i == _currentTool.Fields.Length - 1)
                {
                    Grid.SetRow(cell, row);
                    Grid.SetColumn(cell, 0);
                    Grid.SetColumnSpan(cell, 2);
                }
                else
                {
                    Grid.SetRow(cell, row);
                    Grid.SetColumn(cell, col);
                }
                grid.Children.Add(cell);
            }
            _fieldsHost.Children.Add(grid);

            if (autoRunSample)
            {
                RunCalculation();
            }
            else
            {
                _reportPanel.Visibility = Visibility.Collapsed;
                _mainScroll.ScrollToTop();
            }
        }

        public void FillSampleInputs()
        {
            if (_currentTool == null) return;
            foreach (var f in _currentTool.Fields)
            {
                if (_inputBoxes.ContainsKey(f.Key))
                    _inputBoxes[f.Key].Text = f.DefaultVal;
            }
            RunCalculation();
        }

        public void RunCalculation()
        {
            if (_currentTool == null) return;
            var vals = new Dictionary<string, string>();
            foreach (var f in _currentTool.Fields)
            {
                string raw = _inputBoxes.ContainsKey(f.Key) ? _inputBoxes[f.Key].Text : "";
                if (string.IsNullOrWhiteSpace(raw)) raw = f.DefaultVal;
                vals[f.Key] = raw;
            }

            _latestReport = ReportCalculator.Compute(_currentTool, vals);
            _lblReportBadge.Text = _latestReport.HealthBadge;

            _reportMetricsHost.Children.Clear();
            foreach (var m in _latestReport.Metrics)
            {
                var mb = new Border
                {
                    Background = Palette.BgCard,
                    BorderBrush = Palette.Amber,
                    BorderThickness = new Thickness(0, 0, 3.5, 0),
                    CornerRadius = new CornerRadius(6),
                    Padding = new Thickness(11, 8, 11, 8),
                    Margin = new Thickness(0, 0, 0, 6),
                    Child = new TextBlock
                    {
                        Text = "• " + m,
                        FontSize = 13.5,
                        FontWeight = FontWeights.SemiBold,
                        Foreground = Palette.TextPrimary,
                        TextWrapping = TextWrapping.Wrap
                    }
                };
                _reportMetricsHost.Children.Add(mb);
            }

            _lblReportDiag.Text = _latestReport.RootDiagnosis;

            _reportStepsHost.Children.Clear();
            for (int i = 0; i < _latestReport.ActionSteps.Count; i++)
            {
                _reportStepsHost.Children.Add(new TextBlock
                {
                    Text = (i + 1) + ") " + _latestReport.ActionSteps[i],
                    FontSize = 13,
                    Foreground = Palette.TextPrimary,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 0, 0, 5)
                });
            }

            _reportPanel.Visibility = Visibility.Visible;
            _statusText.Text = "✅ تم توليد التقرير التشخيصي بنجاح (" + _latestReport.GeneratedAt + ") — يمكنك حفظه PDF أو نسخه لعبقرينو.";
        }

        private void ExportOrPrintPdf()
        {
            if (_latestReport == null) RunCalculation();
            try
            {
                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    Title = "حفظ التقرير التشخيصي (PDF أو HTML جاهز للطباعة)",
                    Filter = "ملف تقرير PDF (*.pdf)|*.pdf|ملف تقرير للطباعة (*.html)|*.html",
                    FileName = "ABKRINO-Report-" + _currentTool.Id + "-" + DateTime.Now.ToString("yyyyMMdd")
                };
                if (dlg.ShowDialog() != true) return;

                string targetPath = dlg.FileName;
                string htmlContent = BuildPrintableHtml(_latestReport);

                if (targetPath.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    string tmpHtml = Path.Combine(Path.GetTempPath(), "abk_rep_" + Guid.NewGuid().ToString("N") + ".html");
                    File.WriteAllText(tmpHtml, htmlContent, Encoding.UTF8);
                    string edge = FindEdgePath();
                    if (!string.IsNullOrEmpty(edge))
                    {
                        var psi = new ProcessStartInfo(edge, "--headless --disable-gpu --print-to-pdf=\"" + targetPath + "\" \"" + new Uri(tmpHtml).AbsoluteUri + "\"")
                        {
                            CreateNoWindow = true,
                            UseShellExecute = false
                        };
                        var p = Process.Start(psi);
                        if (p != null) p.WaitForExit(8000);
                    }
                    if (File.Exists(targetPath))
                    {
                        _statusText.Text = "🖨️ تم حفظ ملف الـ PDF بنجاح في: " + targetPath;
                        MessageBox.Show("تم حفظ التقرير بصيغة PDF بنجاح:\n" + targetPath, "ABKRINO Report", MessageBoxButton.OK, MessageBoxImage.Information);
                        try { File.Delete(tmpHtml); } catch { }
                        return;
                    }
                    // Fallback to native WPF PrintDialog ("Microsoft Print to PDF")
                    var pd = new PrintDialog();
                    if (pd.ShowDialog() == true)
                    {
                        pd.PrintDocument(((IDocumentPaginatorSource)BuildFlowDoc(_latestReport)).DocumentPaginator, "ABKRINO Diagnostic Report");
                    }
                }
                else
                {
                    File.WriteAllText(targetPath, htmlContent, Encoding.UTF8);
                    Process.Start(new ProcessStartInfo(targetPath) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر تصدير التقرير: " + ex.Message, "تنبيه", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private static string FindEdgePath()
        {
            string[] candidates = new string[]
            {
                @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
                @"C:\Program Files\Microsoft\Edge\Application\msedge.exe"
            };
            foreach (var c in candidates) if (File.Exists(c)) return c;
            return null;
        }

        private static FlowDocument BuildFlowDoc(DiagnosticReport r)
        {
            var doc = new FlowDocument
            {
                FlowDirection = FlowDirection.RightToLeft,
                FontFamily = new FontFamily("Segoe UI, Tahoma"),
                PagePadding = new Thickness(44)
            };
            doc.Blocks.Add(new Paragraph(new Bold(new Run("تقرير ABKRINO التشخيصي التنفيذي — " + r.ToolTitleAr))) { FontSize = 19 });
            doc.Blocks.Add(new Paragraph(new Run("التاريخ: " + r.GeneratedAt + " | التقييم: " + r.HealthBadge)) { FontSize = 12, Foreground = Brushes.DarkSlateGray });
            var list = new System.Windows.Documents.List();
            foreach (var m in r.Metrics) list.ListItems.Add(new ListItem(new Paragraph(new Run(m))));
            doc.Blocks.Add(list);
            doc.Blocks.Add(new Paragraph(new Bold(new Run("التشخيص الجذري:"))) { FontSize = 14 });
            doc.Blocks.Add(new Paragraph(new Run(r.RootDiagnosis)) { FontSize = 13 });
            doc.Blocks.Add(new Paragraph(new Bold(new Run("خطة العمل الموصى بها:"))) { FontSize = 14 });
            var sl = new System.Windows.Documents.List { MarkerStyle = TextMarkerStyle.Decimal };
            foreach (var s in r.ActionSteps) sl.ListItems.Add(new ListItem(new Paragraph(new Run(s))));
            doc.Blocks.Add(sl);
            return doc;
        }

        private static string BuildPrintableHtml(DiagnosticReport r)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html><html lang='ar' dir='rtl'><head><meta charset='UTF-8'/>");
            sb.AppendLine("<title>تقرير ABKRINO — " + System.Net.WebUtility.HtmlEncode(r.ToolTitleAr) + "</title>");
            sb.AppendLine("<style>body{font-family:'Segoe UI',Tahoma,sans-serif;padding:32px;color:#0f172a;line-height:1.75;} .box{border:2px solid #0d9488;border-radius:14px;padding:24px;} h1{margin:0 0 6px;color:#0f172a;font-size:22px;} .meta{color:#475569;font-size:13px;margin-bottom:18px;} li{margin-bottom:8px;font-weight:600;} .diag{background:#f0fdfa;border-right:4px solid #0d9488;padding:14px;border-radius:8px;margin:16px 0;} .ftr{margin-top:24px;font-size:12px;color:#64748b;border-top:1px solid #e2e8f0;padding-top:10px;}</style></head><body><div class='box'>");
            sb.AppendLine("<h1>📊 " + System.Net.WebUtility.HtmlEncode(r.ToolTitleAr) + "</h1>");
            sb.AppendLine("<div class='meta'>تاريخ التقرير: " + r.GeneratedAt + " | التقييم: <strong>" + System.Net.WebUtility.HtmlEncode(r.HealthBadge) + "</strong></div>");
            sb.AppendLine("<h3>المؤشرات الرقمية المحسوبة:</h3><ul>");
            foreach (var m in r.Metrics) sb.AppendLine("<li>" + System.Net.WebUtility.HtmlEncode(m) + "</li>");
            sb.AppendLine("</ul><div class='diag'><strong>🔍 التشخيص الجذري:</strong><br/>" + System.Net.WebUtility.HtmlEncode(r.RootDiagnosis) + "</div>");
            sb.AppendLine("<h3>✅ خطة العمل التنفيذية الموصى بها:</h3><ol>");
            foreach (var s in r.ActionSteps) sb.AppendLine("<li>" + System.Net.WebUtility.HtmlEncode(s) + "</li>");
            sb.AppendLine("</ol><div class='ftr'>صدر بواسطة حزمة برامج ABKRINO المجانية الأوفلاين (www.abkrino.app)</div></div></body></html>");
            return sb.ToString();
        }

        private void SendToAbkrino()
        {
            if (_latestReport == null) RunCalculation();
            try
            {
                Clipboard.SetText(_latestReport.PlainSummaryForAbkrino);
                _statusText.Text = "📋 تم نسخ ملخص التقرير للحافظة! يمكنك لصقه مباشرة في شات عبقرينو.";
                var res = MessageBox.Show(
                    "تم نسخ التقرير التشخيصي بالكامل إلى الحافظة (Clipboard) بنجاح!\n\nهل تريد فتح استوديو عبقرينو الآن لمناقشة خطة التنفيذ على مقاس أرقامك؟",
                    "إرسال التقرير لعبقرينو",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    Process.Start(new ProcessStartInfo("https://www.abkrino.app/planning.html?tool=" + _currentTool.Id) { UseShellExecute = true });
                }
            }
            catch { }
        }

        public void SaveAuthenticScreenshot(string outPngPath)
        {
            Width = 1360;
            Height = 960;
            Measure(new Size(1360, 960));
            Arrange(new Rect(0, 0, 1360, 960));
            UpdateLayout();

            var contentVisual = Content as FrameworkElement;
            if (contentVisual == null) return;
            contentVisual.Measure(new Size(1360, 940));
            contentVisual.Arrange(new Rect(0, 0, 1360, 940));
            contentVisual.UpdateLayout();

            var rtb = new RenderTargetBitmap(1360, 940, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(contentVisual);

            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(rtb));
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPngPath)));
            using (var fs = File.Create(outPngPath))
            {
                enc.Save(fs);
            }
        }
    }

    public static class Program
    {
        private static ToolDef[] BuildCatalog()
        {
            return new ToolDef[]
            {
            new ToolDef(
                "competitor_analysis",
                "فن الحرب التسويقي بدون حرق أسعار",
                "رادار تحليل المنافسين والفجوة الذكية (Competitor Gap Radar)",
                "Competitor Gap & Positioning Matrix",
                "حدد مجالك، وأكتر غلطة المنافسين بيقعوا فيها مع الزباين، والميزة العملية اللي تقدر تلتزم بيها 100%، ومتوسط سعرك.",
                "لما تلاقي منافسين في السوق بيحرقوا أسعار وعايز تكسب الزبون الكويس من غير ما تنزل بسعرك وتخسر هامش ربحك.",
                "شركة توريدات طبية المنافسين بيحرقوا 5% في السعر بس بيتأخروا 4 أيام في التسليم: لما بنت ميزتها على «توريد خلال 24 ساعة + فاتورة وضمان استبدال فوري» كسبت التعاقدات الكبيرة بسعرها الكامل.",
                "competitor_analysis",
                new FieldDef[] { new FieldDef("sector", "1. مجالك أو قطاعك في السوق", "text", "توريد مستلزمات تشغيل وتغليف للمطاعم والكافيهات"), new FieldDef("comp_weakness", "2. أكتر نقطة ضعف أو تقصير عند المنافسين حالياً", "text", "عدم الالتزام بمواعيد التوريد وتغير جودة الخامة من طلبية للتانية"), new FieldDef("your_edge", "3. الميزة الحاسمة اللي تقدر تضمنها 100%", "text", "ثبات الخامة بعينة معتمدة وتوريد في 24 ساعة أو خصم فوري"), new FieldDef("avg_deal_egp", "4. متوسط قيمة الطلبية أو التعاقد (ج.م)", "number", "6500") },
                new string[] { "اليوم: ارفض الدخول في حرب حرق الأسعار، وحوّل نقطة ضعف المنافس إلى «ضمان مكتوب» في عرضك.", "هذا الأسبوع: اعرض على 10 عملاء متضررين من تأخير السوق تجربة طلبية أولى صغيرة لاختبار التزامك.", "خلال 30 يوم: ثبّت عقود توريد أو اشتراك شهري مع العملاء اللي لمسوا فرق الالتزام بنفسهم." }
            ),
            new ToolDef(
                "market_segmentation",
                "مضاعفة الدخل بـ 3 باقات",
                "تجزئة شرائح السوق والتسعير الثلاثي (Market Segmentation)",
                "3-Tier Market Segmentation Pricer",
                "دخّل خدمتك الأساسية، وسعر شريحة البداية الاقتصادية، وسعر شريحة الـ VIP الشاملة، وعدد العملاء المتوقع شهرياً.",
                "لما يكون عندك سعر واحد بس؛ فالعميل الصغير يستغلاه ويمشي، والعميل الكبير يدفع أقل بكتير من القيمة اللي كان مستعد يدفعها!",
                "مركز خدمات رقمية قسّم عرضه لـ 3 شرائح (بداية 300 ج.م • أساسية 2,900 ج.م • شاملة VIP بـ 6,500 ج.م): فكسب ثقة المتردد وكبر متوسط العائد الشهري بـ 62%.",
                "market_segmentation",
                new FieldDef[] { new FieldDef("core_service", "1. المنتج أو الخدمة الأساسية", "text", "خدمات التسويق وأتمتة المبيعات للشركات"), new FieldDef("low_budget_egp", "2. سعر باقة البداية الاقتصادية لكسر التردد (ج.م)", "number", "600"), new FieldDef("vip_budget_egp", "3. سعر باقة الـ VIP المتكاملة شاملة التنفيذ (ج.م)", "number", "6500"), new FieldDef("monthly_clients", "4. إجمالي عدد العملاء المستهدف شهرياً عبر الـ 3 شرائح", "number", "20") },
                new string[] { "اليوم: صمم 3 باقات واضحة: (باقة معاينة آمنة • باقة التشغيل الأساسية الأكثر طلباً • باقة VIP الشاملة).", "هذا الأسبوع: ميّز الباقة الوسطى بوضوح كأفضل قيمة مقابل سعر لأن 60% من المشترين بيميلوا ليها.", "خلال 30 يوم: فعّل مسار ترقية تدريجي (As You Go) ينقل عميل البداية للباقة الأساسية بعد ما يلمس النتيجة." }
            ),
            new ToolDef(
                "value_prop",
                "مدرسة العرض الذي لا يُرفض",
                "مصمم عرض القيمة والضمان (Value Proposition Builder)",
                "Irresistible Value Proposition Designer",
                "اكتب النتيجة النهائية اللي العميل بيحلم بيها، وفي وقت قد إيه هيلمس أول خطوة، وإيه الضمان اللي يرفع المخاطرة من على كتفه.",
                "لما تلاقي العميل فاهم منتجك بس مش متحمس يدفع دلوقتي أو بيحس إن العرض عادي شبه أي حد تاني في السوق.",
                "بدل جملة «بنصمم مواقع»، العرض اتحول إلى «موقع شركتك شغال مربوط بواتساب في 5 أيام عمل، وبمعاينة حية قبل استلام الدفعة النهائية».",
                "value_prop",
                new FieldDef[] { new FieldDef("dream_outcome", "1. النتيجة النهائية الملموسة اللي العميل عايزها", "text", "ضبط مخازن وحسابات المحل بالكامل ومعرفة صافي الربح كل ليلة"), new FieldDef("time_to_result", "2. في وقت قد إيه يلمس أول نتيجة شغالة؟", "text", "تشغيل كامل وتدريب الكاشير خلال 24 ساعة فقط"), new FieldDef("risk_reversal", "3. الضمان العملي اللي يطمن قلب المشتري", "text", "محاكي تجربة حي مجاني + دعم فني وتحديثات مضمونة"), new FieldDef("offer_price_egp", "4. سعر العرض المقترح (ج.م)", "number", "5900") },
                new string[] { "اليوم: احذف المصطلحات المعقدة من عرضك، واكتب (النتيجة + المدة الزمنية + الضمان) في جملة واحدة.", "هذا الأسبوع: ضيف «بونص سرعة» مجاني (مثل استيراد ملف الأصناف جاهز) يشيل مجهود البداية من على العميل.", "خلال 30 يوم: قارن نسبة إغلاق المبيعات بالصياغة الجديدة مقابل الصياغة القديمة." }
            ),
            new ToolDef(
                "unit_economics",
                "خطة التسويق وصحة الحملات الممولة",
                "خطة التسويق واقتصاديات الإعلانات (Marketing Plan & CAC vs LTV)",
                "Marketing Plan & CAC vs LTV Analyzer",
                "دخّل ميزانية الإعلانات الشهرية، وعدد العملاء الفعليين اللي اشتروا من الحملة، وإجمالي صافي ربحك من العميل الواحد (شراء + تكرار).",
                "عشان تكشف فوراً بالورقة والقلم: هل حملاتك الممولة على فيسبوك/إنستجرام/جوجل بتكسبك فعلاً وينفع تكبرها، ولا بتحرق فلوسك في صمت!",
                "متجر صرف 6,000 ج.م إعلانات وجاب 30 مشتري وصافي ربح العميل 500 ج.م: تكلفة العميل (CAC = 200 ج.م) ونسبة الربح للتكلفة (2.5x) وصافي الربح +9,000 ج.م!",
                "unit_economics",
                new FieldDef[] { new FieldDef("ad_spend_egp", "1. إجمالي صرف الإعلانات في الشهر أو الحملة (ج.م)", "number", "6000"), new FieldDef("customers_won", "2. عدد العملاء اللي اشتروا ودفعوا فعلياً من الحملة", "number", "30"), new FieldDef("net_profit_per_customer_egp", "3. صافي ربحك من العميل الواحد شاملاً تكرار الشراء (ج.م)", "number", "550") },
                new string[] { "اليوم: لا تزود ميزانية الإعلان جنيه واحد إذا كانت نسبة (LTV : CAC) أقل من 2.0x — عالج سرعة الرد والعرض أولاً.", "هذا الأسبوع: فعّل إعادة بيع (Upsell / متابعة واتساب للعملاء السابقين) لرفع قيمة العميل LTV بتكلفة إعلان صفر.", "خلال 30 يوم: لما تعدي النسبة 3.0x بثبات، زوّد ميزانية الحملة الرابحة تدريجياً بنسبة 20% كل أسبوع." }
            ),
            new ToolDef(
                "ansoff",
                "بوصلة التوسع التسويقي الآمن",
                "مصفوفة أنسوف لاختيار مسار النمو (Ansoff Growth Matrix)",
                "Ansoff Market Expansion Planner",
                "اكتب سوقك ومنتجك الحالي، ومسار النمو المقترح (نفس السوق / شحن لمحافظات جديدة / منتج جديد)، وميزانية التجربة الأولى.",
                "لما شغلك يستقر في منطقتك وعايز تكبر، ومحتاج تعرف أقل مسار مخاطرة وأعلى عائد تبدأ بيه التوسع.",
                "تاجر جملة في دايرة الرمل بإسكندرية: بدل المغامرة بتصنيع صنف غريب، فتح مسار (تطوير السوق) بالشحن أونلاين لتجار البحيرة وكفر الشيخ بميزانية تجربة 5,000 ج.م وحقق 38,000 ج.م مبيعات.",
                "ansoff",
                new FieldDef[] { new FieldDef("current_market", "1. سوقك ومنتجك الأساسي الحالي", "text", "تجارة جملة مستلزمات كهربائية في إسكندرية"), new FieldDef("growth_choice", "2. مسار التوسع المقترح (تعميق السوق / محافظات جديدة / منتج مكمل)", "text", "فتح البيع والشحن لتجار المحافظات المجاورة عبر كتالوج واتساب"), new FieldDef("budget_egp", "3. الميزانية المرصودة لتجربة التوسع الأولى (ج.م)", "number", "5000") },
                new string[] { "اليوم: ابدأ بتعظيم البيع لقاعدة عملائك الحاليين أولاً لأنها أسرع سيولة بصفر مخاطر.", "هذا الأسبوع: اختبر السوق أو المحافظة الجديدة بعرض محدد وسقف ميزانية صارم لمدة 14 يوم.", "خلال 30 يوم: قيّم العائد الفعلي للتجربة قبل تثبيت أي التزامات ثابتة أو إيجارات جديدة." }
            ),
            new ToolDef(
                "okrs",
                "انضباط التارجت الربع سنوي",
                "مخطط الأهداف والنتائج التسويقية والبيعية (90-Day OKRs)",
                "90-Day Marketing & Sales OKRs",
                "اكتب هدفك الرئيسي للـ 90 يوم الجايين، والرقم الأسبوعي المطلوب تحقيقه، وعدد الأفراد المسؤولين عنه.",
                "لما خطط التسويق والمبيعات تتكتب أول السنة بحماس وبعد أسبوعين الفريق ينساها ومحدش يبقى عارف إحنا سابقين التارجت ولا متأخرين.",
                "شركة حددت هدف 90 يوم: رفع التعاقدات الشهرية 50% عبر نتيجة قياسية أسبوعية = 15 معاينة حية شغالة لعملاء مؤهلين موزعة على 3 أفراد (5 لكل فرد أسبوعياً).",
                "okrs",
                new FieldDef[] { new FieldDef("main_objective", "1. الهدف الرئيسي الحاسم للـ 90 يوم القادمة (Objective)", "text", "الوصول إلى 45 تعاقد شركات نشط ومستقر"), new FieldDef("kr1_target", "2. النتيجة الرقمية المطلوبة كل أسبوع بلا أعذار (Weekly KR)", "number", "15"), new FieldDef("team_size", "3. عدد أفراد الفريق المشاركين في التنفيذ", "number", "3") },
                new string[] { "اليوم: حوّل الهدف العام من أمنية («عايزين نبيع أكتر») إلى رقم أسبوعي محدد لكل فرد في الفريق.", "هذا الأسبوع: اعقد مراجعة 15 دقيقة فقط كل يوم سبت الصبح لقياس الرقم المحقق مقابل المستهدف.", "خلال 30 يوم: كافئ الالتزام بالنتيجة الرقمية وعالج أي عنق زجاجة عطّل الوصول لتارجت الأسبوع." }
            ),
            new ToolDef(
                "pitch_deck",
                "للتعاقدات الكبيرة B2B والشراكات",
                "ملخص عرض المبيعات والشراكات التنفيذي (B2B Pitch Brief)",
                "Executive B2B & Partnership Pitch Builder",
                "دخّل اسم شركتك، وأقوى إنجاز أو رقم حققته لحد دلوقتي، وهدف التوسع أو التعاقد المطلوب، وقيمة الصفقة المستهدفة.",
                "لما تقعد مع مدير مشتريات شركة كبيرة أو شريك محتمل وعايز تعرض شغلك في دقيقتين بهيبة وأرقام واضحة بدون رغي.",
                "شركة توريدات دخلت اجتماع مصنع بملخص من صفحة واحدة (خدمنا 85 عميل بنسبة التزام 98% وهدفنا توفير 15% من هالك التعبئة عندكم) فحصلت على أمر التوريد التجريبي في نفس الجلسة.",
                "pitch_deck",
                new FieldDef[] { new FieldDef("company_name", "1. اسم الشركة أو البراند", "text", "شركة النور للحلول الصناعية والتوريدات"), new FieldDef("traction_now", "2. أقوى رقم أو سابقة أعمال حققتها حتى الآن", "text", "خدمة 95 عميل بمبيعات شهرية مستقرة ونسبة التزام 98%"), new FieldDef("growth_goal", "3. القيمة المحددة اللي بتعرضها على الشريك أو العميل الكبير", "text", "خفض تكلفة التوريد والهالك بنسبة 15% بعقد سنوي ثابت"), new FieldDef("deal_value_egp", "4. القيمة المستهدفة للتعاقد أو الشراكة (ج.م)", "number", "120000") },
                new string[] { "اليوم: اختصر عرضك التنفيذي في صفحة واحدة: (المشكلة المكلفة • حلنا المجرّب • أرقام التزامنا • خطوة البدء).", "هذا الأسبوع: ابعت الملخص لـ 5 شركات مستهدفة مع اقتراح خطوة تجربة أولى محددة المخاطر.", "خلال 30 يوم: وثّق كل قصة نجاح رقمية جديدة لأنها أقوى سلاح إقناع في صفقات الـ B2B." }
            )
            };
        }

        [STAThread]
        public static int Main(string[] args)
        {
            var catalog = BuildCatalog();
            if (args != null && args.Length >= 2 && args[0] == "--screenshot")
            {
                var win = new MainWindow(catalog);
                win.SaveAuthenticScreenshot(args[1]);
                return 0;
            }
            if (args != null && args.Length >= 1 && args[0] == "--self-test")
            {
                foreach (var t in catalog)
                {
                    var d = new Dictionary<string, string>();
                    foreach (var f in t.Fields) d[f.Key] = f.DefaultVal;
                    var rep = ReportCalculator.Compute(t, d);
                    if (rep == null || rep.Metrics.Count == 0 || string.IsNullOrEmpty(rep.RootDiagnosis))
                        return 2;
                }
                Console.WriteLine("SELF_TEST_OK:" + catalog.Length);
                return 0;
            }

            var app = new Application();
            app.Run(new MainWindow(catalog));
            return 0;
        }
    }
}
