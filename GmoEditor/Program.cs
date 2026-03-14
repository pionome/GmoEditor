using PiosGmoLibrary;
using System;
using System.Globalization;
using System.Runtime.InteropServices;
using static GmoEditor.GmoTree;
using static GmoEditor.TreeFunc;

namespace GmoEditor
{
    internal static class Program
    {
        [DllImport("kernel32.dll")]
        static extern bool AllocConsole();

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();

            PiosGmoLibrary.Functions.Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);


            if (args.Length > 0)
            {
                if (args[0].ToLower() == "shell")
                    StartShellMode();
                else
                    Application.Run(new MainForm(args[0]));
            }
            else
                Application.Run(new MainForm());
        }
        static void ShowHelp()
        {
            Console.WriteLine("help - shows this message");
            Console.WriteLine("exit - Quits");
            Console.WriteLine("open {path to a file} - opens a gmo file as the current file");
            Console.WriteLine("save {path to save to} - saves the current gmo file");
        }
        static void StartShellMode()
        {
            AllocConsole();
            Console.WriteLine("GmoEditor shell mode\n");
            Console.WriteLine("Use help for a list of commands or exit to quit\n\n");
            GmoModelTree? model = null;
            while (true)
            {
                Console.Write("> ");
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                    return;
                string[] Command = input.Split('"')
                     .Select((element, index) => index % 2 == 0 
                                           ? element.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                           : new string[] { element })
                     .SelectMany(element => element).ToArray();

                string CmdName = Command[0].ToLower();
                switch(CmdName)
                {
                    case "open":
                    {
                        if (Command.Length == 1)
                            Console.WriteLine("Specify a path of the file to open");
                        else
                        {
                            try
                            {
                                model = new GmoModelTree(new GmoFile(Command[Command.Length - 1]));
                                Console.WriteLine("Succesfully opened: " + Command[Command.Length - 1]);
                            }
                            catch
                            {
                                Console.WriteLine("Unable to open: " + Command[Command.Length - 1]);
                            }
                        }
                        break;
                    }
                    case "save":
                    {
                        if (Command.Length == 1)
                            Console.WriteLine("Specify a path of the file to open");
                        else if (model != null)
                        {
                            try
                            {
                                model.ToGmo().Save(Command[Command.Length - 1]);
                            }
                            catch
                            {
                                Console.WriteLine("Unable to save to: " + Command[Command.Length - 1]);
                            }
                        }
                        else
                            Console.WriteLine("No file to save");
                        break;
                    }
                    case "help":
                    {
                        ShowHelp();
                        break;
                    }
                    case "quit":
                    case "exit":
                        return;
                    default:
                    {
                        Console.WriteLine($"Unrecognized command: {CmdName}");
                        break;
                    }
                }
            }
        }
    }
}