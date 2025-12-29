using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    class Dfa
    {
        public Dictionary<int, Dictionary<string, int>> Transitions { get; set; }
        public HashSet<int> Accepting { get; set; }

        public Dfa()
        {
            Transitions = new Dictionary<int, Dictionary<string, int>>();
            Accepting = new HashSet<int>();
        }
    }

    static void Main(string[] args)
    {
        string filename = "auts1.txt"; // Можно поменять на auts2.txt, тамавтоматы не эквивалентны

        if (!File.Exists(filename))
        {
            Console.WriteLine($"Файл {filename} не найден.");
            return;
        }

        var dfas = ReadDfasFromFile(filename);

        if (dfas.Count < 2)
        {
            Console.WriteLine("В файле недостаточно автоматов.");
            return;
        }

        var dfa1 = dfas[0];
        var dfa2 = dfas[1];

        if (EquivalentDfas(dfa1, dfa2))
        {

            Console.WriteLine("\nАвтоматы эквивалентны");
        }
        else
        {
            Console.WriteLine("\nАвтоматы не эквивалентны");
        }
    }

    static List<Dfa> ReadDfasFromFile(string filename)
    {
        var dfas = new List<Dfa>();

        using (StreamReader reader = new StreamReader(filename))
        {
            string line;
            // Внешний цикл, аналог Ruby: while (line = file.gets)
            while ((line = reader.ReadLine()) != null)
            {
                var transitions = new Dictionary<int, Dictionary<string, int>>();
                var accepting = new HashSet<int>();
                bool readingTransitions = false;

                while (line != null)
                {
                    if (line.StartsWith("transitions:"))
                    {
                        readingTransitions = true;
                        line = reader.ReadLine();
                        continue;
                    }

                    if (readingTransitions)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            readingTransitions = false;
                            line = reader.ReadLine();
                            continue;
                        }

                        // Парсинг строки перехода: 0 'a' 1
                        var parts = line.Split('\'');
                        if (parts.Length >= 3)
                        {
                            int fromState = int.Parse(parts[0].Trim());
                            string symbol = parts[1].Trim();
                            int toState = int.Parse(parts[2].Trim());

                            if (!transitions.ContainsKey(fromState))
                                transitions[fromState] = new Dictionary<string, int>();

                            transitions[fromState][symbol] = toState;
                        }
                    }
                    else if (line.StartsWith("accepting:"))
                    {
                        var parts = line.Split(':');
                        if (parts.Length > 1)
                        {
                            var stateStrings = parts[1].Trim().Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (var s in stateStrings)
                            {
                                accepting.Add(int.Parse(s.Trim()));
                            }
                        }
                        break;
                    }

                    line = reader.ReadLine();
                }

                dfas.Add(new Dfa { Transitions = transitions, Accepting = accepting });
            }
        }

        return dfas;
    }

    static bool EquivalentDfas(Dfa dfa1, Dfa dfa2)
    {
        var transitions1 = dfa1.Transitions;
        var transitions2 = dfa2.Transitions;
        var isAccepting1 = dfa1.Accepting;
        var isAccepting2 = dfa2.Accepting;

        var visited = new HashSet<string>();
        // Очередь хранит пары состояний (u, v)
        var queue = new Queue<Tuple<int, int>>();

        queue.Enqueue(Tuple.Create(0, 0));
        visited.Add("0-0");

        while (queue.Count > 0)
        {
            var pair = queue.Dequeue();
            int u = pair.Item1;
            int v = pair.Item2;

            Console.WriteLine($"u: {u}, v: {v}");

            // Проверка на эквивалентность: оба должны быть либо принимающими, либо нет
            if (isAccepting1.Contains(u) != isAccepting2.Contains(v))
            {
                return false;
            }

            // Перебор переходов первого автомата
            if (transitions1.ContainsKey(u))
            {
                foreach (var entry in transitions1[u])
                {
                    string symbol = entry.Key;
                    int nextU = entry.Value;

                    int nextV = -1;
                    if (transitions2.ContainsKey(v) && transitions2[v].ContainsKey(symbol))
                    {
                        nextV = transitions2[v][symbol];
                    }

                    if (nextV == -1)
                        return false;

                    string pairKey = $"{nextU}-{nextV}";
                    if (!visited.Contains(pairKey))
                    {
                        visited.Add(pairKey);
                        Console.WriteLine($"next_u: {nextU}, v: {v}");
                        queue.Enqueue(Tuple.Create(nextU, nextV));
                    }
                }
            }
        }

        return true;
    }
}