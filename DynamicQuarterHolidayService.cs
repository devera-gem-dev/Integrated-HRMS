using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace Siticone_hrms.Services
{
    /// <summary>
    /// Dynamic Quarter-Based Holiday Service
    /// Automatically displays holidays for the current quarter
    /// </summary>
    public class DynamicQuarterHolidayService
    {
        private readonly string connectionString;
        private static readonly HttpClient httpClient = new HttpClient();

        public DynamicQuarterHolidayService(string connString)
        {
            connectionString = connString;
            httpClient.Timeout = TimeSpan.FromSeconds(15);
            if (!httpClient.DefaultRequestHeaders.Contains("User-Agent"))
            {
                httpClient.DefaultRequestHeaders.Add("User-Agent", "HRMS-Holiday-Service/1.0");
            }
        }

        /// <summary>
        /// Gets the current quarter (1-4)
        /// </summary>
        public static int GetCurrentQuarter()
        {
            int month = DateTime.Now.Month;
            return (month - 1) / 3 + 1;
        }

        /// <summary>
        /// Gets the start and end dates for a specific quarter
        /// </summary>
        public static (DateTime start, DateTime end) GetQuarterDateRange(int year, int quarter)
        {
            switch (quarter)
            {
                case 1: // Q1: Jan-Mar
                    return (new DateTime(year, 1, 1), new DateTime(year, 3, 31));
                case 2: // Q2: Apr-Jun
                    return (new DateTime(year, 4, 1), new DateTime(year, 6, 30));
                case 3: // Q3: Jul-Sep
                    return (new DateTime(year, 7, 1), new DateTime(year, 9, 30));
                case 4: // Q4: Oct-Dec
                    return (new DateTime(year, 10, 1), new DateTime(year, 12, 31));
                default:
                    throw new ArgumentException("Quarter must be between 1 and 4");
            }
        }

        /// <summary>
        /// Gets UPCOMING holidays (future only, not past)
        /// </summary>
        public async Task<List<Holiday>> GetUpcomingHolidaysAsync(int monthsAhead = 3)
        {
            DateTime today = DateTime.Now.Date;
            DateTime endDate = today.AddMonths(monthsAhead);

            System.Diagnostics.Debug.WriteLine($"📅 Getting upcoming holidays from {today:MMM dd, yyyy} to {endDate:MMM dd, yyyy}");

            // Get holidays for current year
            var currentYearHolidays = await GetHolidaysAsync(today.Year);

            // If we're near end of year, also get next year's holidays
            var allHolidays = new List<Holiday>(currentYearHolidays);
            if (endDate.Year > today.Year)
            {
                var nextYearHolidays = await GetHolidaysAsync(endDate.Year);
                allHolidays.AddRange(nextYearHolidays);
            }

            // Filter to only UPCOMING holidays (today or future)
            var upcomingHolidays = allHolidays
                .Where(h => h.Date >= today && h.Date <= endDate)
                .OrderBy(h => h.Date)
                .ToList();

            System.Diagnostics.Debug.WriteLine($"✓ Found {upcomingHolidays.Count} upcoming holidays");
            foreach (var h in upcomingHolidays)
            {
                System.Diagnostics.Debug.WriteLine($"  - {h.Date:MMM dd}: {h.Name} (Source: {h.Source})");
            }

            return upcomingHolidays;
        }

        /// <summary>
        /// Gets holidays for a specific quarter
        /// </summary>
        public async Task<List<Holiday>> GetQuarterHolidaysAsync(int year, int quarter)
        {
            var (startDate, endDate) = GetQuarterDateRange(year, quarter);

            System.Diagnostics.Debug.WriteLine($"📅 Getting holidays for Q{quarter} {year} ({startDate:MMM dd} to {endDate:MMM dd})");

            // Get all holidays for the year
            var allHolidays = await GetHolidaysAsync(year);

            // Filter to current quarter only
            var quarterHolidays = allHolidays
                .Where(h => h.Date >= startDate && h.Date <= endDate)
                .OrderBy(h => h.Date)
                .ToList();

            System.Diagnostics.Debug.WriteLine($"✓ Found {quarterHolidays.Count} holidays in Q{quarter} {year}");

            return quarterHolidays;
        }

        /// <summary>
        /// Gets holidays for upcoming quarters (for planning ahead)
        /// </summary>
        public async Task<List<Holiday>> GetUpcomingQuartersHolidaysAsync(int numberOfQuarters = 2)
        {
            List<Holiday> holidays = new List<Holiday>();

            int currentYear = DateTime.Now.Year;
            int currentQuarter = GetCurrentQuarter();

            for (int i = 0; i < numberOfQuarters; i++)
            {
                int targetQuarter = currentQuarter + i;
                int targetYear = currentYear;

                // Handle year rollover
                while (targetQuarter > 4)
                {
                    targetQuarter -= 4;
                    targetYear++;
                }

                var quarterHolidays = await GetQuarterHolidaysAsync(targetYear, targetQuarter);
                holidays.AddRange(quarterHolidays);
            }

            return holidays.OrderBy(h => h.Date).ToList();
        }

        /// <summary>
        /// Gets all holidays for the specified year
        /// </summary>
        private async Task<List<Holiday>> GetHolidaysAsync(int year)
        {
            List<Holiday> holidays = new List<Holiday>();

            try
            {
                // Try online API first
                var onlineHolidays = await FetchFromNagerDateAPIAsync(year);

                if (onlineHolidays != null && onlineHolidays.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"✓ Successfully fetched {onlineHolidays.Count} holidays from API for {year}");
                    holidays.AddRange(onlineHolidays);
                    await CacheHolidaysAsync(onlineHolidays, year);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"⚠ API failed, using cached/calculated data for {year}");
                    var cachedHolidays = await GetCachedHolidaysAsync(year);

                    if (cachedHolidays.Count > 0)
                    {
                        holidays.AddRange(cachedHolidays);
                    }
                    else
                    {
                        holidays.AddRange(GetCalculatedPhilippineHolidays(year));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error: {ex.Message}");
                var cachedHolidays = await GetCachedHolidaysAsync(year);
                holidays.AddRange(cachedHolidays.Count > 0 ? cachedHolidays : GetCalculatedPhilippineHolidays(year));
            }

            // Add local holidays
            holidays.AddRange(GetLocalHolidays(year));

            // Add proclamation holidays
            holidays.AddRange(await GetProclamationHolidaysAsync(year));

            // Remove duplicates
            holidays = holidays
                .GroupBy(h => new { h.Date, h.Name })
                .Select(g => g.First())
                .OrderBy(h => h.Date)
                .ToList();

            return holidays;
        }

        private async Task<List<Holiday>> FetchFromNagerDateAPIAsync(int year)
        {
            try
            {
                string url = $"https://date.nager.at/api/v3/publicholidays/{year}/PH";
                var response = await httpClient.GetStringAsync(url);
                var json = JArray.Parse(response);

                return json.Select(h => new Holiday
                {
                    Date = DateTime.Parse(h["date"].ToString()),
                    Name = h["localName"]?.ToString() ?? h["name"].ToString(),
                    IsRegularHoliday = DetermineIfRegularHoliday(h["name"].ToString()),
                    IsLocalHoliday = false,
                    Source = "nager.date API"
                }).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"API Error: {ex.Message}");
                return null;
            }
        }

        private bool DetermineIfRegularHoliday(string holidayName)
        {
            string[] regularHolidays = new[]
            {
                "New Year's Day", "New Year",
                "Maundy Thursday", "Holy Thursday",
                "Good Friday",
                "Araw ng Kagitingan", "Day of Valor", "Bataan Day",
                "Labor Day", "Labour Day",
                "Independence Day",
                "National Heroes Day",
                "Bonifacio Day",
                "Christmas Day", "Christmas",
                "Rizal Day"
            };

            // Convert to lowercase for case-insensitive comparison
            string lowerHolidayName = holidayName.ToLower();
            return regularHolidays.Any(rh => lowerHolidayName.Contains(rh.ToLower()));
        }

        private List<Holiday> GetCalculatedPhilippineHolidays(int year)
        {
            var holidays = new List<Holiday>();

            // Fixed date regular holidays
            holidays.Add(new Holiday { Date = new DateTime(year, 1, 1), Name = "New Year's Day", IsRegularHoliday = true, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 4, 9), Name = "Araw ng Kagitingan", IsRegularHoliday = true, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 5, 1), Name = "Labor Day", IsRegularHoliday = true, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 6, 12), Name = "Independence Day", IsRegularHoliday = true, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 11, 30), Name = "Bonifacio Day", IsRegularHoliday = true, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 12, 25), Name = "Christmas Day", IsRegularHoliday = true, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 12, 30), Name = "Rizal Day", IsRegularHoliday = true, Source = "Calculated" });

            // Moveable regular holidays
            holidays.Add(new Holiday { Date = GetHolyThursday(year), Name = "Maundy Thursday", IsRegularHoliday = true, Source = "Calculated" });
            holidays.Add(new Holiday { Date = GetGoodFriday(year), Name = "Good Friday", IsRegularHoliday = true, Source = "Calculated" });
            holidays.Add(new Holiday { Date = GetLastMondayOfAugust(year), Name = "National Heroes Day", IsRegularHoliday = true, Source = "Calculated" });

            // Special non-working holidays
            var chineseNewYear = GetChineseNewYear(year);
            holidays.Add(new Holiday { Date = chineseNewYear, Name = "Chinese New Year", IsRegularHoliday = false, Source = "Calculated" });

            holidays.Add(new Holiday { Date = new DateTime(year, 2, 14), Name = "Valentine's Day", IsRegularHoliday = false, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 2, 25), Name = "EDSA People Power Revolution Anniversary", IsRegularHoliday = false, Source = "Calculated" });
            holidays.Add(new Holiday { Date = GetBlackSaturday(year), Name = "Black Saturday", IsRegularHoliday = false, Source = "Calculated" });

            var eidAlFitr = GetEidAlFitr(year);
            holidays.Add(new Holiday { Date = eidAlFitr, Name = "Eid al-Fitr", IsRegularHoliday = false, Source = "Calculated" });

            holidays.Add(new Holiday { Date = new DateTime(year, 8, 21), Name = "Ninoy Aquino Day", IsRegularHoliday = false, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 11, 1), Name = "All Saints' Day", IsRegularHoliday = false, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 11, 2), Name = "All Souls' Day", IsRegularHoliday = false, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 12, 8), Name = "Feast of the Immaculate Conception", IsRegularHoliday = false, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 12, 24), Name = "Christmas Eve", IsRegularHoliday = false, Source = "Calculated" });
            holidays.Add(new Holiday { Date = new DateTime(year, 12, 31), Name = "New Year's Eve", IsRegularHoliday = false, Source = "Calculated" });

            return holidays;
        }

        private DateTime GetChineseNewYear(int year)
        {
            Dictionary<int, DateTime> dates = new Dictionary<int, DateTime>
            {
                { 2024, new DateTime(2024, 2, 10) },
                { 2025, new DateTime(2025, 1, 29) },
                { 2026, new DateTime(2026, 2, 17) },  // Year of the Horse
                { 2027, new DateTime(2027, 2, 6) },
                { 2028, new DateTime(2028, 1, 26) },
                { 2029, new DateTime(2029, 2, 13) },
                { 2030, new DateTime(2030, 2, 3) },
                { 2031, new DateTime(2031, 1, 23) },
                { 2032, new DateTime(2032, 2, 11) },
                { 2033, new DateTime(2033, 1, 31) },
                { 2034, new DateTime(2034, 2, 19) },
                { 2035, new DateTime(2035, 2, 8) }
            };
            return dates.ContainsKey(year) ? dates[year] : new DateTime(year, 2, 1);
        }

        private DateTime GetEidAlFitr(int year)
        {
            Dictionary<int, DateTime> dates = new Dictionary<int, DateTime>
            {
                { 2024, new DateTime(2024, 4, 10) },
                { 2025, new DateTime(2025, 3, 30) },
                { 2026, new DateTime(2026, 3, 20) },  // Approximate
                { 2027, new DateTime(2027, 3, 9) },
                { 2028, new DateTime(2028, 2, 26) },
                { 2029, new DateTime(2029, 2, 14) },
                { 2030, new DateTime(2030, 2, 4) },
                { 2031, new DateTime(2031, 1, 24) },
                { 2032, new DateTime(2032, 1, 13) },
                { 2033, new DateTime(2033, 1, 2) },
                { 2034, new DateTime(2034, 12, 23) },
                { 2035, new DateTime(2035, 12, 12) }
            };
            return dates.ContainsKey(year) ? dates[year] : new DateTime(year, 3, 1);
        }

        private List<Holiday> GetLocalHolidays(int year)
        {
            return new List<Holiday>
            {
                new Holiday { Date = new DateTime(year, 5, 5), Name = "SJDM Foundation Day", IsRegularHoliday = false, IsLocalHoliday = true, Source = "Local" },
                new Holiday { Date = new DateTime(year, 8, 15), Name = "Bulacan Foundation Day", IsRegularHoliday = false, IsLocalHoliday = true, Source = "Local" }
            };
        }

        private async Task<List<Holiday>> GetProclamationHolidaysAsync(int year)
        {
            List<Holiday> holidays = new List<Holiday>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();
                    string query = @"SELECT HolidayDate, HolidayName, IsRegularHoliday, ProclamationNumber 
                                   FROM ProclamationHolidays 
                                   WHERE YEAR(HolidayDate) = @Year AND IsActive = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Year", year);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string proc = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                holidays.Add(new Holiday
                                {
                                    Date = reader.GetDateTime(0),
                                    Name = reader.GetString(1) + (string.IsNullOrEmpty(proc) ? "" : $" ({proc})"),
                                    IsRegularHoliday = reader.GetBoolean(2),
                                    Source = "Proclamation"
                                });
                            }
                        }
                    }
                }
            }
            catch { }
            return holidays;
        }

        private async Task CacheHolidaysAsync(List<Holiday> holidays, int year)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();
                    string deleteQuery = "DELETE FROM CachedHolidays WHERE YEAR(HolidayDate) = @Year AND Source != 'Proclamation'";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Year", year);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    string insertQuery = @"INSERT INTO CachedHolidays 
                        (HolidayDate, HolidayName, IsRegularHoliday, IsLocalHoliday, Source, CachedDate) 
                        VALUES (@Date, @Name, @IsRegular, @IsLocal, @Source, @CachedDate)";

                    foreach (var holiday in holidays)
                    {
                        using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Date", holiday.Date);
                            cmd.Parameters.AddWithValue("@Name", holiday.Name);
                            cmd.Parameters.AddWithValue("@IsRegular", holiday.IsRegularHoliday);
                            cmd.Parameters.AddWithValue("@IsLocal", holiday.IsLocalHoliday);
                            cmd.Parameters.AddWithValue("@Source", holiday.Source ?? "Unknown");
                            cmd.Parameters.AddWithValue("@CachedDate", DateTime.Now);
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }
            }
            catch { }
        }

        private async Task<List<Holiday>> GetCachedHolidaysAsync(int year)
        {
            List<Holiday> holidays = new List<Holiday>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();
                    string query = @"SELECT HolidayDate, HolidayName, IsRegularHoliday, IsLocalHoliday, Source 
                                   FROM CachedHolidays 
                                   WHERE YEAR(HolidayDate) = @Year 
                                   AND DATEDIFF(day, CachedDate, GETDATE()) <= 30";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Year", year);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                holidays.Add(new Holiday
                                {
                                    Date = reader.GetDateTime(0),
                                    Name = reader.GetString(1),
                                    IsRegularHoliday = reader.GetBoolean(2),
                                    IsLocalHoliday = reader.GetBoolean(3),
                                    Source = reader.IsDBNull(4) ? "Cached" : reader.GetString(4) + " (Cached)"
                                });
                            }
                        }
                    }
                }
            }
            catch { }
            return holidays;
        }

        private DateTime GetHolyThursday(int year) => GetEasterSunday(year).AddDays(-3);
        private DateTime GetGoodFriday(int year) => GetEasterSunday(year).AddDays(-2);
        private DateTime GetBlackSaturday(int year) => GetEasterSunday(year).AddDays(-1);

        private DateTime GetEasterSunday(int year)
        {
            int a = year % 19;
            int b = year / 100;
            int c = year % 100;
            int d = b / 4;
            int e = b % 4;
            int f = (b + 8) / 25;
            int g = (b - f + 1) / 3;
            int h = (19 * a + b - d - g + 15) % 30;
            int i = c / 4;
            int k = c % 4;
            int l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;
            int month = (h + l - 7 * m + 114) / 31;
            int day = ((h + l - 7 * m + 114) % 31) + 1;
            return new DateTime(year, month, day);
        }

        private DateTime GetLastMondayOfAugust(int year)
        {
            DateTime lastDay = new DateTime(year, 8, 31);
            while (lastDay.DayOfWeek != DayOfWeek.Monday)
                lastDay = lastDay.AddDays(-1);
            return lastDay;
        }
    }
}