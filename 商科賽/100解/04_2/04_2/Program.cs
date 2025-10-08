using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace _04_2
{
    internal class Program
    {
        public static void Main()
        {
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                string[] cards = Console.ReadLine().Split(' ');
                List<Card> hand = new List<Card>();

                foreach (string card in cards)
                {
                    char suit = card[0];
                    int rank = GetCardRank(card.Substring(1));
                    hand.Add(new Card(suit, rank));
                }

                hand.Sort();

                Console.WriteLine($"Case {i + 1}:");
                Console.WriteLine($"Max hand: {hand[4]} {hand[3]} {hand[2]} {hand[1]} {hand[0]}");
                Console.WriteLine($"Min hand: {hand[0]} {hand[1]} {hand[2]} {hand[3]} {hand[4]}");
            }
            Console.ReadKey();
        }

        public static int GetCardRank(string rank)
        {
            if (rank == "A") return 1;
            if (rank == "J") return 11;
            if (rank == "Q") return 12;
            if (rank == "K") return 13;
            return int.Parse(rank);
        }
    }
    public class Card : IComparable<Card>
    {
        public char Suit { get; set; }
        public int Rank { get; set; }

        public Card(char suit, int rank)
        {
            Suit = suit;
            Rank = rank;
        }

        public int CompareTo(Card other)
        {
            return other.Rank.CompareTo(this.Rank);
        }

        public override string ToString()
        {
            return $"{Suit}{GetCardName()}";
        }

        public string GetCardName()
        {
            switch (Rank)
            {
                case 1: return "A";
                case 11: return "J";
                case 12: return "Q";
                case 13: return "K";
                default: return Rank.ToString();
            }
        }
    }
}
