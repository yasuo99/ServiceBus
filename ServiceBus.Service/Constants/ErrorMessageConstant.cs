using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Service.Constants
{
    public class ErrorMessageConstant
    {
        public const string INTERNAL_SERVER_ERROR = "Có lỗi xảy ra, vui lòng thử lại sau.";
        public const string ASSEMBLY_EMPTY = "Không tìm thấy thông tin trong assembly, vui lòng kiểm tra";
        public const string ASSEMBLY_WORKFLOW_EMPTY = "Không tìm thấy thông tin workflow trong assembly, vui lòng kiểm tra";
    }
}
