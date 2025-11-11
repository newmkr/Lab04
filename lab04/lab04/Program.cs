namespace lab04
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Лабораторная работа 04. Выполнил студент 6104-020302D Круглов Данил");
			int mainMenuOption;
			do
			{
				Console.WriteLine("Введите номер задания:");
				Console.WriteLine("1 - \"Десятичный счётчик\"");
				Console.WriteLine("2 - \"Многочлен\"");
				Console.WriteLine();
				Console.WriteLine("0 - Завершение работы");
				mainMenuOption = GetOption(0, 2);
				switch (mainMenuOption)
				{
					case 1:
						Console.WriteLine("Задание 1 - \"Десятичный счётчик\". Текст задания:");
						Console.WriteLine("Описать класс, реализующий десятичный счётчик, который может увеличивать или уменьшать своё значение не единицу в заданном диапазоне.\nСчётчик должен иметь соедующую структуру:\n три поля: рабочий диапазон (мин. и макс. значения) и текущее значение;\n- метод увеличения значения счётчика;\n- метод уменьшения значения счётчика;\n- метод получения значения состояния счётчика.\nПри попытке выхода за одну из границ, текущее значение принимает значение противоположной границы диапазона.\nВ классе Program в методе Main() реализовать функциональность описанного класса (написать программу, проверяющую все разработанные элементы класса).\n");
						int task1MenuOption;
						do
						{
							Console.WriteLine("# Создание нового счётчика #");
							Console.WriteLine("Введите минимальную границу диапазона счётчика:");
							int minValue = Convert.ToInt32(Console.ReadLine());
							Console.WriteLine("Введите максимальную границу диапазона счётчика:");
							int maxValue = Convert.ToInt32(Console.ReadLine());
							Console.WriteLine("Введите изначальное положение счётчика:");
							int initialValue = Convert.ToInt32(Console.ReadLine());
							Counter counter = new Counter(minValue, maxValue, initialValue);
							Console.WriteLine("Новый счётчик был создан.\n");

							do
							{
								Console.WriteLine("Значение счётчика = {0}\nДиапазон: [{1} ; {2}]\n", counter.GetValue(), counter.minValue, counter.maxValue);
								Console.WriteLine("Выберите опцию:\n1 - Создать новый счётчик;\n2 - Уменьшить значение счётчика на 1;\n3 - Увеличить значение счётчика на 1.\n\n0 - Завершить работу со счётчиками");
								task1MenuOption = GetOption(0, 3);
								switch (task1MenuOption)
								{
									case 2:
										counter.Decrement();
										break;
									case 3:
										counter.Increment();
										break;
								}
								Console.Clear();
							} while (task1MenuOption > 1);
						} while (task1MenuOption != 0);
						break;
					case 2:
						Console.WriteLine("Задание 2 - \"Многочлен\". Текст задания:");
						Console.WriteLine("Описать класс - многочлен типа ax^2 + bx + c.\nВ классе должны присутствовать следующие члены:\n- поля - переменные вещественных типов - коэффиценты многочлена;\n- метод, возвращающий решения уравнения.\nВсю функциональность описанного класса проверить в методе Main() класса Program.\n");
						int task2MenuOption;
						do
						{
							Console.WriteLine("# Ввод многочлена ax^2 + bx + c: #");
							double a;
							do
							{
								Console.WriteLine("Введите a != 0 :");
								a = Convert.ToDouble(Console.ReadLine());
							} while (Math.Abs(a) < 0.0001);
							Console.WriteLine("Введите b:");
                            double b = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите c:");
                            double c = Convert.ToDouble(Console.ReadLine());
							Console.WriteLine();

							QuadraticPolynomial poly = new QuadraticPolynomial(a, b, c);
							double[] roots = poly.CalculateRoots();
							switch (roots.Length)
							{
								case 2:
									Console.WriteLine("Корни многочлена: {0} ; {1}", roots[0], roots[1]);
									break;
								case 1:
									Console.WriteLine("Корень многочлена: {0}", roots[0]);
									break;
								case 0:
									Console.WriteLine("У многочлена нет корней.");
									break;
							}

							Console.WriteLine("\nВыберите опцию:\n1 - Задать новый многочлен\n\n0 - Завершить работу с многочленами");
							task2MenuOption = GetOption(0, 1);
							Console.Clear();
                        } while (task2MenuOption != 0);
						break;
				}
			} while (mainMenuOption != 0);
		}

		static int GetOption(int lowerBound, int upperBound)
		{
			int option;
			do
			{
				option = Convert.ToInt32(Console.ReadLine());
			} while (option < lowerBound || option > upperBound);
			return option;
		}
	}

	public class Counter
	{
		public int maxValue;
		public int minValue;
		public int currentValue;

		public Counter()
		{
			maxValue = 10;
			minValue = 0;
			currentValue = 0;
		}

		public Counter(int minValue, int maxValue)
		{
			if (minValue > maxValue)
			{
				// нужно поменять макс и мин значения местами
				Console.ForegroundColor = ConsoleColor.Red;
				Console.Write("! ");
				Console.ForegroundColor = ConsoleColor.Gray;
				Console.WriteLine("Минимальное значение больше максимального. Они будут поменяны местами.");
				int temp = maxValue;
				maxValue = minValue;
				minValue = temp;
			}
			this.maxValue = maxValue;
			this.minValue = minValue;
			this.currentValue = minValue;
		}

		public Counter(int minValue, int maxValue, int initialValue) : this(minValue, maxValue)
		{
			if (minValue > initialValue || initialValue > maxValue)
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.Write("! ");
				Console.ForegroundColor = ConsoleColor.Gray;
				Console.WriteLine("Изначальное значение счётчика выходит за границы его диапазона. Оно будет ограничено диапазоном.");
				if (initialValue > this.maxValue)
				{
					currentValue = this.maxValue;
				}
				else
				{
					currentValue = this.minValue;
				}
			}
			else
			{
				currentValue = initialValue;
			}
		}

		public void Increment()
		{
			if (currentValue >= maxValue)
			{
				currentValue = minValue;
			}
			else
			{
				currentValue += 1;
			}
		}

		public void Decrement()
		{
			if (currentValue <= minValue)
			{
				currentValue = maxValue;
			}
			else
			{
				currentValue -= 1;
			}
		}

		public int GetValue()
		{
			return currentValue;
		}
	}

	public class QuadraticPolynomial
	{
		double a;
		double b;
		double c;

		public QuadraticPolynomial()
		{
			a = 1;
			b = 0;
			c = 0;
		}

		public QuadraticPolynomial(double a, double b, double c)
		{
			if (Math.Abs(a) < 0.0001)
			{
				throw new ArgumentException("Коэффициент a должен быть больше нуля.");
			}
			this.a = a;
			this.b = b;
			this.c = c;
		}

		public double[] CalculateRoots()
		{
			double discriminant = Math.Pow(b, 2) - 4 * a * c;
			if (Math.Abs(discriminant) < 0.00001) 
			{
				return new double[] { -b / 2 / a };
			}
			else if (discriminant > 0)
			{
				double discriminantRoot = Math.Sqrt(discriminant);
				return new double[] { (-b + discriminantRoot) / 2 / a, (-b - discriminantRoot) / 2 / a };
			}
			else
			{
				return new double[] { };
			}
		}
	}
}
