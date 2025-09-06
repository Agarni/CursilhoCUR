using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia;
using Avalonia.Styling;
using System;

namespace MCC_CUR.Componentes;

public class DatePickerComboCalendar : ComboBox
{
    private Calendar? _calendar;
    private bool _calendarAdded;

    public static readonly StyledProperty<DateTime?> SelectedDateProperty =
        AvaloniaProperty.Register<DatePickerComboCalendar, DateTime?>(nameof(SelectedDate));

    public DateTime? SelectedDate
    {
        get => GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    public DatePickerComboCalendar()
    {
        this.DropDownOpened += DatePickerComboCalendar_DropDownOpened;
    }

    private void DatePickerComboCalendar_DropDownOpened(object? sender, EventArgs e)
    {
        if (!_calendarAdded)
        {
            _calendar = new Calendar();
            _calendar.SelectedDatesChanged += Calendar_SelectedDatesChanged;
            this.Items.Clear();
            this.Items.Add(_calendar);
            _calendarAdded = true;
        }
        if (SelectedDate.HasValue && _calendar != null)
            _calendar.SelectedDate = SelectedDate;
    }

    private void Calendar_SelectedDatesChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_calendar?.SelectedDate != null)
        {
            SetCurrentValue(SelectedDateProperty, _calendar.SelectedDate);
            this.SelectedItem = _calendar.SelectedDate;
            this.IsDropDownOpen = false;
        }
    }
}