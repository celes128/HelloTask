using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HelloTask.Examples
{
    internal partial class MailParsing
    {
        public static async Task RunAsync()
        {
            const string directory = @"C:\Users\pierr\source\repos\HelloTask\HelloTask\ExtractedMails";

            //Data.GenerateMailFiles(directory, numberOfFiles: 10, mailsPerFile: 10);

            (SemaphoreSlim semaphore, ParseResult[] results) = await ProcessMailsAsync(directory);

            DisplayResults(results);
        }

        private static async Task<(SemaphoreSlim semaphore, ParseResult[] results)> ProcessMailsAsync(string directory)
        {
            var files = Directory.EnumerateFiles(directory, "*.json", SearchOption.TopDirectoryOnly);

            // Limite le nombre de tâches parallèles à la taille logique du processeur
            using var semaphore = new SemaphoreSlim(Environment.ProcessorCount);
            var tasks = new List<Task<ParseResult>>();

            foreach (var file in files)
            {
                await semaphore.WaitAsync();

                // Lance une tâche qui parse le fichier (méthode synchrone) et libère le sémaphore à la fin
                tasks.Add(Task.Run(() =>
                {
                    try
                    {
                        return ParseFile(file);
                    }
                    catch (Exception ex)
                    {
                        return new ParseResult(file, Success: false, Message: ex.Message, Matches: Array.Empty<MailDto>());
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                }));
            }

            // Attendre que toutes les tâches soient terminées
            var results = await Task.WhenAll(tasks);
            return (semaphore, results);
        }

        private static void DisplayResults(ParseResult[] results)
        {
            // Afficher un résumé et les mails correspondants
            foreach (var r in results)
            {
                Console.WriteLine($"{Path.GetFileName(r.File)} : {(r.Success ? "OK" : "ERREUR")} {r.Message} Matches={r.Matches.Count}");
                if (r.Matches.Count > 0)
                {
                    foreach (var m in r.Matches)
                    {
                        Console.WriteLine($"  - {m.ReceivedTime:yyyy-MM-dd HH:mm} | {m.Sender} | {m.Subject}");
                    }
                }
            }
        }

        // Méthode de parsing SYNCHRONE : lit et désérialise le JSON, retourne les mails qui matchent le prédicat
        private static ParseResult ParseFile(string path)
        {
            var text = File.ReadAllText(path);

            if (string.IsNullOrWhiteSpace(text))
            {
                return new ParseResult(path, Success: false, Message: "Fichier vide", Matches: Array.Empty<MailDto>());
            }

            // Petit contrôle rapide : vérifier que le contenu ressemble à du JSON
            var trimmedStart = text.TrimStart();
            if (!(trimmedStart.StartsWith("[") || trimmedStart.StartsWith("{")))
            {
                return new ParseResult(path, Success: false, Message: "Contenu non JSON (ne commence pas par '[' ou '{')", Matches: Array.Empty<MailDto>());
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            try
            {
                var mails = JsonSerializer.Deserialize<List<MailDto>>(text, options) ?? new List<MailDto>();
                // Filtre : body contient "message 3" ou "file 7" (insensible à la casse)
                var matches = mails
                    .Where(m => !string.IsNullOrEmpty(m.Body) &&
                                (m.Body.Contains("message 3", StringComparison.OrdinalIgnoreCase) ||
                                 m.Body.Contains("file 7", StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                return new ParseResult(path, Success: true, Message: $"Mails={mails.Count}", Matches: matches);
            }
            catch (JsonException jex)
            {
                return new ParseResult(path, Success: false, Message: $"JSON invalide: {jex.Message}", Matches: Array.Empty<MailDto>());
            }
            catch (Exception ex)
            {
                return new ParseResult(path, Success: false, Message: ex.Message, Matches: Array.Empty<MailDto>());
            }
        }

        private readonly record struct ParseResult(string File, bool Success, string Message, IReadOnlyList<MailDto> Matches);
    }
}
