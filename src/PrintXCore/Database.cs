using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using System.Text;

namespace PrintXCore
{
    public sealed class Database : IDisposable
    {
        private readonly string _databasePath;
        private readonly string _connectionString;
        private readonly object _syncRoot = new object();

        /// <summary>
        /// Returns the canonical absolute path for the PrintX database.
        /// Both PrintXService and PrintXAdmin must use this same path.
        /// </summary>
        public static string GetDefaultDatabasePath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "printx.db");
        }

        public Database(string databasePath = null)
        {
            _databasePath = string.IsNullOrWhiteSpace(databasePath)
                ? GetDefaultDatabasePath()
                : Path.GetFullPath(databasePath);

            var folder = Path.GetDirectoryName(_databasePath);
            if (!string.IsNullOrWhiteSpace(folder))
            {
                try
                {
                    Directory.CreateDirectory(folder);
                }
                catch (UnauthorizedAccessException)
                {
                    // Expected when PrintXAdmin runs as normal user in Program Files.
                    // The service (SYSTEM) will create this directory.
                }
            }

            _connectionString = new SQLiteConnectionStringBuilder
            {
                DataSource = _databasePath,
                ForeignKeys = true
            }.ToString();
        }

        public string DatabasePath
        {
            get { return _databasePath; }
        }

        public void Initialize()
        {
            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
CREATE TABLE IF NOT EXISTS print_jobs (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    operator_id TEXT NOT NULL DEFAULT 'ADMIN',
    computer_name TEXT NOT NULL,
    printer_name TEXT NOT NULL,
    document_name TEXT,
    source_job_key TEXT NOT NULL DEFAULT '',
    pages INTEGER NOT NULL,
    print_type TEXT NOT NULL,
    paper_size TEXT NOT NULL DEFAULT 'Unknown',
    price_per_page REAL NOT NULL,
    total_cost REAL NOT NULL,
    needs_review INTEGER NOT NULL DEFAULT 0,
    detection_layer INTEGER NOT NULL DEFAULT 3,
    is_duplex INTEGER NOT NULL DEFAULT 0,
    timestamp TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS service_records (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    service_id INTEGER NOT NULL,
    price REAL NOT NULL,
    timestamp TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS settings (
    id INTEGER PRIMARY KEY CHECK (id = 1),
    bw_price_per_page REAL NOT NULL,
    color_price_per_page REAL NOT NULL,
    currency TEXT NOT NULL,
    shop_name TEXT NOT NULL DEFAULT 'PrintX'
);

CREATE TABLE IF NOT EXISTS admin_log (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    timestamp TEXT NOT NULL,
    action TEXT NOT NULL,
    details TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS service_catalog (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    service_name TEXT NOT NULL,
    default_price REAL NOT NULL DEFAULT 0,
    is_active INTEGER NOT NULL DEFAULT 1,
    notes TEXT NOT NULL DEFAULT ''
);

CREATE TABLE IF NOT EXISTS service_entries (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    catalog_service_id INTEGER NOT NULL DEFAULT 0,
    service_name TEXT NOT NULL,
    amount_charged REAL NOT NULL DEFAULT 0,
    operator_id TEXT NOT NULL DEFAULT '',
    notes TEXT NOT NULL DEFAULT '',
    timestamp TEXT NOT NULL
);

INSERT OR IGNORE INTO settings (id, bw_price_per_page, color_price_per_page, currency, shop_name)
VALUES (1, 2.0, 10.0, 'INR', 'PrintX');
";
                    command.ExecuteNonQuery();
                    EnsurePrintJobColumns(connection);
                    EnsureSettingsColumns(connection);
                    SeedDefaultCatalogServices(connection);
                }
            }
        }

        public long AddPrintJob(PrintJob job)
        {
            if (job == null)
            {
                throw new ArgumentNullException(nameof(job));
            }

            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
INSERT INTO print_jobs (
    operator_id,
    computer_name,
    printer_name,
    document_name,
    source_job_key,
    pages,
    print_type,
    paper_size,
    price_per_page,
    total_cost,
    needs_review,
    detection_layer,
    is_duplex,
    timestamp
)
VALUES (
    @operator_id,
    @computer_name,
    @printer_name,
    @document_name,
    @source_job_key,
    @pages,
    @print_type,
    @paper_size,
    @price_per_page,
    @total_cost,
    @needs_review,
    @detection_layer,
    @is_duplex,
    @timestamp
);
SELECT last_insert_rowid();
";
                    command.Parameters.AddWithValue("@operator_id", SafeText(job.OperatorId, "ADMIN"));
                    command.Parameters.AddWithValue("@computer_name", SafeText(job.ComputerName, string.Empty));
                    command.Parameters.AddWithValue("@printer_name", SafeText(job.PrinterName, string.Empty));
                    command.Parameters.AddWithValue("@document_name", SafeNullableText(job.DocumentName));
                    command.Parameters.AddWithValue("@source_job_key", SafeText(job.SourceJobKey, string.Empty));
                    command.Parameters.AddWithValue("@pages", job.Pages);
                    command.Parameters.AddWithValue("@print_type", SafeText(job.PrintType, "black_and_white"));
                    command.Parameters.AddWithValue("@paper_size", SafeText(job.PaperSize, "Unknown"));
                    command.Parameters.AddWithValue("@price_per_page", job.PricePerPage);
                    command.Parameters.AddWithValue("@total_cost", job.TotalCost);
                    command.Parameters.AddWithValue("@needs_review", job.NeedsReview ? 1 : 0);
                    command.Parameters.AddWithValue("@detection_layer", job.DetectionLayer <= 0 ? 3 : job.DetectionLayer);
                    command.Parameters.AddWithValue("@is_duplex", job.IsDuplex ? 1 : 0);
                    command.Parameters.AddWithValue("@timestamp", ToDbTimestamp(job.Timestamp == default(DateTime) ? DateTime.Now : job.Timestamp));

                    var result = command.ExecuteScalar();
                    return Convert.ToInt64(result, CultureInfo.InvariantCulture);
                }
            }
        }

        public IReadOnlyList<PrintJob> ListPrintJobs()
        {
            return ListPrintJobs(null);
        }

        public IReadOnlyList<PrintJob> ListPrintJobs(PrintJobFilter filter)
        {
            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    var sql = new StringBuilder(@"
SELECT
    id,
    operator_id,
    computer_name,
    printer_name,
    document_name,
    source_job_key,
    pages,
    print_type,
    paper_size,
    price_per_page,
    total_cost,
    needs_review,
    detection_layer,
    is_duplex,
    timestamp
FROM print_jobs
WHERE 1 = 1");

                    if (filter != null)
                    {
                        if (filter.DateFrom.HasValue)
                        {
                            sql.Append(" AND timestamp >= @date_from");
                            command.Parameters.AddWithValue("@date_from", ToDbTimestamp(filter.DateFrom.Value.Date));
                        }

                        if (filter.DateTo.HasValue)
                        {
                            sql.Append(" AND timestamp < @date_to");
                            command.Parameters.AddWithValue("@date_to", ToDbTimestamp(filter.DateTo.Value.Date.AddDays(1)));
                        }

                        if (!string.IsNullOrWhiteSpace(filter.PrinterName))
                        {
                            sql.Append(" AND printer_name LIKE @printer_name");
                            command.Parameters.AddWithValue("@printer_name", "%" + filter.PrinterName.Trim() + "%");
                        }

                        if (!string.IsNullOrWhiteSpace(filter.PrintType))
                        {
                            sql.Append(" AND print_type = @print_type");
                            command.Parameters.AddWithValue("@print_type", filter.PrintType.Trim());
                        }

                        if (filter.NeedsReviewOnly)
                        {
                            sql.Append(" AND needs_review = 1");
                        }
                    }

                    sql.Append(" ORDER BY timestamp DESC, id DESC;");
                    command.CommandText = sql.ToString();
                    return ReadPrintJobs(command);
                }
            }
        }

        public DashboardSummary GetDashboardSummary()
        {
            var now = DateTime.Now;
            var startOfToday = now.Date;
            var startOfTomorrow = startOfToday.AddDays(1);
            var startOfMonth = new DateTime(now.Year, now.Month, 1);
            var startOfNextMonth = startOfMonth.AddMonths(1);

            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                {
                    var summary = new DashboardSummary();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = @"
SELECT
    SUM(CASE WHEN timestamp >= @today_from AND timestamp < @today_to THEN 1 ELSE 0 END) AS jobs_today,
    SUM(CASE WHEN timestamp >= @today_from AND timestamp < @today_to THEN pages ELSE 0 END) AS pages_today,
    SUM(CASE WHEN timestamp >= @today_from AND timestamp < @today_to THEN total_cost ELSE 0 END) AS revenue_today,
    SUM(CASE WHEN timestamp >= @month_from AND timestamp < @month_to THEN 1 ELSE 0 END) AS jobs_this_month,
    SUM(CASE WHEN timestamp >= @month_from AND timestamp < @month_to THEN total_cost ELSE 0 END) AS revenue_this_month
FROM print_jobs;";
                        command.Parameters.AddWithValue("@today_from", ToDbTimestamp(startOfToday));
                        command.Parameters.AddWithValue("@today_to", ToDbTimestamp(startOfTomorrow));
                        command.Parameters.AddWithValue("@month_from", ToDbTimestamp(startOfMonth));
                        command.Parameters.AddWithValue("@month_to", ToDbTimestamp(startOfNextMonth));

                        using (var reader = command.ExecuteReader(CommandBehavior.SingleRow))
                        {
                            if (reader.Read())
                            {
                                summary.JobsToday = ReadInt32(reader, "jobs_today");
                                summary.PagesToday = ReadInt32(reader, "pages_today");
                                summary.RevenueToday = ReadDecimal(reader, "revenue_today");
                                summary.JobsThisMonth = ReadInt32(reader, "jobs_this_month");
                                summary.RevenueThisMonth = ReadDecimal(reader, "revenue_this_month");
                            }
                        }
                    }

                    using (var svcCommand = connection.CreateCommand())
                    {
                        svcCommand.CommandText = @"
SELECT
    COALESCE(SUM(CASE WHEN timestamp >= @today_from AND timestamp < @today_to THEN amount_charged ELSE 0 END), 0) AS svc_revenue_today,
    COALESCE(SUM(CASE WHEN timestamp >= @month_from AND timestamp < @month_to THEN amount_charged ELSE 0 END), 0) AS svc_revenue_month
FROM service_entries;";
                        svcCommand.Parameters.AddWithValue("@today_from", ToDbTimestamp(startOfToday));
                        svcCommand.Parameters.AddWithValue("@today_to", ToDbTimestamp(startOfTomorrow));
                        svcCommand.Parameters.AddWithValue("@month_from", ToDbTimestamp(startOfMonth));
                        svcCommand.Parameters.AddWithValue("@month_to", ToDbTimestamp(startOfNextMonth));

                        using (var reader = svcCommand.ExecuteReader(CommandBehavior.SingleRow))
                        {
                            if (reader.Read())
                            {
                                summary.ServiceRevenueToday = ReadDecimal(reader, "svc_revenue_today");
                                summary.ServiceRevenueThisMonth = ReadDecimal(reader, "svc_revenue_month");
                            }
                        }
                    }

                    return summary;
                }
            }
        }

        public IReadOnlyList<PrintJob> GetRecentJobs(int count)
        {
            if (count <= 0)
            {
                return new List<PrintJob>();
            }

            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
SELECT
    id,
    operator_id,
    computer_name,
    printer_name,
    document_name,
    source_job_key,
    pages,
    print_type,
    paper_size,
    price_per_page,
    total_cost,
    needs_review,
    detection_layer,
    is_duplex,
    timestamp
FROM print_jobs
ORDER BY timestamp DESC, id DESC
LIMIT @count;";
                    command.Parameters.AddWithValue("@count", count);
                    return ReadPrintJobs(command);
                }
            }
        }

        public ReportResult GetReport(DateTime from, DateTime to)
        {
            var start = from.Date;
            var endExclusive = to.Date.AddDays(1);
            var summary = new ReportResult
            {
                ByPrinter = new List<PrinterReportRow>()
            };

            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                {
                    using (var summaryCommand = connection.CreateCommand())
                    {
                        summaryCommand.CommandText = @"
SELECT
    COUNT(*) AS total_jobs,
    COALESCE(SUM(pages), 0) AS total_pages,
    COALESCE(SUM(CASE WHEN print_type = 'color' THEN 1 ELSE 0 END), 0) AS total_color_jobs,
    COALESCE(SUM(CASE WHEN print_type = 'black_and_white' THEN 1 ELSE 0 END), 0) AS total_bw_jobs,
    COALESCE(SUM(total_cost), 0) AS total_revenue,
    COALESCE(SUM(CASE WHEN print_type = 'color' THEN total_cost ELSE 0 END), 0) AS color_revenue,
    COALESCE(SUM(CASE WHEN print_type = 'black_and_white' THEN total_cost ELSE 0 END), 0) AS bw_revenue,
    COALESCE(SUM(CASE WHEN needs_review = 1 THEN 1 ELSE 0 END), 0) AS review_jobs
FROM print_jobs
WHERE timestamp >= @from AND timestamp < @to;";
                        summaryCommand.Parameters.AddWithValue("@from", ToDbTimestamp(start));
                        summaryCommand.Parameters.AddWithValue("@to", ToDbTimestamp(endExclusive));

                        using (var reader = summaryCommand.ExecuteReader(CommandBehavior.SingleRow))
                        {
                            if (reader.Read())
                            {
                                summary.TotalJobs = ReadInt32(reader, "total_jobs");
                                summary.TotalPages = ReadInt32(reader, "total_pages");
                                summary.TotalColorJobs = ReadInt32(reader, "total_color_jobs");
                                summary.TotalBlackAndWhiteJobs = ReadInt32(reader, "total_bw_jobs");
                                summary.TotalRevenue = ReadDecimal(reader, "total_revenue");
                                summary.RevenueFromColorJobs = ReadDecimal(reader, "color_revenue");
                                summary.RevenueFromBlackAndWhiteJobs = ReadDecimal(reader, "bw_revenue");
                                summary.JobsFlaggedForReview = ReadInt32(reader, "review_jobs");
                            }
                        }
                    }

                    using (var printerCommand = connection.CreateCommand())
                    {
                        printerCommand.CommandText = @"
SELECT
    printer_name,
    COUNT(*) AS jobs,
    COALESCE(SUM(pages), 0) AS pages,
    COALESCE(SUM(CASE WHEN print_type = 'color' THEN 1 ELSE 0 END), 0) AS color_jobs,
    COALESCE(SUM(CASE WHEN print_type = 'black_and_white' THEN 1 ELSE 0 END), 0) AS bw_jobs,
    COALESCE(SUM(total_cost), 0) AS total_revenue
FROM print_jobs
WHERE timestamp >= @from AND timestamp < @to
GROUP BY printer_name
ORDER BY total_revenue DESC, printer_name ASC;";
                        printerCommand.Parameters.AddWithValue("@from", ToDbTimestamp(start));
                        printerCommand.Parameters.AddWithValue("@to", ToDbTimestamp(endExclusive));

                        var byPrinter = new List<PrinterReportRow>();
                        using (var reader = printerCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                byPrinter.Add(new PrinterReportRow
                                {
                                    PrinterName = reader["printer_name"].ToString(),
                                    Jobs = ReadInt32(reader, "jobs"),
                                    Pages = ReadInt32(reader, "pages"),
                                    ColorJobs = ReadInt32(reader, "color_jobs"),
                                    BlackAndWhiteJobs = ReadInt32(reader, "bw_jobs"),
                                    TotalRevenue = ReadDecimal(reader, "total_revenue")
                                });
                            }
                        }

                        summary.ByPrinter = byPrinter;
                    }
                }
            }

            return summary;
        }

        public Settings GetSettings()
        {
            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
SELECT
    id,
    bw_price_per_page,
    color_price_per_page,
    currency,
    shop_name
FROM settings
WHERE id = 1
LIMIT 1;";

                    using (var reader = command.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (reader.Read())
                        {
                            return new Settings
                            {
                                Id = Convert.ToInt32(reader["id"], CultureInfo.InvariantCulture),
                                BwPricePerPage = Convert.ToDecimal(reader["bw_price_per_page"], CultureInfo.InvariantCulture),
                                ColorPricePerPage = Convert.ToDecimal(reader["color_price_per_page"], CultureInfo.InvariantCulture),
                                Currency = reader["currency"].ToString(),
                                ShopName = reader["shop_name"] == DBNull.Value ? "PrintX" : reader["shop_name"].ToString()
                            };
                        }
                    }
                }
            }

            return new Settings
            {
                Id = 1,
                BwPricePerPage = 2m,
                ColorPricePerPage = 10m,
                Currency = "INR",
                ShopName = "PrintX"
            };
        }

        public void SaveSettings(Settings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
INSERT INTO settings (id, bw_price_per_page, color_price_per_page, currency, shop_name)
VALUES (1, @bw_price_per_page, @color_price_per_page, @currency, @shop_name)
ON CONFLICT(id) DO UPDATE SET
    bw_price_per_page = excluded.bw_price_per_page,
    color_price_per_page = excluded.color_price_per_page,
    currency = excluded.currency,
    shop_name = excluded.shop_name;";
                    command.Parameters.AddWithValue("@bw_price_per_page", settings.BwPricePerPage);
                    command.Parameters.AddWithValue("@color_price_per_page", settings.ColorPricePerPage);
                    command.Parameters.AddWithValue("@currency", SafeText(settings.Currency, "INR"));
                    command.Parameters.AddWithValue("@shop_name", SafeText(settings.ShopName, "PrintX"));
                    command.ExecuteNonQuery();
                }
            }
        }

        public void LogAdminAction(string action, string details)
        {
            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
INSERT INTO admin_log (timestamp, action, details)
VALUES (@timestamp, @action, @details);";
                    command.Parameters.AddWithValue("@timestamp", ToDbTimestamp(DateTime.Now));
                    command.Parameters.AddWithValue("@action", SafeText(action, "unknown"));
                    command.Parameters.AddWithValue("@details", SafeText(details, string.Empty));
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<CatalogService> GetCatalogServices()
        {
            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
SELECT id, service_name, default_price, is_active, notes
FROM service_catalog
WHERE is_active = 1
ORDER BY service_name ASC;";
                    return ReadCatalogServices(command);
                }
            }
        }

        public List<CatalogService> GetAllCatalogServices()
        {
            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
SELECT id, service_name, default_price, is_active, notes
FROM service_catalog
ORDER BY service_name ASC;";
                    return ReadCatalogServices(command);
                }
            }
        }

        public int AddCatalogService(CatalogService service)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
