using System;
using System.Text;

namespace project_war.UI
{
    /// <summary>
    /// Набор утильных методов для консольного вывода и форматирования.
    /// Централизует работу с цветом, обрамлением, форматированием строк и безопасный вывод.
    /// </summary>
    internal static class ConsoleHelpers
    {
        /// <summary>
        /// Безопасно выводит строку в консоль заданным цветом (восстанавливает предыдущий цвет).
        /// Предполагается, что этот метод вызывается из UI-потока (основного потока вывода).
        /// </summary>
        /// <param name="text">Текст для вывода.</param>
        /// <param name="color">Цвет текста.</param>
        public static void WriteLineColored(string text, ConsoleColor color)
        {
            if (text is null)
            {
                return;
            }

            var previous = Console.ForegroundColor;
            try
            {
                Console.ForegroundColor = color;
                Console.WriteLine(text);
            }
            finally
            {
                Console.ForegroundColor = previous;
            }
        }

        /// <summary>
        /// Печатает отцентрированный заголовок в пределах ширины консоли.
        /// </summary>
        /// <param name="text">Текст заголовка.</param>
        /// <param name="padChar">Символ заполнения слева и справа.</param>
        public static void WriteCenteredHeader(string text, char padChar = ' ')
        {
            if (text is null)
            {
                text = string.Empty;
            }

            var width = Math.Max(10, Console.WindowWidth);
            var trimmed = text.Length > width ? text.Substring(0, Math.Max(0, width - 4)) + "..." : text;
            var leftPadding = Math.Max(0, (width - trimmed.Length) / 2);
            var sb = new StringBuilder();
            sb.Append(new string(padChar, leftPadding));
            sb.Append(trimmed);
            Console.WriteLine(sb.ToString());
        }

        /// <summary>
        /// Форматирует строку описания юнита для табличного вывода.
        /// Пример: "[0] Archer          HP: 50  ATK: 10  DEF:  3  COST: 40"
        /// </summary>
        /// <param name="index">Индекс юнита в армии.</param>
        /// <param name="typeName">Имя типа юнита.</param>
        /// <param name="health">Текущее здоровье.</param>
        /// <param name="attack">Урон атаки.</param>
        /// <param name="defense">Защита.</param>
        /// <param name="cost">Стоимость.</param>
        /// <returns>Отформатированная строка.</returns>
        public static string FormatUnitLine(int index, string typeName, int health, int attack, int defense, int cost)
        {
            return string.Format(
                "[{0}] {1,-15} HP: {2,3}   ATK: {3,3}   DEF: {4,3}   COST: {5,3}",
                index,
                Truncate(typeName, 15),
                health,
                attack,
                defense,
                cost);
        }

        /// <summary>
        /// Печатает разделитель заданной длины (по ширине консоли).
        /// </summary>
        /// <param name="ch">Символ-разделитель.</param>
        public static void WriteSeparator(char ch = '-')
        {
            var width = Math.Max(10, Console.WindowWidth);
            Console.WriteLine(new string(ch, width));
        }

        /// <summary>
        /// Читает строку из консоли. Предполагается, что вызывается в UI-потоке.
        /// </summary>
        /// <returns>Введенная пользователем строка или null.</returns>
        public static string? ReadLineSafe()
        {
            return Console.ReadLine();
        }

        private static string Truncate(string? value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            if (value.Length <= maxLength)
            {
                return value;
            }

            return value.Substring(0, Math.Max(0, maxLength - 3)) + "...";
        }
    }
}