using System;
using System.Collections.Generic;

class MainClass
{



	static void Main()
	{
		Game game = new Game();
		game.Start();
	}

}

public class LetterGenerator
{
	private static readonly char[] vowels = { 'A', 'E', 'I', 'O', 'U' };
	private static readonly char[] consonants = "BCDFGHJKLMNPQRSTVWXYZ".ToCharArray();

	private Random random = new Random();

	public char GetVowel() => vowels[random.Next(vowels.Length)];
	public char GetConsonant() => consonants[random.Next(consonants.Length)];

}

public class WordSolver
{
	private List<string> dictionary;

	public WordSolver()
	{
		// dictionary = File.ReadAllLines("words.text").ToList();
		dictionary = new List<string> { "cat", "dog", "apple" };
	}

	public string GetLongestWord(List<char> letters)
	{
		string bestWord = "";
		foreach (var word in dictionary)
		{
			if (CanFormWord(word.ToUpper(), letters) && word.Length > bestWord.Length)
			{
				bestWord = word;
			}
		}
		return bestWord;
	}

	private bool CanFormWord(string word, List<char> letters)
	{
		var tempLetters = new List<char>(letters);
		foreach (char c in word)
		{
			if (!tempLetters.Remove(c))
			{
				return false;
			}

		}
		return true;
	}
}


public class Game
{
	private LetterGenerator generator = new LetterGenerator();
	private WordSolver solver = new WordSolver();
	private int totalScore = 0;

	public void Start()
	{
		for (int round = 1; round <= 4; round++)
		{
			Console.WriteLine($"\n--- Round {round} ----");

			List<char> letters = new List<char>();
			for (int i = 0; i < 9; i++)
			{
				Console.Write("Pick (V)owel or (C)onsonant");
				string input = Console.ReadLine();
				if (string.IsNullOrEmpty(input))
				{
					input = "C";
				}
				input.ToUpper();

				if (input == "V")
				{
					letters.Add(generator.GetVowel());
				}
				else
				{
					letters.Add(generator.GetConsonant());
				}
			}

			Console.WriteLine("Letters: " + string.Join(" ", letters));

			string bestWord = solver.GetLongestWord(letters);
			Console.WriteLine("Longest possible word " + bestWord);

			int score = bestWord.Length;
			totalScore += score;

			Console.WriteLine($"Round Score: {score}");
		}
		Console.WriteLine($"\nFinal Score: {totalScore}");
	}

}