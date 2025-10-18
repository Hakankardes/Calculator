namespace HesapMakinesi.Views;

public partial class StandardCalculatorPage : ContentPage
{
    private string currentState = "initial";
    private string? mathOperator;
    private decimal firstNumber, secondNumber;

    public StandardCalculatorPage()
    {
        InitializeComponent();
        Clear(this, EventArgs.Empty);
    }

    void Number(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        string pressed = button.Text;

        if (currentState == "operator" || currentState == "calculationComplete" || result.Text == "0")
        {
            if (pressed == "." || pressed == ",") {
                result.Text = "0,";
            }
            else {
                result.Text = pressed;
            }

            if (currentState == "operator")
            {
                currentState = "operand";
            }
            else if (currentState == "calculationComplete")
            {
                currentState = "initial";
            }
        }
        else
        {
            if (pressed == "." || pressed == ",")
            {
                if (!result.Text.Contains(",")) { 
                    result.Text += ","; 
                }
            }
            else { 
                result.Text += pressed; 
            }
        }
    }

    void Operator(object sender, EventArgs e)
    {
        if (currentState != "operator")
        {
            currentState = "operator";
            Button button = (Button)sender;
            mathOperator = button.Text;
            firstNumber = decimal.Parse(result.Text);
        }
    }

    void Equals(object sender, EventArgs e)
    {
        if (currentState == "operand")
        {
            secondNumber = decimal.Parse(result.Text);
            decimal res = Calculate(firstNumber, secondNumber, mathOperator);
            result.Text = res.ToString();
            firstNumber = res;
            currentState = "calculationComplete";
        }
    }

    void Clear(object sender, EventArgs e)
    {
        firstNumber = 0;
        secondNumber = 0;
        currentState = "initial";
        mathOperator = null;
        result.Text = "0";
    }

    void ClearEntry(object sender, EventArgs e)
    {
        result.Text = "0";
    }

    void Backspace(object sender, EventArgs e)
    {
        if (result.Text.Length > 1)
        {
            result.Text = result.Text.Substring(0, result.Text.Length - 1);
        }
        else
        {
            result.Text = "0";
        }
    }

    void Sign(object sender, EventArgs e)
    {
        
        if (result.Text != "0")
        {
            if (result.Text.StartsWith("-"))
            {
                result.Text = result.Text.Substring(1);
            }
            else
            {
                result.Text = "-" + result.Text;
            }
        }
    }

    void Percent(object sender, EventArgs e)
    {
        if (currentState == "operand")
        {
            secondNumber = decimal.Parse(result.Text);
            decimal percentageValue = firstNumber * (secondNumber / 100);
            result.Text = percentageValue.ToString();
        }
    }

    void UnaryOperation(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        string operation = button.Text;
        decimal number = decimal.Parse(result.Text);
        decimal res = 0;

        switch (operation)
        {
            case "x²": 
                res = number * number; break;
            case "√x":
                if (number < 0) { 
                    DisplayAlert("Hata", "Geçersiz giriş", "Tamam"); 
                    return; }
                res = (decimal)Math.Sqrt((double)number);
                break;
            case "1/x":
                if (number == 0) { 
                    DisplayAlert("Hata", "Sıfıra bölünemez.", "Tamam"); 
                    return; 
                }
                res = 1 / number;
                break;
        }
        result.Text = res.ToString();
        currentState = "calculationComplete";
    }

    private decimal Calculate(decimal value1, decimal value2, string? op)
    {
        decimal res = 0;
        switch (op)
        {
            case "+": 
                res = value1 + value2; break;
            case "-": 
                res = value1 - value2; break;
            case "×": 
                res = value1 * value2; break;
            case "÷":
                if (value2 == 0) { 
                    DisplayAlert("Hata", "Sıfıra bölünemez.", "Tamam"); 
                    return 0;
                }
                res = value1 / value2;
                break;
        }
        return res;
    }
}