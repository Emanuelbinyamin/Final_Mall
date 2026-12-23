using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

public class ConsoleApp_CodeToWord
{
    [STAThread]

    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the full path to the Solution directory:");
        string solutionPath = Console.ReadLine().ToLower();

        if (!Directory.Exists(solutionPath))
        {
            Console.WriteLine("Error: Solution directory not found.");
            return;
        }

        string solutionName = Path.GetFileName(solutionPath); // Get the solution folder name.

        //Get each project folder by searching for the keywords (model, data, api, blazor) in the folder name.
        string modelProjectPath = Directory.GetDirectories(solutionPath)
                                        .FirstOrDefault(d => Path.GetFileName(d).ToLower().Contains("model"));
        string dataProjectPath = Directory.GetDirectories(solutionPath)
                                       .FirstOrDefault(d => Path.GetFileName(d).ToLower().Contains("data"));
        string apiProjectPath = Directory.GetDirectories(solutionPath)
                                      .FirstOrDefault(d => Path.GetFileName(d).ToLower().Contains("api"));
        string blazorProjectPath = Directory.GetDirectories(solutionPath)
                                         .FirstOrDefault(d => Path.GetFileName(d).ToLower().Contains("blazor"));
        StringBuilder allCodeBuilder = new StringBuilder();
        if (modelProjectPath != null)
            allCodeBuilder.Append(ProcessProject(modelProjectPath, Path.GetFileName(modelProjectPath), "*.cs", "", "Model"));
        else
            Console.WriteLine("Warning: Project folder containing 'model' not found.");


        //if (dataProjectPath != null)
        //    allCodeBuilder.Append(ProcessProject(dataProjectPath, Path.GetFileName(dataProjectPath), "*.cs", "", "Data"));
        //else
        //    Console.WriteLine("Warning: Project folder containing 'data' not found.");


        //if (apiProjectPath != null)
        //    allCodeBuilder.Append(ProcessProject(apiProjectPath, Path.GetFileName(apiProjectPath), "*.cs", "controllers", "API"));
        //else
        //    Console.WriteLine("Warning: Project folder containing 'api' not found.");

        //if (blazorProjectPath != null)
        //{
        //    allCodeBuilder.Append(ProcessProject(blazorProjectPath, Path.GetFileName(blazorProjectPath), "*.cs", "services", "Blazor - Services"));
        //    allCodeBuilder.Append(ProcessProject(blazorProjectPath, Path.GetFileName(blazorProjectPath), "*.razor", Path.Combine("components", "pages"), "Blazor - Pages"));
        //}
        //else
        //    Console.WriteLine("Warning: Project folder containing 'blazor' not found.");

        try
        {
            Clipboard.SetText(allCodeBuilder.ToString());
            Console.WriteLine("\nCode has been copied to the clipboard. You can now paste it into your Word document.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error copying to clipboard: {ex.Message}");
            Console.WriteLine("The code output is also printed below:");
            Console.WriteLine(allCodeBuilder.ToString());
        }

        Console.WriteLine();
        Console.WriteLine(" ------------ ");
        Console.WriteLine(" --- Done --- ");
        Console.WriteLine(" ------------ ");
    }

    static string ProcessProject(string projectPath, string projectName, string filePattern, string subDirectory, string sectionName)
    {
        StringBuilder sb = new StringBuilder();
        string targetPath = string.IsNullOrEmpty(subDirectory) ? projectPath : Path.Combine(projectPath, subDirectory);

        if (Directory.Exists(targetPath))
        {
            sb.AppendLine("--- NEW PAGE ---");
            sb.AppendLine($"Project: {projectName}");
            sb.AppendLine($"Section: {sectionName}");
            sb.AppendLine("----------------");

            List<string> files = Directory.GetFiles(targetPath, filePattern)
                                        .OrderBy(Path.GetFileName)
                                        .ToList();

            foreach (string filePath in files)
            {
                sb.AppendLine($"File: {Path.GetFileName(filePath)}");
                sb.AppendLine("--- NEW PAGE ---");
                try
                {
                    string code = File.ReadAllText(filePath);
                    sb.AppendLine(code);
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"Error reading file {filePath}: {ex.Message}");
                }
            }
        }
        else
        {
            Console.WriteLine($"Warning: Directory not found: {targetPath}");
        }

        return sb.ToString();
    }
}