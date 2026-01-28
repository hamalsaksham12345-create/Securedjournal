using JournalApp.Models;
using System.Text;
using System.IO;

namespace JournalApp.Services
{
    public class PdfService
    {
        public async Task<byte[]> GenerateEntryPdfAsync(JournalEntry entry)
        {
            var content = GenerateEntryText(entry);
            return Encoding.UTF8.GetBytes(content);
        }

        public async Task<byte[]> GenerateMonthPdfAsync(List<JournalEntry> entries, DateTime month)
        {
            var content = GenerateMonthText(entries, month);
            return Encoding.UTF8.GetBytes(content);
        }

        // New: Generate PDF for date range
        public async Task<byte[]> GenerateDateRangePdfAsync(List<JournalEntry> entries, DateTime startDate, DateTime endDate)
        {
            var content = GenerateDateRangeText(entries, startDate, endDate);
            return Encoding.UTF8.GetBytes(content);
        }

        // New: Generate PDF for all entries
        public async Task<byte[]> GenerateAllEntriesPdfAsync(List<JournalEntry> entries)
        {
            var content = GenerateAllEntriesText(entries);
            return Encoding.UTF8.GetBytes(content);
        }

        private string GenerateEntryText(JournalEntry entry)
        {
            var wordCount = entry.Content.Split(' ').Length;
            var readingTime = Math.Max(1, (int)Math.Ceiling(wordCount / 200.0));
            
            var content = new StringBuilder();
            content.AppendLine(new string('=', 60));
            content.AppendLine($"JOURNAL ENTRY - {entry.Date:MMMM dd, yyyy}");
            content.AppendLine(new string('=', 60));
            content.AppendLine();
            content.AppendLine($"Date: {entry.Date:dddd, MMMM dd, yyyy}");
            content.AppendLine($"Title: {entry.Title}");
            content.AppendLine($"Mood: {entry.PrimaryMood}");
            content.AppendLine();
            content.AppendLine("Statistics:");
            content.AppendLine($"  Words: {wordCount}");
            content.AppendLine($"  Characters: {entry.Content.Length}");
            content.AppendLine($"  Reading Time: ~{readingTime} min");
            content.AppendLine();
            content.AppendLine("Content:");
            content.AppendLine(entry.Content);
            content.AppendLine();
            
            if (!string.IsNullOrEmpty(entry.Tags))
            {
                content.AppendLine("Tags:");
                foreach (var tag in entry.Tags.Split(',').Select(t => t.Trim()).Where(t => !string.IsNullOrEmpty(t)))
                {
                    content.AppendLine($"  #{tag}");
                }
                content.AppendLine();
            }
            
            content.AppendLine("Metadata:");
            content.AppendLine($"  Created: {entry.CreatedAt:MMMM dd, yyyy at h:mm tt}");
            if (entry.UpdatedAt > entry.CreatedAt)
            {
                content.AppendLine($"  Updated: {entry.UpdatedAt:MMMM dd, yyyy at h:mm tt}");
            }
            content.AppendLine($"  Generated: {DateTime.Now:MMMM dd, yyyy at h:mm tt}");
            content.AppendLine("  Personal Journal App");
            content.AppendLine(new string('=', 60));
            
            return content.ToString();
        }

        private string GenerateMonthText(List<JournalEntry> entries, DateTime month)
        {
            var content = new StringBuilder();
            content.AppendLine(new string('=', 60));
            content.AppendLine($"JOURNAL ENTRIES - {month:MMMM yyyy}");
            content.AppendLine(new string('=', 60));
            content.AppendLine();
            
            // Monthly Summary
            content.AppendLine("MONTHLY SUMMARY:");
            content.AppendLine($"  Total Entries: {entries.Count}");
            if (entries.Any())
            {
                var topMood = entries.GroupBy(e => e.PrimaryMood).OrderByDescending(g => g.Count()).First().Key;
                var avgWords = Math.Round(entries.Average(e => e.Content.Split(' ').Length));
                content.AppendLine($"  Most Common Mood: {topMood}");
                content.AppendLine($"  Average Words: {avgWords}");
            }
            content.AppendLine();
            content.AppendLine(new string('-', 60));
            content.AppendLine();
            
            // Add entries
            foreach (var entry in entries.OrderBy(e => e.Date))
            {
                content.AppendLine($"{entry.Date:dddd, MMMM dd, yyyy}");
                content.AppendLine($"{entry.Title}");
                content.AppendLine($"Mood: {entry.PrimaryMood}");
                content.AppendLine();
                content.AppendLine(entry.Content);
                content.AppendLine();
                
                if (!string.IsNullOrEmpty(entry.Tags))
                {
                    content.AppendLine($"Tags: {entry.Tags}");
                    content.AppendLine();
                }
                content.AppendLine(new string('-', 40));
                content.AppendLine();
            }
            
            content.AppendLine(new string('=', 60));
            content.AppendLine($"Generated on {DateTime.Now:MMMM dd, yyyy at h:mm tt}");
            content.AppendLine($"Personal Journal App");
            content.AppendLine($"Contains {entries.Count} journal entries for {month:MMMM yyyy}");
            content.AppendLine(new string('=', 60));
            
            return content.ToString();
        }

