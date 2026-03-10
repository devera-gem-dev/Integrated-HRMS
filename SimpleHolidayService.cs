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
    /// Simple Holiday Service that works without API keys
    /// Uses free public APIs and web scraping as fallback
    /// </summary>
    public class SimpleHolidayService
    {
        private readonly string connectionString;
        private static readonly HttpClient httpClient = new HttpClient();

        public SimpleHolidayService(string connString)
        {
            connectionString = connString;
            httpClient.Timeout = TimeSpan.FromSeconds(10);
        }

        public async Task<List<Services.Holiday>> GetHolidaysAsync(int year)
        {
            List<Services.Holiday> holidays = new List<Services.Holiday>();

            try
            {
                // Try online sources first
                var onlineHolidays = await TryFetchOnlineHolidaysAsync(year);

                if (onlineHolidays != null && onlineHolidays.Count > 0)
                {
                    holidays.AddRange(onlineHolidays);
                    await CacheHolidaysAsync(onlineHolidays, year);
                }
                else
                {
                    // Fallback to cache
                    holidays.AddRange(await GetCachedHolidaysAsync(year));
                }
            }
            catch
            {
                holidays.AddRange(await GetCachedHolidaysAsync(year));
            }

            // Add local holidays
            holidays.AddRange(GetLocalHolidays(year));

            // Add proclamation-based holidays from database
            holidays.AddRange(await GetProclamationHolidaysAsync(year));

            // Remove duplicates
            holidays = holidays
                .GroupBy(h => new { h.Date, h.Name })
                .Select(g => g.First())
                .OrderBy(h => h.Date)
                .ToList();

            return holidays;
        }

        private async Task<List<Services.Holiday>> TryFetchOnlineHolidaysAsync(int year)
        {
            // Try multiple free sources

            // Source 1: nager.date API (Free, no API key needed)
            try
            {
                string url = $"https://date.nager.at/api/v3/publicholidays/{year}/PH";
                var response = await httpClient.GetStringAsync(url);
                var json = JArray.Parse(response);

                return json.Select(h => new Services.Holiday
                {
                    Date = DateTime.Parse(h["date"].ToString()),
                    Name = h["localName"]?.ToString() ?? h["name"].ToString(),
                    IsRegularHoliday = h["type"]?.ToString() == "Public",
                    IsLocalHoliday = h["counties"] != null,
                    Source = "Online - nager.date"
                }).ToList();
            }
            catch { }

            // Fallback to hardcoded list
            return GetHardcodedHolidays(year);
        }

        private List<Services.Holiday> GetHardcodedHolidays(int year)
        {
            return new List<Services.Holiday>
            {
                // Fixed Regular Holidays
                new Services.Holiday { Date = new DateTime(year, 1, 1), Name = "New Year's Day", IsRegularHoliday = true },
                new Services.Holiday { Date = new DateTime(year, 4, 9), Name = "Araw ng Kagitingan", IsRegularHoliday = true },
                new Services.Holiday { Date = new DateTime(year, 5, 1), Name = "Labor Day", IsRegularHoliday = true },
                new Services.Holiday { Date = new DateTime(year, 6, 12), Name = "Independence Day", IsRegularHoliday = true },
                new Services.Holiday { Date = new DateTime(year, 11, 30), Name = "Bonifacio Day", IsRegularHoliday = true },
                new Services.Holiday { Date = new DateTime(year, 12, 25), Name = "Christmas Day", IsRegularHoliday = true },
                new Services.Holiday { Date = new DateTime(year, 12, 30), Name = "Rizal Day", IsRegularHoliday = true },
                
                // Moveable Regular Holidays
                new Services.Holiday { Date = GetHolyThursday(year), Name = "Maundy Thursday", IsRegularHoliday = true },
                new Services.Holiday { Date = GetGoodFriday(year), Name = "Good Friday", IsRegularHoliday = true },
                new Services.Holiday { Date = GetLastMondayOfAugust(year), Name = "National Heroes Day", IsRegularHoliday = true },
                
                // Special Non-Working Days (commonly observed)
                new Services.Holiday { Date = new DateTime(year, 2, 14), Name = "Valentine's Day", IsRegularHoliday = false },
                new Services.Holiday { Date = new DateTime(year, 2, 25), Name = "EDSA Revolution Anniversary", IsRegularHoliday = false },
                new Services.Holiday { Date = GetBlackSaturday(year), Name = "Black Saturday", IsRegularHoliday = false },
                new Services.Holiday { Date = new DateTime(year, 8, 21), Name = "Ninoy Aquino Day", IsRegularHoliday = false },
                new Services.Holiday { Date = new DateTime(year, 11, 1), Name = "All Saints' Day", IsRegularHoliday = false },
                new Services.Holiday { Date = new DateTime(year, 11, 2), Name = "All Souls' Day", IsRegularHoliday = false },
                new Services.Holiday { Date = new DateTime(year, 12, 8), Name = "Feast of Immaculate Conception", IsRegularHoliday = false },
                new Services.Holiday { Date = new DateTime(year, 12, 24), Name = "Christmas Eve", IsRegularHoliday = false },
                new Services.Holiday { Date = new DateTime(year, 12, 31), Name = "New Year's Eve", IsRegularHoliday = false },
            };
        }

        private List<Services.Holiday> GetLocalHolidays(int year)
        {
            return new List<Services.Holiday>
            {
                new Services.Holiday { Date = new DateTime(year, 5, 5), Name = "SJDM Foundation Day", IsRegularHoliday = false, IsLocalHoliday = true },
                new Services.Holiday { Date = new DateTime(year, 8, 15), Name = "Bulacan Foundation Day", IsRegularHoliday = false, IsLocalHoliday = true }
            };
        }

        /// <summary>
        /// Gets proclamation-based holidays from database (manually added by admin)
        /// </summary>
        private async Task<List<Services.Holiday>> GetProclamationHolidaysAsync(int year)
        {
            List<Services.Holiday> holidays = new List<Services.Holiday>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();

                    string query = @"SELECT HolidayDate, HolidayName, IsRegularHoliday, ProclamationNumber, Notes 
                                   FROM ProclamationHolidays 
                                   WHERE YEAR(HolidayDate) = @Year AND IsActive = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Year", year);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                string proclamation = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                string notes = reader.IsDBNull(4) ? "" : reader.GetString(4);

                                holidays.Add(new Services.Holiday
                                {
                                    Date = reader.GetDateTime(0),
                                    Name = reader.GetString(1) + (string.IsNullOrEmpty(proclamation) ? "" : $" ({proclamation})"),
                                    IsRegularHoliday = reader.GetBoolean(2),
                                    IsLocalHoliday = false,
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

        private async Task CacheHolidaysAsync(List<Services.Holiday> holidays, int year)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    await conn.OpenAsync();

                    string deleteQuery = "DELETE FROM CachedHolidays WHERE YEAR(HolidayDate) = @Year AND IsLocalHoliday = 0 AND Source != 'Proclamation'";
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
                            cmd.Parameters.AddWithValue("@Source", holiday.Source ?? "Hardcoded");
                            cmd.Parameters.AddWithValue("@CachedDate", DateTime.Now);
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }
            }
            catch { }
        }

        private async Task<List<Services.Holiday>> GetCachedHolidaysAsync(int year)
        {
            List<Services.Holiday> holidays = new List<Services.Holiday>();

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
                                holidays.Add(new Services.Holiday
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

                if (holidays.Count == 0)
                {
                    holidays = GetHardcodedHolidays(year);
                }
            }
            catch
            {
                holidays = GetHardcodedHolidays(year);
            }

            return holidays;
        }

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

        // Easter calculation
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
            {
                lastDay = lastDay.AddDays(-1);
            }
            return lastDay;
        }
    }
}