INSERT INTO service_catalog (service_name, default_price, is_active, notes)
VALUES (@service_name, @default_price, @is_active, @notes);
SELECT last_insert_rowid();";
                    command.Parameters.AddWithValue("@service_name", SafeText(service.ServiceName, "Unnamed Service"));
                    command.Parameters.AddWithValue("@default_price", service.DefaultPrice);
                    command.Parameters.AddWithValue("@is_active", service.IsActive ? 1 : 0);
                    command.Parameters.AddWithValue("@notes", SafeText(service.Notes, string.Empty));
                    var result = command.ExecuteScalar();
                    return Convert.ToInt32(result, CultureInfo.InvariantCulture);
                }
            }
        }

        public bool UpdateCatalogService(CatalogService service)
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
UPDATE service_catalog
SET service_name = @service_name,
    default_price = @default_price,
    is_active = @is_active,
    notes = @notes
WHERE id = @id;";
                    command.Parameters.AddWithValue("@id", service.Id);
                    command.Parameters.AddWithValue("@service_name", SafeText(service.ServiceName, "Unnamed Service"));
                    command.Parameters.AddWithValue("@default_price", service.DefaultPrice);
                    command.Parameters.AddWithValue("@is_active", service.IsActive ? 1 : 0);
                    command.Parameters.AddWithValue("@notes", SafeText(service.Notes, string.Empty));
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteCatalogService(int id)
        {
            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
UPDATE service_catalog
SET is_active = 0
WHERE id = @id;";
                    command.Parameters.AddWithValue("@id", id);
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        public int RecordServiceEntry(ServiceEntry entry)
        {
            if (entry == null)
            {
                throw new ArgumentNullException(nameof(entry));
            }

            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
INSERT INTO service_entries (catalog_service_id, service_name, amount_charged, operator_id, notes, timestamp)
VALUES (@catalog_service_id, @service_name, @amount_charged, @operator_id, @notes, @timestamp);
SELECT last_insert_rowid();";
                    command.Parameters.AddWithValue("@catalog_service_id", entry.CatalogServiceId);
                    command.Parameters.AddWithValue("@service_name", SafeText(entry.ServiceName, "Unknown"));
                    command.Parameters.AddWithValue("@amount_charged", entry.AmountCharged);
                    command.Parameters.AddWithValue("@operator_id", SafeText(entry.OperatorId, "OPERATOR"));
                    command.Parameters.AddWithValue("@notes", SafeText(entry.Notes, string.Empty));
                    command.Parameters.AddWithValue("@timestamp", ToDbTimestamp(entry.Timestamp == default(DateTime) ? DateTime.Now : entry.Timestamp));
                    var result = command.ExecuteScalar();
                    return Convert.ToInt32(result, CultureInfo.InvariantCulture);
                }
            }
        }

        public List<ServiceEntry> GetRecentServiceEntries(int count)
        {
            if (count <= 0)
            {
                return new List<ServiceEntry>();
            }

            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
SELECT id, catalog_service_id, service_name, amount_charged, operator_id, notes, timestamp
FROM service_entries
ORDER BY timestamp DESC, id DESC
LIMIT @count;";
                    command.Parameters.AddWithValue("@count", count);
                    return ReadServiceEntries(command);
                }
            }
        }

        public List<ServiceEntry> GetServiceEntriesForDate(DateTime date)
        {
            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
SELECT id, catalog_service_id, service_name, amount_charged, operator_id, notes, timestamp
FROM service_entries
WHERE timestamp >= @from AND timestamp < @to
ORDER BY timestamp DESC, id DESC;";
                    command.Parameters.AddWithValue("@from", ToDbTimestamp(date.Date));
                    command.Parameters.AddWithValue("@to", ToDbTimestamp(date.Date.AddDays(1)));
                    return ReadServiceEntries(command);
                }
            }
        }

        public decimal GetServiceRevenueForDate(DateTime date)
        {
            lock (_syncRoot)
            {
                using (var connection = OpenConnection())
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
SELECT COALESCE(SUM(amount_charged), 0) AS total
FROM service_entries
WHERE timestamp >= @from AND timestamp < @to;";
                    command.Parameters.AddWithValue("@from", ToDbTimestamp(date.Date));
                    command.Parameters.AddWithValue("@to", ToDbTimestamp(date.Date.AddDays(1)));
                    var result = command.ExecuteScalar();
                    return result == null || result == DBNull.Value
                        ? 0m
                        : Convert.ToDecimal(result, CultureInfo.InvariantCulture);
                }
            }
        }

        public void Dispose()
        {
        }

        private SQLiteConnection OpenConnection()
        {
            var connection = new SQLiteConnection(_connectionString);
            connection.Open();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
PRAGMA journal_mode=WAL;
PRAGMA synchronous=NORMAL;
PRAGMA foreign_keys=ON;";
                command.ExecuteNonQuery();
            }

            return connection;
        }

        private static void EnsurePrintJobColumns(SQLiteConnection connection)
        {
            var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "PRAGMA table_info(print_jobs);";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        existingColumns.Add(reader["name"].ToString());
                    }
                }
            }

            AddColumnIfMissing(connection, existingColumns, "needs_review", "ALTER TABLE print_jobs ADD COLUMN needs_review INTEGER NOT NULL DEFAULT 0;");
            AddColumnIfMissing(connection, existingColumns, "detection_layer", "ALTER TABLE print_jobs ADD COLUMN detection_layer INTEGER NOT NULL DEFAULT 3;");
            AddColumnIfMissing(connection, existingColumns, "is_duplex", "ALTER TABLE print_jobs ADD COLUMN is_duplex INTEGER NOT NULL DEFAULT 0;");
        }

        private static void EnsureSettingsColumns(SQLiteConnection connection)
        {
            var existingColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "PRAGMA table_info(settings);";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        existingColumns.Add(reader["name"].ToString());
                    }
                }
            }

            AddColumnIfMissing(connection, existingColumns, "shop_name", "ALTER TABLE settings ADD COLUMN shop_name TEXT NOT NULL DEFAULT 'PrintX';");

            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
