using JournalApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace JournalApp.Services
{
    public class StreakService
    {
        public StreakData CalculateStreakData(List<JournalEntry> entries)
        {
            if (entries == null || !entries.Any())
            {
                return new StreakData
                {
                    CurrentStreak = 0,
                    LongestStreak = 0,
                    MissedDays = 0,
                    TotalDays = 0,
                    CompletionRate = 0
                };
            }

            var sortedEntries = entries.OrderByDescending(e => e.Date).ToList();
            var today = DateTime.Today;
            var firstEntryDate = sortedEntries.Last().Date;
            var totalDays = (today - firstEntryDate).Days + 1;

            // Calculate current streak
            var currentStreak = CalculateCurrentStreak(sortedEntries, today);
            
            // Calculate longest streak
            var longestStreak = CalculateLongestStreak(sortedEntries);
            
            // Calculate missed days
            var missedDays = CalculateMissedDays(sortedEntries, firstEntryDate, today);
            
            // Calculate completion rate
            var completionRate = totalDays > 0 ? (double)entries.Count / totalDays * 100 : 0;

            return new StreakData
            {
                CurrentStreak = currentStreak,
                LongestStreak = longestStreak,
                MissedDays = missedDays,
                TotalDays = totalDays,
                CompletionRate = Math.Round(completionRate, 1)
            };
        }

        private int CalculateCurrentStreak(List<JournalEntry> sortedEntries, DateTime today)
        {
            var streak = 0;
            var currentDate = today;

            foreach (var entry in sortedEntries)
            {
                if (entry.Date.Date == currentDate.Date)
                {
                    streak++;
                    currentDate = currentDate.AddDays(-1);
                }
                else if (entry.Date.Date < currentDate.Date)
                {
                    // If there's a gap, check if it's just today's entry missing
                    if (currentDate == today && entry.Date.Date == today.AddDays(-1).Date)
                    {
                        currentDate = currentDate.AddDays(-1);
                        streak++;
                        currentDate = currentDate.AddDays(-1);
                    }
                    else
                    {
                        break;
                    }
                }
                else
                {
                    break;
                }
            }

            return streak;
        }

        private int CalculateLongestStreak(List<JournalEntry> sortedEntries)
        {
            if (!sortedEntries.Any()) return 0;

            var longestStreak = 0;
            var currentStreak = 1;
            
            var dates = sortedEntries.Select(e => e.Date.Date).OrderByDescending(d => d).ToList();

            for (int i = 1; i < dates.Count; i++)
            {
                if (dates[i - 1].Date == dates[i].Date.AddDays(1))
                {
                    currentStreak++;
                }
                else
                {
                    longestStreak = Math.Max(longestStreak, currentStreak);
                    currentStreak = 1;
                }
            }

            longestStreak = Math.Max(longestStreak, currentStreak);
            return longestStreak;
        }

        private int CalculateMissedDays(List<JournalEntry> sortedEntries, DateTime startDate, DateTime endDate)
        {
            var entryDates = sortedEntries.Select(e => e.Date.Date).ToHashSet();
            var missedDays = 0;
            var currentDate = startDate;

            while (currentDate <= endDate)
            {
                if (!entryDates.Contains(currentDate))
                {
                    missedDays++;
                }
                currentDate = currentDate.AddDays(1);
            }

            return missedDays;
        }

        public List<StreakMilestone> GetMilestones(StreakData streakData)
        {
            var milestones = new List<StreakMilestone>();

            // Define milestone thresholds
            var milestoneThresholds = new[] { 1, 3, 7, 14, 30, 60, 90, 180, 365 };

            foreach (var threshold in milestoneThresholds)
            {
                if (streakData.CurrentStreak >= threshold)
                {
                    milestones.Add(new StreakMilestone
                    {
                        Days = threshold,
                        Title = GetMilestoneTitle(threshold),
                        Description = GetMilestoneDescription(threshold),
                        Achieved = true,
                        AchievedDate = DateTime.Today.AddDays(-(streakData.CurrentStreak - threshold))
                    });
                }
                else if (streakData.LongestStreak >= threshold)
                {
                    milestones.Add(new StreakMilestone
                    {
                        Days = threshold,
                        Title = GetMilestoneTitle(threshold),
                        Description = GetMilestoneDescription(threshold),
                        Achieved = true,
                        AchievedDate = null // Don't know exact date for historical longest streak
                    });
                }
                else
                {
                    milestones.Add(new StreakMilestone
                    {
                        Days = threshold,
                        Title = GetMilestoneTitle(threshold),
                        Description = GetMilestoneDescription(threshold),
                        Achieved = false,
                        DaysUntilAchieved = threshold - streakData.CurrentStreak
                    });
                }
            }

            return milestones;
        }

        private string GetMilestoneTitle(int days)
        {
            return days switch
            {
                1 => "First Step",
                3 => "Getting Started",
                7 => "One Week",
                14 => "Two Weeks",
                30 => "One Month",
                60 => "Two Months",
                90 => "Three Months",
                180 => "Six Months",
                365 => "One Year",
                _ => $"{days} Days"
            };
        }

        private string GetMilestoneDescription(int days)
        {
            return days switch
            {
                1 => "You've started your journaling journey!",
                3 => "Three days of consistent journaling!",
                7 => "A full week of self-reflection!",
                14 => "Two weeks of building the habit!",
                30 => "An entire month of journaling!",
                60 => "Two months of dedication!",
                90 => "Three months of personal growth!",
                180 => "Six months of consistent journaling!",
                365 => "A full year of memories and growth!",
                _ => $"{days} days of journaling achievement!"
            };
        }
    }

    public class StreakData
    {
        public int CurrentStreak { get; set; }
        public int LongestStreak { get; set; }
        public int MissedDays { get; set; }
        public int TotalDays { get; set; }
        public double CompletionRate { get; set; }
    }

    public class StreakMilestone
    {
        public int Days { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool Achieved { get; set; }
        public DateTime? AchievedDate { get; set; }
        public int? DaysUntilAchieved { get; set; }
    }
}
