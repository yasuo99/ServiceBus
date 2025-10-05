using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ServiceBus.Configurations;
using ServiceBus.DTO;
using ServiceBus.SDK.Template;
using ServiceBus.Service.Constants;
using ServiceBus.Service.Helper;
using ServiceBus.Services.Abstractions;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace ServiceBus.Controllers
{
    [Route("[Controller]")]
    public class WorkflowController : Controller
    {
        private readonly AppConfigurations _appConfigurations;
        public WorkflowController(IOptions<AppConfigurations> configs)
        {
            _appConfigurations = configs.Value;
        }
        [Route("[Action]")]
        [HttpPost]
        public IActionResult Register([FromForm] RegisterWFDTO formData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var stream = formData.DLL.OpenReadStream();
            stream.Seek(0, SeekOrigin.Begin);
            using (var fs = new FileStream(Path.Combine(_appConfigurations.DllFolderPath, formData.DLL.FileName), FileMode.Create))
            {
                fs.Seek(0, SeekOrigin.Begin);
                stream.CopyTo(fs);
            }
            stream.Seek(0, SeekOrigin.Begin);
            AssemblyLoadContext assemblyContext = new AssemblyLoadContext(Path.GetRandomFileName(), true);
            Assembly assembly = assemblyContext.LoadFromStream(stream);
            var types = assembly.GetTypes();
            if (!types.Any()) {
                return ResponseHelper.HandleResponse(BadRequest, Service.Enum.ErrorCode.BAD_REQUEST, null, ErrorMessageConstant.ASSEMBLY_EMPTY);
            }
            var workflowTemplate = types.FirstOrDefault(x => x.IsAssignableTo(typeof(IWorkFlowTemplate)));
            if(null == workflowTemplate)
            {
                return ResponseHelper.HandleResponse(BadRequest, Service.Enum.ErrorCode.BAD_REQUEST, null, ErrorMessageConstant.ASSEMBLY_EMPTY);
            }
            return View("Index");
        }
        
    }
}
