namespace HesapMakinesi.Views;

public partial class ScientificCalculatorPage : ContentPage
{
    private string currentState = "initial";
    private string? mathOperator;
    private decimal firstNumber, secondNumber;

    public ScientificCalculatorPage()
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
            if (pressed == "." || pressed == ",")
            {
                result.Text = "0,";
            }
            else {
                result.Text = pressed;
            }

            if (currentState == "operator")
            {
                currentState = "operand";
            }
            else if (currentState == "calculationComplete") { 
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

    void UnaryOperation(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        string operation = button.Text;
        decimal number = decimal.Parse(result.Text);
        decimal res = 0;
        switch (operation)
        {
            case "x²": 
                res = number * number; 
                break;
            case "√x":
                if (number < 0) { 
                    DisplayAlert("Hata", "Geçersiz giriş", "Tamam"); 
                    return;
                }
                res = (decimal)Math.Sqrt((double)number);
                break;
        }
        result.Text = res.ToString();
        currentState = "calculationComplete";
    }

    void ScientificFunction(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        string operation = button.Text;
        decimal number = decimal.Parse(result.Text);
        decimal res = 0;
        double doubleNumber = (double)number;
        double angleInRadians = doubleNumber * Math.PI / 180.0;

        const double epsilon = 1e-15;

        switch (operation)
        {
            case "|x|": 
                res = Math.Abs(number); 
                break;
            case "log":
                if (number <= 0) { 
                    DisplayAlert("Hata", "Geçersiz giriş", "Tamam"); 
                    return; 
                }
                res = (decimal)Math.Log10(doubleNumber);
                break;
            case "ln":
                if (number <= 0) { 
                    DisplayAlert("Hata", "Geçersiz giriş", "Tamam");
                    return;
                }
                res = (decimal)Math.Log(doubleNumber);
                break;
            case "n!":
                if (number < 0 || number % 1 != 0) 
                { DisplayAlert("Hata", "Geçersiz giriş.", "Tamam"); 
                    return;
                }
                res = (decimal)Factorial((int)number);
                break;
            case "sin": 
                res = (decimal)Math.Sin(angleInRadians); 
                break;
            case "cos": 
                res = (decimal)Math.Cos(angleInRadians); 
                break;
            case "tan":
                if (Math.Abs(Math.Cos(angleInRadians)) < epsilon) {
                    DisplayAlert("Hata", "Geçersiz giriş", "Tamam");
                    return; 
                }
                res = (decimal)Math.Tan(angleInRadians);
                break;
            case "sec":
                if (Math.Abs(Math.Cos(angleInRadians)) < epsilon) { 
                    DisplayAlert("Hata", "Geçersiz giriş", "Tamam"); 
                    return; 
                }
                res = 1 / (decimal)Math.Cos(angleInRadians);
                break;
            case "csc":
                if (Math.Abs(Math.Sin(angleInRadians)) < epsilon) { 
                    DisplayAlert("Hata", "Geçersiz giriş", "Tamam"); 
                    return; 
                }
                res = 1 / (decimal)Math.Sin(angleInRadians);
                break;
            case "cot":
                if (Math.Abs(Math.Tan(angleInRadians)) < epsilon) { 
                    DisplayAlert("Hata", "Geçersiz giriş", "Tamam"); 
                    return; 
                }
                res = 1 / (decimal)Math.Tan(angleInRadians);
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
                res = value1 + value2; 
                break;
            case "-":
                res = value1 - value2; 
                break;
            case "×": 
                res = value1 * value2; 
                break;
            case "÷":
                if (value2 == 0) { 
                    DisplayAlert("Hata", "Sıfıra bölünemez.", "Tamam"); 
                    return 0; 
                }
                res = value1 / value2;
                break;
            case "mod": 
                res = value1 % value2; 
                break;
            case "xʸ":
                res = (decimal)Math.Pow((double)value1, (double)value2); 
                break;
        }
        return res;
    }

    void E(object sender, EventArgs e)
    {
        result.Text = Math.E.ToString();
        currentState = "initial";
    }
    void Pi(object sender, EventArgs e)
    {
        result.Text = Math.PI.ToString();
        currentState = "initial";
    }
    private double Factorial(int n)
    {
        if (n == 0) { 
            return 1; 
        }
        double res = 1;
        for (int i = 1; i <= n; i++)
        {
            res *= i;
        }
        return res;
    }
    void Clear(object sender, EventArgs e)
    {
        firstNumber = 0;
        secondNumber = 0;
        currentState = "initial";
        mathOperator = null;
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
}
