using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ---- Модель теста ----
        class TestCase
        {
            public double A, B, C, X;
            public string Info;
            public TestCase(double a, double b, double c, double x, string info)
            {
                A = a; B = b; C = c; X = x; Info = info;
            }
        }
        // Класс для хранения изменяемого строкового свойства
        class PathHolder
        {
            public string Value { get; set; }
            public PathHolder(string value = "")
            {
                Value = value;
            }
            // Перегрузка оператора +=
            public static PathHolder operator +(PathHolder current, string other)
            {
                current.Value += other;
                return current;
            }
        }
        // ---- Реализация блок-схемы ----
        // ---- Эталон ----
        double CorrectY(double a, double b, double c, double x, PathHolder path)
        {
            path += "c";
            if (x + c < 0 && a != 0)
            {
                path += "d";
                path += "h";
                return -a * Math.Pow(x, 3) - b;
            }
            else if ((x + c) > 0 && a == 0)
            {
                path += "e";
                path += "f";
                path += "i";
                return (x - a) / (x - c);
            }
            else
            {
                path += "e";
                path += "g";
                path += "j";
                return x / c + c / x;
            }
        }

        // ---- Ошибка в блоке операторов ----
        double OperatorY(double a, double b, double c, double x)
        {
            if (x + c < 0 && a != 0)
                return a * Math.Pow(x, 3) - b; // <-- ОШИБКА оператора (должно быть -a * x^3 - b)
            else if ((x + c) > 0 && a == 0)
                return (x - a) / (x - c);
            else
                return x / c + c / x;
        }

        // ---- Ошибка в блоке решений ----
        double DecisionY(double a, double b, double c, double x)
        {
            if (x + c < 0 && a != 0)
                return -a * Math.Pow(x, 3) - b;
            else if ((x + c) > 0 || a == 0) // <-- ОШИБКА решения (OR вместо AND)
                return (x - a) / (x - c);
            else
                return x / c + c / x;
        }

        // ---- Ошибка в блоке условий ----
        double ConditionY(double a, double b, double c, double x)
        {
            if (x + c < 0 && a != 0) //
                return -a * Math.Pow(x, 3) - b;
            else if ((x + c) == 0 && a == 0) // < --ОШИБКА в атомарном условии(== вместо >)
                return (x - a) / (x - c);
            else
                return x / c + c / x;
        }

        // ---- Ошибка в блоке решений/условий ----
        double DecisionConditionY(double a, double b, double c, double x)
        {
            if (x - c < 0 && a != 0) // <-- ОШИБКА атомарного условия (x - c < 0 вместо x + c < 0)
                return -a * Math.Pow(x, 3) - b;
            else if ((x + c) > 0 || a == 0) // <-- ОШИБКА решения (OR вместо AND)
                return (x - a) / (x - c);
            else
                return x / c + c / x;
        }

        // ---- Ошибка в блоке комбинаторики (Combinatorial coverage) ----
        double CombinatorialY(double a, double b, double c, double x)
        {
            if (x + c < 0 && a != 0)
                return -a * Math.Pow(x, 3) - b;
            else if (((x + c) > 0) ^ (a == 0)) // <-- ОШИБКА комбинаторики: XOR вместо AND
                return (x - a) / (x - c);
            else
                return x / c + c / x;
        }


        double FlowY(double a, double b, double c, double x, bool isSelected)
        {
            if (radioButtonOperators.Checked)
                return OperatorY(a, b, c, x);
            else if (radioButtonDecisions.Checked)
                return DecisionY(a, b, c, x);
            else if (radioButtonConditions.Checked)
                return ConditionY(a, b, c, x);
            else if (radioButtonDecisionCond.Checked)
                return DecisionConditionY(a, b, c, x);
            else
                return CombinatorialY(a, b, c, x);
        }

        // ---- Генераторы тестов ----

        // Покрытие операторов — 3 ветки
        List<TestCase> GenOperators()
        {
            return new List<TestCase>
            {
                // Ветка 1: x + c < 0 && a != 0 
                new TestCase(1, 2, 2, -5, "оператор 1"),

                // Ветка 2: x + c > 0 && a == 0
                new TestCase(0, 0, 2, 5, "оператор 2"),

                // Ветка 3: else
                new TestCase(1, 0, 2, 1, "оператор 3")
            };
        }

        // Покрытие решений — каждое if/else проверено на true/false
        List<TestCase> GenDecisions()
        {
            return new List<TestCase>
            {
                // D1 = true
                new TestCase(1, 0, 2, -5, "if 1 true"),

                // D1 = false, D2 = true
                new TestCase(0, 0, 2, 5, "if 1 false, if 2 true"),

                // D1 = false, D2 = false
                new TestCase(1, 0, 2, 0, "if 1 false, if 2 false")
            };
        }

        // Покрытие условий — каждое простое условие TRUE/FALSE
        List<TestCase> GenConditions()
        {
            return new List<TestCase>
            {
                // x + c < 0 (FALSE), a != 0 (TRUE)
                new TestCase(1, 0, 2, 4, "U1=False,U2=True"),

                // x + c < 0 (TRUE), a != 0 (FALSE)
                new TestCase(0, 0, 2, -5, "U1=True,U2=False"),

                // x + c > 0 (FALSE), a == 0 (TRUE)
                new TestCase(0, 0, -2, 2, "U3=False,U4=True"),

                // x + c > 0 (TRUE), a == 0 (FALSE)
                new TestCase(1, 0, 2, 5, "U3=True,U4=False"),
            };
        }

        // Покрытие решений/условий — комбинация предыдущих
        List<TestCase> GenDecisionCond()
        {
            var s = new List<TestCase>();
            s.AddRange(GenDecisions());
            s.AddRange(GenConditions());

            // Убраем дубликаты
            var uniq = new Dictionary<string, TestCase>();
            foreach (var t in s)
                uniq[$"{t.A}|{t.B}|{t.C}|{t.X}"] = t;

            return new List<TestCase>(uniq.Values);
        }

        // Комбинаторное покрытие условий — все комбинации атомов U1,U2,U3,U4
        List<TestCase> GenComb()
        {
            var tests = new List<TestCase>
            {
                // x + c < 0 (TRUE), a != 0 (TRUE)
                new TestCase(1, 0, 2, -5, "U1=True,U2=True"),

                // x + c < 0 (TRUE), a != 0 (FALSE)
                new TestCase(0, 0, 2, -5, "U1=True,U2=False"),

                // x + c < 0 (FALSE), a != 0 (TRUE) 
                new TestCase(1, 0, 2, 4, "U1=True,U2=True"),
                
                // x + c < 0 (FALSE), a != 0 (FALSE) 
                new TestCase(0, 0, 2, 4, "U1=False,U2=False"),

                // x + c > 0 (TRUE), a == 0 (TRUE)
                new TestCase(0, 0, 2, 5, "U3=True,U4=True"),

                // x + c > 0 (TRUE), a == 0 (FALSE)
                new TestCase(1, 0, 2, 5, "U3=True,U4=False"),
                
                // x + c > 0 (FALSE), a == 0 (TRUE)
                new TestCase(0, 0, -12, 5, "U3=False,U4=True"),
                
                // x + c > 0 (FALSE), a == 0 (FALSE)
                new TestCase(7, 0, -12, 5, "U3=False,U4=False")
            };
            return tests;
        }

        // ---- Сравнение с допуском ----
        bool Equal(double u, double v)
        {
            if (double.IsNaN(u) && double.IsNaN(v)) return true;
            if (double.IsNaN(u) || double.IsNaN(v)) return false;
            return Math.Abs(u - v) < 1e-9;
        }

        private void buttonTest_Click(object sender, EventArgs e)
        {
            PathHolder path = new PathHolder("a");

            // 1. Выбор набора тестов
            List<TestCase> tests = radioButtonOperators.Checked ? GenOperators()
                : radioButtonDecisions.Checked ? GenDecisions()
                : radioButtonConditions.Checked ? GenConditions()
                : radioButtonDecisionCond.Checked ? GenDecisionCond()
                : GenComb();

            path += "b";
            bool flagIter = false;

            // 2. Выполнение тестов
            foreach (var t in tests)
            {
                if (flagIter)
                    path += "k";
                else flagIter = true;

                double exp, act;
                try { exp = CorrectY(t.A, t.B, t.C, t.X, path); }
                catch { exp = double.NaN; }

                try { act = FlowY(t.A, t.B, t.C, t.X, true); }
                catch { act = double.NaN; }

                bool ok = Equal(exp, act);

                // 3. Вывод в ListView
                var item = new ListViewItem(t.A.ToString());
                item.SubItems.Add(t.B.ToString());
                item.SubItems.Add(t.C.ToString());
                item.SubItems.Add(t.X.ToString());
                item.SubItems.Add(double.IsNaN(exp) ? "NaN" : exp.ToString("G6"));
                item.SubItems.Add(double.IsNaN(act) ? "NaN" : act.ToString("G6"));
                item.SubItems.Add(ok ? "Неуспешно" : "Успешно");
                item.SubItems.Add(t.Info);

                if (!ok) item.BackColor = System.Drawing.Color.MistyRose;

                listView1.Items.Add(item);

                richTextBox1.Text += t.Info + '\n';
            }

            path += "l";

            richTextBox1.Text += "Пройденный путь: " + path.Value + '\n';
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            richTextBox1.Clear();
        }
    }
}
