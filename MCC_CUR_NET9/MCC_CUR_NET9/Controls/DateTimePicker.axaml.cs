using System;
using System.Collections.Specialized;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.VisualTree;
using AvaloniaCalendar = Avalonia.Controls.Calendar;

namespace MCC_CUR_NET9.Controls;

public class DateTimePicker : TemplatedControl
{
    private TextBox? _textBox;
    private Button? _calendarButton;
    private Button? _confirmButton;
    private Button? _cancelButton;
    private Popup? _popup;
    private AvaloniaCalendar? _calendar;
    private bool _isUpdatingText;
    private bool _isUpdatingDate;
    private DateTime? _tempSelectedDate;

    #region Propriedades

    /// <summary>
    /// Define a propriedade SelectedDate (DateTime?)
    /// </summary>
    public static readonly StyledProperty<DateTime?> SelectedDateProperty =
        AvaloniaProperty.Register<DateTimePicker, DateTime?>(
            nameof(SelectedDate),
            defaultValue: null,
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>
    /// Propriedade interna para o texto do TextBox
    /// </summary>
    public static readonly StyledProperty<string> DateTextProperty =
        AvaloniaProperty.Register<DateTimePicker, string>(
            nameof(DateText),
            defaultValue: string.Empty,
            defaultBindingMode: Avalonia.Data.BindingMode.TwoWay);

    /// <summary>
    /// Formato de data usado para exibição e parsing
    /// </summary>
    public static readonly StyledProperty<string> DateFormatProperty =
        AvaloniaProperty.Register<DateTimePicker, string>(
            nameof(DateFormat),
            defaultValue: "dd/MM/yyyy");

    /// <summary>
    /// CultureInfo usado para parsing e formatação
    /// </summary>
    public static readonly StyledProperty<CultureInfo> CultureProperty =
        AvaloniaProperty.Register<DateTimePicker, CultureInfo>(
            nameof(Culture),
            defaultValue: CultureInfo.GetCultureInfo("pt-BR"));

    /// <summary>
    /// Define se o campo é somente leitura
    /// </summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AvaloniaProperty.Register<DateTimePicker, bool>(
            nameof(IsReadOnly),
            defaultValue: false);

    /// <summary>
    /// Data selecionada (pode ser null)
    /// </summary>
    public DateTime? SelectedDate
    {
        get => GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    /// <summary>
    /// Texto exibido no TextBox
    /// </summary>
    public string DateText
    {
        get => GetValue(DateTextProperty);
        set => SetValue(DateTextProperty, value);
    }

    /// <summary>
    /// Formato de data
    /// </summary>
    public string DateFormat
    {
        get => GetValue(DateFormatProperty);
        set => SetValue(DateFormatProperty, value);
    }

    /// <summary>
    /// CultureInfo para formatação
    /// </summary>
    public CultureInfo Culture
    {
        get => GetValue(CultureProperty);
        set => SetValue(CultureProperty, value);
    }

    /// <summary>
    /// Define se o campo é somente leitura
    /// </summary>
    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    #endregion

    #region Construtor

    static DateTimePicker()
    {
        // Observa mudanças na propriedade SelectedDate
        SelectedDateProperty.Changed.AddClassHandler<DateTimePicker>((sender, e) =>
            sender.OnSelectedDateChanged(e));

        // Observa mudanças na propriedade DateText
        DateTextProperty.Changed.AddClassHandler<DateTimePicker>((sender, e) =>
            sender.OnDateTextChanged(e));
    }

    public DateTimePicker()
    {
        // Inicializa com a data atual se não houver valor
        if (!SelectedDate.HasValue)
        {
            SelectedDate = DateTime.Now;
        }
    }

    #endregion

    #region Override Methods

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        // Remove event handlers antigos
        if (_calendarButton != null)
            _calendarButton.Click -= OnCalendarButtonClick;

        if (_confirmButton != null)
            _confirmButton.Click -= OnConfirmButtonClick;

        if (_cancelButton != null)
            _cancelButton.Click -= OnCancelButtonClick;

        if (_calendar != null)
        {
            _calendar.SelectedDates.CollectionChanged -= OnCalendarSelectedDatesCollectionChanged;
        }

        if (_textBox != null)
            _textBox.LostFocus -= OnTextBoxLostFocus;

        if (_popup != null)
        {
            _popup.Opened -= OnPopupOpened;
            _popup.Closed -= OnPopupClosed;
        }

        // Obtém as partes do template
        _textBox = e.NameScope.Find<TextBox>("PART_TextBox");
        _calendarButton = e.NameScope.Find<Button>("PART_CalendarButton");
        _confirmButton = e.NameScope.Find<Button>("PART_ConfirmButton");
        _cancelButton = e.NameScope.Find<Button>("PART_CancelButton");
        _popup = e.NameScope.Find<Popup>("PART_Popup");
        _calendar = e.NameScope.Find<AvaloniaCalendar>("PART_Calendar");

        // Configura event handlers
        if (_calendarButton != null)
            _calendarButton.Click += OnCalendarButtonClick;

        if (_confirmButton != null)
            _confirmButton.Click += OnConfirmButtonClick;

        if (_cancelButton != null)
            _cancelButton.Click += OnCancelButtonClick;

        if (_calendar != null)
        {
            _calendar.SelectedDates.CollectionChanged += OnCalendarSelectedDatesCollectionChanged;
        }

        if (_textBox != null)
        {
            _textBox.LostFocus += OnTextBoxLostFocus;
            _textBox.IsReadOnly = IsReadOnly;
        }

        if (_popup != null)
        {
            _popup.Opened += OnPopupOpened;
            _popup.Closed += OnPopupClosed;
        }

        // Atualiza o texto inicial
        UpdateTextFromDate();
    }

