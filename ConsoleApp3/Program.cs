using System;
using System.Runtime.InteropServices;

class NumberGuessingGame
{
    [DllImport("user32.dll")]
    public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    private const uint MB_OK = 0;
    private const uint MB_YESNO = 4;
    private const uint MB_ICONQUESTION = 32;
    private const uint MB_ICONINFORMATION = 64;

    private const int IDYES = 6;
    private const int IDNO = 7;

    private int minRange = 0;
    private int maxRange = 100;
    private int currentGuess;

    static void Main()
    {
        NumberGuessingGame game = new NumberGuessingGame();
        game.StartGame();
    }

    private void StartGame()
    {
        MessageBox(IntPtr.Zero,
            "Добро пожалувати до гри 'Вгадування числа'!\n\n" +
            "Правила:\n" +
            "1. Загадайте число від 0 до 100\n" +
            "2. Комп'ютер буде його вгадувати\n" +
            "3. Ви повинні відповідати чи число більше, менше або рівне вгадці",
            "Гра 'Вгадування числа'",
            MB_OK | MB_ICONINFORMATION);

        PlayGame();
    }

    private void PlayGame()
    {
        minRange = 0;
        maxRange = 100;

        MessageBox(IntPtr.Zero,
            "Загадайте число від 0 до 100 і натисніть OK",
            "Початок гри",
            MB_OK | MB_ICONQUESTION);

        bool found = false;
        int attempts = 0;

        while (!found)
        {
            attempts++;
            currentGuess = (minRange + maxRange) / 2;

            string message = "Спроба №" + attempts + "\n\n" +
                           "Комп'ютер вгадує: " + currentGuess + "\n\n" +
                           "Ваше число:\n" +
                           "Так - число рівне " + currentGuess + "\n" +
                           "Ні - число не рівне";

            int result = MessageBox(IntPtr.Zero, message, "Вгадування", MB_YESNO | MB_ICONQUESTION);

            if (result == IDYES)
            {
                found = true;
                MessageBox(IntPtr.Zero,
                    "Ура! Я вгадав число " + currentGuess + "!\n" +
                    "Кількість спроб: " + attempts,
                    "Перемога!",
                    MB_OK | MB_ICONINFORMATION);
            }
            else
            {
                string directionMessage = "Ваше число більше за " + currentGuess + "?\n\n" +
                                        "Так - число більше\n" +
                                        "Ні - число менше";

                int directionResult = MessageBox(IntPtr.Zero, directionMessage, "Уточнення діапазону", MB_YESNO | MB_ICONQUESTION);

                if (directionResult == IDYES)
                {
                    minRange = currentGuess + 1;
                }
                else
                {
                    maxRange = currentGuess - 1;
                }

                if (minRange > maxRange)
                {
                    MessageBox(IntPtr.Zero,
                        "Помилка! Діапазон вичерпаний.\n" +
                        "Можливо, ви помилились у відповідях.",
                        "Помилка",
                        MB_OK);
                    break;
                }
            }
        }

        int playAgain = MessageBox(IntPtr.Zero,
            "Бажаєте грати ще раз?",
            "Нова гра",
            MB_YESNO | MB_ICONQUESTION);

        if (playAgain == IDYES)
        {
            PlayGame();
        }
        else
        {
            MessageBox(IntPtr.Zero,
                "Дякую за гру! До побачення!",
                "Вихід",
                MB_OK | MB_ICONINFORMATION);
        }
    }
}