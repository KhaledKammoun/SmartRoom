using System;
using System.Windows.Forms;

namespace SmartRoom.WinForms.UI
{
    internal static class TimePickerHelper
    {
        public static void SetDefaultSlot(
            DateTimePicker datePicker,
            DateTimePicker startPicker,
            DateTimePicker endPicker,
            TimeSpan duration)
        {
            if (duration <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException("duration");
            }

            DateTime date = DateTime.Today;
            TimeSpan now = DateTime.Now.TimeOfDay;
            TimeSpan start;

            if (now < TimeSpan.FromHours(8))
            {
                start = TimeSpan.FromHours(8);
            }
            else
            {
                int nextQuarterHour = ((int)now.TotalMinutes / 15 + 1) * 15;
                if (nextQuarterHour + duration.TotalMinutes <= 18 * 60)
                {
                    start = TimeSpan.FromMinutes(nextQuarterHour);
                }
                else
                {
                    date = date.AddDays(1);
                    start = TimeSpan.FromHours(8);
                }
            }

            datePicker.Value = date;
            startPicker.Value = date.Add(start);
            endPicker.Value = date.Add(start).Add(duration);
        }

        public static DateTime RoundToQuarterHour(DateTime value)
        {
            double roundedMinutes = Math.Round(
                value.TimeOfDay.TotalMinutes / 15.0,
                MidpointRounding.AwayFromZero) * 15.0;
            roundedMinutes = Math.Min(23 * 60 + 45, Math.Max(0, roundedMinutes));
            return value.Date.AddMinutes(roundedMinutes);
        }
    }
}
