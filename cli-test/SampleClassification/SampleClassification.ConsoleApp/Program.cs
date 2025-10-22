using System;
using SampleClassification.Model;

namespace SampleClassification.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            //  Välkomstmeddelande till användaren
            Console.WriteLine("Welcome to the Text Classifier!");
            Console.WriteLine();
//  Oändlig loop för att upprepa analysprocessen
            while (true)
            {
                //  Begär textinmatning från användaren
                Console.Write("Enter text to classify (or just press Enter to exit): ");
                string inputText = Console.ReadLine();
//  Villkor för att avsluta programmet om användaren inte skriver in text
                if (string.IsNullOrWhiteSpace(inputText))
                    break;

                Console.WriteLine();
                Console.WriteLine(">>> Predicting class for your input...");
                Console.WriteLine();

            // Skapa ett ModelInput-objekt och ange texten som ska analyseras
                ModelInput sampleData = new ModelInput()
                {
                    Col0 = inputText //  Col0 representerar inmatningstexten
                };
//  Anropa en ML-modell för att göra förutsägelser och analysera sentiment
                var predictionResult = ConsumeModel.Predict(sampleData);
// Visa den inmatade texten
                Console.WriteLine($"Input: \"{inputText}\"");
                Console.WriteLine();
                // Visa resultat i tabellform
                Console.WriteLine("| Class    | Score (%)    |");
                Console.WriteLine("|---|---|");
                
          // Beräkning av procentandelen av resultaten
                var score0 = predictionResult.Score[0] * 100;//  Procentandel negativa känslor
                var score1 = predictionResult.Score[1] * 100;//  Procentandel positiva känslor
                
             //  Visa resultat med högsta procentandel först
                if (score1 > score0)
                {
                    Console.WriteLine($"| 1    | {score1:F2} %    |");//  1 = Positiv
                    Console.WriteLine($"| 0    | {score0:F2} %    |");//  0 = negativ
                }
                else
                {
                    Console.WriteLine($"| 0    | {score0:F2} %    |");//  0 = negativ
                    Console.WriteLine($"| 1    | {score1:F2} %    |");//  1 = Positiv
                }
                Console.WriteLine();
            }
// Avskedsmeddelande när programmet avslutas
            Console.WriteLine("Thank you for using the Text Classifier!");
        }
    }
}