using System.Data;

namespace API.Helper.Util
{
    public static class GlobalUtil
    {
        // init static dictinary of string string and return the value of the key
        public static string GetDictionaryValueAsString(string key)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>
        {
            { "sacharStatusId".ToLower(), "שכר" },
            { "bituachLeumiStatusId".ToLower(), "ביטוח לאומי" },
            { "nikuimStatusId".ToLower(), "ניקויים" },
            { "pensiaStatusId".ToLower(), "פנסיה" },
            { "tofes100StatusId".ToLower(), "תופס 100" },
            { "maamStatusId".ToLower(), "מע\"מ" },
            { "mikdamotStatusId".ToLower(), "מקדמות" },
            { "ksafimStatusId".ToLower(), "כספים" },
            { "hatamotBankStatusId".ToLower(), "התאמות בנק" },
            { "hatamotCartisimStatusId".ToLower(), "התאמות כרטיסים" }
        };

            string lowerKey = key.ToLower();
            if (dict.TryGetValue(lowerKey, out string value))
            {
                return value;
            }

            return string.Empty;
        }

        public static DataTable ToDataTable(IEnumerable<int> list)
        {
            var table = new DataTable();
            table.Columns.Add("Value", typeof(int));

            if (list != null)
            {
                foreach (var item in list)
                {
                    table.Rows.Add(item);
                }
            }

            return table;
        }

        public static string GetDayName(DayOfWeek dayOfWeek, string language = "he")
        {
            if (language.ToLower() == "en")
            {
                switch (dayOfWeek)
                {
                    case DayOfWeek.Sunday:
                        return "Sunday";
                    case DayOfWeek.Monday:
                        return "Monday";
                    case DayOfWeek.Tuesday:
                        return "Tuesday";
                    case DayOfWeek.Wednesday:
                        return "Wednesday";
                    case DayOfWeek.Thursday:
                        return "Thursday";
                    case DayOfWeek.Friday:
                        return "Friday";
                    case DayOfWeek.Saturday:
                        return "Saturday";
                    default:
                        return "";
                }
            }
            else // Default to Hebrew
            {
                switch (dayOfWeek)
                {
                    case DayOfWeek.Sunday:
                        return "ראשון";
                    case DayOfWeek.Monday:
                        return "שני";
                    case DayOfWeek.Tuesday:
                        return "שלישי";
                    case DayOfWeek.Wednesday:
                        return "רביעי";
                    case DayOfWeek.Thursday:
                        return "חמישי";
                    case DayOfWeek.Friday:
                        return "שישי";
                    case DayOfWeek.Saturday:
                        return "שבת";
                    default:
                        return "";
                }
            }
        }
    }
}
