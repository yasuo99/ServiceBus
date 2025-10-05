using Microsoft.AspNetCore.Mvc;
using ServiceBus.Service.Constants;
using ServiceBus.Service.DTO;
using ServiceBus.Service.Enum;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Service.Helper
{
    public static class ResponseHelper
    {
        public static IActionResult HandleResponse(Func<object?, IActionResult> action, ErrorCode errorCode, object? data, params string[] message)
        {
            ResponseDTO response = new ResponseDTO();
            response.Data = data;
            response.Message = string.Join("/n", message);
            switch (errorCode)
            {
                case ErrorCode.OK:
                    response.StatusCode = 200;
                    break;
                case ErrorCode.BAD_REQUEST:
                    response.StatusCode = 400;
                    break;
                default:
                    response.StatusCode = 500;
                    response.Message = ErrorMessageConstant.INTERNAL_SERVER_ERROR;
                    break;
            }
            return action(response);
        }
    }
}
