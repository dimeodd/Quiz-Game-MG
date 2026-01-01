using GuessWordMG.Engine.Helpers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace GuessWordMG.Levels
{
    public class LevelReader
    {
        private const int MIN_WORD_LENGTH = 3;
        private const int MAX_WORD_LENGTH = 14;

        private readonly int _saveSeed;
        private string[] _allWords;

        public int Count => _allWords.Length;

        public LevelReader(int seed)
        {
            _saveSeed = seed;
            LoadData();
        }

        public string LoadLevel(int nb)
        {
            if (nb < 0 || nb >= _allWords.Length)
                return "overflow";

            return _allWords[nb];
        }

        private void LoadData()
        {
            var loader = new FileHelper();
            var levelString = loader.LoadEmbeddedText("Levels.LevelData.alice30.txt");

            _allWords = Parce(levelString, MIN_WORD_LENGTH, MAX_WORD_LENGTH);

            var max = _allWords.Length;
            var rnd = new Random(_saveSeed);
            _allWords = _allWords.OrderBy(x => rnd.Next(0, max)).ToArray();
        }


        private static string[] Parce(string text, int minLength, int maxLength)
        {
            var list = RegexSearch(text);
            var wordArray = list
                 .Where(x => minLength <= x.Length && x.Length <= maxLength)
                 .Distinct()
                 .OrderBy(x => x)
                 .ToArray();

            return wordArray;
        }

        private static List<string> RegexSearch(string text)
        {
            //Убирает номера глав из списка слов
            var romanNumReg = new Regex(@"\b[XVI]+\b");

            //Выбирает слова из текста, но исключает те в которых есть символы
            //К примеру он выберет слова(символы отрежет): Alisa; --Alisa; --Alisa--; Alisa--;
            //Но проигнорирует: Alisa's; Smart-Alisa; Smart--"Alisa;
            var regex = new Regex(
                    @"/^[a-zA-Z]+(?=[^a-zA-Z]*\s)|(?<=^[^a-zA-Z]*)[a-zA-Z]+(?=[^a-zA-Z]*\s)|(?<=\s[^a-zA-Z]*)[a-zA-Z]+(?=[^a-zA-Z]*\s)|(?<=\s[^a-zA-Z]*)[a-zA-Z]+(?=[^a-zA-Z]*$)/g",
                    RegexOptions.Compiled
                );

            var matches = regex.Matches(text);
            var list = new List<string>();

            foreach (var match in matches)
            {
                var word = match.ToString();
                if (!romanNumReg.IsMatch(word))
                    list.Add(word.ToLower());
            }

            return list;
        }
    }
}