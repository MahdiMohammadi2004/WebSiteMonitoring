
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace WebSiteMonitoring.Services
{
    public static class ConvertTo
    {
        public static bool IsNullOrWhiteSpace([NotNullWhen(false)] string? value)
        {
            if (value == null) return true;

            for (int i = 0; i < value.Length; i++)
            {
                if (!char.IsWhiteSpace(value[i])) return false;
            }

            return true;
        }
        public static bool ThisIsNullOrWhiteSpace([NotNullWhen(false)] this string? value)
        {
            if (value == null) return true;

            for (int i = 0; i < value.Length; i++)
            {
                if (!char.IsWhiteSpace(value[i])) return false;
            }

            return true;
        }

        // متد اعتبارسنجی تاریخ شمسی
        public static bool IsValidShamsiDate(string shamsiDate)
        {
            if (string.IsNullOrEmpty(shamsiDate))
                return false;

            var parts = shamsiDate.Split('/');
            return parts.Length == 3 && int.TryParse(parts[0], out int year) &&
                   int.TryParse(parts[1], out int month) && int.TryParse(parts[2], out int day) &&
                   year > 1300 && month >= 1 && month <= 12 && day >= 1 && day <= 31;
        }

        public static string ConvertDaysToYearsMonths(this int days)
        {
            int years = days / 365;
            int remainingDays = days % 365;
            int months = remainingDays / 30;
            remainingDays = remainingDays % 30;

            string result = "";

            if (years > 0)
            {
                result += $"{years} سال ";
            }

            if (months > 0)
            {
                result += $"{months} ماه ";
            }

            if (months <= 11 && years < 1 && (remainingDays > 0 || result == ""))
            {
                result += $"{remainingDays} روز";
            }

            return result.Trim();
        }
        public static string FixPersianChars(this string Value)
        {
            return Value.Replace("ﮎ", "ک").Replace("ﮏ", "ک").Replace("ﮐ", "ک").Replace("ﮑ", "ک").Replace("ك", "ک").Replace("ي", "ی")
                        .Replace("ئ", "ی").Replace("ى", "ی").Replace(" ", " ").Replace("‌", " ").Replace("ٔ", "").Replace("ھ", "ه")
                        .Replace("دِ", "د").Replace("بِ", "ب").Replace("زِ", "ز").Replace("شِ", "ش").Replace("سِ", "س");
        }
        public static bool isSafeEnglishString(this string input)
        {
            // Define a pattern that includes a-Z, 0-9, and specific special characters (@#$%*)
            string pattern = "^[a-zA-Z0-9._-]+$";

            return Regex.IsMatch(input, pattern);
        }

        public static bool isSafePersianString(this string input)
        {
            // This pattern includes English letters (a-Z), numbers (0-9), and the special characters ., -, _
            // as well as Persian and Arabic characters.
            // The Unicode range for Persian and Arabic characters generally falls
            // within [\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF\uFB50-\uFDFF\uFE70-\uFEFF].
            // Whitespace (\s) is also allowed.
            string pattern = @"^[a-zA-Z0-9._\-\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF\uFB50-\uFDFF\uFE70-\uFEFF\s]+$";

            return Regex.IsMatch(input, pattern);
        }

        public static bool IsValid11DigitNumber(this string input)
        {
            // Define a pattern that matches a string containing exactly 11 digits
            //string pattern = @"^\d{11}$";

            // start with 09
            string pattern = @"^09\d{9}$";

            return Regex.IsMatch(input, pattern);
        }
        public static bool IsDigitsOnly(this string input)
        {
            // Define a pattern that matches a string containing only digits 0-9
            string pattern = @"^\d+$";

            return Regex.IsMatch(input, pattern);
        }

        public static string ToShamsi(this DateTime gregorianDate)
        {
            PersianCalendar pc = new PersianCalendar();
            int year = pc.GetYear(gregorianDate);
            int month = pc.GetMonth(gregorianDate);
            int day = pc.GetDayOfMonth(gregorianDate);

            return $"{year}/{month.ToString().PadLeft(2, '0')}/{day.ToString().PadLeft(2, '0')}";
        }
        private static string CleanText(this string Str)
        {
            Str = Str.Replace("(", " ");
            Str = Str.Replace(")", " ");
            Str = Str.Replace("{", " ");
            Str = Str.Replace("}", " ");
            Str = Str.Replace("[", " ");
            Str = Str.Replace("]", " ");
            return Str;

        }


        public static int ToIntFromString(this string input)
        {
            if (int.TryParse(input, out int result))
            {
                return result;
            }
            else
            {
                return 0; // Default value
            }
        }
        public static long ToLongFromString(this string input)
        {
            if (long.TryParse(input, out long result))
            {
                return result;
            }
            else
            {
                return 0; // Default value
            }
        }

        public static string ConvertToShamsiDate(this DateTime utcDateTime, bool includeTime = false)
        {
            PersianCalendar persianCalendar = new PersianCalendar();
            TimeZoneInfo iranTimeZone;

            try
            {
                // تلاش برای پیدا کردن منطقه زمانی در سیستم‌های مختلف
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    iranTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");
                }
                else
                {
                    iranTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tehran");
                }
            }
            catch
            {
                // اگر منطقه زمانی پیدا نشد، از اختلاف ثابت +3:30 استفاده می‌کنیم
                iranTimeZone = TimeZoneInfo.CreateCustomTimeZone(
                    "Iran_Standard_Time",
                    new TimeSpan(3, 30, 0),
                    "Iran Standard Time",
                    "Iran Standard Time");
            }
            try
            {
                DateTime localDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, iranTimeZone);
                if (includeTime)
                {
                    return $"{persianCalendar.GetYear(localDateTime)}/{persianCalendar.GetMonth(localDateTime):D2}/{persianCalendar.GetDayOfMonth(localDateTime):D2} {localDateTime:HH:mm:ss}";
                }
                else
                {
                    return $"{persianCalendar.GetYear(localDateTime)}/{persianCalendar.GetMonth(localDateTime):D2}/{persianCalendar.GetDayOfMonth(localDateTime):D2}";
                }
            }
            catch (Exception ex)
            {
                // خطا را لاگ کنید یا برگردانید
                throw;
            }
        }

        public static string ToShamsiWithTime(this DateTime utcDateTime)
        {
            return utcDateTime.ConvertToShamsiDate(includeTime: true);
        }

        public static DateTime? ConvertShamsiToUtcDateTime(this string shamsiDate)
        {
            PersianCalendar persianCalendar = new PersianCalendar();
            TimeZoneInfo iranTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tehran");

            // Parse the input Shamsi date string
            string[] parts = shamsiDate.Split(new char[] { '/', ' ', ':' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 3)
            {
                int year = int.Parse(parts[0]);
                int month = int.Parse(parts[1]);
                int day = int.Parse(parts[2]);

                // If time is provided, parse it
                int hour = 0, minute = 0, second = 0;
                if (parts.Length >= 4)
                {
                    hour = int.Parse(parts[3]);
                }
                if (parts.Length >= 5)
                {
                    minute = int.Parse(parts[4]);
                }
                if (parts.Length == 6)
                {
                    second = int.Parse(parts[5]);
                }

                // Create a DateTime object in the Persian calendar
                DateTime persianDateTime = persianCalendar.ToDateTime(year, month, day, hour, minute, second, 0);

                // Convert Persian date to UTC
                DateTime utcResult = TimeZoneInfo.ConvertTimeToUtc(persianDateTime, iranTimeZone);
                return utcResult;
            }
            else
                throw new ArgumentException("Invalid Shamsi Date format.");
        }

        public static string ConvertEnglishNumbersToPersian(this string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return input;
            }

            StringBuilder result = new StringBuilder();
            char[] persianNumbers = new char[] { '۰', '۱', '۲', '۳', '۴', '۵', '۶', '۷', '۸', '۹' };

            foreach (char c in input)
            {
                if (char.IsDigit(c) && c >= '0' && c <= '9')
                {
                    result.Append(persianNumbers[c - '0']);
                }
                else
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }
        public static bool CheckStringIsSafeToSend(this string inputString)
        {
            // تبدیل رشته ورودی برای اطمینان از حالت یکسان حروف
            inputString = inputString.ToLower();
            List<string> badWords = new List<string>([]);
            #region filter
            badWords.AddRange(["خامنه ای","خمینی","نظام جمهوری " ,"جمهوری اسلامی","جنده","حروم زاده","کیرم","تو کس","خواهرت","مادرت","زنازاده","دالکت","نظام دزد","ظالم","گوز","لجن","کثافت","بی شرف","بیشعور","گوه","کون","کیری","کسکش","بی ناموس",
        "سگ پدر",
        "پدرسگ",
        "شاش",
        "ریدن",
        "ریدی",
        "کونی",
        "دیوس",
        "انی",
        "گهی",
        "بی پدر",
        "مادرسگ",
        "بی ناموس",
        "جنده",
        "گایدی",
        "گایدن",
        "کیر",
        "کیروکس",
        "عمتو",
        "خفه شو",
        "خفه",
        "خفه خون",
        "مرض داری",
        "مرضداری",
        "گردن دراز",
        "خری",
        "گاوی",
        "اسبی",
        "سگی",
        "حیوانی",
        "دهنتوببند",
        "انگل",
        "آشغال",
        "خرفت",
        "پپه",
        "خنگ",
        "دکل",
        "دله",
        "قرتی",
        "گوزو",
        "کونده",
        "کون ده",
        "گاگول",
        "ابله",
        "گنده گوز",
        "کس",
        "کله کیری",
        "گشاد",
        "دخترقرتی",
        "خواهرجنده",
        "مادرجنده",
        "لخت",
        "بخورش",
        "بپرسرش",
        "بپرروش",
        "بیابخورش",
        "میخوریش",
        "بمال",
        "دیوس خان",
        "زرنزن",
        "زنشو",
        "زنتو",
        "زن جنده",
        "بکنمت",
        "بکن",
        "بکن توش",
        "بکنش",
        "لز",
        "سکس",
        "سکسی",
        "ساک",
        "ساک بزن",
        "پورن",
        "سکسیی",
        "کونن",
        "کیرر",
        "جاکش",
        "انی",
        "بدبخت",
        "خایه",
        "خایه مال",
        "خایه خور",
        "ممه",
        "ممه خور",
        "دخترجنده",
        "خارکسده",
        "کس ننت",
        "کیردوس",
        "مادرکونی",
        "خارکسده",
        "خارکس ده",
        "کیروکس",
        "کس و کیر",
        "زنا",
        "زنازاده",
        "ولدزنا",
        "ملنگ",
        "سادیسمی",
        "فاحشه",
        "خانم جنده",
        "فاحشه خانم",
        "سیکتیر",
        "سسکی",
        "کس خیس",
        "حشری",
        "گاییدن",
        "بکارت",
        "داف",
        "بچه کونی",
        "کسشعر",
        "سرکیر",
        "سوراخ کون",
        "حشری شدن",
        "کس کردن",
        "کس دادن",
        "بکن بکن",
        "شق کردن",
        "کس لیسیدن",
        "آب کیر",
        "جاکش",
        "جلق زدن",
        "جنده خانه",
        "شهوتی",
        "عن",
        "کردن",
        "کردنی",
        "کس لیس",
        "کس کش",
        "کوس",
        "کیرمکیدن",
        "لاکونی",
        "پستان",
        "آلت",
        "آلت تناسلی",
        "نرکده",
        "مالوندن",
        "سولاخ",
        "جنسی",
        "دوجنسه",
        "سگ تو روحت",
        "بی غیرت",
        "نعشه",
        "بی عفت",
        "مادرقهوه",
        "پلشت",
        "پریود",
        "کله کیری",
        "کیرناز",
        "پشمام",
        "لختی",
        "کسکیر",
        "دوست دختر",
        "دوست پسر",
        "کونشو",
        "دول",
        "شنگول",
        "کیردراز",
        "داف ناز",
        "سکسیم",
        "کوص",
        "ساکونی",
        "کون گنده",
        "سکسی باش",
        "کسخل",
        "صیغه ای",
        "گوش دراز",
        "درازگوش",
        "توله سگ",
        "خز",
        "ماچ",
        "ماچ کردنی",
        "اسکل",
        "هیز",
        "بیناموس",
        "اوسکل",
        "بی آبرو",
        "لاشی",
        "لاش گوشت",
        "باسن",
        "جکس",
        "سگ صفت",
        "کصکش",
        "مشروب",
        "عرق خور",
        "سکس چت",
        "جوون",
        "سرخور",
        "کلفت",
        "حشر",
        "لاس",
        "زارت",
        "رشتیf",
        "ترک",
        "فارس",
        "لر",
        "عرب",
        "خر",
        "گاو",
        "اسب",
        "گوسفند",
        "کرم",
        "الاق",
        "الاغ",
        "احمق",
        "بی شعور",
        "حرومزاده",
        "کونی",
        "گه",
        "مادر جنده",
        "کث",
        "کص",
        "پسون",
        "خارکسّه",
        "دهن گاییده",
        "دهن سرویس",
        "پدر سگ",
        "پدر سوخته",
        "پدر صلواتی",
        "لامصب",
        "زنیکه",
        "مرتیکه",
        "مردیکه",
        "بی خایه",
        "عوضی",
        "اسگل",
        "اوسکل",
        "اوسگل",
        "اوصگل",
        "اوصکل",
        "دیوث",
        "دیوص",
        "قرمصاق",
        "قرمساق",
        "غرمساق",
        "غرمصاق",
        "فیلم سوپر",
        "چاقال",
        "چاغال",
        "چس خور",
        "کس خور",
        "کس خل",
        "کوس خور",
        "کوس خل",
        "کص لیس",
        "کث لیس",
        "کس لیس",
        "کوص لیس",
        "کوث لیس",
        "کوس لیس"]);
            #endregion filter
            foreach (var word in badWords)
            {
                if (inputString.Contains(word))
                {
                    return false; // یافتن کلمه نامناسب
                }
            }
            return true; // هیچ کلمه نامناسبی یافت نشد
        }
    }
}