UPDATE settings
SET shop_name = 'PrintX'
WHERE shop_name IS NULL OR TRIM(shop_name) = '';";
                command.ExecuteNonQuery();
            }
        }

        private static void AddColumnIfMissing(SQLiteConnection connection, HashSet<string> existingColumns, string columnName, string alterStatement)
        {
            if (existingColumns.Contains(columnName))
            {
                return;
            }

            using (var command = connection.CreateCommand())
            {
                command.CommandText = alterStatement;
                command.ExecuteNonQuery();
            }
        }

        private static void SeedDefaultCatalogServices(SQLiteConnection connection)
        {
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT COUNT(*) FROM service_catalog;";
                var count = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
                if (count > 0)
                {
                    return;
                }
            }

            var defaults = new[]
            {
                new { Name = "Exam Registration", Price = 80.00m },
                new { Name = "Lamination", Price = 30.00m },
                new { Name = "PAN Card", Price = 120.00m },
                new { Name = "Photo Printing", Price = 50.00m },
                new { Name = "Scanning", Price = 20.00m }
            };

            foreach (var item in defaults)
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
INSERT INTO service_catalog (service_name, default_price, is_active, notes)
VALUES (@service_name, @default_price, 1, '');";
                    command.Parameters.AddWithValue("@service_name", item.Name);
                    command.Parameters.AddWithValue("@default_price", item.Price);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static List<CatalogService> ReadCatalogServices(SQLiteCommand command)
        {
            var items = new List<CatalogService>();
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    items.Add(new CatalogService
                    {
                        Id = Convert.ToInt32(reader["id"], CultureInfo.InvariantCulture),
                        ServiceName = reader["service_name"].ToString(),
                        DefaultPrice = Convert.ToDecimal(reader["default_price"], CultureInfo.InvariantCulture),
                        IsActive = Convert.ToInt32(reader["is_active"], CultureInfo.InvariantCulture) != 0,
                        Notes = reader["notes"] == DBNull.Value ? string.Empty : reader["notes"].ToString()
                    });
                }
            }

            return items;
        }

        private static List<ServiceEntry> ReadServiceEntries(SQLiteCommand command)
        {
            var items = new List<ServiceEntry>();
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    items.Add(new ServiceEntry
                    {
                        Id = Convert.ToInt32(reader["id"], CultureInfo.InvariantCulture),
                        CatalogServiceId = Convert.ToInt32(reader["catalog_service_id"], CultureInfo.InvariantCulture),
                        ServiceName = reader["service_name"].ToString(),
                        AmountCharged = Convert.ToDecimal(reader["amount_charged"], CultureInfo.InvariantCulture),
                        OperatorId = reader["operator_id"].ToString(),
                        Notes = reader["notes"] == DBNull.Value ? string.Empty : reader["notes"].ToString(),
                        Timestamp = ParseDbTimestamp(reader["timestamp"].ToString())
                    });
                }
            }

            return items;
        }

        private static List<PrintJob> ReadPrintJobs(SQLiteCommand command)
        {
            var items = new List<PrintJob>();
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    items.Add(new PrintJob
                    {
                        Id = reader.GetInt64(reader.GetOrdinal("id")),
                        OperatorId = reader["operator_id"].ToString(),
                        ComputerName = reader["computer_name"].ToString(),
                        PrinterName = reader["printer_name"].ToString(),
                        DocumentName = reader["document_name"] == DBNull.Value ? null : reader["document_name"].ToString(),
                        SourceJobKey = reader["source_job_key"].ToString(),
                        Pages = Convert.ToInt32(reader["pages"], CultureInfo.InvariantCulture),
                        PrintType = reader["print_type"].ToString(),
                        PaperSize = reader["paper_size"].ToString(),
                        PricePerPage = Convert.ToDecimal(reader["price_per_page"], CultureInfo.InvariantCulture),
                        TotalCost = Convert.ToDecimal(reader["total_cost"], CultureInfo.InvariantCulture),
                        NeedsReview = Convert.ToInt32(reader["needs_review"], CultureInfo.InvariantCulture) != 0,
                        DetectionLayer = Convert.ToInt32(reader["detection_layer"], CultureInfo.InvariantCulture),
                        IsDuplex = Convert.ToInt32(reader["is_duplex"], CultureInfo.InvariantCulture) != 0,
                        Timestamp = ParseDbTimestamp(reader["timestamp"].ToString())
                    });
                }
            }

            return items;
        }

        private static int ReadInt32(SQLiteDataReader reader, string columnName)
        {
            return reader[columnName] == DBNull.Value
                ? 0
                : Convert.ToInt32(reader[columnName], CultureInfo.InvariantCulture);
        }

        private static decimal ReadDecimal(SQLiteDataReader reader, string columnName)
        {
            return reader[columnName] == DBNull.Value
                ? 0m
                : Convert.ToDecimal(reader[columnName], CultureInfo.InvariantCulture);
        }

        private static string SafeText(string value, string fallback)
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }

        private static object SafeNullableText(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static string ToDbTimestamp(DateTime value)
        {
            return value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }

        private static DateTime ParseDbTimestamp(string value)
        {
            DateTime parsed;
            if (DateTime.TryParseExact(value, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
            {
                return parsed;
            }

            return DateTime.MinValue;
        }
    }
}
