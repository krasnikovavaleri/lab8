using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab8d
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       
        class Coffee
        {
            public string Name { get; set; }
            public string Origin { get; set; }
            public string Taste { get; set; }

            public Coffee(string name, string origin, string taste)
            {
                this.Name = name;
                this.Origin = origin;
                this.Taste = taste;
            }

            public override string ToString()
            {
                return $"Назва: {Name}\nПоходження: {Origin}\nСмак: {Taste}\n";
            }
        }

        // Колекція CoffeeList — реалізує IEnumerable
        class CoffeeList : IEnumerable
        {
            Coffee[] coffees;

            public CoffeeList(int count)
            {
                coffees = new Coffee[count];
            }

            // Індексатор
            public Coffee this[int index]
            {
                get { return coffees[index]; }
                set { coffees[index] = value; }
            }

            // Ітератор через yield
            public IEnumerator GetEnumerator()
            {
                foreach (Coffee c in coffees)
                    yield return c;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string output = "Види кави:\n\n";

            // Створення колекції
            CoffeeList list = new CoffeeList(4);
            list[0] = new Coffee("Еспресо", "Італія", "Насичений, гіркуватий");
            list[1] = new Coffee("Капучино", "Італія", "М'який, вершковий");
            list[2] = new Coffee("Лате", "Франція", "Молочний, ніжний");
            list[3] = new Coffee("Американо", "США", "Легший, розбавлений");

            // Перебір через foreach
            foreach (Coffee c in list)
            {
                output += c.ToString() + "\n";
            }

            label1.Text = output;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
