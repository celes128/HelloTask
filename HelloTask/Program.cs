using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HelloTask
{
    internal partial class Program
    {
        static async Task Main(string[] args)
        {
            await Examples.WithContainer.RunAsync();
            //await Examples.MailParsing.RunAsync();
        }
    }
}
