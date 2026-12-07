using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Compatibility;
using System;
using System.Collections.Generic;
using Grid = Microsoft.Maui.Controls.Grid;

namespace MyExcelMAUIApp;

public partial class MainPage : ContentPage
{
    const int CountColumn = 20; // кількість стовпчиків (A to Z)
    const int CountRow = 70;    // кількість рядків

    public MainPage()
    {
        InitializeComponent();
        CreateGrid();
    }

    //створення таблиці
    private void CreateGrid()
    {
        AddColumnsAndColumnLabels();
        AddRowsAndCellEntries();
    }

    private void AddColumnsAndColumnLabels()
    {
        // Додати стовпці та підписи для стовпців
        for (int col = 0; col < CountColumn + 1; col++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition());

            if (col > 0)
            {
                var label = new Label
                {
                    Text = GetColumnName(col),
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };
                Grid.SetRow(label, 0);
                Grid.SetColumn(label, col);
                grid.Children.Add(label);
            }
        }
    }

    private void AddRowsAndCellEntries()
    {
        // Додати рядки, підписи для рядків та комірки
        for (int row = 0; row < CountRow; row++)
        {
            grid.RowDefinitions.Add(new RowDefinition());

            // Додати підпис для номера рядка
            var label = new Label
            {
                Text = (row + 1).ToString(),
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            };
            Grid.SetRow(label, row + 1);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            // Додати комірки (Entry) для вмісту
            for (int col = 0; col < CountColumn; col++)
            {
                var entry = new Entry
                {
                    Text = "",
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center
                };
                entry.Unfocused += Entry_Unfocused; // обробник події Unfocused
                Grid.SetRow(entry, row + 1);
                Grid.SetColumn(entry, col + 1);
                grid.Children.Add(entry);
            }
        }
    }

    private string GetColumnName(int colIndex)
    {
        int dividend = colIndex;
        string columnName = string.Empty;

        while (dividend > 0)
        {
            int modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar(65 + modulo) + columnName;
            dividend = (dividend - modulo) / 26;
        }

        return columnName;
    }

    // викликається, коли користувач вийде зі зміненої клітинки (втратить фокус)
    private void Entry_Unfocused(object sender, FocusEventArgs e)
    {
        var entry = (Entry)sender;
        var row = Grid.GetRow(entry) + 3;
        var col = Grid.GetColumn(entry) + 3;
        var content = entry.Text;

        // Додайте додаткову логіку, яка виконується при виході зі зміненої клітинки
    }

        private void CalculateButton_Clicked(object sender, EventArgs e)    
        {

        bool hasDivisionByZero = false;

        foreach (var entry in grid.Children.OfType<Entry>())

        {
            if (string.IsNullOrWhiteSpace(entry.Text))
                continue;

            try
            {
                double result = EvaluateExpression(entry.Text);

                // Перевірка ділення на нуль для дробових чисел (double)
                if (double.IsInfinity(result) || double.IsNaN(result))
                {
                    hasDivisionByZero = true;
                    break;
                }

                entry.Text = result.ToString();
            }
            catch (DivideByZeroException)
            {
                hasDivisionByZero = true;
                break;
            }
            catch (Exception)
            {
                // Обробка некоректного синтаксису виразу, якщо потрібно
            }
        }

        if (hasDivisionByZero)
        {
            SetCellText(row: 1, col: 1, text: "Error");
        }
    }

    private double EvaluateExpression(string expression)
    {
        // Підтримує вирази як з '=', так і без нього (наприклад, "10/0" або "=2+3*4")
        string cleanExpr = expression.TrimStart('=').Replace(',', '.');

        var table = new System.Data.DataTable();
        var value = table.Compute(cleanExpr, string.Empty);
        return Convert.ToDouble(value);
    }

    private void SetCellText(int row, int col, string text)
    {
        var targetCell = grid.Children
            .OfType<Entry>()
            .FirstOrDefault(cell => Grid.GetRow(cell) == row && Grid.GetColumn(cell) == col);

        if (targetCell != null)
        {
            targetCell.Text = text;
        }
        Console.WriteLine($"Cell ({row}, {col}): {text}");
    }


    private async void SaveButton_Clicked(object sender, EventArgs e)  // Обробка кнопки "Зберегти"
    {
        bool answer = await DisplayAlert("Зберегти", "", "Так", "Ні");

        if (answer)
        {
            System.Environment.Exit(0);
        }
    }


    private async void ExitButton_Clicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert("Пітвердження виходу", "Чи дійсно бажаєте вийти?", "Так", "Ні");
        if (answer)
        {
            System.Environment.Exit(0);
        }
    }

    private async void HelpButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Довідка", "Лабораторна робота 1. Студента Фесая Гліба К-26", "Ок");
    }

    private void AddRowButton_Clicked(object sender, EventArgs e)
    {
        int newRow = grid.RowDefinitions.Count;

        // Add a new row definition
        grid.RowDefinitions.Add(new RowDefinition());

        // Add label for the row number
        var label = new Label
        {
            Text = newRow.ToString(),
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center
        };
        Grid.SetRow(label, newRow);
        Grid.SetColumn(label, 0);
        grid.Children.Add(label);

        // Add entry cells for the new row
        for (int col = 1; col < CountColumn; col++)
        {
            var entry = new Entry
            {
                Text = "",
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            };

            entry.Unfocused += Entry_Unfocused;

            Grid.SetRow(entry, newRow);
            Grid.SetColumn(entry, col + 1);
            grid.Children.Add(entry);
        }
    }

    private void AddColumnButton_Clicked(object sender, EventArgs e)
    {
        int newColumn = grid.ColumnDefinitions.Count;

        // Add a new column definition
        grid.ColumnDefinitions.Add(new ColumnDefinition());

        // Add label for the column name
        var label = new Label
        {
            Text = GetColumnName(newColumn),
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center
        };
        Grid.SetRow(label, 0);
        Grid.SetColumn(label, newColumn);
        grid.Children.Add(label);

        // Add entry cells for the new column
        for (int row = 0; row < CountRow; row++)
        {
            var entry = new Entry
            {
                Text = "",
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center
            };

            entry.Unfocused += Entry_Unfocused;
            Grid.SetRow(entry, row + 1);
            Grid.SetColumn(entry, newColumn);
            grid.Children.Add(entry);
        }
    }
}
