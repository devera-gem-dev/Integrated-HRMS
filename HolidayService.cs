using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Siticone_hrms.Services
{
    public class HolidayService
    {
        private readonly string connectionString;
        private static readonly HttpClient httpClient = new HttpClient();

        public HolidayService(string connString)
        {
            connectionString = connString;
            httpClient.Timeout = TimeSpan.FromSeconds(10);
        }

        /// <summary>
        /// Gets all holidays for the specified year, combining online data with local holidays
        /// </summary>
        public async Task<List<Holiday>> GetHolidaysAsync(int year)
        {
            List<Holiday> holidays = new List<Holiday>();

            try
            {
                // Try to get online holidays first
                var onlineHolidays = await FetchOnlineHolidaysAsync(year);
                if (onlineHolidays != null && onlineHolidays.Count > 0)
                {
                    holidays.AddRange(onlineHolidays);
                    // Cache the online holidays
                    await CacheHolidaysAsync(onlineHolidays, year);
                }
                else
                {
                    // Fallback to cached holidays
                    holidays.AddRange(await GetCachedHolidaysAsync(year));
                }
            }
            catch
            {
                // If online fetch fails, use cached data
                holidays.AddRange(await GetCachedHolidaysAsync(year));
            }

            // Add local holidays (Bulacan-specific)
            holidays.AddRange(GetLocalHolidays(year));

            // Remove duplicates and sort
            holidays = holidays
                .GroupBy(h => new { h.Date, h.Name })
                .Select(g => g.First())
                .OrderBy(h => h.Date)
                .ToList();

            return holidays;
        }

        /// <summary>
        /// Fetches holidays from Philippine government API
        /// </summary>
        private async Task<List<Holiday>> FetchOnlineHolidaysAsync(int year)
        {
            try
            {
                // Option 1: Using Philippine Calendar API (Calendarific)
                // You need to get a free API key from https://calendarific.com/
                string apiKey = "YOUR_CALENDARIFIC_API_KEY"; // Replace with actual key
                string url = $"https://calendarific.com/api/v2/holidays?api_key={apiKey}&country=PH&year={year}";

                var response = await httpClient.GetStringAsync(url);
                var result = JsonConvert.DeserializeObject<CalendarificResponse>(response);

                if (result?.Response?.Holidays != null)
                {
                    return result.Response.Holidays
                        .Where(h => h.Type.Contains("National holiday") || h.Type.Contains("Observance"))
                        .Select(h => new Holiday
                        {
                            Date = DateTime.Parse(h.Date.Iso),
                            Name = h.Name,
                            IsRegularHoliday = h.Type.Contains("National holiday"),
                            IsLocalHoliday = false,
                            Source = "Online - Calendarific"
                        })
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching online holidays: {ex.Message}");
            }

            // Fallback to hardcoded list if API fails
            return GetHardcodedHolidays(year);
        }

        /// <summary>
        /// Gets hardcoded Philippine holidays (fallback)
        /// </summary>
        private List<Holiday> GetHardcodedHolidays(int year)
        {
            var holidays = new List<Holiday>
            {
                // Regular Holidays
                new Holiday { Date = new DateTime(year, 1, 1), Name = "New Year's Day", IsRegularHoliday = true },
                new Holiday { Date = GetHolyThursday(year), Name = "Maundy Thursday", IsRegularHoliday = true },
                new Holiday { Date = GetGoodFriday(year), Name = "Good Friday", IsRegularHoliday = true },
                new Holiday { Date = GetBlackSaturday(year), Name = "Black Saturday", IsRegularHoliday = false },
                new Holiday { Date = new DateTime(year, 4, 9), Name = "Araw ng Kagitingan (Day of Valor)", IsRegularHoliday = true },
                new Holiday { Date = new DateTime(year, 5, 1), Name = "Labor Day", IsRegularHoliday = true },
                new Holiday { Date = new DateTime(year, 6, 12), Name = "Independence Day", IsRegularHoliday = true },
                new Holiday { Date = GetLastMondayOfAugust(year), Name = "National Heroes Day", IsRegularHoliday = true },
                new Holiday { Date = new DateTime(year, 11, 30), Name = "Bonifacio Day", IsRegularHoliday = true },
                new Holiday { Date = new DateTime(year, 12, 25), Name = "Christmas Day", IsRegularHoliday = true },
                new Holiday { Date = new DateTime(year, 12, 30), Name = "Rizal Day", IsRegularHoliday = true },
                
                // Special Non-Working Holidays
                new Holiday { Date = new DateTime(year, 2, 14), Name = "Valentine's Day", IsRegularHoliday = false },
                new Holiday { Date = new DateTime(year, 2, 25), Name = "EDSA People Power Revolution Anniversary", IsRegularHoliday = false },
                new Holiday { Date = new DateTime(year, 8, 21), Name = "Ninoy Aquino Day", IsRegularHoliday = false },
                new Holiday { Date = new DateTime(year, 11, 1), Name = "All Saints' Day", IsRegularHoliday = false },
                new Holiday { Date = new DateTime(year, 11, 2), Name = "All Souls' Day", IsRegularHoliday = false },
                new Holiday { Date = new DateTime(year, 12, 8), Name = "Feast of the Immaculate Conception", IsRegularHoliday = false },
                new Holiday { Date = new DateTime(year, 12, 24), Name = "Christmas Eve", IsRegularHoliday = false },
                new Holiday { Date = new DateTime(year, 12, 31), Name = "New Year's Eve", IsRegularHoliday = false },
            };

            return holidays;
        }

        /// <summary>
        /// Gets local holidays specific to San Jose del Monte, Bulacan
        /// </summary>
        private List<Holiday> GetLocalHolidays(int year)
        {
            return new List<Holiday>
            {
                new Holiday { Date = new DateTime(year, 5, 5), Name = "SJDM Foundation Day", IsRegularHoliday = false, IsLocalHoliday = true },
                new Holiday { Date = new DateTime(year, 8, 15), Name = "Bulacan Foundation Day", IsRegularHoliday = false, IsLocalHoliday = true }
            };
        }

        /// <summary>
        /// Caches holidays in the database
        /// </summary>
        private async Task CacheHolidaysAsync(List<Holiday> holidays, int year)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();

                    // Clear existing cache for the year
                    string deleteQuery = "DELETE FROM CachedHolidays WHERE YEAR(HolidayDate) = @Year AND IsLocalHoliday = 0";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Year", year);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    // Insert new cache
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
                            cmd.Parameters.AddWithValue("@Source", holiday.Source ?? "Hardcoded");
                            cmd.Parameters.AddWithValue("@CachedDate", DateTime.Now);
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error caching holidays: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets cached holidays from database
        /// </summary>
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
                                   WHERE YEAR(HolidayDate) = @Year";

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
                                    Source = reader.IsDBNull(4) ? "Cached" : reader.GetString(4)
                                });
                            }
                        }
                    }
                }

                // If no cached data, return hardcoded
                if (holidays.Count == 0)
                {
                    holidays = GetHardcodedHolidays(year);
                }
            }
            catch
            {
                // Fallback to hardcoded
                holidays = GetHardcodedHolidays(year);
            }

            return holidays;
        }

        /// <summary>
        /// Check if cache needs refresh (older than 7 days)
        /// </summary>
        public async Task<bool> ShouldRefreshCacheAsync(int year)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();

                    string query = @"SELECT MAX(CachedDate) FROM CachedHolidays 
                                   WHERE YEAR(HolidayDate) = @Year";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Year", year);
                        var result = await cmd.ExecuteScalarAsync();

                        if (result == null || result == DBNull.Value)
                            return true;

                        DateTime lastCached = Convert.ToDateTime(result);
                        return (DateTime.Now - lastCached).TotalDays > 7;
                    }
                }
            }
            catch
            {
                return true;
            }
        }

        // Easter calculation methods
        private DateTime GetHolyThursday(int year)
        {
            DateTime easter = GetEasterSunday(year);
            return easter.AddDays(-3);
        }

        private DateTime GetGoodFriday(int year)
        {
            DateTime easter = GetEasterSunday(year);
            return easter.AddDays(-2);
        }

        private DateTime GetBlackSaturday(int year)
        {
            DateTime easter = GetEasterSunday(year);
            return easter.AddDays(-1);
        }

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
            {
                lastDay = lastDay.AddDays(-1);
            }
            return lastDay;
        }
    }

    // API Response Models for Calendarific
    public class CalendarificResponse
    {
        [JsonProperty("response")]
        public CalendarificData Response { get; set; }
    }

    public class CalendarificData
    {
        [JsonProperty("holidays")]
        public List<CalendarificHoliday> Holidays { get; set; }
    }

    public class CalendarificHoliday
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("date")]
        public CalendarificDate Date { get; set; }

        [JsonProperty("type")]
        public List<string> Type { get; set; }
    }

    public class CalendarificDate
    {
        [JsonProperty("iso")]
        public string Iso { get; set; }
    }

    // Updated Holiday class
    public class Holiday
    {
        public DateTime Date { get; set; }
        public string Name { get; set; }
        public bool IsRegularHoliday { get; set; }
        public bool IsLocalHoliday { get; set; }
        public string Source { get; set; }
    }
}