    #endregion

    #region Event Handlers

    private void OnCalendarButtonClick(object? sender, RoutedEventArgs e)
    {
        if (_popup != null && _calendar != null)
        {
            // Define a data do calendário baseada na data selecionada ou data atual
            var dateToDisplay = SelectedDate ?? DateTime.Now;
            
            _isUpdatingDate = true;
            _calendar.DisplayDate = dateToDisplay;
            _calendar.SelectedDates.Clear();
            _calendar.SelectedDates.Add(dateToDisplay);
            _isUpdatingDate = false;

            // Abre o popup
            _popup.IsOpen = true;
        }
    }

    private void OnPopupOpened(object? sender, EventArgs e)
    {
        Console.WriteLine("[DateTimePicker] Popup ABERTO");
        // Armazena a data atual como temporária
        _tempSelectedDate = SelectedDate;
        Console.WriteLine($"  Data temporária: {_tempSelectedDate?.ToString("dd/MM/yyyy") ?? "null"}");
    }

    private void OnConfirmButtonClick(object? sender, RoutedEventArgs e)
    {
        Console.WriteLine("[DateTimePicker] Botão CONFIRMAR clicado");
        
        // Atualiza a data selecionada com a data do calendário
        if (_calendar != null && _calendar.SelectedDates.Count > 0)
        {
            var selectedDate = _calendar.SelectedDates[0];
            Console.WriteLine($"  ✅ Confirmando data: {selectedDate:dd/MM/yyyy}");
            SelectedDate = selectedDate;
        }
        
        // Fecha o popup
        if (_popup != null)
        {
            _popup.IsOpen = false;
        }
    }

    private void OnCancelButtonClick(object? sender, RoutedEventArgs e)
    {
        Console.WriteLine("[DateTimePicker] Botão CANCELAR clicado");
        
        // Restaura a data original no calendário
        if (_calendar != null && _tempSelectedDate.HasValue)
        {
            Console.WriteLine($"  ↩️ Restaurando data original: {_tempSelectedDate.Value:dd/MM/yyyy}");
            _isUpdatingDate = true;
            _calendar.DisplayDate = _tempSelectedDate.Value;
            _calendar.SelectedDates.Clear();
            _calendar.SelectedDates.Add(_tempSelectedDate.Value);
            _isUpdatingDate = false;
        }
        
        // Fecha o popup
        if (_popup != null)
        {
            _popup.IsOpen = false;
        }
    }

    private void OnCalendarSelectedDatesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // Apenas logar as mudanças, não processar
        // O processamento acontece apenas quando o usuário clicar em Confirmar
        if (!_isUpdatingDate && _calendar != null && _calendar.SelectedDates.Count > 0)
        {
            var date = _calendar.SelectedDates[0];
            Console.WriteLine($"[DateTimePicker] Calendário - Data selecionada: {date:dd/MM/yyyy} (Action: {e.Action})");
        }
    }

    private void OnPopupClosed(object? sender, EventArgs e)
    {
        Console.WriteLine($"[DateTimePicker] Popup FECHADO");
        
        // Quando o popup fecha (por IsLightDismiss ou qualquer outro motivo),
        // restaura a data original no calendário (não confirma automaticamente)
        if (_calendar != null && _tempSelectedDate.HasValue)
        {
            Console.WriteLine($"  ↩️ Restaurando data ao fechar: {_tempSelectedDate.Value:dd/MM/yyyy}");
            _isUpdatingDate = true;
            _calendar.DisplayDate = _tempSelectedDate.Value;
            _calendar.SelectedDates.Clear();
            _calendar.SelectedDates.Add(_tempSelectedDate.Value);
            _isUpdatingDate = false;
        }
        
        // Garante que o TextBox receba o foco após fechar o popup
        _textBox?.Focus();
    }

    private void OnTextBoxLostFocus(object? sender, RoutedEventArgs e)
    {
        // Tenta fazer o parse do texto quando o usuário sai do campo
        if (_textBox != null && !string.IsNullOrWhiteSpace(_textBox.Text))
        {
            if (TryParseDate(_textBox.Text, out DateTime parsedDate))
            {
                if (!_isUpdatingText)
                {
                    _isUpdatingText = true;
                    SelectedDate = parsedDate;
                    _isUpdatingText = false;
                }
            }
            else
            {
                // Se o parsing falhar, restaura o texto anterior
                UpdateTextFromDate();
            }
        }
    }

    private void OnSelectedDateChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (_isUpdatingDate)
            return;

        var newDate = e.NewValue as DateTime?;

        // Se a data for null, usa a data atual
        if (!newDate.HasValue)
        {
            newDate = DateTime.Now;
            SetValue(SelectedDateProperty, newDate);
            return;
        }

        // Atualiza o calendário
        if (_calendar != null)
        {
            _isUpdatingDate = true;
            _calendar.DisplayDate = newDate.Value;
            _calendar.SelectedDates.Clear();
            _calendar.SelectedDates.Add(newDate.Value);
            _isUpdatingDate = false;
        }

        // Atualiza o texto
        if (!_isUpdatingText)
        {
            UpdateTextFromDate();
        }
    }

    private void OnDateTextChanged(AvaloniaPropertyChangedEventArgs e)
    {
        // Sincroniza o texto com o TextBox
        if (_textBox != null && e.NewValue is string newText)
        {
            if (_textBox.Text != newText)
                _textBox.Text = newText;
        }
    }

    #endregion

    #region Helper Methods

    private void UpdateTextFromDate()
    {
        if (_isUpdatingText)
            return;

        _isUpdatingText = true;

        try
        {
            if (SelectedDate.HasValue)
            {
                DateText = SelectedDate.Value.ToString(DateFormat, Culture);
            }
            else
            {
                DateText = string.Empty;
            }
        }
        finally
        {
            _isUpdatingText = false;
        }
    }

    private bool TryParseDate(string text, out DateTime date)
    {
        // Tenta fazer o parse com o formato especificado
        if (DateTime.TryParseExact(text, DateFormat, Culture, DateTimeStyles.None, out date))
            return true;

        // Tenta fazer o parse com formatos comuns
        string[] formats = { "dd/MM/yyyy", "dd/MM/yy", "d/M/yyyy", "d/M/yy" };
        if (DateTime.TryParseExact(text, formats, Culture, DateTimeStyles.None, out date))
            return true;

        // Tenta fazer o parse genérico
        return DateTime.TryParse(text, Culture, DateTimeStyles.None, out date);
    }

    #endregion
}
