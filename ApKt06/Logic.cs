using System.Collections.Concurrent;
using System.Diagnostics;

namespace ApKt06;

public static class Logic
{
	public static void RunLogic()
	{
		Console.WriteLine("Generating strings...");
		var strings = GenerateNumberAndJustStrings(100_000);

		ConcurrentBag<int> outputNumbers = [];

		Console.WriteLine("Parsing strings...");

		var stopwatch = Stopwatch.StartNew();
		strings.AsParallel().ForAll(x =>
		{
			if (!int.TryParse(x, out var num))
			{
				Console.WriteLine($"Failed parsing: {x}");
				return;
			}

			outputNumbers.Add(num);
		});
		stopwatch.Stop();
		Console.WriteLine($"String to Numbers took: {stopwatch.ElapsedMilliseconds:N0}ms");

		Console.Write(Environment.NewLine);

		Console.WriteLine("Summing numbers...");

		stopwatch.Restart();
		var sum = outputNumbers
			.AsParallel() // it actually makes it worse
			.Select((num, index) =>
			{
				try
				{
					var x = index % 10;
					if (x == 0)
					{
						return 0;
					}

					if (num % x == 0)
					{
						return num;
					}
				}
				catch (Exception e)
				{
					Console.WriteLine("Caught error inside sum logic:");
					Console.WriteLine(e);
				}

				return 0;
			})
			.Sum();

		Console.WriteLine($"Summing took: {stopwatch.ElapsedMilliseconds:N0}ms");

		Console.WriteLine($"Sum = {sum}");
	}

	private static IEnumerable<string> GenerateNumberAndJustStrings(int count)
	{
		for (var i = 0; i < count; i++)
		{
			var rnd = Random.Shared.Next(0, 100);
			if (rnd <= 0)
			{
				yield return $"asdffasdf{rnd}";
			}
			else
			{
				yield return $"{rnd}";
			}
		}
	}
}