        private string GenerateDateRangeText(List<JournalEntry> entries, DateTime startDate, DateTime endDate)
        {
            var content = new StringBuilder();
            content.AppendLine(new string('=', 60));
            content.AppendLine($"JOURNAL ENTRIES - {startDate:MMM dd, yyyy} to {endDate:MMM dd, yyyy}");
            content.AppendLine(new string('=', 60));
            content.AppendLine();
            
            // Date Range Summary
            content.AppendLine("DATE RANGE SUMMARY:");
            content.AppendLine($"  Period: {startDate:MMMM dd, yyyy} - {endDate:MMMM dd, yyyy}");
            content.AppendLine($"  Total Entries: {entries.Count}");
            content.AppendLine($"  Days Spanned: {(endDate - startDate).Days + 1}");
            
            if (entries.Any())
            {
                var topMood = entries.GroupBy(e => e.PrimaryMood).OrderByDescending(g => g.Count()).First().Key;
                var avgWords = Math.Round(entries.Average(e => e.Content.Split(' ').Length));
                var totalWords = entries.Sum(e => e.Content.Split(' ').Length);
                var uniqueTags = entries.Where(e => !string.IsNullOrEmpty(e.Tags))
                    .SelectMany(e => e.Tags.Split(',').Select(t => t.Trim()))
                    .Where(t => !string.IsNullOrEmpty(t))
                    .Distinct()
                    .Count();
                
                content.AppendLine($"  Most Common Mood: {topMood}");
                content.AppendLine($"  Average Words: {avgWords}");
                content.AppendLine($"  Total Words: {totalWords:N0}");
                content.AppendLine($"  Unique Tags: {uniqueTags}");
            }
            content.AppendLine();
            content.AppendLine(new string('-', 60));
            content.AppendLine();
            
            // Add entries
            foreach (var entry in entries.OrderBy(e => e.Date))
            {
                content.AppendLine($"{entry.Date:dddd, MMMM dd, yyyy}");
                content.AppendLine($"{entry.Title}");
                content.AppendLine($"Mood: {entry.PrimaryMood}");
                content.AppendLine();
                content.AppendLine(entry.Content);
                content.AppendLine();
                
                if (!string.IsNullOrEmpty(entry.Tags))
                {
                    content.AppendLine($"Tags: {entry.Tags}");
                    content.AppendLine();
                }
                content.AppendLine(new string('-', 40));
                content.AppendLine();
            }
            
            content.AppendLine(new string('=', 60));
            content.AppendLine($"Generated on {DateTime.Now:MMMM dd, yyyy at h:mm tt}");
            content.AppendLine($"Personal Journal App");
            content.AppendLine($"Contains {entries.Count} journal entries from {startDate:MMMM dd, yyyy} to {endDate:MMMM dd, yyyy}");
            content.AppendLine(new string('=', 60));
            
            return content.ToString();
        }

        private string GenerateAllEntriesText(List<JournalEntry> entries)
        {
            var content = new StringBuilder();
            content.AppendLine(new string('=', 60));
            content.AppendLine($"COMPLETE JOURNAL - ALL ENTRIES");
            content.AppendLine(new string('=', 60));
            content.AppendLine();
            
            // Complete Summary
            content.AppendLine("COMPLETE JOURNAL SUMMARY:");
            if (entries.Any())
            {
                var firstEntry = entries.OrderBy(e => e.Date).First();
                var lastEntry = entries.OrderByDescending(e => e.Date).First();
                var totalDays = (lastEntry.Date - firstEntry.Date).Days + 1;
                var topMood = entries.GroupBy(e => e.PrimaryMood).OrderByDescending(g => g.Count()).First().Key;
                var avgWords = Math.Round(entries.Average(e => e.Content.Split(' ').Length));
                var totalWords = entries.Sum(e => e.Content.Split(' ').Length);
                var uniqueTags = entries.Where(e => !string.IsNullOrEmpty(e.Tags))
                    .SelectMany(e => e.Tags.Split(',').Select(t => t.Trim()))
                    .Where(t => !string.IsNullOrEmpty(t))
                    .Distinct()
                    .Count();
                
                content.AppendLine($"  First Entry: {firstEntry.Date:MMMM dd, yyyy}");
                content.AppendLine($"  Last Entry: {lastEntry.Date:MMMM dd, yyyy}");
                content.AppendLine($"  Total Days: {totalDays:N0}");
                content.AppendLine($"  Total Entries: {entries.Count}");
                content.AppendLine($"  Most Common Mood: {topMood}");
                content.AppendLine($"  Average Words: {avgWords:N0}");
                content.AppendLine($"  Total Words: {totalWords:N0}");
                content.AppendLine($"  Unique Tags: {uniqueTags}");
            }
            content.AppendLine();
            content.AppendLine(new string('-', 60));
            content.AppendLine();
            
            // Add entries
            foreach (var entry in entries.OrderBy(e => e.Date))
            {
                content.AppendLine($"{entry.Date:dddd, MMMM dd, yyyy}");
                content.AppendLine($"{entry.Title}");
                content.AppendLine($"Mood: {entry.PrimaryMood}");
                content.AppendLine();
                content.AppendLine(entry.Content);
                content.AppendLine();
                
                if (!string.IsNullOrEmpty(entry.Tags))
                {
                    content.AppendLine($"Tags: {entry.Tags}");
                    content.AppendLine();
                }
                content.AppendLine(new string('-', 40));
                content.AppendLine();
            }
            
            content.AppendLine(new string('=', 60));
            content.AppendLine($"Generated on {DateTime.Now:MMMM dd, yyyy at h:mm tt}");
            content.AppendLine($"Personal Journal App");
            content.AppendLine($"Contains all {entries.Count} journal entries");
            content.AppendLine(new string('=', 60));
            
            return content.ToString();
        }
    }
}