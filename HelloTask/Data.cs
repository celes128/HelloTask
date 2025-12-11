using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using HelloTask.Examples;

namespace HelloTask
{
    internal static class Data
    {

        // Génère des fichiers JSON contenant des mails
        public static void GenerateMailFiles(string directory, int numberOfFiles, int mailsPerFile)
        {
            if (numberOfFiles <= 0) throw new ArgumentOutOfRangeException(nameof(numberOfFiles));
            if (mailsPerFile <= 0) throw new ArgumentOutOfRangeException(nameof(mailsPerFile));

            Directory.CreateDirectory(directory);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            for (int f = 1; f <= numberOfFiles; f++)
            {
                var mails = new List<MailDto>(mailsPerFile);

                for (int m = 1; m <= mailsPerFile; m++)
                {
                    var mail = new MailDto
                    (
                        ReceivedTime: DateTime.Now.AddMinutes(-(f * m)),
                        Sender: $"john.doe{f}{m}@example.com",
                        Subject: $"Sujet {f}-{m} — Exemple de réunion",
                        Body: string.Join(Environment.NewLine, new[]
                        {
                            " Hello all!",
                            $" We're sending message {m} from file {f}.",
                            " Please note the indentation and blank lines are preserved.",
                            "",
                            " Sorry. Bye.",
                            $" John {f}-{m}"
                        })
                    );

                    mails.Add(mail);
                }

                var filePath = Path.Combine(directory, $"mails_{f:000}.json");
                var json = JsonSerializer.Serialize(mails, options);
                File.WriteAllText(filePath, json);
            }
        }
    }
}
