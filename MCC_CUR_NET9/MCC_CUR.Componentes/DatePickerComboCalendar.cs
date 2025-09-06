using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace MCC_CUR.Componentes
{
    public class DatePickerComboCalendar : ComboBox
    {
        public DatePickerComboCalendar()
        {
            this.DropDownOpened += OnDropDownOpened;
        }

        private Calendar? _calendar;

        protected override void OnDropDownOpened(EventArgs e)
        {
            base.OnDropDownOpened(e);
            if (_calendar == null)
            {
                _calendar = new Calendar();
                _calendar.SelectedDatesChanged += Calendar_SelectedDatesChanged;
                this.Items = new object[] { _calendar };
            }
        }

        private void Calendar_SelectedDatesChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (_calendar?.SelectedDate != null)
            {
                this.SelectedItem = _calendar.SelectedDate;
                this.Text = _calendar.SelectedDate?.ToString("dd/MM/yyyy");
                this.IsDropDownOpen = false;
            }
        }
    }
}
