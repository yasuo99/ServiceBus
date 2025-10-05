using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Emit;
using ServiceBus.Dev.Models;
using ServiceBus.SDK.Models;
using ServiceBus.SDK.Template;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;

namespace ServiceBus.Dev.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult LoadDLL()
        {
            var file = @"D:\Output\App.dll";

            var assembly = Assembly.LoadFrom(file);
            var type = assembly.GetTypes().First(x => x.IsAssignableTo(typeof(IWorkFlowTemplate)));
            var instance = assembly.CreateInstance(type.FullName);
            // method = type.GetMethod("Main", BindingFlags.Public | BindingFlags.NonPublic | Bi  32ndingFlags.Instance | BindingFlags.Static);
           // method.Invoke(instance, BindingFlags.InvokeMethod, Type.DefaultBinder, new object[] { new string[] { "abc" } }, null);
            return Ok();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult GenerateDLL([FromBody] WorkflowCreateDTO workflowCreateDTO)
        {
            WorkFlow wf = new WorkFlow(workflowCreateDTO.Route, workflowCreateDTO.GeneralName);
            string code = $$"""
                using System;
                using ServiceBus.SDK.Template;
                namespace ServiceBus.Dev.WorkFlows{
                   public class {{wf.Name}}: IWorkFlowTemplate{
                        public string Name {get;set;} = "{{wf.Name}}";
                        public string Path {get;set;} = "{{wf.Path}}";
                   }
                }
                """;
            var syntaxTree = CSharpSyntaxTree.ParseText(code, new CSharpParseOptions(LanguageVersion.CSharp8));
            string basePath = Path.GetDirectoryName(typeof(System.Runtime.GCSettings).GetTypeInfo().Assembly.Location);
            var root = syntaxTree.GetRoot() as CompilationUnitSyntax;
            var references = root.Usings;
            var referencePaths = new List<string> {
                typeof(object).GetTypeInfo().Assembly.Location,
                typeof(Console).GetTypeInfo().Assembly.Location,
                Path.Combine(basePath, "System.Runtime.dll"),
                Path.Combine(basePath, "System.Runtime.Extensions.dll"),
                Path.Combine(basePath, "mscorlib.dll"),
                Assembly.GetAssembly(typeof(WorkFlow)).Location
            };
            referencePaths.AddRange(references.Where(x => !x.Name.ToString().Contains("ServiceBus.SDK")).Select(x => Path.Combine(basePath, $"{x.Name}.dll")));
            var executableReferences = new List<PortableExecutableReference>();
            foreach (var reference in referencePaths)
            {
                if (System.IO.File.Exists(reference))
                {
                    executableReferences.Add(MetadataReference.CreateFromFile(reference));
                }
            }
            var compilation = CSharpCompilation.Create(Path.GetRandomFileName(), new[] { syntaxTree }, executableReferences, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            using (var memoryStream = new MemoryStream())
            {
                EmitResult compilationResult = compilation.Emit(memoryStream);
                if (!compilationResult.Success)
                {
                    var errors = compilationResult.Diagnostics.Where(diagnostic =>
                    diagnostic.IsWarningAsError ||
                    diagnostic.Severity == DiagnosticSeverity.Error)?.ToList() ?? new List<Diagnostic>();
                    return Ok(errors);
                }
                else
                {
                    memoryStream.Seek(0, SeekOrigin.Begin);
                    using (var fs = new System.IO.FileStream(@"D:\Output\App.dll", FileMode.OpenOrCreate))
                    {
                        fs.Seek(0, SeekOrigin.Begin);
                        memoryStream.CopyTo(fs);
                    }
                    
                    return Ok();
                }
            }

        }
    }
    public class Test
    {
        public void Action()
        {
            Console.WriteLine("Hello hello");
        }
    }
}
